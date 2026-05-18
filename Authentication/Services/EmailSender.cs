using Authentication.Services;
using System.Net;
using System.Net.Mail;

public class EmailSender : IEmailSender
{
    private readonly IConfiguration _config;

    public EmailSender(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string message)
    {
        var emailSettings = _config.GetSection("EmailSettings");

        var mail = new MailMessage();
        mail.From = new MailAddress(emailSettings["FromEmail"]);
        mail.To.Add(toEmail);
        mail.Subject = subject;
        mail.Body = message;
        mail.IsBodyHtml = true;

        using var smtp = new SmtpClient(emailSettings["SmtpServer"])
        {
            Port = int.Parse(emailSettings["Port"]),
            Credentials = new NetworkCredential(
                emailSettings["FromEmail"],
                emailSettings["Password"]
            ),
            EnableSsl = true
        };

        await smtp.SendMailAsync(mail);
    }
}