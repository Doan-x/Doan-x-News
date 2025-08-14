using Microsoft.IdentityModel.Tokens;
using ReadNewsAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace ReadNewsAPI.Helpers;

public static class TokenGenerator
{
    public static string GenerateSecureOtp()
    {
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[4];
        rng.GetBytes(bytes);
        int value = BitConverter.ToInt32(bytes, 0) & 0x7FFFFFFF; // đảm bảo là số dương

        int otp = value % 900000 + 100000; // vẫn đảm bảo 6 chữ số
        return otp.ToString();
    }

    public static string GenerateJwtToken(User user, JwtSetting jwtSetting , int exprieMinutes)
    {
        var sercretKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtSetting.Key));

        var credentials = new SigningCredentials(sercretKey, SecurityAlgorithms.HmacSha256);
        
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName ?? "Guest"),
            new Claim(ClaimTypes.Email, user.Email!),
        };

        if (user.Roles != null && user.Roles.Any())
        {
            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
            }
        }
        
        var token = new JwtSecurityToken(
            issuer: jwtSetting.Issuer,
            audience: jwtSetting.Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(exprieMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
