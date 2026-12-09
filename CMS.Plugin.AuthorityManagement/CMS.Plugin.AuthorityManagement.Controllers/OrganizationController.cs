using System;
using System.Threading.Tasks;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Log.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.AuthorityManagement.Controllers;

[Route("api/v{version:apiVersion}/authority/[controller]")]
public class OrganizationController : AuthControllerBase
{
	private readonly IOrganizationService _organizationService;

	private readonly IMediator _mediator;

	public OrganizationController(IOrganizationService organizationService, IMediator mediator)
	{
		_organizationService = organizationService;
		_mediator = mediator;
	}

	/// <summary>
	/// 获取所有组织结构形成的树状结构
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[Route("tree")]
	public async Task<IActionResult> GetOrganizationsTree()
	{
		return Ok(await _organizationService.GetOrganizationsTree());
	}

	/// <summary>
	/// 获得当前用户所属组织机构为根节点的树状结构
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[Route("my-tree")]
	public async Task<IActionResult> GetMyOrganizationTree()
	{
		Guid? orgId = null;
		CMSUser currentUser = GetCurrentUser();
		if (currentUser != null && currentUser.UserName != "SuperAdmin")
		{
			orgId = currentUser.OrganizationId;
		}
		return Ok(await _organizationService.GetOrganizationPartTree(orgId));
	}

	/// <summary>
	/// 判断某个组织架构是否是当前用户所属组织架构自身或子组织
	/// </summary>
	/// <param name="organizationId">组织架构ID</param>
	/// <returns></returns>
	[HttpGet]
	[Route("is-child")]
	public async Task<IActionResult> IsMyChildOrganization([FromQuery] Guid? organizationId)
	{
		CMSUser currentUser = GetCurrentUser();
		if (currentUser == null || currentUser.UserName == "SuperAdmin")
		{
			return Ok(true);
		}
		return Ok(await _organizationService.IsDescendantOrganization(organizationId, currentUser.OrganizationId));
	}

	/// <summary>
	/// 根据id获取组织架构
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet]
	[Route("{id}")]
	public async Task<IActionResult> Get([FromRoute] Guid id)
	{
		return Ok(await _organizationService.GetOrganizationById(id));
	}

	/// <summary>
	/// 添加组织架构，返回组织架构id
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPost]
	public async Task<IActionResult> Add([FromBody] OrganizationUpdateDTO dto)
	{
		(Guid, ModuleLogAddDTO) tuple = await _organizationService.AddOrganization(dto);
		await _mediator.Send(new ModuleLogAddRequest(tuple.Item2));
		return Ok(tuple.Item1);
	}

	/// <summary>
	/// 根据id更新组织架构
	/// </summary>
	/// <param name="id"></param>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPut]
	[Route("{id}")]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] OrganizationUpdateDTO dto)
	{
		ModuleLogAddDTO moduleLogAddDTO = await _organizationService.UpdateOrganization(id, dto);
		if (moduleLogAddDTO != null)
		{
			await _mediator.Send(new ModuleLogAddRequest(moduleLogAddDTO));
		}
		return Ok();
	}

	/// <summary>
	/// 根据id删除组织架构，子组织结构会连同删除
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpDelete]
	[Route("{id}")]
	public async Task<IActionResult> Delete([FromRoute] Guid id)
	{
		ModuleLogAddDTO dto = await _organizationService.DeleteOrganization(id);
		await _mediator.Send(new ModuleLogAddRequest(dto));
		return Ok();
	}

	/// <summary>
	/// 根据id和目标id，移动组织架构作为子组织到目标组织架构
	/// </summary>
	/// <param name="id"></param>
	/// <param name="destinationId"></param>
	/// <returns></returns>
	[HttpPut]
	[Route("{id}/destination")]
	public async Task<IActionResult> Move([FromRoute] Guid id, [FromBody] Guid destinationId)
	{
		await _organizationService.MoveOrganization(id, destinationId);
		return Ok();
	}
}
