using System;
using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class ServiceHandler
{
    private readonly AppDBContext? _context;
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
            Thumbnail = await _files.ConvertToByteArray(model.Thumbnail),
            ContentType = model.Thumbnail.ContentType,
            CategoryId = model.CategoryId,
            Price = model.Price,
            Deposit = model.Deposit,
            Category = categoryObject,
        };

        _context.Services.Add(service);

        await _context.SaveChangesAsync();

        return STATUS.CREATED;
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
            .Where(s => s.CategoryId == CategoryID)
            .Select(s => new ServiceModelResponse
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Price = s.Price,
                Deposit = s.Deposit,
                Remind = s.Price - s.Deposit,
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