using System;
using System.Net;
using System.Net.Mail;
using Al_Mohaseb_API.Common;

namespace Al_Mohaseb_API.Services;

public class EmailService
{
    private readonly IConfiguration _config;
    private Security _security;

    public EmailService(IConfiguration config/*, Utils.Utils utils*/)
    {
        _config = config;
        //_utils = utils;
    }

    private (string mail, string password) GetMailInfo()
    {
        _security = Security.GetSecurity();

        string email = _security.Decrypt(_config["EmailSettings_FromEmail"],"EmailService:EmailEncryptionKey");
        string password = _security.Decrypt(_config["EmailSettings_Password"],"EmailService:EmailEncryptionKey");

        return (email,password);
    }

    public void SendEmail(string to, string subject, string body)
    {
        var email = GetMailInfo().mail;
        var password = GetMailInfo().password;

        var smtpClient = new SmtpClient(_config["EmailSettings:SmtpServer"])
        {
            Port = int.Parse(_config["EmailSettings:Port"]),
            Credentials = new NetworkCredential(email 
            , password),
            EnableSsl = true
        };

        var message = new MailMessage
        {
            From = new MailAddress(email
            , "منصة المحاسب"),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        message.To.Add(to);

        smtpClient.Send(message);
    }
}