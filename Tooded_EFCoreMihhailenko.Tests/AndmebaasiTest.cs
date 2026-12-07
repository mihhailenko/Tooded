using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Tooded_EFCore;

namespace Tooded_EFCoreMihhailenko.Tests;

public abstract class AndmebaasiTest : IDisposable
{
    private readonly SqliteConnection _yhendus;
    protected readonly ToodedContext Db;

    protected AndmebaasiTest()
    {
        // Mälus olev andmebaas elab seni, kuni ühendus on avatud
        _yhendus = new SqliteConnection("DataSource=:memory:");
        _yhendus.Open();
        var options = new DbContextOptionsBuilder<ToodedContext>()
            .UseSqlite(_yhendus)
            .Options;
        Db = new ToodedContext(options);
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _yhendus.Dispose();
    }
}
