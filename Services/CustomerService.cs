using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class CustomerService
{
    private readonly AppDBContext _context;

    public CustomerService(AppDBContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CustomerView>> GetAllCustomers(PaginationParams paginationParams, bool? isSpam)
    {

        var pageNumber = Math.Max(paginationParams.PageNumber, 1);
        var pageSize = Math.Clamp(paginationParams.PageSize, 1, 100);

        var query = _context.CustomerViews
            .AsNoTracking();

        if (isSpam.HasValue)
        {
            query = query.Where(c => c.IsSpam == isSpam);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerView
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                Phone = c.Phone,
                RoleID = c.RoleID,
                Role = c.Role,
                IsActive = c.IsActive,
                IsSpam = c.IsSpam,
                Country = c.Country,
                City = c.City
            }).ToListAsync();

        return new PagedResult<CustomerView>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ApiResponse<bool>> BlockOrUnblock(CustomerBlockModel model)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.AccountId == model.AccountID);

        if (customer == null)
        {
            return new ApiResponse<bool>
            {
                code = 404,
                message = $"No customer with ID {model.AccountID}",
                STATUS = STATUS.NOT_FOUND
            };
        }

        bool newValue = !customer.IsSpam;

        customer.IsSpam = newValue;
        await _context.SaveChangesAsync();

        return new ApiResponse<bool>
        {
            code = 200,
            message = newValue ? "Customer blocked successfully" :
                "Customer unblocked successfully",
            data = newValue
        };
    }

    public async Task<ApiResponse<string>> ChangeRole(CustomerBlockModel model)
    {
        var user = await _context.Accounts
            .FirstOrDefaultAsync(c => c.Id == model.AccountID);

        if(user == null)
        {
            return new ApiResponse<string>
            {
                code = 404,
                message = "No user found with this ID",
                STATUS = STATUS.NOT_FOUND
            };
        }

        int newValue = -1;
        if(user.RoleId == 1)
        {
            newValue = 2;
        } else
        {
            newValue = 1;
        }

        user.RoleId = newValue;

        var RoleName = await _context.Roles
            .FirstOrDefaultAsync(r => r.Id == newValue);

        await _context.SaveChangesAsync();

        return new ApiResponse<string>
        {
            code = 200,
            message = $"Role updated to {RoleName!.RoleAr} successfully",
            STATUS = STATUS.ACCEPTED,
            data = RoleName!.RoleAr
        };
    }

}