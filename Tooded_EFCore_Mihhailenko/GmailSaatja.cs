using System.Net;
using System.Net.Mail;

namespace Tooded_EFCore;

public class GmailSaatja : IEmailSaatja
{
    private readonly Tellimus tellimus;
    private readonly PostiSeaded seaded;
    private readonly string saladus;
    private readonly DokumendiSeaded rekvisiidid;
    private readonly TellimuseKirjaLiik liik;

    public GmailSaatja(Tellimus tellimus, PostiSeaded seaded, string saladus,
        DokumendiSeaded rekvisiidid, TellimuseKirjaLiik liik)
    {
        this.tellimus = tellimus;
        this.seaded = seaded;
        this.saladus = saladus;
        this.rekvisiidid = rekvisiidid;
        this.liik = liik;
    }

    public async Task Saada(string saaja, string? manusFail)
    {
        using MailMessage kiri = TellimuseKiri.Loo(tellimus, seaded.Saatja, saaja, manusFail, rekvisiidid, liik);
        using SmtpClient smtp = new SmtpClient(seaded.Server, seaded.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(seaded.Kasutajanimi, saladus)
        };
        using CancellationTokenSource ajalopp = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        await smtp.SendMailAsync(kiri, ajalopp.Token);
    }
}
