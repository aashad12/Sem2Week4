using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Sem2Week4.Services.Implementations
{
    public class JwtService
    {
        public string GenerateToken()
        {
            var secretKey = "ThisIs";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var signingCredentials = new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256 );
            // Implementation for generating JWT token
            var tokenObj = new JwtSecurityToken(
                issuer:"MyCompany",
                audience: "React",
                claims: [],
                signingCredentials: signingCredentials,
                expires: DateTime.UtcNow.AddMinutes(5)
                ); 
            var token = new JwtSecurityTokenHandler().WriteToken(tokenObj);
            return token;

        }
    }
}
