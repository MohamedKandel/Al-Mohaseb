using System;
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

    public ReviewService(AppDBContext context, INotificationService service, ILogger<ReviewService> logger)
    {
        _context = context;
        _service = service;
        _logger = logger;
    }


    public async Task<ApiResponse<ReviewModel>> AddReview(ReviewModel model, string customerId)
    {
        // Validate the model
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

        // Create a new review entity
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
            CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
            Review = review
        };

        // Save both rows in one transaction
        _context.Reviews.Add(review);
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();   // the FCM push happens only AFTER this succeeds

        // Queue the FCM push (a failure here must never break the API response)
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
            _logger.LogError(ex, "Failed to send FCM notification for review {ReviewId}", review.Id);
        }

        // Return the created review
        return new ApiResponse<ReviewModel>
        {
            code = 201,
            STATUS = STATUS.CREATED,
            message = "Review added successfully.",
            data = model,
            errors = null
        };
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