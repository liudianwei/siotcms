using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Models.ObjectExtending;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Log.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.AuthorityManagement.Controllers;

[Route("api/v{version:apiVersion}/authority/[controller]")]
public class UserController : AuthControllerBase
{
	private readonly IUserService _userService;

	private readonly IMediator _mediator;

	private readonly IServiceProvider _serviceProvider;

	public UserController(IUserService userService, IMediator mediator, UserManager<CMSUser> manager, IServiceProvider serviceProvider)
	{
		_userService = userService;
		_mediator = mediator;
		_serviceProvider = serviceProvider;
		manager.UserValidators.Clear();
	}

	/// <summary>
	/// 获取所有用户
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> Get([FromQuery] string? keyword, [FromQuery] Guid? organizationId)
	{
		return Ok(await _userService.GetUsers(organizationId, keyword));
	}

	/// <summary>
	/// 获取当前用户
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[Route("current")]
	public async Task<IActionResult> GetCurrentUser([FromServices] ClientInfoService clientInfoService)
	{
		string text = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;
		if (string.IsNullOrWhiteSpace(text) || !Guid.TryParse(text, out var result))
		{
			IUserRepository requiredService = HttpContext.RequestServices.GetRequiredService<IUserRepository>();
			result = ((!(text == "Tourist")) ? (requiredService.AsQueryable().FirstOrDefault((CMSUser p) => p.UserName == "SuperAdmin")?.Id ?? Guid.Empty) : (requiredService.AsQueryable().FirstOrDefault((CMSUser p) => p.UserName == "Tourist")?.Id ?? Guid.Empty));
		}
		UserGetDTO userGetDTO = await _userService.GetUser(result);
		string httpContextClientId = ClientInfoService.GetHttpContextClientId(HttpContext);
		if (!string.IsNullOrWhiteSpace(httpContextClientId) && userGetDTO != null)
		{
			clientInfoService.UpdateClientLogin(httpContextClientId, userGetDTO.UserName, userGetDTO.Name, userGetDTO.RolesDisplay, userGetDTO.PhoneNumber, userGetDTO.Email, userGetDTO.CardNumber);
		}
		return Ok(userGetDTO);
	}

	/// <summary>
	/// 根据id获取用户
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("{id}")]
	public async Task<IActionResult> Get([FromRoute] Guid id)
	{
		return Ok(await _userService.GetUser(id));
	}

	/// <summary>
	/// 添加用户，返回用户id
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> Add([FromBody] UserAddDTO dto)
	{
		(Guid, ModuleLogAddDTO) tuple = await _userService.AddUser(dto);
		await _mediator.Send(new ModuleLogAddRequest(tuple.Item2));
		return Ok(tuple.Item1);
	}

	/// <summary>
	/// 根据id修改用户（不修改密码）
	/// </summary>
	/// <param name="id"></param>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPut]
	[Route("{id}")]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UserUpdateDTO dto)
	{
		ModuleLogAddDTO moduleLogAddDTO = await _userService.UpdateUser(id, dto);
		if (moduleLogAddDTO != null)
		{
			await _mediator.Send(new ModuleLogAddRequest(moduleLogAddDTO));
		}
		return Ok();
	}

	/// <summary>
	/// 根据id删除用户
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpDelete]
	[Route("{id}")]
	public async Task<IActionResult> Delete([FromRoute] Guid id)
	{
		ModuleLogAddDTO dto = await _userService.DeleteUser(id);
		await _mediator.Send(new ModuleLogAddRequest(dto));
		return Ok();
	}

	/// <summary>
	/// 根据id获取修改密码的token
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("{id}/password/token")]
	public async Task<IActionResult> Reset([FromRoute] Guid id, [FromBody] UserPasswordDTO dto)
	{
		try
		{
			return Ok(await _userService.GetPasswordToken(id, dto));
		}
		catch (Exception ex)
		{
			return BadRequest(new
			{
				code = 400,
				msg = ex.Message
			});
		}
	}

	/// <summary>
	/// 根据id获取重置密码的token
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("{id}/password/token")]
	public async Task<IActionResult> Reset([FromRoute] Guid id)
	{
		try
		{
			return Ok(await _userService.GetPasswordToken(id));
		}
		catch (Exception ex)
		{
			return BadRequest(new
			{
				code = 400,
				msg = ex.Message
			});
		}
	}

	/// <summary>
	/// 根据id修改用户密码
	/// </summary>
	/// <param name="id"></param>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPut]
	[Route("{id}/password")]
	public async Task<IActionResult> Reset([FromRoute] Guid id, [FromBody] UserResetPasswordDTO dto)
	{
		ModuleLogAddDTO dto2 = await _userService.ResetPassword(id, dto);
		await _mediator.Send(new ModuleLogAddRequest(dto2));
		return Ok();
	}

	/// <summary>
	/// 验证密码是否符合规则，不验证历史密码
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("password/validate")]
	public async Task<IActionResult> ValidatePassword([FromBody] UserPasswordDTO dto)
	{
		try
		{
			await _userService.ValidatePlainPassword(dto);
			return Ok();
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			return Ok(message);
		}
	}

	/// <summary>
	/// 根据id锁定用户
	/// </summary>
	/// <param name="id">用户ID</param>
	/// <returns></returns>
	[HttpPut]
	[Route("{id}/lock")]
	public async Task<IActionResult> Lock([FromRoute] Guid id)
	{
		ModuleLogAddDTO dto = await _userService.LockUser(id);
		await _mediator.Send(new ModuleLogAddRequest(dto));
		return Ok();
	}

	/// <summary>
	/// 根据id解锁用户
	/// </summary>
	/// <param name="id">用户ID</param>
	/// <returns></returns>
	[HttpPut]
	[Route("{id}/unlock")]
	public async Task<IActionResult> Unlock([FromRoute] Guid id)
	{
		ModuleLogAddDTO dto = await _userService.UnlockUser(id);
		await _mediator.Send(new ModuleLogAddRequest(dto));
		return Ok();
	}

	/// <summary>
	/// 导出所有用户
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[Route("file")]
	public async Task<IActionResult> Export()
	{
		Stream stream = await _userService.ExportUsers(out ModuleLogAddDTO log);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		if (log != null)
		{
			await _mediator.Send(new ModuleLogAddRequest(log));
		}
		return File(stream, "application/octet-stream", "users.xlsx");
	}

	/// <summary>
	/// 导入用户，用户名作为索引，有则更新、无则新增（更新时不修改用户密码）
	/// </summary>
	/// <param name="files"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("file")]
	public async Task<IActionResult> Import([FromForm] List<IFormFile> files)
	{
		ModuleLogAddDTO moduleLogAddDTO = await _userService.ImportUsers(files);
		if (moduleLogAddDTO != null)
		{
			await _mediator.Send(new ModuleLogAddRequest(moduleLogAddDTO));
		}
		return Ok();
	}

	/// <summary>
	/// 获取扩展属性配置.
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[Route("extrapropertyconfig")]
	public IActionResult GetExtraPropertyConfigs()
	{
		List<CMSExtraPropertyConfig> value = _serviceProvider.GetService<IUserExtendConfig>()?.GetExtraPropertyConfigs() ?? new List<CMSExtraPropertyConfig>();
		return Ok(value);
	}

	/// <summary>
	/// 获取扩展属性下拉控件对应的数据源.
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[Route("extrapropertydatasource")]
	public async Task<IActionResult> GetExtraPropertyConfigs(string code)
	{
		List<CMSExtraPropertyDataSource> list = null;
		IUserExtendConfig service = _serviceProvider.GetService<IUserExtendConfig>();
		if (service != null)
		{
			list = await service.GetUserExtraPropertyDataSourceAsync(code);
		}
		return Ok(list ?? new List<CMSExtraPropertyDataSource>());
	}
}
