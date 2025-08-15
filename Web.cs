using SendGrid.Helpers.Mail;
using System.Net;

internal class Web
{
    private NetworkCredential credentials;

    public Web(NetworkCredential credentials)
    {
        this.credentials = credentials;
    }

    internal Task DeliverAsync(SendGridMessage myMessage)
    {
        throw new NotImplementedException();
    }
}