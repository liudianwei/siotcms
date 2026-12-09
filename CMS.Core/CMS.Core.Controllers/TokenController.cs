using System;
using System.Threading.Tasks;
using CMS.Framework.AspNetCore;
using CMS.Framework.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Core.Controllers;

/// <summary>
/// 授权
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/auth/[action]")]
[ApiVersion("1.0")]
public class TokenController : ControllerBase
{
	private readonly IAuthenticateService _authService;

	public TokenController(IAuthenticateService authService)
	{
		_authService = authService;
	}

	/// <summary>
	/// 请求Token
	/// </summary>
	/// <param name="id">授权id（测试）</param>
	/// <returns>Token</returns>
	[AllowAnonymous]
	[HttpPost]
	public async ValueTask<IActionResult> RequestTokenAsync([FromBody] string id)
	{
		if (!ModelState.IsValid)
		{
			return BadRequest();
		}
		try
		{
			string value = await _authService.IssueToken(id);
			if (string.IsNullOrEmpty(value))
			{
				return BadRequest();
			}
			return Ok(value);
		}
		catch (ArgumentNullException ex)
		{
			return BadRequest(ex.CreateReport());
		}
	}
}
