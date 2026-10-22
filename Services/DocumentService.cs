using System;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class DocumentService
{
    private readonly AppDBContext _context;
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

        if (serviceObject == null)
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

    public async Task<PagedResult<DocumentModelResponse>> GetAllDocuments(PaginationParams paginationParams, int ServiceID)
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

    public async Task<ApiResponse<List<RequestDocumentStatus>>> GetRequestDocumentStatus(string accountId, int ServiceID)
    {
        // Documents the service asks for (same filter used when a request is created)
        var serviceDocuments = await _context.Documents
            .AsNoTracking()
            .Where(d => d.ServiceId == ServiceID && d.IsValid)
            .OrderBy(d => d.Id)
            .Select(d => new { d.Id, d.Name, d.IsMandatory })
            .ToListAsync();

        if (serviceDocuments.Count == 0
            && !await _context.Services.AnyAsync(s => s.Id == ServiceID))
        {
            return new ApiResponse<List<RequestDocumentStatus>>
            {
                code = 404,
                STATUS = STATUS.NOT_FOUND,
                message = "Service not found"
            };
        }

        // Unpaid requests of this user for this service (RemainingReceipt is null).
        // Only the ids of the uploaded documents are loaded, never the file bytes.
        var unpaidRequests = await _context.Requests
            .AsNoTracking()
            .Where(r => r.CustomerId == accountId
                     && r.ServiceId == ServiceID
                     && r.RemainingReceipt == null)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .Select(r => new
            {
                r.Id,
                r.OrderCode,
                UploadedDocumentIds = r.Documents.Select(rd => rd.DocumentId).ToList()
            })
            .ToListAsync();

        // One status per service document: IsUploaded = it has a RequestDocument row
        List<RequestDocumentStatus> BuildStatuses(ICollection<int> uploadedIds) =>
            serviceDocuments
                .Select(d => new RequestDocumentStatus
                {
                    Id = d.Id,
                    Name = d.Name,
                    IsMandatory = d.IsMandatory,
                    IsUploaded = uploadedIds.Contains(d.Id)
                })
                .ToList();

        // 1. Unpaid request with ALL documents uploaded -> complete it first
        foreach (var request in unpaidRequests)
        {
            var uploaded = request.UploadedDocumentIds.ToHashSet();

            if (serviceDocuments.All(d => uploaded.Contains(d.Id)))
            {
                return new ApiResponse<List<RequestDocumentStatus>>
                {
                    code = 400,
                    STATUS = STATUS.INVALID,
                    message = $"You have an incomplete request for same service with Order code {request.OrderCode}, complete it first",
                    data = BuildStatuses(uploaded)
                };
            }
        }

        // 2. Unpaid request with some documents missing -> upload the missing ones
        //    (every unpaid request left here is partial; take the latest)
        var partialRequest = unpaidRequests.FirstOrDefault();
        if (partialRequest != null)
        {
            return new ApiResponse<List<RequestDocumentStatus>>
            {
                code = 200,
                STATUS = STATUS.ACCEPTED,
                message = $"You can upload the missing documents for request {partialRequest.OrderCode}",
                data = BuildStatuses(partialRequest.UploadedDocumentIds.ToHashSet())
            };
        }

        // 3. No requests, or all of them are complete -> upload everything from scratch
        return new ApiResponse<List<RequestDocumentStatus>>
        {
            code = 200,
            STATUS = STATUS.ACCEPTED,
            message = "Available to request this service",
            data = BuildStatuses(new HashSet<int>())
        };
    }
}
