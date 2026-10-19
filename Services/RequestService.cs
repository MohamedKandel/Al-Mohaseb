using System;
using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class RequestService
{
    private readonly AppDBContext _context;
    private Files _files;

    private const long MaxFileSize = 5 * 1024 * 1024;       // 5 MB

    public RequestService(AppDBContext context)
    {
        _context = context;
        _files = Files.GetFiles();
    }

    /// <summary>
    /// Creates a request for the customer identified by <paramref name="accountId"/>
    /// (taken from the token) and stores the InstaPay deposit receipt together with
    /// the service's documents. Everything is saved in a single SaveChanges call,
    /// so it is all-or-nothing.
    /// </summary>
    public async Task<ApiResponse<RequestModelResponse>> AddRequest(string accountId, RequestModelAdd model)
    {
        // 1. The account must belong to a customer
        var customerExists = await _context.Customers
            .AsNoTracking()
            .AnyAsync(c => c.AccountId == accountId);

        if (!customerExists)
        {
            return new ApiResponse<RequestModelResponse>
            {
                code = 404,
                message = "User not found",
                STATUS = STATUS.NOT_FOUND
            };
            //return Fail(STATUS.NOT_FOUND, 404, "Customer not found");
        }

        // 2. The service must exist
        var serviceExists = await _context.Services
            .AsNoTracking()
            .AnyAsync(s => s.Id == model.ServiceID);

        if (!serviceExists)
        {
            return new ApiResponse<RequestModelResponse>
            {
                code = 404,
                message = "Service Not found",
                STATUS = STATUS.NOT_FOUND
            };
            //return Fail(STATUS.NOT_FOUND, 404, "Service not found");
        }

        // 3. Required documents are dynamic: whatever is registered (and valid) for this service
        var serviceDocuments = (await _context.Documents
            .AsNoTracking()
            .Where(d => d.ServiceId == model.ServiceID && d.IsValid)
            .Select(d => new { d.Id, d.Name, d.IsMandatory })
            .ToListAsync())
            .ToDictionary(d => d.Id);

        // 4. Validate all files and collect every problem (not just the first one)
        var errors = new List<string>();

        // InstaPay deposit receipt: always required
        var receipt = await ReadFileAsync(model.InstaPay, "InstaPay", errors);

        var uploads = new List<(int DocumentId, byte[] Content, string ContentType)>();
        var uploadedIds = new HashSet<int>();

        // DocumentIDs[i] is the document that Documents[i] fulfils (same order, same count).
        // The client only decides WHICH document and the file; the name and the mandatory
        // flag are always read from the database.
        if (model.DocumentIDs.Count != model.Documents.Count)
        {
            errors.Add("DocumentIDs and Documents must contain the same number of items, in the same order");
        }
        else
        {
            for (var i = 0; i < model.Documents.Count; i++)
            {
                var documentId = model.DocumentIDs[i];

                if (!serviceDocuments.TryGetValue(documentId, out var doc))
                {
                    errors.Add($"Document {documentId} does not belong to this service");
                    continue;
                }

                if (!uploadedIds.Add(documentId))
                {
                    errors.Add($"Document '{doc.Name}' was uploaded more than once");
                    continue;
                }

                var file = await ReadFileAsync(model.Documents[i], doc.Name, errors);
                if (file != null)
                {
                    uploads.Add((doc.Id, file.Value.Content, file.Value.ContentType));
                }
            }

            // Every mandatory document of the service must be present
            foreach (var doc in serviceDocuments.Values.Where(d => d.IsMandatory && !uploadedIds.Contains(d.Id)))
            {
                errors.Add($"Mandatory document '{doc.Name}' is missing");
            }
        }

        if (errors.Count > 0 || receipt == null)
        {
            return new ApiResponse<RequestModelResponse>
            {
                code = 400,
                message = "Invalid request files",
                errors = errors,
                STATUS = STATUS.BAD_REQUEST
            };
            //return Fail(STATUS.BAD_REQUEST, 400, "Invalid request files", errors);
        }

        // 5. Insert the request with its documents in one transaction (one SaveChanges)
        var request = new Request
        {
            CustomerId = accountId,
            ServiceId = model.ServiceID,
            DepositReceipt = receipt.Value.Content,
            DepositContentType = receipt.Value.ContentType
        };

        foreach (var upload in uploads)
        {
            request.Documents.Add(new RequestDocument
            {
                CustomerId = accountId,
                DocumentId = upload.DocumentId,
                Content = upload.Content,
                ContentType = upload.ContentType
            });
        }

        _context.Requests.Add(request);
        await _context.SaveChangesAsync();

        // OrderCode is computed by the database and is read back after the insert
        return new ApiResponse<RequestModelResponse>
        {
            code = 201,
            message = "Request submitted successfully",
            STATUS = STATUS.CREATED,
            data = new RequestModelResponse
            {
                Id = request.Id,
                OrderCode = request.OrderCode
            }
        };
    }
    private async Task<(byte[] Content, string ContentType)?> ReadFileAsync(
        IFormFile? file, string label, List<string> errors)
    {
        if (file == null || file.Length == 0)
        {
            errors.Add($"'{label}' file is required");
            return null;
        }

        if (file.Length > MaxFileSize)
        {
            errors.Add($"'{label}' exceeds the 5 MB limit");
            return null;
        }

        var content = await _files.ConvertToByteArray(file);
        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType;

        return (content, contentType);
    }

    public async Task<STATUS> ReadRequest(ReadRequestModel model)
    {
        var request = await _context.Requests
            .FirstOrDefaultAsync(r => r.Id == model.Id
            && r.OrderCode == model.OrderCode);

        if (request == null)
        {
            return STATUS.NOT_FOUND;
        }

        if (request.IsRead)
        {
            return STATUS.INVALID;
        }

        request.IsRead = true;
        await _context.SaveChangesAsync();
        return STATUS.ACCEPTED;
    }

    // get account id from token in controller
    public async Task<PagedResult<CustomerOrdersView>> GetCstOrders(PaginationParams paginationParams, string accountID, bool? allPaid)
    {
        var pageNumber = Math.Max(paginationParams.PageNumber, 1);
        var pageSize = Math.Clamp(paginationParams.PageSize, 1, 100);

        var query = _context.CstOrders
            .AsNoTracking()
            .Where(cs => cs.CustomerID == accountID);

        if(allPaid.HasValue)
        {
            query = query.Where(cs => cs.IsPaidComplete == allPaid);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerOrdersView
            {
                CustomerID = c.CustomerID,
                CategoryID = c.CategoryID,
                ServiceID = c.ServiceID,
                OrderCode = c.OrderCode,
                Category = c.Category,
                Service = c.Service,
                RequestID = c.RequestID,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                Price = c.Price,
                IsPaidComplete = c.IsPaidComplete
            }).ToListAsync();

        return new PagedResult<CustomerOrdersView>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }  

    // get all requests for admin only
    public async Task<PagedResult<CustomerOrderResponse>> GetCustomerOrdersAdmin(PaginationParams paginationParams, string baseUrl, bool? isSpam)
    {
        var pageNumber = Math.Max(paginationParams.PageNumber, 1);
        var pageSize = Math.Clamp(paginationParams.PageSize, 1, 100);

        var query = _context.OrdersAdmin.AsNoTracking();

        if(isSpam.HasValue)
        {
            query = query.Where(cst => cst.IsSpam == isSpam);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(d => d.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new CustomerOrderResponse
            {
                Id = d.Id,
                Name = d.Name,
                Code = d.Code,
                CreatedAt = d.CreatedAt,
                Deposit = d.Deposit,
                Email = d.Email,
                IsRead = d.IsRead,
                IsSpam = d.IsSpam,
                Phone = d.Phone,
                Price = d.Price,
                Remind = d.Remind,
                Service = d.Service,
                ReceiptUrl = $"{baseUrl}/api/Request/thumbnail/{d.Id}"
            }).ToListAsync();

        return new PagedResult<CustomerOrderResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<CustomerOrdersAdmin?> GetRequestAsync(int id)
    {
        return await _context.OrdersAdmin
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CustomerOrdersAdmin
            {
                Receipt = c.Receipt,
                ContentType = c.ContentType
            })
            .FirstOrDefaultAsync();
    }
}