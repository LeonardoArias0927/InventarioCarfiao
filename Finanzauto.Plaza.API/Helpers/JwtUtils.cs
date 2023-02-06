using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebsiteForms.Helpers
{
    public class JwtUtils
    {
        private string Secretkey { get; set; }
        private string AudienceToken { get; set; }
        private string IssuerToken { get; set; }
        private double ExpireTime { get; set; }

        public JwtUtils(AppSettings appSettings)
        {
            Secretkey = appSettings.SecretKey;
            AudienceToken = appSettings.AudienceToken;
            IssuerToken = appSettings.IssuerToken;
            ExpireTime = appSettings.ExpireTokenMinutes;
        }

        public string Generate(int id)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(Secretkey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim("id", id.ToString()) }),
                Expires = DateTime.UtcNow.AddMinutes(ExpireTime),
                Issuer = IssuerToken,
                Audience = AudienceToken,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public Tuple<string, string>? Verify(string token)
        {
            if (token ==  null) return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(Secretkey);
            try
            {
                var stream = token;
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(stream);
                var tokenS = jsonToken as JwtSecurityToken;

                dynamic data = JsonConvert.DeserializeObject(tokenS.ToString().Split("}.")[1].Replace("\"", "'")); 

                return new Tuple<string,string>(data.Id.ToString(), data.role.ToString());
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return null;
            }
        }
    }
}
