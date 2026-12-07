using Moq;
using Tooded_EFCore;

namespace Tooded_EFCoreMihhailenko.Tests;

public class TellimuseTeenusTests
{
    [Fact]
    public void Kinnita_PositiivneSumma_SaadabUheKirja()
    {
        var epost = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(epost.Object);

        teenus.Kinnita("mari@example.com", 12m);

        epost.Verify(e => e.Saada("mari@example.com", It.IsAny<string>()), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Kinnita_NullVoiNegatiivneSumma_EiSaadaKirja(int summa)
    {
        var epost = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(epost.Object);

        teenus.Kinnita("mari@example.com", summa);

        epost.Verify(e => e.Saada(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}
