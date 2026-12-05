using System;
using System.Text;
using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Encryptor;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Services;

public class AuthService
{
    private readonly AppDBContext _context;
    private readonly EmailService _emailService;
    private readonly JwtService _jwt;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IOtpHasher _otpHasher;
    private readonly TimeSpan OtpLifetime = TimeSpan.FromMinutes(5);
    private readonly TimeSpan OtpResendWindow = TimeSpan.FromMinutes(2);
    private string OtpContext(Account account) => $"{account.Id}:email-activation";
    private Utils _utils;
    private EmailTemplates _emailTemplates;
    private Security _security;

    public AuthService(AppDBContext context, EmailService emailService, JwtService jwt,
                       IPasswordHasher passwordHasher, IOtpHasher otpHasher)
    {
        _context = context;
        _emailService = emailService;
        _jwt = jwt;
        _passwordHasher = passwordHasher;
        _otpHasher = otpHasher;
        _utils = Utils.Instance;
        _emailTemplates = EmailTemplates.GetTemplates();
        _security = Security.GetSecurity();
    }

    public async Task<List<CountryCityModel>> GetAllCountries()
    {
        return await _context.Countries
        .AsNoTracking()
        .Select(c => new CountryCityModel
        {
            Id = c.Id,
            Name = c.CountryName
        })
        .OrderBy(c => c.Id)
        .ToListAsync();
    }

    public async Task<List<CountryCityModel>> GetCitiesForCountry(int countryId)
    {
        return await _context.Cities
        .AsNoTracking()
        .Where(c => c.CountryId == countryId)
        .Select(c => new CountryCityModel
        {
            Id = c.Id,
            Name = c.CityName
        })
        .OrderBy(c => c.Id)
        .ToListAsync();
    }

    public async Task<ApiResponse<STATUS>> ResetPassword(LoginRequest request)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(x => x.Email == request.email);

        if (account == null)
        {
            return new ApiResponse<STATUS>
            {
                code = 404,
                message = "Account not found",
                data = STATUS.NOT_FOUND
            };
        }

        if (account.OTP != null)
        {
            return new ApiResponse<STATUS>
            {
                code = 400,
                message = "Not verified",
                data = STATUS.NOT_VERIFIED
            };
        }

        if (string.IsNullOrEmpty(request.password)
        || Encoding.UTF8.GetByteCount(request.password) > 72)
        {
            return new ApiResponse<STATUS>
            {
                code = 400,
                message = "invalid password",
                data = STATUS.INVALID
            };
        }

        if (!_security.PasswordValidation(request.password))
        {
            string errors = string.Empty;
            foreach (string error in _security.Validate(request.password))
            {
                errors += $"{error}\n";
            }
            return new ApiResponse<STATUS>
            {
                code = 400,
                message = "weak password",
                errors = _security.Validate(request.password),
                data = STATUS.WEAK_PASSWORD
            };
        }



        account.Password = _passwordHasher.Hash(request.password);
        await _context.SaveChangesAsync();

        return new ApiResponse<STATUS>
        {
            code = 200,
            message = "updated",
            data = STATUS.ACCEPTED
        };
    }

    public async Task<STATUS> ForgetOrResend(ForgetRequest request)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(x => x.Email == request.email);
        if (account == null)
        {
            return STATUS.NOT_FOUND;
        }

        await SendOtpAsync(account);

        return STATUS.ACCEPTED;
    }

    private async Task<bool> SendOtpAsync(Account account)
    {
        var now = DateTime.UtcNow;

        if (account.OTPExpiresAt is { } exp && exp - now > OtpResendWindow)
            return false;

        string otp = _otpHasher.Generate(6);
        account.OTP = _otpHasher.Hash(otp, OtpContext(account));
        account.OTPExpiresAt = now.Add(OtpLifetime);

        await _context.SaveChangesAsync();

        try
        {
            _emailService.SendEmail(
                account.Email,
                "كود تحقق منصة المحاسب",
                _emailTemplates.GenerateOtpEmailTemplate(otp, "المحاسب"));
        }
        catch (Exception)
        {
            return false;
        }

        return true;
    }

    public async Task<STATUS> VerifyOTP(VerifyRequest request)
    {
        var storedHashed = await _context.Accounts
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (storedHashed == null)
        {
            return STATUS.NOT_FOUND;
        }

        if (storedHashed.OTPExpiresAt < DateTime.UtcNow)
        {
            return STATUS.EXPIRED;
        }

        bool isValid = _otpHasher.Verify(request.Otp, storedHashed.OTP!, OtpContext(storedHashed));

        if (isValid)
        {
            storedHashed.OTP = null;
            storedHashed.OTPExpiresAt = null;

            await _context.SaveChangesAsync();

            return STATUS.ACCEPTED;
        }
        return STATUS.INVALID;
    }

    public async Task<STATUS> Logout(string accountId, string jti, DateTime expiresAtUtc)
    {
        if (!await _context.RevokedTokens.AnyAsync(x => x.Jti == jti))
        {
            _context.RevokedTokens.Add(new RevokedTokens
            {
                Jti = jti,
                AccountId = accountId,
                ExpiresAt = expiresAtUtc,
                RevokedAt = DateTime.UtcNow
            });

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException) { /* double-tap logout: already revoked */ }
        }

        // housekeeping: expired tokens are rejected by ValidateLifetime anyway
        await _context.RevokedTokens
            .Where(x => x.ExpiresAt < DateTime.UtcNow)
            .ExecuteDeleteAsync();

        return STATUS.ACCEPTED;
    }

    public async Task<ApiResponse<DeviceTokenModel>> RegisterAccountToken(string AccountId, DeviceTokenModel model)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(x => x.Id == AccountId);

        if (account == null)
        {
            return new ApiResponse<DeviceTokenModel>
            {
                code = 404,
                message = "Account not found",
                data = null
            };
        }

        var existingToken = await _context.DeviceTokens
            .FirstOrDefaultAsync(x => x.Token == model.Token && x.AccountId == AccountId);

        if (existingToken != null)
        {
            return new ApiResponse<DeviceTokenModel>
            {
                code = 200,
                message = "Token already registered",
                data = model
            };
        }

        var deviceToken = new DeviceToken
        {
            AccountId = AccountId,
            Token = model.Token,
            CreatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc)
        };

        _context.DeviceTokens.Add(deviceToken);
        await _context.SaveChangesAsync();

        return new ApiResponse<DeviceTokenModel>
        {
            code = 201,
            message = "Token registered successfully",
            data = model
        };
    }

    public async Task UnregisterAsync(string token)
    {
        await _context.DeviceTokens
            .Where(t => t.Token == token)
            .ExecuteDeleteAsync();
    }

    public async Task<ApiResponse<STATUS>> Register(RegisterRequest request)
    {
        var checkExistance = await _context.Accounts
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (checkExistance != null)
        {
            return new ApiResponse<STATUS>
            {
                code = 400,
                message = "Account exists before",
                data = STATUS.EXISTS
            };
        }

        if (string.IsNullOrEmpty(request.Password)
        || request.Password != request.PasswordConfirmation ||
        Encoding.UTF8.GetByteCount(request.Password) > 72)
        {
            return new ApiResponse<STATUS>
            {
                code = 400,
                message = "Invalid",
                data = STATUS.INVALID
            };
        }

        if (!_security.PasswordValidation(request.Password))
        {
            string errors = string.Empty;
            foreach (string error in _security.Validate(request.Password))
            {
                errors += $"{error}\n";
            }

            return new ApiResponse<STATUS>
            {
                code = 400,
                message = "weak password",
                errors = _security.Validate(request.Password),
                data = STATUS.WEAK_PASSWORD
            };
        }

        string Id = _utils.GenerateId();

        var account = new Account
        {
            Id = Id,
            FullName = request.Fullname,
            Email = request.Email,
            IsActive = true,
            Password = _passwordHasher.Hash(request.Password),
            RoleId = 2,
            OTP = null,
            OTPExpiresAt = null
        };

        _context.Accounts.Add(account);

        var customer = new Customer
        {
            AccountId = Id,
            Account = account,
            CountryId = request.Country,
            CityId = request.City,
            IsSpam = false,
            WhatsAppPhone = request.WAPhone
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        await SendOtpAsync(account);

        return new ApiResponse<STATUS>
        {
            code = 201,
            message = "Created",
            data = STATUS.CREATED
        };
    }

    public async Task<ApiResponse<STATUS>> Login(LoginRequest request)
    {
        var account = await _context.Accounts
            .Include(a => a.Role)
            .FirstOrDefaultAsync(x => x.Email == request.email);

        if (account == null)
        {
            return new ApiResponse<STATUS>
            {
                code = 404,
                message = "No account found",
                data = STATUS.NOT_FOUND
            };

        }

        bool isValid = _passwordHasher.Verify(request.password, account.Password);
        if (!isValid)
        {
            return new ApiResponse<STATUS>
            {
                code = 400,
                message = "Incorrect password",
                data = STATUS.INVALID
            };
        }

        if (account.OTP != null || account.OTPExpiresAt != null)
        {
            return new ApiResponse<STATUS>
            {
                code = 400,
                message = "Not verified",
                data = STATUS.NOT_VERIFIED
            };
        }

        return new ApiResponse<STATUS>
        {
            code = 200,
            message = _jwt.GenerateToken(account),
            data = STATUS.ACCEPTED
        };
    }
}