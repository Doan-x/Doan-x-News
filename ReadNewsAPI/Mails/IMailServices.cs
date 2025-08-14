namespace ReadNewsAPI.Mails;

public interface IMailServices
{
    public Task<string> SendMailAsync(MailContent mailContent);
}
