using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Exceptions;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Authority.Utility;
using CMS.Unit.Log.Models;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models;
using Microsoft.AspNetCore.Http;

namespace CMS.Unit.Authority.Services;

public class OrganizationClaimService : IOrganizationClaimService
{
	private readonly IOrganizationClaimRepository _organizationClaimRepository;

	private readonly IOrganizationRepository _organizationRepository;

	private readonly IRoleClaimRepository _roleClaimRepository;

	private readonly IRoleRepository _roleRepository;

	private readonly IViewPermissionService _permissionService;

	private readonly ILanguageRoot _lang;

	private readonly IHttpContextAccessor _httpContextAccessor;

	public OrganizationClaimService(IOrganizationClaimRepository organizationClaimRepository, IOrganizationRepository organizationRepository, IRoleClaimRepository roleClaimRepository, IRoleRepository roleRepository, IViewPermissionService permissionService, ILanguageRoot lang, IHttpContextAccessor httpContextAccessor)
	{
		_organizationClaimRepository = organizationClaimRepository;
		_organizationRepository = organizationRepository;
		_permissionService = permissionService;
		_lang = lang;
		_httpContextAccessor = httpContextAccessor;
		_roleRepository = roleRepository;
		_roleClaimRepository = roleClaimRepository;
	}

	public async Task<AuthPermissionCollection[]> PrepareOrganizationClaims(Guid? orgId)
	{
		AuthPermissionCollection[] permissions = await _permissionService.GetAuthPermissionAsync();
		if (!orgId.HasValue || orgId == Guid.Empty)
		{
			return permissions;
		}
		Organization organization = await _organizationRepository.Validate(_lang, orgId.Value);
		List<Organization> organizations = (await _organizationRepository.GetAllAsync()).ToList();
		List<Organization> list = OrganizationTool.FindOrganizationFullPath(organization, organizations);
		ClaimKeyDTO currentClaim;
		foreach (Organization item in list)
		{
			_ = item;
			currentClaim = await GetOrganizationClaims(organization.Id);
			if (currentClaim.Left.Count <= 0)
			{
				continue;
			}
			AuthPermissionCollection[] array = permissions.Where((AuthPermissionCollection p) => p.Menu.Length != 0 && currentClaim.Left.Contains(p.Menu[0].Key)).ToArray();
			AuthPermissionCollection[] array2 = array;
			foreach (AuthPermissionCollection obj in array2)
			{
				obj.Content = obj.Content.Where((AuthPermission c) => currentClaim.Right.Contains(c.Key)).ToArray();
			}
			return array;
		}
		return permissions;
	}

	public async Task<ClaimKeyDTO> GetOrganizationClaims(Guid orgId)
	{
		return ClaimTool.ChangeToClaimKeyDto(await _organizationClaimRepository.GetByOrganizationIdAsync(orgId));
	}

	public async Task<ModuleLogAddDTO?> UpdateOrganizationClaims(Guid orgId, ClaimKeyDTO claim)
	{
		List<Organization> organizations = (await _organizationRepository.GetAllAsync()).ToList();
		Organization organization = _organizationRepository.ValidateId(_lang, organizations, orgId);
		ClaimKeyDTO parentClaims = null;
		if (organization.ParentId != Guid.Empty)
		{
			parentClaims = await GetOrganizationClaims(organization.ParentId);
			if (parentClaims.Left.Count == 0)
			{
				throw new CMSArgumentException(_lang["AuthorityManagement:OrgParentNoClaim", Array.Empty<object>()]);
			}
		}
		if (parentClaims != null)
		{
			claim.Left = claim.Left.Where((string l) => parentClaims.Left.Contains(l)).ToList();
			claim.Right = claim.Right.Where((string l) => parentClaims.Right.Contains(l)).ToList();
		}
		Dictionary<string, string> leftDic = claim.Left.Distinct().ToDictionary((string l) => l);
		Dictionary<string, string> rightDic = claim.Right.Distinct().ToDictionary((string l) => l);
		Dictionary<string, OrganizationClaim> dictionary = (await _organizationClaimRepository.GetByOrganizationIdAsync(orgId)).ToDictionary((OrganizationClaim l) => l.ClaimType);
		List<OrganizationClaim> addList = new List<OrganizationClaim>();
		foreach (string key in leftDic.Keys)
		{
			if (!dictionary.ContainsKey(key))
			{
				addList.Add(new OrganizationClaim
				{
					OrganizationId = orgId,
					ClaimType = key,
					ClaimValue = "left"
				});
			}
		}
		foreach (string key2 in rightDic.Keys)
		{
			if (!dictionary.ContainsKey(key2))
			{
				addList.Add(new OrganizationClaim
				{
					OrganizationId = orgId,
					ClaimType = key2,
					ClaimValue = "right"
				});
			}
		}
		List<OrganizationClaim> deleteList = new List<OrganizationClaim>();
		foreach (KeyValuePair<string, OrganizationClaim> item in dictionary)
		{
			if (!leftDic.ContainsKey(item.Key) && !rightDic.ContainsKey(item.Key))
			{
				deleteList.Add(item.Value);
			}
		}
		await _organizationClaimRepository.AddRangeAsync(addList);
		await _organizationClaimRepository.DeleteRangeAsync(deleteList);
		if (deleteList.Count > 0)
		{
			List<string> deleteClaimTypes = deleteList.Select((OrganizationClaim l) => l.ClaimType).ToList();
			List<Organization> source = OrganizationTool.FindChildOrganizations(organization, organizations);
			List<Guid> childIds = source.Select((Organization l) => l.Id).ToList();
			List<Guid> list = (await _roleRepository.GetByOrganizationsAsync(childIds)).Select((CMSRole l) => l.Id).ToList();
			if (list.Count > 0)
			{
				List<CMSRoleClaim> list2 = (await _roleClaimRepository.GetByRoleIdsAndClaimTypesAsync(list, deleteClaimTypes)).ToList();
				if (list2.Any())
				{
					await _roleClaimRepository.DeleteRangeAsync(list2);
				}
			}
			childIds.Remove(orgId);
			if (childIds.Count > 0)
			{
				List<OrganizationClaim> list3 = (await _organizationClaimRepository.GetByOrganizationIdsAndClaimTypesAsync(childIds, deleteClaimTypes)).ToList();
				if (list3.Any())
				{
					await _organizationClaimRepository.DeleteRangeAsync(list3);
				}
			}
		}
		if (addList.Count > 0 || deleteList.Count > 0)
		{
			string userName = _httpContextAccessor.HttpContext?.User.Identity?.Name ?? string.Empty;
			return new ModuleLogAddDTO
			{
				RecordTime = DateTime.Now,
				UserName = userName,
				ModuleKey = "ModuleKey:organization",
				Target = organization.Name,
				Type = LogType.AuthSetting,
				DynamicParamList = new List<ModuleLogDynamicParam>
				{
					new ModuleLogDynamicParam
					{
						Key = "LogManagement:UpdateOrganizationClaim"
					}
				}
			};
		}
		return null;
	}
}
