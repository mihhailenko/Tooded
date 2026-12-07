using Tooded_EFCore;

namespace Tooded_EFCoreMihhailenko.Tests
{
    public class HinnaKalkulaatorTests
    {
        [Theory]
        [InlineData(10, 0)]
        [InlineData(-1, 2)]
        public void ArvutaLopphind_ValeHindVoiKogus_ViskabErindi(int hind, int kogus)
        {
            Assert.Throws<ArgumentException>(() => HinnaKalkulaator.ArvutaLopphind(hind, kogus));
        }

        [Fact]
        public void ArvutaLopphind_HindOnNull_TagastabNulli()
        {
            Assert.Equal(0m, HinnaKalkulaator.ArvutaLopphind(0m, 3));
        }

        [Fact]
        public void ArvutaLopphind_IlmaAllahindluseta_KorrutabHinnaKogusega()
        {
            decimal tulemus = HinnaKalkulaator.ArvutaLopphind(2.50m, 4);

            Assert.Equal(10.00m, tulemus);
        }

        [Fact]
        public void ArvutaLopphind_KymneProtsendiAllahindlusega_VahendabHinda()
        {
            decimal tulemus = HinnaKalkulaator.ArvutaLopphind(20m, 3, 10);

            Assert.Equal(54.00m, tulemus);
        }

        [Fact]
        public void ArvutaLopphind_NegatiivneKogus_ViskabErindi()
        {
            Assert.Throws<ArgumentException>(() => HinnaKalkulaator.ArvutaLopphind(10m, -1));
        }

        [Theory]
        [InlineData(100.0, 1, 0, 100.0)]
        [InlineData(100.0, 1, 50, 50.0)]
        [InlineData(100.0, 1, 100, 0.0)]
        [InlineData(19.99, 3, 10, 53.97)]
        public void ArvutaLopphind_ErinevadAllahindlused_ArvutabOigesti(
            double hind, int kogus, int protsent, double oodatud)
        {
            decimal tulemus = HinnaKalkulaator.ArvutaLopphind((decimal)hind, kogus, protsent);

            Assert.Equal((decimal)oodatud, tulemus);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        public void ArvutaLopphind_ValeAllahindlus_ViskabErindi(int protsent)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => HinnaKalkulaator.ArvutaLopphind(10m, 2, protsent));
        }

        [Theory]
        [InlineData(10, 24, 12.40)]
        [InlineData(10, 0, 10)]
        [InlineData(10, 100, 20)]
        [InlineData(0, 24, 0)]
        [InlineData(1.99, 24, 2.47)]
        public void LisaKaibemaks_ErinevadHinnadJaMaarad_AnnabOigeHinna(double hind, int maar, double oodatud)
        {
            decimal tulemus = HinnaKalkulaator.LisaKaibemaks((decimal)hind, maar);

            Assert.Equal((decimal)oodatud, tulemus);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        public void LisaKaibemaks_ValeMaar_ViskabErindi(int maar)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => HinnaKalkulaator.LisaKaibemaks(10m, maar));
        }

        [Fact]
        public void LisaKaibemaks_NegatiivneHind_ViskabErindi()
        {
            Assert.Throws<ArgumentException>(() => HinnaKalkulaator.LisaKaibemaks(-1m, 24));
        }

        // Tõstsin ühikuhinna arvutamise Tootekaardist HinnaKalkulaatorisse,
        // et saaksin seda testida ilma vormi avamata.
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
