using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class ClientsService
{
    private readonly AppDBContext _context;
    private /*readonly*/ Files _files;

    public ClientsService(AppDBContext context)
    {
        _context = context;
        _files = Files.GetFiles();
    }

    public async Task<ApiResponse<GetClientsModel>> AddClient(AddClientModel model)
    {
        var entity = new Clients
        {
            Name = model.Name,
            Description = model.Description,
            Img = model.Image != null ? await _files.ConvertToByteArray(model.Image) : null,
            ContentType = model.Image != null ? model.Image.ContentType : null,
            isValid = true
        };

        _context.Clients.Add(entity);

        await _context.SaveChangesAsync();

        return new ApiResponse<GetClientsModel>
        {
            code = 201,
            STATUS = STATUS.CREATED,
            message = "Client added successfully"
        };
    }

    public async Task<ApiResponse<bool>> DeleteClient(int Id)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == Id);

        if (client == null)
        {
            return new ApiResponse<bool>
            {
                code = 404,
                STATUS = STATUS.NOT_FOUND,
                message = "No client with this ID"
            };
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return new ApiResponse<bool>
        {
            code = 200,
            message = "Deleted successfully",
            STATUS = STATUS.ACCEPTED,
            data = true
        };
    }

    public async Task<PagedResult<GetClientsModel>> GetClients(PaginationParams paginationParams, string baseUrl)
    {
        var pageNumber = Math.Max(paginationParams.PageNumber, 1);
        var pageSize = Math.Clamp(paginationParams.PageSize, 1, 100);

        var query = _context.Clients.AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(c => c.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new GetClientsModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Url = $"{baseUrl}/api/Clients/thumbnail/{c.Id}"
            }).ToListAsync();

        return new PagedResult<GetClientsModel>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Clients?> GetClientsAsync(int id)
    {
        return await _context.Clients
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new Clients
            {
                Img = c.Img,
                ContentType = c.ContentType
            })
            .FirstOrDefaultAsync();
    }

}