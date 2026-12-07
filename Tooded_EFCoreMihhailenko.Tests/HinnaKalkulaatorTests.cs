using Tooded_EFCore;

namespace Tooded_EFCoreMihhailenko.Tests
{
    public class HinnaKalkulaatorTests
    {
        [Theory]
        [InlineData("Õunad 500 g", 2.0, 4.0, "kg")]
        [InlineData("Piim 1 l", 1.50, 1.50, "l")]
        [InlineData("Mahl 250 ml", 2.0, 8.0, "l")]
        [InlineData("Jogurt 4 x 125 g", 3.0, 6.0, "kg")]
        [InlineData("Riis 2 kg", 5.0, 2.50, "kg")]
        [InlineData("Vesi 1,5 l", 3.0, 2.0, "l")]
        [InlineData("Leib", 2.35, 2.35, "tk")]
        public void ArvutaUhikuHind_ErinevadTooted_AnnabOigeHinna(
            string nimetus, double hind, double oodatudHind, string uhik)
        {
            Toode toode = new()
            {
                Toodenimetus = nimetus,
                Hind = (decimal)hind,
                Uhik = "tk"
            };

            string? tulemus = HinnaKalkulaator.ArvutaUhikuHind(toode);

            Assert.Equal($"{(decimal)oodatudHind:N2} €/{uhik}", tulemus);
        }

        [Theory]
        [InlineData("Toode 0 g")]
        [InlineData("Jogurt 0 x 125 g")]
        [InlineData("Konserv 400 g / 240 g")]
        [InlineData("Toode")]
        public void ArvutaUhikuHind_ValeSisend_TagastabNull(string nimetus)
        {
            Toode toode = new()
            {
                Toodenimetus = nimetus,
                Hind = 2m,
                Uhik = "pakk"
            };

            string? tulemus = HinnaKalkulaator.ArvutaUhikuHind(toode);

            Assert.Null(tulemus);
        }
    }
}
