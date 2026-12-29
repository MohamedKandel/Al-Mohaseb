using System;
using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Models.DTO.Review;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class ReviewService
{
    private readonly AppDBContext _context;
    private readonly INotificationService _service;
    private readonly ILogger<ReviewService> _logger;
    private EmailTemplates _emailTemplates;
    private readonly EmailService _emailService;

    public ReviewService(AppDBContext context, INotificationService service, ILogger<ReviewService> logger, EmailService emailService)
    {
        _context = context;
        _service = service;
        _logger = logger;
        _emailTemplates = EmailTemplates.GetTemplates();
        _emailService = emailService;
    }


    public async Task<ApiResponse<ReviewModel>> AddReview(ReviewModel model, string customerId)
    {
        // 1) Validate
        var errors = new List<string>();
        if (!Enum.IsDefined(model.ReviewType))
            errors.Add("Invalid ReviewType.");
        if (model.ReviewType == ReviewType.Location && model.LocationId == null)
            errors.Add("LocationId is required for location reviews.");
        if (model.ReviewType == ReviewType.Service && model.ServiceId == null)
            errors.Add("ServiceId is required for service reviews.");
        if (model.Rate < 1 || model.Rate > 5)
            errors.Add("Rate must be between 1 and 5.");

        if (errors.Count > 0)
            return new ApiResponse<ReviewModel>
            {
                code = 400,
                STATUS = STATUS.BAD_REQUEST,
                message = "Validation failed.",
                data = null,
                errors = errors
            };

        // 2) Build entities
        var review = new Reviews
        {
            CustomerId = customerId,
            ReviewType = model.ReviewType,
            LocationId = model.LocationId,
            ServiceId = model.ServiceId,
            Rate = model.Rate,
            CustomerName = model.CustomerName,
            CompanyName = model.CompanyName,
            Comment = model.Comment,
            CreatedAt = DateTime.UtcNow
        };

        string type = model.ReviewType == ReviewType.Location ? "موقع" : "خدمة";

        var notification = new Notifications
        {
            NotificationTitle = $"تم تقييم {model.CustomerName} لـ{type}",
            NotificationMsg = $" قام بتقييم {type} {model.CompanyName} بتقييم {model.Rate} نجوم",
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            Review = review
        };

        // 3) Name of the rated service/location (based on ReviewType, not on ServiceId)
        string? ratingName = model.ReviewType == ReviewType.Service
            ? await _context.CatalogNodes
                .AsNoTracking()
                .Where(s => s.Id == model.ServiceId)
                .Select(s => s.Name)
                .FirstOrDefaultAsync()
            : await _context.Locations
                .AsNoTracking()
                .Where(l => l.Id == model.LocationId)
                .Select(l => l.LocationName)
                .FirstOrDefaultAsync();

        // 4) Save review + notification in one transaction (SaveChanges is atomic)
        _context.Reviews.Add(review);
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();

        // 5) Push notification: failure must not break the API
        try
        {
            await _service.SendToAdminsAsync(
                notification.NotificationTitle,
                notification.NotificationMsg,
                new Dictionary<string, string>
                {
                    ["type"] = "review",
                    ["notificationId"] = notification.NotificiationId.ToString(),
                    ["reviewId"] = review.Id.ToString(),
                    ["reviewType"] = review.ReviewType.ToString()
                });
        }
        catch (Exception ex)
        {
            errors.Add("Push notification failed to send.");
            _logger.LogError(ex, "FCM push failed for review {ReviewId}", review.Id);
        }

        // 6) Emails: independent from the push, and each email isolated
        try
        {
            var emails = await GetAdminEmailsAsync();

            if (emails.Count == 0)
            {
                _logger.LogWarning("No admin email found for review {ReviewId}", review.Id);
                errors.Add("No admin email configured.");
            }
            else
            {
                var body = _emailTemplates.GenerateNewReviewAdminEmailTemplate(
                    "منصة المحاسب",
                    model.CustomerName,
                    model.CompanyName,
                    model.Rate,
                    model.Comment,
                    model.ReviewType,
                    ratingName!);

                var failed = 0;
                foreach (var email in emails)
                {
                    try
                    {
                        _emailService.SendEmail(email, "تقييم جديد", body);
                    }
                    catch (Exception ex)
                    {
                        failed++;
                        _logger.LogError(ex, "Email to {Email} failed for review {ReviewId}", email, review.Id);
                    }
                }

                if (failed > 0)
                    errors.Add("Email notification failed for some admins.");
            }
        }
        catch (Exception ex)
        {
            errors.Add("Email notification failed to send.");
            _logger.LogError(ex, "Email step failed for review {ReviewId}", review.Id);
        }

        // 7) Review is saved, so return 201 with any notification errors
        return new ApiResponse<ReviewModel>
        {
            code = 201,
            STATUS = STATUS.CREATED,
            message = "Review added successfully.",
            data = model,
            errors = errors
        };
    }

    public async Task<PagedResult<GetReviewes>> GetAllReviews(PaginationParams paginationParams)
    {
        var pageNumber = Math.Max(paginationParams.PageNumber, 1);
        var pageSize = Math.Clamp(paginationParams.PageSize, 1, 100);

        var query = _context.Reviews.AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(c => c.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new GetReviewes
            {
                Id = c.Id,
                Rate = c.Rate,
                Comment = c.Comment,
                CompanyName = c.CompanyName,
                CustomerName = c.CustomerName,
                ReviewType = c.ReviewType,
                CreatedAt = c.CreatedAt,
                LocationName = c.ReviewType == ReviewType.Location ? c.Location!.LocationName : "",
                ServiceName = c.ReviewType == ReviewType.Service ? c.Catalog!.Name : ""
            }).ToListAsync();

        return new PagedResult<GetReviewes>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    private async Task<List<string>> GetAdminEmailsAsync()
    {
        var contactEmail = await _context.ContactUs
            .AsNoTracking()
            .Select(c => c.Email)
            .FirstOrDefaultAsync();

        if (!string.IsNullOrWhiteSpace(contactEmail))
            return new List<string> { contactEmail };

        return await _context.Accounts
            .AsNoTracking()
            .Where(a => a.RoleId == 1 && a.Email != null && a.Email != "")
            .Select(a => a.Email!)
            .Distinct()
            .ToListAsync();
    }

    public async Task<ApiResponse<List<GetReviewes>>> GetAllReviewes(PaginationParams paginationParams)
    {
        var query = _context.Reviews.AsQueryable();

        // Apply pagination
        var totalCount = await query.CountAsync();
        var reviews = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .Select(r => new GetReviewes
            {
                Id = r.Id,
                ReviewType = r.ReviewType,
                LocationName = r.LocationId != null ? r.Location!.LocationName : string.Empty,
                ServiceName = r.ServiceId != null ? r.Catalog!.Name : string.Empty,
                Rate = r.Rate,
                CustomerName = r.CustomerName,
                CompanyName = r.CompanyName != null ? r.CompanyName : string.Empty,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        if (reviews.Count == 0 || reviews == null)
        {
            return new ApiResponse<List<GetReviewes>>
            {
                code = 404,
                message = "No reviews found.",
                data = null,
                STATUS = STATUS.NOT_FOUND
            };
        }

        return new ApiResponse<List<GetReviewes>>
        {
            code = 200,
            message = "Reviews retrieved successfully.",
            data = reviews,
            STATUS = STATUS.ACCEPTED
        };
    }

}