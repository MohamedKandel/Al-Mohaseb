using System;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;

namespace Al_Mohaseb_API.Services;

public class ReviewService
{
    private readonly AppDBContext _context;
    private readonly NotificationQueue _queue;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(AppDBContext context, NotificationQueue queue, ILogger<ReviewService> logger)
    {
        _context = context;
        _queue = queue;
        _logger = logger;
    }

    public async Task<ApiResponse<ReviewModel>> AddReview(ReviewModel model)
    {
        // Validate the model
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(model.CustomerId))
            errors.Add("CustomerId is required.");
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
            CustomerId = model.CustomerId,
            ReviewType = model.ReviewType,
            LocationId = model.LocationId,
            ServiceId = model.ServiceId,
            Rate = model.Rate,
            CustomerName = model.CustomerName,
            CompanyName = model.CompanyName,
            Comment = model.Comment,
            CreatedAt = DateTime.UtcNow
        };

        var notification = new Notifications
        {
            NotificationTitle = $"تم تقييم {model.CustomerName} لخدمة/موقع",
            NotificationMsg = $" قام بتقييم خدمة/موقع {model.CompanyName} بتقييم {model.Rate} نجوم",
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
            await _queue.EnqueueAsync(new NotificationJob(
                Title: notification.NotificationTitle,
                Body: notification.NotificationMsg,
                Data: new Dictionary<string, string>
                {
                    ["type"] = "review",
                    ["notificationId"] = notification.NotificiationId.ToString(),
                    ["reviewId"] = review.Id.ToString(),
                    ["reviewType"] = review.ReviewType.ToString()
                }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to queue FCM notification for review {ReviewId}", review.Id);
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
}