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

}