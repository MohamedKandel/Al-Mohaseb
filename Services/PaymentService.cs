using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class PaymentService
{
    private readonly AppDBContext _context;

    public PaymentService(AppDBContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<PaymentMethod>>> AddPaymentData(List<PaymentModel> models)
    {
        if (models == null || models.Count == 0)
        {
            return new ApiResponse<List<PaymentMethod>>
            {
                code = 400,
                message = "Payment list is empty",
                STATUS = STATUS.BAD_REQUEST // use whatever enum value you have
            };
        }

        var entities = models.Select(m => new PaymentMethod
        {
            accountName = m.accountName,
            Ipan = m.Ipan,
            notes = m.Notes
        }).ToList();

        await _context.PaymentMethods.AddRangeAsync(entities);
        await _context.SaveChangesAsync();

        return new ApiResponse<List<PaymentMethod>>
        {
            code = 200,
            message = "Payment data added",
            STATUS = STATUS.ACCEPTED,
            data = entities
        };
    }

    public async Task<ApiResponse<List<PaymentMethod>>> GetPaymentData()
    {
        var payments = await _context.PaymentMethods
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(pm => new PaymentMethod
            {
                Id = pm.Id,
                accountName = pm.accountName,
                Ipan = pm.Ipan,
                notes = pm.notes
            })
            .ToListAsync();

        if (payments.Count == 0)
        {
            return new ApiResponse<List<PaymentMethod>>
            {
                code = 404,
                message = "No payment added yet",
                STATUS = STATUS.NOT_FOUND
            };
        }

        return new ApiResponse<List<PaymentMethod>>
        {
            code = 200,
            message = "Payment data",
            STATUS = STATUS.ACCEPTED,
            data = payments
        };
    }
}