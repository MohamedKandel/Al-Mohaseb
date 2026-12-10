using System;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO.Dcouments;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class DocumentService
{
    private readonly AppDBContext _context;

    public DocumentService(AppDBContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<List<ServiceDocument>>> GetServiceDocuments(int serviceId, bool includeInActive = false)
    {
        var documents = await _context.CatalogNodes
            .AsNoTracking()
            .Where(c => c.Id == serviceId)
            .SelectMany(c => c.Documents)
            .Where(d => includeInActive || d.IsActive)
            .Select(d => new ServiceDocument
            {
                Id = d.Id,
                Name = d.Name,
                IsActive = d.IsActive,
                IsMandatory = d.IsMandatory
            })
            .ToListAsync();

        if (documents.Count == 0)
        {
            return new ApiResponse<List<ServiceDocument>>
            {
                code = 404,
                message = "There is no documents for this service",
                STATUS = STATUS.NOT_FOUND
            };
        }

        return new ApiResponse<List<ServiceDocument>>
        {
            code = 200,
            message = "Documents returned successfully",
            data = documents
        };
    }

    public async Task<ApiResponse<ServiceDocument>> AddServiceDocument(AddDocument document)
    {
        var service = await _context.CatalogNodes
            .Include(c => c.Documents)
            .FirstOrDefaultAsync(c => c.Id == document.ServiceId && c.NodeType == CatalogNodeType.Service);

        if (service == null)
        {
            return new ApiResponse<ServiceDocument>
            {
                code = 404,
                message = "Service not found or is not a service node",
                STATUS = STATUS.NOT_FOUND
            };
        }

        var newDocument = new Document
        {
            Name = document.Name,
            IsMandatory = document.IsMandatory,
            IsActive = true
        };

        service.Documents.Add(newDocument);
        await _context.SaveChangesAsync();

        return new ApiResponse<ServiceDocument>
        {
            code = 201,
            message = "Document added successfully",
            data = new ServiceDocument
            {
                Id = newDocument.Id,
                Name = newDocument.Name,
                IsMandatory = newDocument.IsMandatory,
                IsActive = newDocument.IsActive
            }
        };
    }
}