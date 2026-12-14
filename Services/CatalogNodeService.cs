using System;
using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class CatalogNodeService
{
    private readonly AppDBContext _context;
    private readonly FileStorage _storage;

    // ServicePrices.Price is decimal(18,2)
    private const decimal MaxPrice = 9_999_999_999_999_999.99m;

    public CatalogNodeService(AppDBContext context, FileStorage storage)
    {
        _context = context;
        _storage = storage;
    }

    public async Task<ApiResponse<CatalogNodeModel>> AddCatalogNodeAsync(CatalogNodeModel model)
    {
        var name = model.Name?.Trim() ?? string.Empty;
        var description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        var errors = new List<string>();
        if (name.Length == 0) errors.Add("Name is required.");
        else if (name.Length > 200) errors.Add("Name must be 200 characters or less.");
        if (description?.Length > 1000) errors.Add("Description must be 1000 characters or less.");

        if (!Enum.IsDefined(model.NodeType))
            errors.Add("Invalid node type.");
        else if (model.NodeType == CatalogNodeType.Category)
        {
            if (model.Price != null) errors.Add("A category can't have a price.");
        }
        else
        {
            if (model.ParentId == null) errors.Add("ParentId is required for services.");
            if (model.Price == null || model.Price < 0) errors.Add("A service must have a price of 0 or more.");
            else if (model.Price > MaxPrice) errors.Add($"Price must not exceed {MaxPrice:0.00}.");
            if (model.CurrencyId == null) errors.Add("CurrencyId is required for services.");
        }

        if (errors.Count > 0)
            return new ApiResponse<CatalogNodeModel>
            {
                code = 400,
                STATUS = STATUS.BAD_REQUEST,
                message = "Validation failed.",
                data = null,
                errors = errors
            };

        if (model.NodeType == CatalogNodeType.Service)
        {
            var currencyExists = await _context.Currency
                .AsNoTracking()
                .AnyAsync(c => c.Id == model.CurrencyId);

            if (!currencyExists)
                return new ApiResponse<CatalogNodeModel>
                {
                    code = 400,
                    STATUS = STATUS.BAD_REQUEST,
                    message = "The specified currency does not exist.",
                    data = null,
                    errors = new List<string> { "The specified currency does not exist." }
                };
        }

        if (model.ParentId != null)
        {
            var parent = await _context.CatalogNodes
                .AsNoTracking()
                .Where(n => n.Id == model.ParentId)
                .Select(n => new { n.NodeType })
                .FirstOrDefaultAsync();

            if (parent == null)
                return new ApiResponse<CatalogNodeModel>
                {
                    code = 400,
                    STATUS = STATUS.BAD_REQUEST,
                    message = "The specified parent node does not exist.",
                    data = null,
                    errors = new List<string> { "The specified parent node does not exist." }
                };
            if (parent.NodeType != CatalogNodeType.Category)
                return new ApiResponse<CatalogNodeModel>
                {
                    code = 400,
                    STATUS = STATUS.BAD_REQUEST,
                    message = "Only a category can contain other nodes.",
                    data = null,
                    errors = new List<string> { "Only a category can contain other nodes." }
                };
        }

        // 3) Duplicate name under the same parent
        var exists = await _context.CatalogNodes
            .AnyAsync(n => n.ParentId == model.ParentId && n.Name == name);
        if (exists)
            return new ApiResponse<CatalogNodeModel>
            {
                code = 400,
                STATUS = STATUS.BAD_REQUEST,
                message = "A catalog node with the same name already exists under the specified parent.",
                data = null,
                errors = new List<string> { "A catalog node with the same name already exists under the specified parent." }
            };

        string? savedPath = null;
        var committed = false;
        try
        {
            if (model.Icon != null)
                savedPath = await _storage.SaveAsync(model.Icon);

            var node = new CatalogNode
            {
                ParentId = model.ParentId,
                Name = name,
                Description = description,
                NodeType = model.NodeType,
                Path = savedPath,
                CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
                UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),

                // Service only: EF inserts the node and its price in the same SaveChanges
                // (one transaction) and fills ServicePrices.ServiceID with the new node Id.
                Price = model.NodeType == CatalogNodeType.Service
                    ? new ServicesPrices
                    {
                        Price = model.Price!.Value,
                        CurrencyId = model.CurrencyId!.Value
                    }
                    : null
            };

            _context.CatalogNodes.Add(node);
            await _context.SaveChangesAsync();
            committed = true;

            return new ApiResponse<CatalogNodeModel>
            {
                STATUS = STATUS.CREATED,
                code = 201,
                message = "Catalog node added successfully.",
                data = new CatalogNodeModel
                {
                    ParentId = node.ParentId,
                    Name = node.Name,
                    Description = node.Description,
                    NodeType = node.NodeType,
                    Price = node.Price?.Price,
                    CurrencyId = node.Price?.CurrencyId
                }
            };
        }
        catch (FileValidationException ex)
        {
            return new ApiResponse<CatalogNodeModel>
            {
                code = 400,
                STATUS = STATUS.BAD_REQUEST,
                message = ex.Message,
                data = null,
                errors = new List<string> { ex.Message }
            };
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            return new ApiResponse<CatalogNodeModel>
            {
                code = 400,
                STATUS = STATUS.BAD_REQUEST,
                message = "A catalog node with the same name already exists under the specified parent.",
                data = null,
                errors = new List<string> { "A catalog node with the same name already exists under the specified parent." }
            };
        }
        finally
        {
            if (!committed) _storage.Delete(savedPath);
        }
    }

    public async Task<ApiResponse<List<CatalogTreeNode>>> GetCatalogNodesAsync(string baseUrl, bool includeInactive = false)
    {
        var query = _context.CatalogNodes.AsNoTracking();
        if (!includeInactive)
            query = query.Where(n => n.IsActive);

        // One query for the whole catalog
        var nodes = await query
            .OrderBy(n => n.SortOrder).ThenBy(n => n.Id)
            .Select(n => new
            {
                n.Id,
                n.ParentId,
                n.Name,
                n.NodeType,
                Price = n.Price != null ? (decimal?)n.Price.Price : null,
                CurrencyId = n.Price != null ? (int?)n.Price.CurrencyId : null,
                Currency = n.Price != null ? n.Price.Currency.Currency : null,
                n.IsActive,
                HasIcon = n.Path != null
            })
            .ToListAsync();

        baseUrl = baseUrl.TrimEnd('/');

        var map = nodes.ToDictionary(n => n.Id, n => new CatalogTreeNode
        {
            Id = n.Id,
            Name = n.Name,
            NodeType = n.NodeType,
            ParentId = n.ParentId,
            isActive = n.IsActive,
            Price = n.NodeType == CatalogNodeType.Service ? n.Price : null,
            //CurrencyId = n.NodeType == CatalogNodeType.Service ? n.CurrencyId : null,
            Currency = n.NodeType == CatalogNodeType.Service ? n.Currency : null,
            IconUrl = n.HasIcon ? $"{baseUrl}/api/CategoryService/{n.Id}/icon" : null,
            Children = n.NodeType == CatalogNodeType.Category ? new List<CatalogTreeNode>() : null
        });

        var roots = new List<CatalogTreeNode>();
        foreach (var n in nodes)
        {
            var item = map[n.Id];

            if (n.ParentId == null)
                roots.Add(item);
            else if (map.TryGetValue(n.ParentId.Value, out var parent) && parent.Children != null)
                parent.Children.Add(item);
        }

        return new ApiResponse<List<CatalogTreeNode>>
        {
            code = 200,
            STATUS = STATUS.ACCEPTED,
            message = "Catalog loaded successfully.",
            data = roots
        };
    }

    public async Task<(string FullPath, string ContentType)?> GetIconAsync(int id)
    {
        var relativePath = await _context.CatalogNodes
            .AsNoTracking()
            .Where(n => n.Id == id && n.IsActive)
            .Select(n => n.Path)
            .FirstOrDefaultAsync();

        if (string.IsNullOrEmpty(relativePath)) return null;

        var full = _storage.GetFullPath(relativePath);
        if (!File.Exists(full)) return null;

        var contentType = System.IO.Path.GetExtension(full).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream"
        };

        return (full, contentType);
    }
}