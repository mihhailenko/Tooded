namespace Tooded_EFCore;

public class TooteTeenus
{
    private readonly ToodedContext _db;

    public TooteTeenus(ToodedContext db) => _db = db;

    public async Task KustutaAsync(int id)
    {
        var toode = await _db.Toodetabel.FindAsync(id);
        if (toode == null)
            throw new KeyNotFoundException($"Toodet {id} ei leitud.");

        _db.Toodetabel.Remove(toode);
        await _db.SaveChangesAsync();
    }
}
