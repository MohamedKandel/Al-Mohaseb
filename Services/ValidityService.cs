using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class ValidityService
{
    private readonly AppDBContext _context;

    public ValidityService(AppDBContext context)
    {
        _context = context;
    }


    public async Task<ApiResponse<ValidityModel>> AddValidity(ValidityModel validityModel)
    {
        var entity = await _context.Validity
            .OrderBy(v => v.Id)
            .FirstOrDefaultAsync();

        var isNew = entity is null;

        if (isNew)
        {
            entity = new Validity();
            _context.Validity.Add(entity);
        }

        entity!.IsValid = validityModel.IsValid;
        entity.message = validityModel.message;
        entity.Phone = validityModel.Phone;

        await _context.SaveChangesAsync();

        return new ApiResponse<ValidityModel>
        {
            code = 200,
            message = isNew 
                ? "Validity record created successfully"
                : "Validity record updated successfully",
            STATUS = STATUS.ACCEPTED,
            data = new ValidityModel
            {
                IsValid = entity.IsValid,
                message = entity.message,
                Phone = entity.Phone
            }
        };
    }

    public async Task<ApiResponse<ValidityModel>> GetValidity()
    {
        var entity = await _context.Validity
            .OrderBy(v => v.Id)
            .FirstOrDefaultAsync();

        if (entity is null)
        {
            return new ApiResponse<ValidityModel>
            {
                code = 404,
                message = "No validity record found",
                STATUS = STATUS.NOT_FOUND,
                data = null
            };
        }

        return new ApiResponse<ValidityModel>
        {
            code = 200,
            message = "Validity record retrieved successfully",
            STATUS = STATUS.ACCEPTED,
            data = new ValidityModel
            {
                IsValid = entity.IsValid,
                message = entity.message,
                Phone = entity.Phone
            }
        };
    }

}