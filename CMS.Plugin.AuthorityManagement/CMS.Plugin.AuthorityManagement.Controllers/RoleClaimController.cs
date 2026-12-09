using System;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Log.Models;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.AuthorityManagement.Controllers;

[Route("api/v{version:apiVersion}/authority/[controller]")]
public class RoleClaimController : AuthControllerBase
{
	private readonly IRoleClaimService _roleClaimService;

	private readonly IMediator _mediator;

	private readonly IViewPermissionService _permissionService;

	public RoleClaimController(IRoleClaimService roleClaimService, IMediator mediator, IViewPermissionService permissionService)
	{
		_roleClaimService = roleClaimService;
		_mediator = mediator;
		_permissionService = permissionService;
	}

	/// <summary>
	/// 获取所有权限的列表，树状
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> GetAllClaim([FromQuery] string? keyword)
	{
		AuthPermissionCollection[] array = await _permissionService.GetAuthPermissionAsync();
		if (!string.IsNullOrWhiteSpace(keyword))
		{
			array = array.Where((AuthPermissionCollection p) => p.Menu.Any((AuthPermission x) => x.Name.Contains(keyword)) || p.Content.Any((AuthPermission x) => x.Name.Contains(keyword))).ToArray();
		}
		return Ok(array);
	}

	/// <summary>
	/// 根据角色id获取权限
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("role/{id}")]
	public async Task<IActionResult> GetRoleClaims([FromRoute] Guid id)
	{
		return Ok(await _roleClaimService.GetRoleClaims(id));
	}

	/// <summary>
	/// 根据组织架构id获取权限
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("organization/{id}")]
	[Obsolete]
	public async Task<IActionResult> GetOrganizationRoleClaims([FromRoute] Guid id)
	{
		return Ok(await _roleClaimService.GetOrganizationRoleClaims(id));
	}

	/// <summary>
	/// 根据用户id获取权限
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("user/{id}")]
	public async Task<IActionResult> GetUserRoleClaims([FromRoute] Guid id)
	{
		return Ok(await _roleClaimService.GetUserRoleClaims(id));
	}

	/// <summary>
	/// 根据角色id，更新角色权限
	/// </summary>
	/// <param name="id"></param>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPut]
	[Route("role/{id}")]
	public async Task<IActionResult> UpdateRoleClaims([FromRoute] Guid id, [FromBody] ClaimKeyDTO dto)
	{
		ModuleLogAddDTO moduleLogAddDTO = await _roleClaimService.UpdateRoleClaims(id, dto);
		if (moduleLogAddDTO != null)
		{
			await _mediator.Send(new ModuleLogAddRequest(moduleLogAddDTO));
		}
		return Ok();
	}
}
