using System;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Log.Models;
using CMS.Unit.View.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.AuthorityManagement.Controllers;

/// <summary>
/// 组织架构权限设置
/// </summary>
[Route("api/v{version:apiVersion}/authority/[controller]")]
public class OrganizationClaimController : AuthControllerBase
{
	private readonly IOrganizationClaimService _orgClaimService;

	private readonly IMediator _mediator;

	public OrganizationClaimController(IOrganizationClaimService orgClaimService, IMediator mediator)
	{
		_orgClaimService = orgClaimService;
		_mediator = mediator;
	}

	/// <summary>
	/// 获得准备分配给组织的权限
	/// </summary>
	/// <param name="orgId">组织机构ID</param>
	/// <param name="keyword">查询关键词</param>
	/// <returns></returns>
	[HttpGet]
	[Route("{orgId}/prepare")]
	[ProducesResponseType(typeof(AuthPermissionCollection[]), 200)]
	public async Task<IActionResult> PrepareOrganizationClaims([FromRoute] Guid orgId, string? keyword)
	{
		AuthPermissionCollection[] array = await _orgClaimService.PrepareOrganizationClaims(orgId);
		if (!string.IsNullOrWhiteSpace(keyword))
		{
			array = array.Where((AuthPermissionCollection p) => p.Menu.Any((AuthPermission x) => x.Name.Contains(keyword)) || p.Content.Any((AuthPermission x) => x.Name.Contains(keyword))).ToArray();
		}
		return Ok(array);
	}

	/// <summary>
	/// 获得组织已分配的权限
	/// </summary>
	/// <param name="orgId">组织机构ID</param>
	/// <returns></returns>
	[HttpGet]
	[Route("{orgId}")]
	[ProducesResponseType(typeof(ClaimKeyDTO), 200)]
	public async Task<IActionResult> GetOrganizationClaims([FromRoute] Guid orgId)
	{
		return Ok(await _orgClaimService.GetOrganizationClaims(orgId));
	}

	/// <summary>
	/// 更新组织权限
	/// </summary>
	/// <param name="orgId">组织机构ID</param>
	/// <param name="dto">权限集</param>
	/// <returns></returns>
	[HttpPut]
	[Route("{orgId}")]
	[ProducesResponseType(typeof(void), 200)]
	public async Task<IActionResult> UpdateOrganizationClaims([FromRoute] Guid orgId, [FromBody] ClaimKeyDTO dto)
	{
		ModuleLogAddDTO moduleLogAddDTO = await _orgClaimService.UpdateOrganizationClaims(orgId, dto);
		if (moduleLogAddDTO != null)
		{
			await _mediator.Send(new ModuleLogAddRequest(moduleLogAddDTO));
		}
		return Ok();
	}
}
