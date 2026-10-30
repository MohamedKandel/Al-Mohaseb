using System;
using System.Runtime.Intrinsics.Arm;
using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class ServiceHandler
{
    private readonly AppDBContext _context;
    private Files _files;
    public ServiceHandler(AppDBContext context)
    {
        _context = context;
        _files = Files.GetFiles();
    }

    public async Task<STATUS> AddService(ServiceModelAdd model)
    {
        var checkExists = await _context.Services
            .FirstOrDefaultAsync(x => x.Name == model.Name && x.CategoryId == model.CategoryId);
        if (checkExists != null)
        {
            return STATUS.EXISTS;
        }

        var categoryObject = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == model.CategoryId);

        if (categoryObject == null)
        {
            return STATUS.NOT_FOUND;
        }

        var service = new Service
        {
            Name = model.Name,
            Description = model.Description,
            Thumbnail = await _files.ConvertToByteArray(model.Thumbnail!),
            ContentType = model.Thumbnail!.ContentType,
            CategoryId = model.CategoryId,
            Price = model.Price,
            Deposit = model.Deposit,
            Category = categoryObject,
        };

        _context.Services.Add(service);

        await _context.SaveChangesAsync();

        return STATUS.CREATED;
    }

    // delete service (admin only)
    public async Task<ApiResponse<bool>> DeleteService(int serviceID)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == serviceID);

        if (service == null)
        {
            return new ApiResponse<bool>
            {
                code = 404,
                STATUS = STATUS.NOT_FOUND,
                message = "No Service found with this ID"
            };
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {

            var documents = await _context.Documents
                .Where(d => d.ServiceId == serviceID)
                .ToListAsync();

            var requests = await _context.Requests
                .Where(r => r.ServiceId == serviceID)
                .ToListAsync();

            var requestIds = requests.Select(r => r.Id).ToList();

            var requestDocuments = await _context.RequestDocuments
                .Where(rd => requestIds.Contains(rd.RequestId))
                .ToListAsync();

            _context.RequestDocuments.RemoveRange(requestDocuments);
            _context.Requests.RemoveRange(requests);
            _context.Documents.RemoveRange(documents);
            _context.Services.Remove(service);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new ApiResponse<bool>
            {
                code = 200,
                STATUS = STATUS.ACCEPTED,
                message = "Service and all related requests and documents deleted",
                data = true
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return new ApiResponse<bool>
            {
                code = 500,
                STATUS = STATUS.INVALID,
                message = $"Failed to delete service: {ex.Message}"
            };
        }
    }

    public async Task<PagedResult<ServiceModelResponse>> GetAllServices(
        PaginationParams paginationParams, string baseUrl, int CategoryID
    )
    {
        var pageNumber = Math.Max(paginationParams.PageNumber, 1);
        var pageSize = Math.Clamp(paginationParams.PageSize, 1, 100);

        var query = _context.Services.AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Where(s => s.CategoryId == CategoryID
                && s.Category!.IsValid)
            .Select(s => new ServiceModelResponse
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Price = s.Price,
                Deposit = s.Deposit,
                Remind = s.Price - s.Deposit,
                count = s.Documents.Count(d => d.IsValid),
                Documents = s.Documents
                    .Where(d => d.IsValid && d.ServiceId == s.Id)
                    .Select(d => new DocumentModelResponse
                    {
                        Id = d.Id,
                        Name = d.Name,
                        IsMandatory = d.IsMandatory
                    }).ToList()
            })
            .ToListAsync();

        foreach (var item in items)
        {
            item.Url = $"{baseUrl}/api/Service/thumbnail/{item.Id}";
        }

        return new PagedResult<ServiceModelResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Service?> GetServiceAsync(int id)
    {
        return await _context.Services
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(c => new Service
            {
                Thumbnail = c.Thumbnail,
                ContentType = c.ContentType
            })
            .FirstOrDefaultAsync();
    }
}