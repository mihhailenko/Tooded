using Microsoft.EntityFrameworkCore;
using Tooded_EFCore;

namespace Tooded_EFCoreMihhailenko.Tests;

public class TooteTeenusTests
{
    private static ToodedContext LooKontekst(string nimi)
    {
        var options = new DbContextOptionsBuilder<ToodedContext>()
            .UseInMemoryDatabase(nimi)
            .Options;
        return new ToodedContext(options);
    }

    [Fact]
    public async Task KustutaAsync_OlemasolevToode_KustutabToote()
    {
        string nimi = Guid.NewGuid().ToString();
        using var db = LooKontekst(nimi);
        var toode = new Toode { Toodenimetus = "Piim", Hind = 1.20m, KategooriaId = 1 };
        db.Toodetabel.Add(toode);
        await db.SaveChangesAsync();
        var teenus = new TooteTeenus(db);

        await teenus.KustutaAsync(toode.Id);

        using var kontroll = LooKontekst(nimi);
        Assert.Null(await kontroll.Toodetabel.FindAsync(toode.Id));
    }

    [Fact]
    public async Task KustutaAsync_OlematuId_ViskabErindi()
    {
        using var db = LooKontekst(Guid.NewGuid().ToString());
        var teenus = new TooteTeenus(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => teenus.KustutaAsync(99));
    }
}
