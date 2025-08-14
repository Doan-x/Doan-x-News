using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ReadNewsAPI.Mails;

public class MailServices: IMailServices
{
    private readonly MailSettings _options;
    public MailServices(IOptions<MailSettings> options)
    {
        _options = options.Value;
    }

    public async Task<string> SendMailAsync(MailContent mailContent)
    {
        var email = new MimeMessage();
        email.Sender = new MailboxAddress(_options.DisplayName, _options.Mail);
        email.From.Add(new MailboxAddress(_options.DisplayName, _options.Mail));
        email.To.Add(new MailboxAddress(mailContent.ReceiverEmail, mailContent.ReceiverEmail));

        email.Subject = mailContent.Subject;

        var builder = new BodyBuilder
        {
            HtmlBody = mailContent.Body
        };

        email.Body = builder.ToMessageBody();

        using var smtp = new MailKit.Net.Smtp.SmtpClient();

        try
        {
            // connect
            await smtp.ConnectAsync(_options.Host, _options.Port, MailKit.Security.SecureSocketOptions.StartTls);
            // authenticate gmail
            await smtp.AuthenticateAsync(_options.Mail, _options.AppPassword);
            // send
            await smtp.SendAsync(email);
            
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return $"Send Email fail: {e.Message}";
        }
        smtp.Disconnect(true);
        return "Send email Successful";
        
    }
}

public class MailContent
{
    public string? ReceiverEmail { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

}