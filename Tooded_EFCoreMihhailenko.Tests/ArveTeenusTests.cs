using System.Net.Mail;
using Moq;
using Tooded_EFCore;

namespace Tooded_EFCoreMihhailenko.Tests;

[Collection("Ostukorv")]
public class ArveTeenusTests : IDisposable
{
    private readonly Mock<IEmailSaatja> _saatja = new();
    private readonly ArveTeenus _teenus;
    private readonly string _pdf = Path.GetTempFileName();

    public ArveTeenusTests()
    {
        _teenus = new ArveTeenus(_saatja.Object);
        Ostukorv.Tyhjenda();
        Ostukorv.Lisa(new Toode { Id = 1, Toodenimetus = "Piim", Kogus = 10, Hind = 1.20m }, 2);
    }

    public void Dispose()
    {
        File.Delete(_pdf);
        Ostukorv.Tyhjenda();
    }

    [Fact]
    public async Task SaadaArve_KorrektneAadress_SaadabKirjaUheKorra()
    {
        string? viga = await _teenus.SaadaArve("ostja@pood.ee", _pdf);
        Assert.Null(viga);
        _saatja.Verify(s => s.Saada("ostja@pood.ee", _pdf), Times.Once);
    }

    [Fact]
    public async Task SaadaArve_KorrektneAadress_TyhjendabKorvi()
    {
        await _teenus.SaadaArve("ostja@pood.ee", _pdf);
        Assert.Empty(Ostukorv.Ridad);
    }

    [Fact]
    public async Task SaadaArve_VanaTellimus_UusKorvJaabAlles()
    {
        string? viga = await _teenus.SaadaArve("ostja@pood.ee", _pdf, tyhjendaKorv: false);

        Assert.Null(viga);
        _saatja.Verify(s => s.Saada("ostja@pood.ee", _pdf), Times.Once);
        Assert.Single(Ostukorv.Ridad);
    }

    [Theory]
    [InlineData("")]
    [InlineData("pole-aadress")]
    [InlineData("ostja@")]
    public async Task SaadaArve_ValeAadress_EiSaadaKirja(string aadress)
    {
        string? viga = await _teenus.SaadaArve(aadress, _pdf);
        Assert.Equal("Vale e-posti aadress.", viga);
        _saatja.Verify(s => s.Saada(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        Assert.Single(Ostukorv.Ridad);
    }

    [Fact]
    public async Task SaadaArve_PdfPuudub_EiSaadaKirja()
    {
        string? viga = await _teenus.SaadaArve("ostja@pood.ee", _pdf + ".pdf");
        Assert.Equal("PDF-faili ei leitud.", viga);
        _saatja.VerifyNoOtherCalls();
        Assert.Single(Ostukorv.Ridad);
    }

    [Fact]
    public async Task SaadaArve_PdfLoomata_EiSaadaKirja()
    {
        string? viga = await _teenus.SaadaArve("ostja@pood.ee", null);

        Assert.Equal("PDF-faili ei leitud.", viga);
        _saatja.VerifyNoOtherCalls();
        Assert.Single(Ostukorv.Ridad);
    }

    [Fact]
    public async Task SaadaArve_ServeriViga_KorvJaabAlles()
    {
        _saatja.Setup(s => s.Saada(It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new SmtpException("Server ei vasta"));
        await Assert.ThrowsAsync<SmtpException>(() => _teenus.SaadaArve("ostja@pood.ee", _pdf));
        Assert.Single(Ostukorv.Ridad);
    }
}
