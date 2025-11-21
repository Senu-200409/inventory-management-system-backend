using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace InventoryPro.BusinessLayer
{
    public class JwtTokenGenerators
    {
        private static readonly string SecretKey = "your_secret_key_heresdfdasdwaedsdadfddsesa"; // Replace with a strong key (store securely)

        public static string GenerateToken(string UserName)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(SecretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                //new Claim(ClaimTypes.U_UserName, UserName),
                //new Claim("UserID", UserID)

                new Claim("UserName", UserName),   // custom claim
                
            }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}