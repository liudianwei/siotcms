using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Exceptions;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Authority.Utility;
using CMS.Unit.Log.Models;
using Microsoft.AspNetCore.Http;

namespace CMS.Unit.Authority.Services;

public class OrganizationService : IOrganizationService
{
	private const int MaxLevel = 4;

	private readonly IOrganizationRepository _organizationRepository;

	private readonly IRoleRepository _roleRepository;

	private readonly IUserRepository _userRepository;

	private readonly IOrganizationClaimRepository _organizationClaimRepository;

	private readonly ILanguageRoot _language;

	private readonly string _userName;

	public OrganizationService(IOrganizationRepository organizationRepository, IRoleRepository roleRepository, IUserRepository userRepository, IOrganizationClaimRepository organizationClaimRepository, ILanguageRoot language, IHttpContextAccessor httpContextAccessor)
	{
		_organizationRepository = organizationRepository;
		_roleRepository = roleRepository;
		_language = language;
		_userRepository = userRepository;
		_organizationClaimRepository = organizationClaimRepository;
		_userName = httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault((Claim l) => l.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? string.Empty;
	}

	public async Task<OrganizationGetDTO> GetOrganizationsTree()
	{
		OrganizationGetDTO root = new OrganizationGetDTO
		{
			DisplayName = string.Empty,
			Name = string.Empty,
			Description = string.Empty,
			RolesDisplayName = string.Empty,
			Children = new List<OrganizationGetDTO>()
		};
		IEnumerable<Organization> organizations = await _organizationRepository.GetAllAsync();
		if (organizations.Count() > 0)
		{
			Dictionary<Guid, string> roles = (await _roleRepository.GetAllAsync()).ToDictionary((CMSRole l) => l.Id, (CMSRole l) => l.Name);
			List<Organization> addCache = new List<Organization>();
			Dictionary<Guid, string> parentRoles = new Dictionary<Guid, string>();
			SetDisplayName(root, organizations, roles, addCache, parentRoles);
		}
		return root;
	}

	public async Task<OrganizationGetDTO?> GetOrganizationPartTree(Guid? orgId)
	{
		return OrganizationTool.GetPartTree(orgId, await GetOrganizationsTree());
	}

	public async Task<bool> IsDescendantOrganization(Guid? orgId, Guid? potentialAncestorId)
	{
		if (!orgId.HasValue || !potentialAncestorId.HasValue || orgId == Guid.Empty || potentialAncestorId == Guid.Empty)
		{
			return true;
		}
		if (orgId == potentialAncestorId)
		{
			return true;
		}
		List<Organization> organizations = (await _organizationRepository.GetAllAsync()).ToList();
		return OrganizationTool.FindChildOrganizations(_organizationRepository.ValidateId(_language, organizations, potentialAncestorId.Value), organizations).Any((Organization l) =>
		{
			Guid id = l.Id;
			Guid? guid = orgId;
			return id == guid;
		});
	}

	public async Task<IEnumerable<OrganizationGetDTO>> GetAllOrganizations()
	{
		OrganizationGetDTO organizationGetDTO = await GetOrganizationsTree();
		if (organizationGetDTO.Children.Count == 0)
		{
			return new List<OrganizationGetDTO>();
		}
		List<OrganizationGetDTO> list = new List<OrganizationGetDTO>();
		AddOrganizationList(organizationGetDTO, list);
		return list.Where((OrganizationGetDTO l) => l.Id != Guid.Empty);
	}

	public async Task<OrganizationGetDTO?> GetOrganizationById(Guid id)
	{
		Organization organization = await _organizationRepository.SingleAsync((Organization l) => l.Id == id);
		if (organization != null)
		{
			return ToDto(organization);
		}
		return null;
	}

	public async Task<(Guid, ModuleLogAddDTO)> AddOrganization(OrganizationUpdateDTO organization)
	{
		Guid parentId = organization.ParentId ?? Guid.Empty;
		Guid roleId = organization.RoleId ?? Guid.Empty;
		List<Organization> organizations = (await _organizationRepository.GetAllAsync()).ToList();
		if (OrganizationTool.GetOrganizationLevel(parentId, organizations) + 1 > 4)
		{
			throw new CMSArgumentException(_language["AuthorityManagement:OrgLevelLimit", new object[1] { 4 }]);
		}
		await _organizationRepository.ValidateName(_language, organization.Name, parentId, Guid.Empty);
		organization.Name = organization.Name.Replace(" ", string.Empty);
		await _roleRepository.ValidateId(_language, roleId);
		int sort = await _organizationRepository.GetMaxSortAsync(parentId);
		DateTime now = DateTime.Now;
		Organization addOrganization = new Organization
		{
			Id = Guid.NewGuid(),
			Name = organization.Name,
			Description = (organization.Description ?? string.Empty),
			ParentId = parentId,
			RoleId = roleId,
			Sort = sort,
			UpdateTime = now
		};
		await _organizationRepository.AddAsync(addOrganization);
		ModuleLogAddDTO item = new ModuleLogAddDTO
		{
			RecordTime = now,
			UserName = _userName,
			ModuleKey = "ModuleKey:organization",
			Target = addOrganization.Name,
			Type = LogType.Add,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:AddOrg"
				}
			}
		};
		return (addOrganization.Id, item);
	}

	public async Task<ModuleLogAddDTO?> UpdateOrganization(Guid id, OrganizationUpdateDTO organization)
	{
		Guid parentId = organization.ParentId ?? Guid.Empty;
		Guid roleId = organization.RoleId ?? Guid.Empty;
		List<Organization> organizations = (await _organizationRepository.GetAllAsync()).ToList();
		Organization oldOrg = _organizationRepository.ValidateId(_language, organizations, id);
		await _organizationRepository.ValidateName(_language, organization.Name, parentId, id, organizations);
		organization.Name = organization.Name.Replace(" ", string.Empty);
		string fullPath = ((!(organization.Name != oldOrg.Name)) ? oldOrg.Name : OrganizationTool.GetOrganizationFullName(oldOrg, organizations));
		string oldRoleName = (await _roleRepository.FindAsync(oldOrg.RoleId))?.Name ?? string.Empty;
		string newRoleName = string.Empty;
		if (roleId != oldOrg.RoleId)
		{
			newRoleName = (await _roleRepository.ValidateId(_language, roleId)).Name;
		}
		if (organization.Name == oldOrg.Name && roleId == oldOrg.RoleId)
		{
			return null;
		}
		Organization updateOrganization = new Organization
		{
			Id = id,
			Name = organization.Name,
			Description = (organization.Description ?? string.Empty),
			RoleId = roleId
		};
		DateTime now = DateTime.Now;
		await _organizationRepository.UpdateAsync(updateOrganization, now);
		ModuleLogAddDTO moduleLogAddDTO = new ModuleLogAddDTO
		{
			RecordTime = now,
			UserName = _userName,
			ModuleKey = "ModuleKey:organization",
			Target = updateOrganization.Name,
			Type = LogType.Modify,
			DynamicParamList = new List<ModuleLogDynamicParam>()
		};
		if (organization.Name != oldOrg.Name)
		{
			ModuleLogDynamicParam moduleLogDynamicParam = new ModuleLogDynamicParam();
			moduleLogDynamicParam.Key = "LogManagement:OrgName";
			moduleLogDynamicParam.OldValues = new string[1] { fullPath };
			ModuleLogDynamicParam moduleLogDynamicParam2 = moduleLogDynamicParam;
			string[] array = fullPath.Split('/');
			if (array.Length == 1)
			{
				moduleLogDynamicParam2.NewValues = new string[1] { updateOrganization.Name };
			}
			else
			{
				string text = string.Join("/", array.Take(array.Length - 1).ToArray()) + "/" + organization.Name;
				moduleLogDynamicParam2.NewValues = new string[1] { text };
			}
			moduleLogAddDTO.DynamicParamList.Add(moduleLogDynamicParam2);
		}
		if (oldRoleName != newRoleName)
		{
			moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
			{
				Key = "LogManagement:OrgClaim",
				OldValues = new string[1] { oldRoleName },
				NewValues = new string[1] { newRoleName }
			});
		}
		return moduleLogAddDTO;
	}

	public async Task<ModuleLogAddDTO> DeleteOrganization(Guid id)
	{
		(IEnumerable<Organization>, Organization) tuple = await _organizationRepository.ValidateIdWithReturn(_language, id);
		IEnumerable<Organization> item = tuple.Item1;
		Organization root = tuple.Item2;
		List<Organization> deleteList = OrganizationTool.FindChildOrganizations(root, item);
		await _organizationRepository.DeleteAsync(deleteList);
		List<Guid> orgIds = deleteList.Select((Organization l) => l.Id).ToList();
		await _organizationClaimRepository.DeleteByOrganizationIdsAsync(orgIds);
		List<CMSRole> list = (await _roleRepository.GetByOrganizationsAsync(orgIds)).ToList();
		if (list.Any())
		{
			foreach (CMSRole item2 in list)
			{
				item2.OrganizationId = null;
			}
			await _roleRepository.UpdateRangeAsync(list);
		}
		List<CMSUser> list2 = (await _userRepository.GetByOrganizationsAsync(orgIds)).ToList();
		if (list2.Any())
		{
			foreach (CMSUser item3 in list2)
			{
				item3.OrganizationId = Guid.Empty;
			}
			await _userRepository.UpdateRangeAsync(list2);
		}
		return new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:organization",
			Target = root.Name,
			Type = LogType.Delete,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:DeleteOrg"
				}
			}
		};
	}

	public async Task MoveOrganization(Guid id, Guid destinationId)
	{
		IEnumerable<Organization> enumerable = await _organizationRepository.GetAllAsync();
		_organizationRepository.ValidateId(_language, enumerable, id);
		if (destinationId != Guid.Empty)
		{
			_organizationRepository.ValidateId(_language, enumerable, destinationId);
			Organization root = enumerable.SingleOrDefault((Organization l) => l.Id == destinationId);
			List<Guid> list = new List<Guid>();
			list.Add(destinationId);
			while (root.ParentId != Guid.Empty)
			{
				Organization organization = enumerable.SingleOrDefault((Organization l) => l.Id == root.ParentId);
				if (organization == null || list.Contains(organization.Id))
				{
					break;
				}
				list.Add(organization.Id);
				if (organization.Id == id)
				{
					throw new CMSArgumentException(_language["AuthorityManagement:CanNotMoveOrg", Array.Empty<object>()]);
				}
				root = organization;
			}
		}
		await _organizationRepository.UpdateParentIdAsync(id, destinationId);
	}

	private void SetDisplayName(OrganizationGetDTO parent, IEnumerable<Organization> organizations, Dictionary<Guid, string> roles, List<Organization> addCache, Dictionary<Guid, string> parentRoles)
	{
		foreach (Organization item in from l in organizations
			where l.ParentId == parent.Id
			orderby l.Sort
			select l)
		{
			if (addCache.Contains(item))
			{
				continue;
			}
			addCache.Add(item);
			OrganizationGetDTO organizationGetDTO = ToDto(item);
			organizationGetDTO.DisplayName = (parent.DisplayName + "/" + item.Name).TrimStart('/');
			parent.Children.Add(organizationGetDTO);
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			if (roles.ContainsKey(item.RoleId))
			{
				dictionary[item.RoleId] = roles[item.RoleId];
			}
			SetDisplayName(organizationGetDTO, organizations, roles, addCache, dictionary);
			foreach (KeyValuePair<Guid, string> item2 in dictionary)
			{
				parentRoles[item2.Key] = item2.Value;
			}
			organizationGetDTO.RolesDisplayName = string.Join(";", dictionary.Values.Distinct().ToList());
		}
	}

	private void AddOrganizationList(OrganizationGetDTO parent, List<OrganizationGetDTO> addList)
	{
		addList.Add(parent);
		foreach (OrganizationGetDTO child in parent.Children)
		{
			AddOrganizationList(child, addList);
		}
		parent.Children.Clear();
	}

	private OrganizationGetDTO ToDto(Organization organization)
	{
		return new OrganizationGetDTO
		{
			Id = organization.Id,
			ParentId = organization.ParentId,
			Name = organization.Name,
			DisplayName = organization.Name,
			Description = organization.Description,
			RoleId = organization.RoleId,
			RolesDisplayName = string.Empty,
			Children = new List<OrganizationGetDTO>()
		};
	}
}
