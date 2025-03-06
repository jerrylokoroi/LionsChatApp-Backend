using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LLFS.LionsChat.API.Services;

public class TokenService : ITokenService
{
	private readonly IConfiguration _configuration;

	public TokenService(IConfiguration configuration)
	{
		_configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
	}

	public string GenerateToken(User user)
	{
		var key = _configuration["JwtSettings:SecretKey"];
		var issuer = _configuration["JwtSettings:Issuer"];
		var audience = _configuration["JwtSettings:Audience"];

		if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(issuer) || string.IsNullOrEmpty(audience))
		{
			throw new InvalidOperationException("JWT settings are not configured properly.");
		}

		var claims = new[]
		{
			new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new Claim(ClaimTypes.Name, user.UserName),
			new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User")
		};

		var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
		var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			issuer,
			audience,
			claims,
			expires: DateTime.Now.AddHours(1),
			signingCredentials: signingCredentials
		);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}
}