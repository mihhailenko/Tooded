using System.Net.Mail;

namespace Tooded_EFCore;

public class ArveTeenus
{
    private readonly IEmailSaatja _saatja;

    public ArveTeenus(IEmailSaatja saatja) => _saatja = saatja;

    public async Task<string?> SaadaArve(string saaja, string? pdfFail, bool tyhjendaKorv = true)
    {
        if (!MailAddress.TryCreate(saaja.Trim(), out var aadress))
            return "Vale e-posti aadress.";
        if (!File.Exists(pdfFail))
            return "PDF-faili ei leitud.";

        await _saatja.Saada(aadress.Address, pdfFail);
        if (tyhjendaKorv)
            Ostukorv.Tyhjenda();

        return null;
    }
}
