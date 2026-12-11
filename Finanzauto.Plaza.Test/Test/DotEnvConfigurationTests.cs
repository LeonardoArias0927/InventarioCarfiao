using Finanzauto.Plaza.API.Configuration;

using Microsoft.Extensions.Configuration;

using NUnit.Framework;

namespace Finanzauto.Plaza.Test.Test
{
    public class DotEnvConfigurationTests
    {
        [NUnit.Framework.Test]
        public void Reads_keys_ignoring_comments_and_quotes()
        {
            var path = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(path, ["# JwtSettings__Issuer=comentado", "", "JwtSettings__Key=\"abc+/==\"", " JwtSettings__ExpireTime = 00:20:00 "]);

                var config = new ConfigurationBuilder().AddDotEnvFile(path).Build();

                Assert.That(config["JwtSettings:Key"], Is.EqualTo("abc+/=="));
                Assert.That(config["JwtSettings:ExpireTime"], Is.EqualTo("00:20:00"));
                Assert.That(config["JwtSettings:Issuer"], Is.Null);
            }
            finally { File.Delete(path); }
        }

        [NUnit.Framework.Test]
        public void Missing_file_is_ignored() =>
            Assert.DoesNotThrow(() => new ConfigurationBuilder().AddDotEnvFile("no-existe.env").Build());
    }
}
