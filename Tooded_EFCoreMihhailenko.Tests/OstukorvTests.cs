using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tooded_EFCore;

namespace Tooded_EFCoreMihhailenko.Tests
{
    [Collection("Ostukorv")]
    public class OstukorvTests : IDisposable
    {
        private readonly Toode piim = new()
        {
            Id = 1,
            Toodenimetus = "Piim",
            Hind = 1.20m,
            Kogus = 10,
            Aktiivne = true
        };

        private readonly Toode leib = new()
        {
            Id = 2,
            Toodenimetus = "Leib",
            Hind = 2.35m,
            Kogus = 10,
            Aktiivne = true
        };

        private readonly string eelmineRoll = AktiivneKasutaja.Roll;

        // Enne iga testi
        public OstukorvTests()
        {
            AktiivneKasutaja.Roll = "kasutaja";
            Ostukorv.Tyhjenda();
        }

        // Pärast iga testi
        public void Dispose()
        {
            Ostukorv.Tyhjenda();
            AktiivneKasutaja.Roll = eelmineRoll;
        }

        [Fact]
        public void Lisa_UusToode_LisabUheRea()
        {
            Ostukorv.Lisa(piim, 2);

            Assert.Single(Ostukorv.Ridad);
            Assert.Equal(2, Ostukorv.Ridad[0].Kogus);
        }

        [Fact]
        public void Lisa_SamaToodeKahesti_SuurendabKogust()
        {
            Ostukorv.Lisa(piim, 2);
            Ostukorv.Lisa(piim, 3);

            Assert.Single(Ostukorv.Ridad);
            Assert.Equal(5, Ostukorv.Ridad[0].Kogus);
        }

        [Fact]
        public void Kokku_KaksToodet_LiidabRidadeSummad()
        {
            Ostukorv.Lisa(piim, 2);
            Ostukorv.Lisa(leib, 1);

            decimal kokku = Ostukorv.Kokku;

            Assert.Equal(4.75m, kokku);
        }

        [Fact]
        public void Tyhjenda_TaisKorv_EemaldabKoikRead()
        {
            Ostukorv.Lisa(piim, 1);
            Ostukorv.Lisa(leib, 1);

            Ostukorv.Tyhjenda();

            Assert.Empty(Ostukorv.Ridad);
            Assert.Equal(0m, Ostukorv.Kokku);
        }

        [Fact]
        public void Summa_Rida_KorrutabHinnaKogusega()
        {
            var rida = new OstukorviRida
            {
                Hind = 2.35m,
                Kogus = 3
            };

            Assert.Equal(7.05m, rida.Summa);
        }
    }
}