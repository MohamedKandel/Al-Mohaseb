using System;
using System.Text;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Models.DTO;
using Encryptor;

namespace Al_Mohaseb_API.Services;

public class AuthService
{
    private readonly AppDBContext _context;
    private readonly EmailService _emailService;
    private readonly JwtService _jwt;
    private readonly IPasswordHasher _passwordHasher;   // was PasswordHasher
    private readonly IOtpHasher _otpHasher;             // was OtpHasher
    private readonly TimeSpan OtpLifetime = TimeSpan.FromMinutes(5);
    private readonly TimeSpan OtpResendWindow = TimeSpan.FromMinutes(2);
    private string OtpContext(Account account) => $"{account.Id}:email-activation";

    private Utils.Utils _utils;

    public AuthService(AppDBContext context, EmailService emailService, JwtService jwt,
                       IPasswordHasher passwordHasher, IOtpHasher otpHasher)
    {
        _context = context;
        _emailService = emailService;
        _jwt = jwt;
        _passwordHasher = passwordHasher;
        _otpHasher = otpHasher;
        _utils = Utils.Utils.Instance;
    }

    private async Task<bool> SendOtpAsync(Account account)
    {
        Utils.Utils _utils = Utils.Utils.Instance;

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
                _utils.GenerateOtpEmailTemplate(otp, "المحاسب"));
        }
        catch (Exception)
        {
            return false;
        }

        return true;
    }

    public async Task<STATUS> Register(RegisterRequest request)
    {
        var checkExistance = _context.Accounts
            .FirstOrDefault(x => x.Email == request.Email);

        if (checkExistance != null)
        {
            return STATUS.EXISTS;
        }

        if (string.IsNullOrEmpty(request.Password) 
        || request.Password != request.PasswordConfirmation ||
        Encoding.UTF8.GetByteCount(request.Password) > 72)
        {
            return STATUS.INVALID;
        }
       
        string Id = _utils.GenerateId(); //Guid.CreateVersion7().ToString();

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

        return STATUS.CREATED;
    }
}