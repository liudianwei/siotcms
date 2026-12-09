using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Exceptions;
using CMS.Framework.Repository;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Repository.Abstracstions;

namespace CMS.Unit.Authority.Utility;

public static class ArgumentValidate
{
	public const string SuperAdmin = "SuperAdmin";

	public const string Tourist = "Tourist";

	public const string TouristRoleId = "1A52780A-C7AC-436C-8EDE-AEC80F8E6631";

	public static async Task<CMSRole> ValidateId(this IRoleRepository repository, ILanguageRoot language, Guid id)
	{
		if (id != Guid.Empty)
		{
			CMSRole cMSRole = await repository.SingleAsync((CMSRole l) => l.Id == id);
			if (cMSRole == null)
			{
				ThrowRoleNotExistException(language);
			}
			return cMSRole;
		}
		return new CMSRole
		{
			Name = string.Empty
		};
	}

	public static async Task ValidateIds(this IRoleRepository repository, ILanguageRoot language, IEnumerable<Guid> ids, IDictionary<Guid, CMSRole>? roleDic)
	{
		if (roleDic == null)
		{
			roleDic = (await repository.GetAllAsync()).ToDictionary((CMSRole l) => l.Id);
		}
		foreach (Guid id in ids)
		{
			if (!roleDic.ContainsKey(id))
			{
				ThrowRoleNotExistException(language);
			}
		}
	}

	public static async Task ValidateName(this IRoleRepository repository, ILanguageRoot language, string? name, Guid id)
	{
		if (string.IsNullOrEmpty(name) || name.Trim().Length == 0)
		{
			ThrowRoleNameEmptyException(language);
		}
		if (name.Contains(';'))
		{
			throw new CMSArgumentException(language["AuthorityManagement:UserNameCannotContain", Array.Empty<object>()]);
		}
		if (name == "Tourist")
		{
			ThrowRoleNameNotAllowedException(language);
		}
		if ((!(id == Guid.Empty)) ? (await repository.ExistNameAsync(name, id)) : (await repository.ExistNameAsync(name)))
		{
			ThrowRoleNameAlreadyExistedException(language);
		}
	}

	public static async Task ValidateId(this IOrganizationRepository repository, ILanguageRoot language, Guid id)
	{
		if (id != Guid.Empty && !(await repository.ExistIdAsync(id)))
		{
			ThrowOrganizationNotExistException(language);
		}
	}

	public static async Task<Organization> Validate(this IOrganizationRepository repository, ILanguageRoot language, Guid id)
	{
		Organization organization = await repository.SingleAsync((Organization l) => l.Id == id);
		if (organization == null)
		{
			ThrowOrganizationNotExistException(language);
		}
		return organization;
	}

	public static Organization ValidateId(this IOrganizationRepository repository, ILanguageRoot language, IEnumerable<Organization> organizations, Guid id)
	{
		Organization? organization = organizations.SingleOrDefault((Organization l) => l.Id == id);
		if (organization == null)
		{
			ThrowOrganizationNotExistException(language);
		}
		return organization;
	}

	public static async Task<(IEnumerable<Organization>, Organization)> ValidateIdWithReturn(this IOrganizationRepository repository, ILanguageRoot language, Guid id)
	{
		IEnumerable<Organization> enumerable = await repository.GetAllAsync();
		Organization organization = enumerable.SingleOrDefault((Organization l) => l.Id == id);
		if (organization == null)
		{
			ThrowOrganizationNotExistException(language);
		}
		return (enumerable, organization);
	}

	public static async Task ValidateName(this IOrganizationRepository repository, ILanguageRoot language, string? name, Guid parentId, Guid id, IEnumerable<Organization>? orgs = null)
	{
		if (string.IsNullOrEmpty(name) || name.Trim().Length == 0)
		{
			ThrowOrganizationNameEmptyException(language);
		}
		if (name.Contains('/'))
		{
			throw new CMSArgumentException(language["AuthorityManagement:OrgNameCannotContain", Array.Empty<object>()]);
		}
		if ((id == Guid.Empty) ? (orgs?.Any((Organization l) => l.Name == name && l.ParentId == parentId) ?? (await repository.ExistNameAsync(name, parentId))) : (orgs?.Any((Organization l) => l.Name == name && l.ParentId == parentId && l.Id != id) ?? (await repository.ExistNameAsync(name, parentId, id))))
		{
			ThrowOrganizationNameAlreadyExistedException(language);
		}
	}

	public static async Task<CMSUser> ValidateId(this IUserRepository repository, ILanguageRoot language, Guid id)
	{
		CMSUser cMSUser = await repository.SingleAsync((CMSUser l) => l.Id == id);
		if (cMSUser == null)
		{
			ThrowUserNotExistException(language);
		}
		return cMSUser;
	}

	public static async Task ValidateUserName(this IUserRepository repository, ILanguageRoot language, string? name, Guid id)
	{
		if (string.IsNullOrEmpty(name) || name.Trim().Length == 0)
		{
			ThrowUserNameEmptyException(language);
		}
		if (name == "SuperAdmin" || name == "Tourist")
		{
			ThrowUserNameNotAllowedException(language);
		}
		if ((!(id == Guid.Empty)) ? (await repository.ExistUsernameAsync(name, id)) : (await repository.ExistUsernameAsync(name)))
		{
			ThrowUserNameAlreadyExistedException(language);
		}
	}

	public static void ThrowRoleNameEmptyException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:RoleNameCannotBeEmpty", Array.Empty<object>()]);
	}

	public static void ThrowOrganizationNameEmptyException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:RoleNameCannotBeEmpty", Array.Empty<object>()]);
	}

	public static void ThrowUserNameEmptyException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:UserNameCannotBeEmpty", Array.Empty<object>()]);
	}

	public static void ThrowNameEmptyException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:NameCannotBeEmpty", Array.Empty<object>()]);
	}

	public static void ThrowRoleNotExistException(ILanguageRoot language, string? name = null)
	{
		string text = ((name == null) ? string.Empty : (" " + name));
		throw new CMSArgumentException(language["AuthorityManagement:RoleNotExistDetail", new object[1] { text }]);
	}

	public static void ThrowOrganizationNotExistException(ILanguageRoot language, string? name = null)
	{
		string text = ((name == null) ? string.Empty : (" " + name));
		throw new CMSArgumentException(language["AuthorityManagement:OrgNotExist", new object[1] { text }]);
	}

	public static void ThrowUserNotExistException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:UserNotExist", Array.Empty<object>()]);
	}

	public static void ThrowOldPasswordErrorException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:OldPasswordError", Array.Empty<object>()]);
	}

	public static void ThrowRoleNameAlreadyExistedException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:RoleNameAlreadlyExist", Array.Empty<object>()]);
	}

	public static void ThrowOrganizationNameAlreadyExistedException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:OrgNameAlreadlyExist", Array.Empty<object>()]);
	}

	public static void ThrowUserNameAlreadyExistedException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:UserNameAlreadlyExist", Array.Empty<object>()]);
	}

	public static void ThrowRoleNameNotAllowedException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:RoleNameNotAllow", Array.Empty<object>()]);
	}

	public static void ThrowUserNameNotAllowedException(ILanguageRoot language)
	{
		throw new CMSArgumentException(language["AuthorityManagement:UserNameNotAllow", Array.Empty<object>()]);
	}
}
