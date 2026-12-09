using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Ao.Cache;
using Ao.Lang;
using CMS.ConfigDb;
using CMS.Core.Models;
using CMS.Framework.AspNetCore;
using CMS.Framework.Login;
using CMS.Framework.Models;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Log.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.View.Models.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SecurityLogin;

namespace CMS.Core.Controllers;

/// <summary>
/// 授权
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
[ApiVersion("1.0")]
public class AuthController : ControllerBase
{
	private static readonly JsonSerializerSettings SettingSerializerOptions = new JsonSerializerSettings
	{
		ContractResolver = new CamelCasePropertyNamesContractResolver()
	};

	private readonly UserLoginService<CMSUser> _userLoginService;

	private readonly IAuthenticateService _authenticateService;

	private readonly UserTokenService _userTokenService;

	private readonly ConfigDbContext _configDbContext;

	private readonly ILoginFailCache _loginFailCache;

	private readonly IUserRepository _userRepository;

	public AuthController(UserLoginService<CMSUser> userLoginService, IAuthenticateService authenticateService, UserTokenService userTokenService, ConfigDbContext configDbContext, ILoginFailCache loginFailCache, IUserRepository userRepository)
	{
		_userTokenService = userTokenService;
		_configDbContext = configDbContext;
		_loginFailCache = loginFailCache;
		_userRepository = userRepository;
		_authenticateService = authenticateService;
		_userLoginService = userLoginService;
	}

	[HttpGet]
	[AllowAnonymous]
	public async ValueTask<IActionResult> FlushKey()
	{
		AsymmetricFullKey asymmetricFullKey = await ((SecurityLoginService<AsymmetricFullKey>)(object)_userLoginService).FlushKeyAsync();
		return Ok(new { asymmetricFullKey.Identity, asymmetricFullKey.PublicKey });
	}

	[HttpPost]
	[Authorize]
	public async Task<IActionResult> Logout([FromServices] IMediator mediator)
	{
		Claim nameClaim = HttpContext.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name");
		Claim idClaim = HttpContext.User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
		if (nameClaim == null || idClaim == null)
		{
			return BadRequest();
		}
		string token = HttpContext.Request.Headers.Authorization.ToString().Substring("Bearer".Length + 1);
		await _userTokenService.KeyDeleteAsync(idClaim.Value, token);
		string httpContextClientId = ClientInfoService.GetHttpContextClientId(HttpContext);
		if (string.IsNullOrEmpty(httpContextClientId))
		{
			return BadRequest("client id is empty");
		}
		WithTokenLoginLogAddDTO log = new WithTokenLoginLogAddDTO
		{
			UserName = nameClaim.Value,
			RecordTime = DateTime.Now,
			Type = LogType.Logout,
			Token = token,
			UserId = idClaim.Value,
			ClientId = httpContextClientId
		};
		await mediator.Send(new LoginLogAddRequest(log));
		await mediator.Publish(new LoginLogAddRequest(log));
		return Ok();
	}

	[HttpPost]
	[AllowAnonymous]
	public async ValueTask<IActionResult> Login([FromBody] LoginRequest request, [FromServices] IMediator mediator, [FromServices] ILanguageRoot langRoot)
	{
		CheckPasswordResult<CMSUser> ok = await _userLoginService.CheckPasswordByNameAsync(request.Identity, request.UserName, request.Password);
		PasswordPolicyDto passwordPolicy = await GetPasswordPolicy();
		CMSUser user = ok.Context?.User;
		if (user != null && user.Locked)
		{
			double num = passwordPolicy.LockPeriod;
			DateTime now = DateTime.Now;
			DateTime? lockTime = user.LockTime;
			double num2 = num - (now - lockTime).Value.TotalMinutes;
			return BadRequest(new BaseErrorInfo
			{
				Code = 400,
				Msg = langRoot["Core:UserLocked", new object[1] { (int)num2 }]
			});
		}
		if (passwordPolicy.LoginFailLock && ok.ResultTypes == UserLoginResultTypes.PasswordError)
		{
			Guid? guid = ok.Context?.User.Id;
			if (guid.HasValue)
			{
				int num3 = _loginFailCache.LoginFail(guid.Value);
				if (num3 >= passwordPolicy.LoginFailCount)
				{
					user.Locked = true;
					user.LockTime = DateTime.Now;
					await _userRepository.UpdateAsync(user);
					_loginFailCache.Remove(user.Id);
					return BadRequest(new BaseErrorInfo
					{
						Code = 400,
						Msg = langRoot["Core:UserLocked", new object[1] { passwordPolicy.LockPeriod }]
					});
				}
				int num4 = passwordPolicy.LoginFailCount - num3;
				return BadRequest(new BaseErrorInfo
				{
					Code = 400,
					Msg = langRoot["Core:PasswordError", new object[1] { num4 }]
				});
			}
		}
		if (ok.ResultTypes == UserLoginResultTypes.Succeed && ok.Context != null)
		{
			string tk = await _authenticateService.IssueToken(ok.Context.User.Id.ToString(), new Claim[1]
			{
				new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", ok.Context.User.UserName)
			});
			string httpContextClientId = ClientInfoService.GetHttpContextClientId(HttpContext);
			if (string.IsNullOrEmpty(httpContextClientId))
			{
				return BadRequest("client id is empty");
			}
			WithTokenLoginLogAddDTO log = new WithTokenLoginLogAddDTO
			{
				UserName = ok.Context.User.UserName,
				RecordTime = DateTime.Now,
				Type = LogType.Login,
				Token = tk,
				UserId = ok.Context.User.Id.ToString(),
				ClientId = httpContextClientId
			};
			await mediator.Send(new LoginLogAddRequest(log));
			await mediator.Publish(new LoginLogAddRequest(log));
			return Ok(tk);
		}
		if (ok.Exception != null)
		{
			return BadRequest(new BaseErrorInfo
			{
				Code = 400,
				Msg = ok.Exception.Message
			});
		}
		return BadRequest(new BaseErrorInfo
		{
			Code = 400,
			Msg = langRoot["Core:LoginFailed", Array.Empty<object>()]
		});
	}

	[HttpGet]
	[Authorize]
	public async Task<IActionResult> PasswordInfo()
	{
		string text = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;
		CMSUser user = ((!string.IsNullOrWhiteSpace(text) && Guid.TryParse(text, out var result)) ? (await _userLoginService.UserManager.FindByIdAsync(result.ToString())) : (await _userLoginService.UserManager.FindByNameAsync(text)));
		if (user == null)
		{
			return BadRequest();
		}
		double num = (double)((await GetPasswordPolicy()).ValidityPeriod * 24 * 60) - (DateTime.Now - user.PasswordUpdateTime.Value).TotalMinutes;
		PasswordInfoDto value = new PasswordInfoDto
		{
			Id = user.Id,
			IsFirstLogin = !user.HasUpdatePassword,
			ValidityPeriod = (int)num
		};
		return Ok(JsonConvert.SerializeObject(value, SettingSerializerOptions));
	}

	[HttpGet]
	[AllowAnonymous]
	public async ValueTask<IActionResult> Encrypt([FromQuery] string identity, [FromQuery] string password)
	{
		string key = KeyGenerator.Concat(typeof(UserLoginService<CMSUser>).FullName, identity);
		AsymmetricFullKey asymmetricFullKey = await ((SecurityLoginService<AsymmetricFullKey>)(object)_userLoginService).CacheVisitor.GetAsync<AsymmetricFullKey>(key);
		if (asymmetricFullKey != null)
		{
			string value = ((AsymmetricLoginService<AsymmetricFullKey>)(object)_userLoginService).Encryptor.EncryptToString(asymmetricFullKey, password);
			return Ok(value);
		}
		return Ok();
	}

	private async Task<PasswordPolicyDto> GetPasswordPolicy()
	{
		ViewSettings viewSettings = await (from x in _configDbContext.Set<ViewSettings>()
			where x.Key == "passwordPolicy"
			select x).FirstOrDefaultAsync();
		if (viewSettings != null)
		{
			return JsonConvert.DeserializeObject<PasswordPolicyDto>(viewSettings.Value, SettingSerializerOptions);
		}
		return new PasswordPolicyDto();
	}
}
