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

    public async Task<ApiResponse<PaymentMethod>> AddPaymentData(PaymentModel model)
    {
        var entity = await _context.PaymentMethods
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync();

        var isUpdate = entity != null;

        if (isUpdate)
        {
            entity!.Ipan = model.Ipan;
            entity.accountName = model.accountName;
            entity.notes = model.Notes;
        }
        else
        {
            entity = new PaymentMethod
            {
                Ipan = model.Ipan,
                accountName = model.accountName,
                notes = model.Notes
            };

            _context.PaymentMethods.Add(entity);
        }

        await _context.SaveChangesAsync();

        return new ApiResponse<PaymentMethod>
        {
            code = 200,
            message = isUpdate
                ? "Payment information updated successfully"
                : "Payment information added successfully",
            data = entity,
            STATUS = STATUS.ACCEPTED
        };
    }

    public async Task<ApiResponse<PaymentModel>> GetPaymentData()
    {
        var paymentObject = await _context.PaymentMethods
            .OrderBy(p => p.Id)
            .FirstOrDefaultAsync();

        if(paymentObject == null)
        {
            return new ApiResponse<PaymentModel>
            {
                code = 404,
                message = "No payment added yet",
                STATUS = STATUS.NOT_FOUND
            };
        }

        return new ApiResponse<PaymentModel>
        {
            code = 200,
            message = "Payment data",
            data = new PaymentModel
            {
                Ipan = paymentObject.Ipan,
                accountName = paymentObject.accountName,
                Notes = paymentObject.notes
            },
            STATUS = STATUS.ACCEPTED
        };
    }
}