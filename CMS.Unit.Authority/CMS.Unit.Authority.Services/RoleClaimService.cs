using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.ConfigDb;
using CMS.Framework.Exceptions;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Models.Enums;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Authority.Utility;
using CMS.Unit.Log.Models;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Authority.Services;

public class RoleClaimService : IRoleClaimService
{
	private readonly IRoleClaimRepository _roleClaimRepository;

	private readonly IRoleRepository _roleRepository;

	private readonly IOrganizationRepository _organizationRepository;

	private readonly IUserRepository _userRepository;

	private readonly IUserRoleRepository _userRoleRepository;

	private readonly ConfigDbContext _configDbContext;

	private readonly IViewPermissionService _permissionService;

	private readonly ILanguageRoot _language;

	private readonly string _userName;

	public RoleClaimService(IRoleClaimRepository roleClaimRepository, IRoleRepository roleRepository, IOrganizationRepository organizationRepository, IUserRepository userRepository, IUserRoleRepository userRoleRepository, ILanguageRoot language, IHttpContextAccessor httpContextAccessor, ConfigDbContext configDbContext, IViewPermissionService permissionService)
	{
		_roleClaimRepository = roleClaimRepository;
		_roleRepository = roleRepository;
		_organizationRepository = organizationRepository;
		_userRepository = userRepository;
		_userRoleRepository = userRoleRepository;
		_language = language;
		_configDbContext = configDbContext;
		_permissionService = permissionService;
		_userName = httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault((Claim l) => l.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? string.Empty;
	}

	public async Task<ClaimKeyDTO> GetRoleClaims(Guid id)
	{
		await _roleRepository.ValidateId(_language, id);
		ClaimKeyDTO totalClaim = new ClaimKeyDTO();
		ClaimKeyDTO add = ClaimTool.ChangeToClaimKeyDto(await _roleClaimRepository.GetByRoleIdAsync(id));
		totalClaim.AddRange(add);
		return totalClaim;
	}

	public async Task<ModuleLogAddDTO?> UpdateRoleClaims(Guid id, ClaimKeyDTO claim)
	{
		CMSRole role = await _roleRepository.ValidateId(_language, id);
		Dictionary<string, string> leftDic = claim.Left.Distinct().ToDictionary((string l) => l);
		Dictionary<string, string> rightDic = claim.Right.Distinct().ToDictionary((string l) => l);
		Dictionary<string, CMSRoleClaim> dictionary = (await _roleClaimRepository.GetByRoleIdAsync(id)).ToDictionary((CMSRoleClaim l) => l.ClaimType);
		_ = DateTime.Now;
		List<CMSRoleClaim> addList = new List<CMSRoleClaim>();
		foreach (string key in leftDic.Keys)
		{
			if (!dictionary.ContainsKey(key))
			{
				addList.Add(new CMSRoleClaim
				{
					RoleId = id,
					ClaimType = key,
					ClaimValue = "left"
				});
			}
		}
		foreach (string key2 in rightDic.Keys)
		{
			if (!dictionary.ContainsKey(key2))
			{
				addList.Add(new CMSRoleClaim
				{
					RoleId = id,
					ClaimType = key2,
					ClaimValue = "right"
				});
			}
		}
		List<CMSRoleClaim> deleteList = new List<CMSRoleClaim>();
		foreach (KeyValuePair<string, CMSRoleClaim> item in dictionary)
		{
			if (!leftDic.ContainsKey(item.Key) && !rightDic.ContainsKey(item.Key))
			{
				deleteList.Add(new CMSRoleClaim
				{
					Id = item.Value.Id
				});
			}
		}
		await _roleClaimRepository.UpdateAsync(addList, deleteList);
		if (addList.Count > 0 || deleteList.Count > 0)
		{
			return new ModuleLogAddDTO
			{
				RecordTime = DateTime.Now,
				UserName = _userName,
				ModuleKey = "ModuleKey:roleClaim",
				Target = role.Name,
				Type = LogType.AuthSetting,
				DynamicParamList = new List<ModuleLogDynamicParam>
				{
					new ModuleLogDynamicParam
					{
						Key = "LogManagement:UpadteRoleClaim"
					}
				}
			};
		}
		return null;
	}

	public async Task<ClaimKeyDTO> GetOrganizationRoleClaims(Guid id)
	{
		IEnumerable<Organization> enumerable = await _organizationRepository.GetAllAsync();
		Organization? parent = enumerable.SingleOrDefault((Organization l) => l.Id == id) ?? throw new CMSArgumentException(_language["AuthorityManagement:OrgNotExist", Array.Empty<object>()]);
		List<Organization> list = new List<Organization>();
		OrganizationTool.FindChildOrganizations(parent, enumerable, list, validateRoleId: true);
		ClaimKeyDTO totalClaim = new ClaimKeyDTO();
		IEnumerable<Guid> enumerable2 = list.Select((Organization l) => l.RoleId).Distinct();
		if (enumerable2.Count() > 0)
		{
			ClaimKeyDTO add = ClaimTool.ChangeToClaimKeyDto(await _roleClaimRepository.GetByRoleIdAsync(enumerable2));
			totalClaim.AddRange(add);
		}
		return totalClaim;
	}

	public async Task<ClaimKeyDTO> GetUserRoleClaims(Guid id)
	{
		CMSUser user = await _userRepository.ValidateId(_language, id);
		if (user.Name == "SuperAdmin")
		{
			return new ClaimKeyDTO
			{
				All = true
			};
		}
		ClaimKeyDTO organizationClaim = new ClaimKeyDTO();
		if (user.OrganizationId != Guid.Empty)
		{
			try
			{
				organizationClaim = await GetOrganizationRoleClaims(user.OrganizationId);
			}
			catch (CMSArgumentException)
			{
			}
		}
		Guid touristRoleId = Guid.Parse("1A52780A-C7AC-436C-8EDE-AEC80F8E6631");
		List<Guid> roleIds = (await _userRoleRepository.GetByUserIdAsync(id)).Select((CMSUserRole l) => l.RoleId).ToList();
		if (await GetPermissionMode() == PermissionMode.Full)
		{
			if (user.Name == "Tourist")
			{
				roleIds.Add(touristRoleId);
			}
			ClaimKeyDTO claimKeyDTO = ClaimTool.ChangeToClaimKeyDto(await _roleClaimRepository.GetByRoleIdAsync(roleIds));
			claimKeyDTO.AddRange(organizationClaim);
			return claimKeyDTO;
		}
		ClaimKeyDTO totalClaim = ClaimTool.ChangeToClaimKeyDto(await _permissionService.GetAuthPermissionAsync());
		totalClaim.RemoveRange(ClaimTool.ChangeToClaimKeyDto(await _roleClaimRepository.GetByOtherRoleAsync(touristRoleId)));
		if (roleIds.Contains(touristRoleId))
		{
			roleIds.Remove(touristRoleId);
		}
		totalClaim.AddRange(ClaimTool.ChangeToClaimKeyDto(await _roleClaimRepository.GetByRoleIdAsync(roleIds)));
		totalClaim.AddRange(organizationClaim);
		return totalClaim;
	}

	private async Task<PermissionMode> GetPermissionMode()
	{
		ViewSettings viewSettings = await _configDbContext.ViewSettings.FirstOrDefaultAsync((ViewSettings s) => s.Key == "permissionMode");
		if (viewSettings == null)
		{
			return PermissionMode.Simple;
		}
		if (int.TryParse(viewSettings.Value, out var result))
		{
			return (PermissionMode)result;
		}
		return PermissionMode.Simple;
	}
}
