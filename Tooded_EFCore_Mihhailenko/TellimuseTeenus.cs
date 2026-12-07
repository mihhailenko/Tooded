namespace Tooded_EFCore;

public class TellimuseTeenus
{
    private readonly IEpostiTeenus _epost;

    public TellimuseTeenus(IEpostiTeenus epost) => _epost = epost;

    public void Kinnita(string aadress, decimal summa)
    {
        if (summa > 0)
            _epost.Saada(aadress, $"Tellimus on kinnitatud. Summa on {summa:F2} €.");
    }
}
