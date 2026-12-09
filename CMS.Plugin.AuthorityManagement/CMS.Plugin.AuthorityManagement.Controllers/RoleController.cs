using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Authority.Utility;
using CMS.Unit.Log.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.AuthorityManagement.Controllers;

[Route("api/v{version:apiVersion}/authority/[controller]")]
public class RoleController : AuthControllerBase
{
	private readonly IRoleService _roleService;

	private readonly IOrganizationService _organizationService;

	private readonly IMediator _mediator;

	public RoleController(IRoleService roleService, IMediator mediator, IOrganizationService organizationService)
	{
		_roleService = roleService;
		_mediator = mediator;
		_organizationService = organizationService;
	}

	/// <summary>
	/// 获取所有角色
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> Get([FromQuery] string? keyword, [FromQuery] Guid? organizationId)
	{
		List<RoleGetDTO> roles = (await _roleService.GetRoles(organizationId, keyword)).ToList();
		OrganizationGetDTO org = await _organizationService.GetOrganizationsTree();
		foreach (RoleGetDTO item in roles)
		{
			SetOrganizationName(item, org);
		}
		roles = (from l in roles
			orderby l.OrganizationName, l.Sort
			select l).ToList();
		return Ok(roles);
	}

	/// <summary>
	/// 准备组织机构用户可选角色列表
	/// </summary>
	/// <param name="organizationId">组织机构ID</param>
	/// <returns></returns>
	[HttpGet]
	[Route("prepare")]
	public async Task<IActionResult> PrepareForOrganization([FromQuery] Guid? organizationId)
	{
		return Ok(await _roleService.PrepareForOrganization(organizationId));
	}

	/// <summary>
	/// 根据id获取角色
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("{id}")]
	public async Task<IActionResult> Get([FromRoute] Guid id)
	{
		RoleGetDTO role = await _roleService.GetRole(id);
		SetOrganizationName(role, await _organizationService.GetOrganizationsTree());
		return Ok(role);
	}

	/// <summary>
	/// 添加角色，返回角色id
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> Add([FromBody] RoleUpdateDTO dto)
	{
		(Guid, ModuleLogAddDTO) tuple = await _roleService.AddRole(dto);
		await _mediator.Send(new ModuleLogAddRequest(tuple.Item2));
		return Ok(tuple.Item1);
	}

	/// <summary>
	/// 根据id修改角色
	/// </summary>
	/// <param name="id"></param>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPut]
	[Route("{id}")]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] RoleUpdateDTO dto)
	{
		ModuleLogAddDTO moduleLogAddDTO = await _roleService.UpdateRole(id, dto);
		if (moduleLogAddDTO != null)
		{
			await _mediator.Send(new ModuleLogAddRequest(moduleLogAddDTO));
		}
		return Ok();
	}

	/// <summary>
	/// 根据id删除角色
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpDelete]
	[Route("{id}")]
	public async Task<IActionResult> Delete([FromRoute] Guid id)
	{
		ModuleLogAddDTO dto = await _roleService.DeleteRole(id);
		await _mediator.Send(new ModuleLogAddRequest(dto));
		return Ok();
	}

	/// <summary>
	/// 判断角色已有权限是否超出所属新组织机构的权限限制
	/// </summary>
	/// <param name="id">角色ID</param>
	/// <param name="organizationId">组织机构ID</param>
	/// <returns></returns>
	[HttpGet]
	[Route("{id}/exceed-limit")]
	[ProducesResponseType(typeof(bool), 200)]
	public async Task<IActionResult> IsExceedNewOrganizationLimit([FromRoute] Guid id, [FromQuery] Guid? organizationId)
	{
		return Ok(await _roleService.IsExceedNewOrganizationLimit(id, organizationId));
	}

	private void SetOrganizationName(RoleGetDTO role, OrganizationGetDTO org)
	{
		role.OrganizationName = OrganizationTool.GetPartTree(role.OrganizationId, org)?.DisplayName;
	}
}
