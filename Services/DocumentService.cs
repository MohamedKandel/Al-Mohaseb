using System;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class DocumentService
{
    private readonly AppDBContext? _context;
    public DocumentService(AppDBContext context)
    {
        _context = context;
    }
    
    public async Task<STATUS> AddDocument(DocumentModelAdd model)
    {
        var checkExists = await _context.Documents
            .FirstOrDefaultAsync(x => x.Name == model.Name && x.ServiceId == model.ServiceId);
        if (checkExists != null)
        {
            return STATUS.EXISTS;
        }

        var serviceObject = await _context.Services
            .FirstOrDefaultAsync(c => c.Id == model.ServiceId);

        if(serviceObject == null)
        {
            return STATUS.NOT_FOUND;
        }

        var document = new Documents
        {
            Name = model.Name,
            IsMandatory = model.IsMandatory,
            IsValid = model.IsValid,
            ServiceId = model.ServiceId,
            Service = serviceObject
        };

        _context.Documents.Add(document);

        await _context.SaveChangesAsync();

        return STATUS.CREATED;
    }

    public async Task<PagedResult<DocumentModelResponse>> GetAllDocuments (PaginationParams paginationParams, int ServiceID)
    {
        var pageNumber = Math.Max(paginationParams.PageNumber, 1);
        var pageSize = Math.Clamp(paginationParams.PageSize, 1, 100);

        var query = _context.Documents.AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(d => d.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Where(d => d.IsValid && d.ServiceId == ServiceID)
            .Select(d => new DocumentModelResponse
            {
                Id = d.Id,
                Name = d.Name,
                IsMandatory = d.IsMandatory
            })
            .ToListAsync();

        return new PagedResult<DocumentModelResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
