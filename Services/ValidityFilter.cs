using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class ValidityFilter : IAsyncActionFilter
{
    private readonly AppDBContext _context;

    public ValidityFilter(AppDBContext context) => _context = context;

    public async Task OnActionExecutionAsync(ActionExecutingContext ctx, ActionExecutionDelegate next)
    {
        // Skip controllers/actions marked with [SkipValidity]
        if (ctx.ActionDescriptor.EndpointMetadata.OfType<SkipValidityAttribute>().Any())
        {
            await next();
            return;
        }

        var record = await _context.Validity
            .AsNoTracking()
            .OrderBy(v => v.Id)
            .FirstOrDefaultAsync();

        if (record is { IsValid: false })
        {
            ctx.Result = new ObjectResult(new ApiResponse<ValidityModel?>
            {
                code = 503,
                message = record.message!,
                STATUS = STATUS.INACTIVE,
                data = new ValidityModel
                {
                    IsValid = record.IsValid,
                    message = record.message,
                    Phone = record.Phone
                }
            })
            {
                StatusCode = 503
            };
            return;
        }

        await next();
    }
}