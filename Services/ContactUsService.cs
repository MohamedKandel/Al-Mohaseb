using System;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class ContactUsService
{
    private readonly AppDBContext _context;

    public ContactUsService(AppDBContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<bool>> DeleteLocation(int locationId)
    {
        var location = await _context.Locations
            .FirstOrDefaultAsync(l => l.Id == locationId);

        if(location == null)
        {
            return new ApiResponse<bool>
            {
                code = 404,
                message = "Location not found with this ID",
                STATUS = STATUS.NOT_FOUND,
                data = false
            };
        }

        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();
        return new ApiResponse<bool>
        {
            code = 200,
            message = "Location deleted successfully",
            STATUS = STATUS.ACCEPTED,
            data = true
        };
    }

    public async Task<ApiResponse<bool>> DeletePhone(int phoneId)
    {
        var phone = await _context.AdminPhones
            .FirstOrDefaultAsync(l => l.Id == phoneId);

        if(phone == null)
        {
            return new ApiResponse<bool>
            {
                code = 404,
                message = "Phone not found with this ID",
                STATUS = STATUS.NOT_FOUND,
                data = false
            };
        }

        _context.AdminPhones.Remove(phone);
        await _context.SaveChangesAsync();
        return new ApiResponse<bool>
        {
            code = 200,
            message = "Phone deleted successfully",
            STATUS = STATUS.ACCEPTED,
            data = true
        };
    }
    
    public async Task<ApiResponse<ContactUsModelResponse>> Add(ContactUsModelAdd model)
    {
        var errors = new List<string>();

        var duplicatedPhones = model.Phones
            .GroupBy(p => p.Phone.Trim())
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);
        foreach (var phone in duplicatedPhones)
            errors.Add($"Phone '{phone}' is repeated");

        var duplicatedLocations = model.Locations
            .GroupBy(l => l.LocationName.Trim())
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);
        foreach (var location in duplicatedLocations)
            errors.Add($"Location '{location}' is repeated");

        if (errors.Count > 0)
        {
            return new ApiResponse<ContactUsModelResponse>
            {
                code = 400,
                message = "Invalid contact data",
                errors = errors,
                STATUS = STATUS.BAD_REQUEST
            };
        }

        // One transaction: the main row and its phones/locations succeed or fail together
        await using var transaction = await _context.Database.BeginTransactionAsync();

        var now = DateTime.UtcNow;

        // Is there already a contact record?
        var contact = await _context.ContactUs
            .OrderBy(c => c.Id)
            .FirstOrDefaultAsync();

        var isNew = contact == null;

        if (contact == null)
        {
            contact = new ContactUs { CreatedAt = now };
            _context.ContactUs.Add(contact);
        }

        contact.Email = model.Email.Trim();
        contact.ContactText = model.ContactText;
        contact.WorkingDays = model.WorkingDays;
        contact.WorkingTimes = model.WorkingTimes;
        contact.ExtraNotes = model.ExtraNotes;
        contact.FacebookUrl = model.FacebookUrl;
        contact.XUrl = model.XUrl;
        contact.YoutubeUrl = model.YoutubeUrl;
        contact.WhatsAppUrl = model.WhatsAppUrl;
        contact.UpdatedAt = now;                    // time of THIS save (insert or update)

        await _context.SaveChangesAsync();          // INSERT or UPDATE; contact.Id is known now

        // Replace the phones and the locations (delete the old ones, then add the new ones)
        await _context.AdminPhones
            .Where(p => p.ContactUsId == contact.Id)
            .ExecuteDeleteAsync();

        await _context.Locations
            .Where(l => l.ContactUsId == contact.Id)
            .ExecuteDeleteAsync();

        _context.AdminPhones.AddRange(model.Phones.Select(p => new AdminPhone
        {
            ContactUsId = contact.Id,
            Phone = p.Phone.Trim(),
            PhoneName = p.Name
        }));

        _context.Locations.AddRange(model.Locations.Select(l => new Location
        {
            ContactUsId = contact.Id,
            LocationName = l.LocationName.Trim(),
            Address = l.Address,
            AddressUrl = l.mapUrl
        }));

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new ApiResponse<ContactUsModelResponse>
        {
            code = isNew ? 201 : 200,
            message = isNew ? "Contact data created" : "Contact data updated",
            STATUS = isNew ? STATUS.CREATED : STATUS.ACCEPTED,
            data = new ContactUsModelResponse
            {
                Id = contact.Id,
                CreatedAt = contact.CreatedAt,
                UpdatedAt = contact.UpdatedAt
            }
        };
    }

    public async Task<ApiResponse<ContactUsModel>> GetContactData()
    {
        //var data = await _context.ContactUs.FirstOrDefaultAsync();
        var data = await _context.ContactUs
        .Include(c => c.AdminPhones)
        .Include(c => c.Locations)
        .AsSplitQuery()
        .AsNoTracking()
        .FirstOrDefaultAsync();
        
        if (data == null)
        {
            return new ApiResponse<ContactUsModel>
            {
                code = 404,
                STATUS = STATUS.NOT_FOUND,
                message = "No contact us added yet"
            };
        }

        var contactUsModel = new ContactUsModel
        {
            Id = data.Id,
            ContactText = data.ContactText,
            Email = data.Email,
            ExtraNotes = data.ExtraNotes,
            FacebookUrl = data.FacebookUrl,
            WhatsAppUrl = data.WhatsAppUrl,
            XUrl = data.XUrl,
            YoutubeUrl = data.YoutubeUrl,
            WorkingDays = data.WorkingDays,
            WorkingTimes = data.WorkingTimes,
            Phones = data.AdminPhones
            .Select(p => new AdminPhonesModel
            {
                Id = p.Id,
                Phone = p.Phone,
                Name = p.PhoneName!
            }).ToList(),
            Locations = data.Locations
            .Select(l => new LocationsModelAdd
            {
                Id = l.Id,
                Address = l.Address,
                LocationName = l.LocationName,
                mapUrl = l.AddressUrl!
            }).ToList(),
            UpdatedAt = DateTime.SpecifyKind(data.UpdatedAt, DateTimeKind.Utc) //data.UpdatedAt
        };

        return new ApiResponse<ContactUsModel>
        {
            code = 200,
            message = "Contact us",
            STATUS = STATUS.ACCEPTED,
            data = contactUsModel
        };
    }
}