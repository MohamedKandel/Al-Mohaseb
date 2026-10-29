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
        if (model == null)
        {
            return new ApiResponse<PaymentMethod>
            {
                code = 400,
                message = "Payment is empty",
                STATUS = STATUS.BAD_REQUEST
            };
        }

        var accountTypeExists = await _context.AccountTypes
        .AsNoTracking()
        .AnyAsync(ac => ac.Id == model.AccountType);

        if (!accountTypeExists)
        {
            return new ApiResponse<PaymentMethod>
            {
                code = 400,
                message = "Invalid account type",
                STATUS = STATUS.BAD_REQUEST
            };
        }

        var entity = new PaymentMethod
        {
            accountName = model.accountName,
            AccType = model.AccountType,
            Ipan = model.Ipan,
            notes = model.Notes
        };

        _context.PaymentMethods.Add(entity);
        await _context.SaveChangesAsync();
        return new ApiResponse<PaymentMethod>
        {
            code = 201,
            message = "Payment added successfully",
            STATUS = STATUS.CREATED,
            data = entity
        };
    }

    public async Task<ApiResponse<bool>> DeletePayment(int Id)
    {
        var payment = await _context.PaymentMethods
            .FirstOrDefaultAsync(p => p.Id == Id);

        if (payment == null)
        {
            return new ApiResponse<bool>
            {
                code = 404,
                message = "There is no payment with this ID",
                STATUS = STATUS.NOT_FOUND
            };
        }

        _context.PaymentMethods.Remove(payment);
        await _context.SaveChangesAsync();
        return new ApiResponse<bool>
        {
            code = 200,
            message = "Payment method deleted successfully",
            STATUS = STATUS.ACCEPTED
        };
    }

    public async Task<ApiResponse<List<GetPaymentModel>>> GetPaymentData()
    {
        var payments = await _context.PaymentMethods
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(pm => new GetPaymentModel
            {
                Id = pm.Id,
                accountName = pm.accountName,
                Ipan = pm.Ipan,
                Notes = pm.notes ?? string.Empty,
                AccountType = new AccountTypeModel
                {
                    Id = pm.AccType,
                    AccountType = pm.AccountTypes!.AccountType
                }
            })
            .ToListAsync();

        if (payments.Count == 0)
        {
            return new ApiResponse<List<GetPaymentModel>>
            {
                code = 404,
                message = "No payment added yet",
                STATUS = STATUS.NOT_FOUND
            };
        }

        return new ApiResponse<List<GetPaymentModel>>
        {
            code = 200,
            message = "Payment data",
            STATUS = STATUS.ACCEPTED,
            data = payments
        };
    }

    public async Task<ApiResponse<List<AccountTypeModel>>> GetAccountTypes()
    {
        var accountTypes = await _context.AccountTypes
            .AsNoTracking()
            .ToListAsync();

        if(accountTypes.Count == 0 || accountTypes == null)
        {
            return new ApiResponse<List<AccountTypeModel>>
            {
                code = 400,
                message = "Account types are empty",
                STATUS = STATUS.INVALID
            };
        }

        return new ApiResponse<List<AccountTypeModel>>
        {
            code = 200,
            message = "Account types",
            STATUS = STATUS.ACCEPTED,
            data = accountTypes
                .Select(ac => new AccountTypeModel
                {
                    Id = ac.Id,
                    AccountType = ac.AccountType
                }).ToList()
        };
    }
}