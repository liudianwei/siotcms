using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.AspNetCore;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Log.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.SpecialLogin;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMS.Plugin.SpecialLogin.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class SpecialLoginController : ControllerBase
{
	private class LoginResult
	{
		public bool Succeed { get; set; }

		public bool IsLoginDuplicate { get; set; }

		public string Token { get; set; }

		public string UserName { get; set; }

		public SpecialAuthorizedResult Result { get; set; }
	}

	private readonly SpecialAuthorizerFactoryManager authorizerFactories;

	private readonly IServiceProvider serviceProvider;

	private readonly IAuthenticateService _authenticateService;

	private readonly RuntimeDbContext runtimeDbContext;

	private readonly UserTokenService userTokenService;

	public SpecialLoginController(SpecialAuthorizerFactoryManager specialAuthorizerFactory, IServiceProvider serviceProvider, IAuthenticateService authenticateService, RuntimeDbContext runtimeDbContext, UserTokenService userTokenService)
	{
		authorizerFactories = specialAuthorizerFactory;
		this.serviceProvider = serviceProvider;
		_authenticateService = authenticateService;
		this.runtimeDbContext = runtimeDbContext;
		this.userTokenService = userTokenService;
	}

	[HttpGet]
	public IActionResult GetTypes()
	{
		return Ok(authorizerFactories.Select((ISpecialAuthorizerFactory x) => new
		{
			id = x.Type,
			name = x.GetName(serviceProvider)
		}).ToList());
	}

	[HttpPost("logout")]
	public async Task<IActionResult> Logout([FromQuery] string token, [FromServices] IMediator mediator)
	{
		await SpecialLoginManager.Slim.WaitAsync();
		try
		{
			string httpContextClientId = ClientInfoService.GetHttpContextClientId(HttpContext);
			await LogoutCoreAsync(httpContextClientId, token, mediator);
			return Ok(1);
		}
		finally
		{
			SpecialLoginManager.Slim.Release();
		}
	}

	private async Task LogoutCoreAsync(string? clientId, string token, IMediator mediator)
	{
		KeyValuePair<string, SpecialLoginManager.LoginInfo> pair = SpecialLoginManager.LoginedMap.FirstOrDefault((KeyValuePair<string, SpecialLoginManager.LoginInfo> x) => x.Value.Token == token);
		if (pair.Value != null)
		{
			await userTokenService.KeyDeleteAsync(pair.Key, token);
			if (!string.IsNullOrEmpty(clientId))
			{
				SpecialLoginManager.LoginedMap.Remove(clientId);
			}
			LoginLogAddDTO dto = new LoginLogAddDTO
			{
				UserName = pair.Value.UserName,
				RecordTime = DateTime.Now,
				Type = LogType.Logout
			};
			await mediator.Send(new LoginLogAddRequest(dto));
		}
	}

	[HttpPost("all")]
	public IActionResult All()
	{
		return Ok(SpecialLoginManager.LoginedMap);
	}

	[HttpPost("login")]
	public async Task<IActionResult> Login([FromQuery] string type, [FromQuery] string clientId, [FromServices] IMediator mediator, [FromServices] ILanguageRoot root)
	{
		ISpecialAuthorizerFactory factory = authorizerFactories.FirstOrDefault((ISpecialAuthorizerFactory x) => x.Type == type);
		if (factory == null)
		{
			return BadRequest("Factory not found");
		}
		string body = await new StreamReader(Request.Body).ReadToEndAsync();
		SpecialAuthorizedResult result = await (await factory.CreateAsync(serviceProvider)).AuthAsync(new SpecialAuthorizeInput(body), HttpContext.RequestAborted);
		if (result.Type == SpecialAuthorizedResultType.Succeed)
		{
			string userName = await (from x in runtimeDbContext.Users
				where ((object)x.Id).ToString() == result.UserId
				select x.UserName).FirstOrDefaultAsync();
			await SpecialLoginManager.Slim.WaitAsync();
			try
			{
				List<KeyValuePair<string, SpecialLoginManager.LoginInfo>> list = SpecialLoginManager.LoginedMap.Where((KeyValuePair<string, SpecialLoginManager.LoginInfo> x) => x.Value.ClientId == clientId).ToList();
				foreach (KeyValuePair<string, SpecialLoginManager.LoginInfo> item in list)
				{
					SpecialLoginManager.LoginedMap.Remove(item.Key);
					await LogoutCoreAsync(clientId, item.Value.Token, mediator);
				}
				string tk = await _authenticateService.IssueToken(result.UserId, new Claim[1]
				{
					new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", userName)
				});
				SpecialLoginManager.LoginedMap[clientId] = new SpecialLoginManager.LoginInfo(tk, clientId, userName, result.UserId);
				WithTokenLoginLogAddDTO dto = new WithTokenLoginLogAddDTO
				{
					UserName = userName,
					RecordTime = DateTime.Now,
					Type = LogType.Login,
					ClientId = clientId,
					Token = tk,
					UserId = result.UserId
				};
				await mediator.Send(new LoginLogAddRequest(dto));
				return Ok(new LoginResult
				{
					Succeed = true,
					Result = result,
					Token = tk,
					UserName = userName
				});
			}
			finally
			{
				SpecialLoginManager.Slim.Release();
			}
		}
		return Ok(new LoginResult
		{
			Succeed = false,
			Result = result
		});
	}
}
