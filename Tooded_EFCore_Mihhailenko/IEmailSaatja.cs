namespace Tooded_EFCore;

public interface IEmailSaatja
{
    Task Saada(string saaja, string? manusFail);
}
