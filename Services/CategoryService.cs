using System;
using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class CategoryService
{
    private readonly AppDBContext? _context;
    private Files _files;
    public CategoryService(AppDBContext context)
    {
        _context = context;
        _files = Files.GetFiles();
    }

    public async Task<STATUS> AddCategory(CategoryModelAdd model)
    {
        var checkExists = await _context.Categories
            .FirstOrDefaultAsync(x => x.Name == model.Name);
        if (checkExists != null)
        {
            return STATUS.EXISTS;
        }

        var category = new Category
        {
            Name = model.Name,
            Thumbnail = await _files.ConvertToByteArray(model.Thumbnail),
            ContentType = model.Thumbnail.ContentType
        };

        _context.Categories.Add(category);

        await _context.SaveChangesAsync();

        return STATUS.CREATED;
    }

    public async Task<PagedResult<CategoryModelResponse>> GetAllCategories(
        PaginationParams paginationParams, string baseUrl
    )
    {
        var pageNumber = Math.Max(paginationParams.PageNumber, 1);
        var pageSize = Math.Clamp(paginationParams.PageSize, 1, 100);

        var query = _context.Categories.AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(c => c.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CategoryModelResponse
            {
                Id = c.Id,
                Name = c.Name,
                Services = c.Services
                    .Select(s => new ServiceModelResponse
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Price = s.Price,
                        Deposit = s.Deposit,
                        Remind = s.Price - s.Deposit,
                        Description = s.Description,
                        Url = $"{baseUrl}/api/Service/thumbnail/{s.Id}",
                        Documents = s.Documents
                            .Where(d => d.ServiceId == s.Id && d.IsValid)
                            .Select(d => new DocumentModelResponse
                            {
                                Id = d.Id,
                                Name = d.Name,
                                IsMandatory = d.IsMandatory
                            }).ToList()
                    })
                    .ToList()
            })
            .ToListAsync();

        foreach (var item in items)
        {
            item.Url = $"{baseUrl}/api/Category/thumbnail/{item.Id}";
        }

        return new PagedResult<CategoryModelResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Category?> GetCategoryAsync(int id)
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new Category
            {
                Thumbnail = c.Thumbnail,
                ContentType = c.ContentType
            })
            .FirstOrDefaultAsync();
    }
}