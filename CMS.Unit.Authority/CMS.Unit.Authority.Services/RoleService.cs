using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Ao.Lang;
using Autofac.Extras.DynamicProxy;
using CMS.ConfigDb;
using CMS.Framework.AOP.Interceptors;
using CMS.Framework.Attributes;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.Models.Enums;
using CMS.RuntimeDb.UnitOfWork;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Models.Enums;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Authority.Utility;
using CMS.Unit.Log.Models;
using CMS.Unit.View.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Authority.Services;

[Intercept(typeof(TransactionInterceptor<RuntimeDbUnitOfWork>))]
public class RoleService : IRoleService
{
	private readonly IRoleRepository _roleRepository;

	private readonly IRoleClaimRepository _roleClaimRepository;

	private readonly IUserRoleRepository _userRoleRepository;

	private readonly IOrganizationRepository _organizationRepository;

	private readonly IOrganizationClaimRepository _organizationClaimRepository;

	private readonly ConfigDbContext _configDbContext;

	private readonly ILanguageRoot _language;

	private readonly IOrganizationClaimService _organizationClaimService;

	private readonly string _userName;

	public RoleService(IRoleRepository roleRepository, IRoleClaimRepository roleClaimRepository, IUserRoleRepository userRoleRepository, IOrganizationRepository organizationRepository, IOrganizationClaimRepository organizationClaimRepository, ILanguageRoot language, IHttpContextAccessor httpContextAccessor, ConfigDbContext configDbContext, IOrganizationClaimService organizationClaimService)
	{
		_roleRepository = roleRepository;
		_roleClaimRepository = roleClaimRepository;
		_userRoleRepository = userRoleRepository;
		_language = language;
		_configDbContext = configDbContext;
		_organizationClaimService = organizationClaimService;
		_organizationClaimRepository = organizationClaimRepository;
		_organizationRepository = organizationRepository;
		_userName = httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault((Claim l) => l.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? string.Empty;
	}

	public async Task<IEnumerable<RoleGetDTO>> GetAllRoles()
	{
		IOrderedEnumerable<CMSRole> roles = (await _roleRepository.GetAllAsync()).OrderBy((CMSRole l) => l.Sort);
		return await ToDtoList(roles);
	}

	public async Task<IEnumerable<RoleGetDTO>> GetRoles(Guid? orgId, string? keyword)
	{
		IQueryable<CMSRole> queryable = _roleRepository.AsQueryable();
		if (orgId.HasValue)
		{
			List<Organization> organizations = (await _organizationRepository.GetAllAsync()).ToList();
			Organization parent = _organizationRepository.ValidateId(_language, organizations, orgId.Value);
			IEnumerable<Guid> orgIds = from l in OrganizationTool.FindChildOrganizations(parent, organizations)
				select l.Id;
			queryable = queryable.Where((CMSRole l) => l.OrganizationId.HasValue && orgIds.Contains(l.OrganizationId.Value));
		}
		if (!string.IsNullOrWhiteSpace(keyword))
		{
			queryable = queryable.Where((CMSRole l) => l.Name.Contains(keyword) || (l.Remark != null && l.Remark.Contains(keyword)));
		}
		return await ToDtoList(await EntityFrameworkQueryableExtensions.ToListAsync(queryable.OrderBy((CMSRole l) => l.Sort)));
	}

	public async Task<IEnumerable<RoleGetDTO>> PrepareForOrganization(Guid? orgId)
	{
		List<CMSRole> roles = (await _roleRepository.GetAllAsync()).OrderBy((CMSRole l) => l.Sort).ToList();
		if (!orgId.HasValue || orgId.Value == Guid.Empty)
		{
			List<CMSRole> roles2 = roles.Where((CMSRole l) => !l.OrganizationId.HasValue).ToList();
			return await ToDtoList(roles2);
		}
		Organization org = await _organizationRepository.Validate(_language, orgId.Value);
		List<CMSRole> roles3 = roles.Where((CMSRole l) => l.OrganizationId == org.Id || !l.OrganizationId.HasValue).ToList();
		return await ToDtoList(roles3);
	}

	public async Task<RoleGetDTO?> GetRole(Guid id)
	{
		CMSRole cMSRole = await _roleRepository.FindAsync(id);
		if (cMSRole != null)
		{
			return ToDto(cMSRole);
		}
		return null;
	}

	public async Task<(Guid, ModuleLogAddDTO)> AddRole(RoleUpdateDTO role)
	{
		await _roleRepository.ValidateName(_language, role.Name, Guid.Empty);
		role.Name = role.Name.Replace(" ", string.Empty);
		if (role.Remark == null)
		{
			role.Remark = string.Empty;
		}
		if (role.OrganizationId.HasValue)
		{
			await _organizationRepository.ValidateId(_language, role.OrganizationId.Value);
		}
		int sort = await _roleRepository.GetMaxSortAsync(role.OrganizationId);
		DateTime now = DateTime.Now;
		CMSRole addRole = new CMSRole
		{
			Id = Guid.NewGuid(),
			Name = role.Name,
			Remark = role.Remark,
			Sort = sort,
			OrganizationId = role.OrganizationId,
			UpdateTime = now
		};
		await _roleRepository.AddAsync(addRole);
		ModuleLogAddDTO item = new ModuleLogAddDTO
		{
			RecordTime = now,
			UserName = _userName,
			ModuleKey = "ModuleKey:roleClaim",
			Target = role.Name,
			Type = LogType.Add,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:AddRole"
				}
			}
		};
		return (addRole.Id, item);
	}

	public async Task<ModuleLogAddDTO?> UpdateRole(Guid id, RoleUpdateDTO role)
	{
		CMSRole oldRole = await _roleRepository.ValidateId(_language, id);
		await _roleRepository.ValidateName(_language, role.Name, id);
		role.Name = role.Name.Replace(" ", string.Empty);
		if (role.Remark == null)
		{
			role.Remark = string.Empty;
		}
		bool cleanClaims = false;
		if (oldRole.OrganizationId != role.OrganizationId)
		{
			cleanClaims = await IsExceedNewOrganizationLimit(id, role.OrganizationId);
		}
		CMSRole updateRole = new CMSRole
		{
			Id = id,
			Name = role.Name,
			Remark = role.Remark,
			OrganizationId = role.OrganizationId
		};
		DateTime now = DateTime.Now;
		await _roleRepository.UpdateAsync(updateRole, now);
		if (cleanClaims)
		{
			await _roleClaimRepository.DeleteByRoleIdAsync(id);
		}
		if (oldRole.Name != updateRole.Name)
		{
			ModuleLogAddDTO moduleLogAddDTO = new ModuleLogAddDTO();
			moduleLogAddDTO.RecordTime = now;
			moduleLogAddDTO.UserName = _userName;
			moduleLogAddDTO.ModuleKey = "ModuleKey:roleClaim";
			moduleLogAddDTO.Target = updateRole.Name;
			moduleLogAddDTO.Type = LogType.Modify;
			moduleLogAddDTO.DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:RoleName",
					OldValues = new string[1] { oldRole.Name },
					NewValues = new string[1] { updateRole.Name }
				}
			};
			return moduleLogAddDTO;
		}
		return null;
	}

	[Transactional]
	public async Task<ModuleLogAddDTO> DeleteRole(Guid id)
	{
		CMSRole role = await _roleRepository.ValidateId(_language, id);
		await _roleRepository.DeleteAsync(role);
		await _roleClaimRepository.DeleteByRoleIdAsync(id);
		await _userRoleRepository.DeleleByRoleIdAsync(id);
		return new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:roleClaim",
			Target = role.Name,
			Type = LogType.Delete,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:DeleteRole"
				}
			}
		};
	}

	public async Task<bool> IsExceedNewOrganizationLimit(Guid id, Guid? newOrganizationId)
	{
		CMSRole cMSRole = await _roleRepository.ValidateId(_language, id);
		if (!newOrganizationId.HasValue)
		{
			return false;
		}
		if (cMSRole.OrganizationId == newOrganizationId)
		{
			return false;
		}
		ClaimKeyDTO orgClaimDto = ClaimTool.ChangeToClaimKeyDto(await _organizationClaimService.PrepareOrganizationClaims(newOrganizationId));
		ClaimKeyDTO claimKeyDTO = ClaimTool.ChangeToClaimKeyDto(await _roleClaimRepository.GetByRoleIdAsync(id));
		if (!claimKeyDTO.Left.All((string r) => orgClaimDto.Left.Contains(r)))
		{
			return true;
		}
		if (!claimKeyDTO.Right.All((string r) => orgClaimDto.Right.Contains(r)))
		{
			return true;
		}
		return false;
	}

	private RoleGetDTO ToDto(CMSRole role)
	{
		return new RoleGetDTO
		{
			Id = role.Id,
			Name = role.Name,
			Remark = role.Remark,
			Sort = role.Sort,
			OrganizationId = role.OrganizationId
		};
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

	private async Task<List<RoleGetDTO>> ToDtoList(IEnumerable<CMSRole> roles)
	{
		List<RoleGetDTO> list = new List<RoleGetDTO>();
		PermissionMode permissionMode = await GetPermissionMode();
		foreach (CMSRole role in roles)
		{
			if (permissionMode != PermissionMode.Simple || !(role.Name == "Tourist"))
			{
				list.Add(ToDto(role));
			}
		}
		return list;
	}
}
