using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tooded_EFCore;


namespace Tooded_EFCoreMihhailenko.Tests
{
    public class PasswordHelperTests
    {
        [Fact]
        public void Hash_Parool_EiSalvestaParooliEnnast()
        {
            string parool = "salajane";

            string rasi = PasswordHelper.Hash(parool);

            Assert.NotEqual(parool, rasi);
            Assert.DoesNotContain(parool, rasi);
        }

        [Fact]
        public void Verify_OigeParool_TagastabTrue()
        {
            string rasi = PasswordHelper.Hash("salajane");

            bool tulemus = PasswordHelper.Verify("salajane", rasi);

            Assert.True(tulemus);
        }

        [Fact]
        public void Verify_ValeParool_TagastabFalse()
        {
            string rasi = PasswordHelper.Hash("salajane");

            bool tulemus = PasswordHelper.Verify("Salajane", rasi);

            Assert.False(tulemus);
        }

        [Fact]
        public void Hash_SamaParoolKahesti_AnnabErinevadRasid()
        {
            string rasi1 = PasswordHelper.Hash("salajane");
            string rasi2 = PasswordHelper.Hash("salajane");

            Assert.NotEqual(rasi1, rasi2);
        }
    }
}
