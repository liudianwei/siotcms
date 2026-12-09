using System;
using System.Text;
using System.Threading.Tasks;
using CMS.Framework.AspNetCore.Models.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CMS.Framework.AspNetCore.Options;

public class ConfigureJwtBearerOptions : IConfigureNamedOptions<JwtBearerOptions>, IConfigureOptions<JwtBearerOptions>
{
	private readonly IOptions<TokenInfo> _tokenInfoOptions;

	public ConfigureJwtBearerOptions(IOptions<TokenInfo> tokenInfoOptions)
	{
		_tokenInfoOptions = tokenInfoOptions;
	}

	public void Configure(string name, JwtBearerOptions options)
	{
		Configure(options);
	}

	public void Configure(JwtBearerOptions options)
	{
		options.RequireHttpsMetadata = true;
		options.SaveToken = true;
		options.TokenValidationParameters = CreateValidationParameters();
		options.Events = CreateEvents();
	}

	private TokenValidationParameters CreateValidationParameters()
	{
		TokenInfo value = _tokenInfoOptions.Value;
		return new TokenValidationParameters
		{
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(value.Secret ?? string.Empty)),
			ValidateIssuer = true,
			ValidIssuer = value.Issuer,
			ValidateAudience = true,
			ValidAudience = value.Audience,
			ValidateLifetime = true,
			ClockSkew = TimeSpan.FromSeconds(30.0),
			RequireExpirationTime = false
		};
	}

	private JwtBearerEvents CreateEvents()
	{
		return new JwtBearerEvents
		{
			OnAuthenticationFailed = (AuthenticationFailedContext context) =>
			{
				if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
				{
					context.Response.Headers.Add("Token-Expired", "true");
				}
				return Task.CompletedTask;
			}
		};
	}
}
