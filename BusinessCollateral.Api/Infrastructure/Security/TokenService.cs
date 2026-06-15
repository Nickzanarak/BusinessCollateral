using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BusinessCollateral.Api.Domain.Entities;
using BusinessCollateral.Api.Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace BusinessCollateral.Api.Infrastructure.Security;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public string CreateToken(User user)
    {
        // 1. อ่าน config จาก appsettings.json
        var key = _config["Jwt:Key"]!;
        var issuer = _config["Jwt:Issuer"];
        var audience = _config["Jwt:Audience"];
        var expireHours = int.Parse(_config["Jwt:ExpireHours"]!);

        // 2. ข้อมูลที่จะฝังใน token (claims) — ไม่ใส่ password
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("username", user.Username),
            new Claim("firstName", user.First_Name ?? ""),
            new Claim("lastName", user.Last_Name ?? "")
        };

        // 3. สร้างลายเซ็นด้วย secret key
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // 4. ประกอบ token
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expireHours),
            signingCredentials: credentials
        );

        // 5. แปลงเป็น string ส่งกลับ
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}