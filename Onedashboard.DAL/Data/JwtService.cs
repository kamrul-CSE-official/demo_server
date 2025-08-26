using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OneDashboard.Model;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class JwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateToken(UserLoginModel user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        // Create user claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
            new Claim("EmpID", user.EmpID ?? string.Empty),
            new Claim("UserID", user.UserID?.ToString() ?? string.Empty)
        };

        // Get JWT configuration settings
        var jwtKey = _config["Jwt:Key"] ?? throw new ArgumentNullException("Jwt:Key", "JWT signing key is missing.");
        var jwtIssuer = _config["Jwt:Issuer"];
        var jwtAudience = _config["Jwt:Audience"];
        var expireMinutesConfig = _config["Jwt:ExpireMinutes"];

        if (string.IsNullOrWhiteSpace(expireMinutesConfig) || !double.TryParse(expireMinutesConfig, out var expireMinutes))
        {
            throw new ArgumentException("Invalid or missing expiration time in configuration.", "Jwt:ExpireMinutes");
        }

        // Create signing credentials
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Create JWT token
        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: credentials
        );

        // Return token string
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}
