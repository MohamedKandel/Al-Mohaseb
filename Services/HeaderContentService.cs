using Microsoft.EntityFrameworkCore;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Al_Mohaseb_API.Common;

namespace Al_Mohaseb_API.Services;

public class HeaderContentService
{
    private readonly AppDBContext _context;
    private readonly FileStorage _storage;

    public HeaderContentService(AppDBContext context, FileStorage storage)
    {
        _context = context;
        _storage = storage;
    }

    public async Task<ApiResponse<HeaderResponse>> AddHeaderContent(HeaderModel model, string baseUrl)
    {
        if (model.Cover == null)
            return Fail(400, STATUS.BAD_REQUEST, "Cover image is required");

        if (Path.GetExtension(model.Cover.FileName).ToLowerInvariant() == ".pdf")
            return Fail(400, STATUS.BAD_REQUEST, "Cover must be an image");

        string? savedPath = null;
        try
        {
            savedPath = await _storage.SaveAsync(model.Cover);

            var oldHeaders = await _context.HeaderContents
                .Where(h => h.isValid)
                .ToListAsync();
            oldHeaders.ForEach(h => h.isValid = false);

            var header = new HeaderContent
            {
                title = model.Title,
                description = model.Description,
                Cover = savedPath,
                isValid = true
            };
            _context.HeaderContents.Add(header);

            await _context.SaveChangesAsync();   // update + insert together

            return Success(201, STATUS.CREATED, "Object created successfully", header, baseUrl);
        }
        catch (FileValidationException ex)
        {
            return Fail(400, STATUS.BAD_REQUEST, ex.Message);
        }
        catch (Exception)
        {
            _storage.Delete(savedPath);
            return Fail(500, STATUS.BAD_REQUEST, "Unexpected error"); // use your server-error STATUS
        }
    }

    public async Task<ApiResponse<HeaderResponse>> GetHeaderContent(string baseUrl)
    {
        var header = await _context.HeaderContents
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.isValid);

        return header == null
            ? Fail(404, STATUS.NOT_FOUND, "Header content not found")
            : Success(200, STATUS.ACCEPTED, "Success", header, baseUrl);
    }

    public async Task<string?> GetCoverPath(int id)
    {
        var cover = await _context.HeaderContents
            .AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => h.Cover)
            .FirstOrDefaultAsync();

        if (string.IsNullOrEmpty(cover)) return null;

        var fullPath = _storage.GetFullPath(cover);
        return File.Exists(fullPath) ? fullPath : null;
    }

    private static ApiResponse<HeaderResponse> Success(
        int code, STATUS status, string message, HeaderContent header, string baseUrl) => new()
    {
        code = code,
        STATUS = status,
        message = message,
        data = new HeaderResponse
        {
            Title = header.title,
            Description = header.description,
            Cover = $"{baseUrl.TrimEnd('/')}/api/Header/{header.Id}/cover"
        }
    };

    private static ApiResponse<HeaderResponse> Fail(int code, STATUS status, string error) => new()
    {
        code = code,
        STATUS = status,
        message = "Error occurred",
        data = null,
        errors = new List<string> { error }
    };
}