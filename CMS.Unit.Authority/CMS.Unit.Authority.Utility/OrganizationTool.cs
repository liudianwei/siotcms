using System;
using System.Collections.Generic;
using System.Linq;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Models;

namespace CMS.Unit.Authority.Utility;

public static class OrganizationTool
{
	public static void FindChildOrganizations(Organization parent, IEnumerable<Organization> organizations, List<Organization> findList, bool validateRoleId = false)
	{
		if (findList.Contains(parent) || (validateRoleId && parent.RoleId == Guid.Empty))
		{
			return;
		}
		findList.Add(parent);
		foreach (Organization item in organizations.Where((Organization l) => l.ParentId == parent.Id).ToList())
		{
			FindChildOrganizations(item, organizations, findList, validateRoleId);
		}
	}

	public static List<Organization> FindChildOrganizations(Organization parent, IEnumerable<Organization> organizations)
	{
		List<Organization> list = new List<Organization>();
		FindChildOrganizations(parent, organizations, list);
		return list;
	}

	public static List<Organization> FindOrganizationFullPath(Organization child, IEnumerable<Organization> organizations)
	{
		List<Organization> list = new List<Organization>();
		FindOrganizationFullPath(child, organizations, list);
		return list;
	}

	public static void FindOrganizationFullPath(Organization child, IEnumerable<Organization> organizations, List<Organization> findList)
	{
		if (findList.Contains(child))
		{
			return;
		}
		findList.Add(child);
		if (child.ParentId != Guid.Empty)
		{
			Organization organization = organizations.SingleOrDefault((Organization l) => l.Id == child.ParentId);
			if (organization != null)
			{
				FindOrganizationFullPath(organization, organizations, findList);
			}
		}
	}

	public static string GetOrganizationFullName(Organization child, IEnumerable<Organization> organizations)
	{
		return ToOrganizationName(FindOrganizationFullPath(child, organizations));
	}

	public static string GetOrganizationFullName(Guid orgId, IEnumerable<Organization> organizations)
	{
		Organization organization = organizations.SingleOrDefault((Organization l) => l.Id == orgId);
		if (organization == null)
		{
			return string.Empty;
		}
		return ToOrganizationName(FindOrganizationFullPath(organization, organizations));
	}

	private static string ToOrganizationName(List<Organization> findList)
	{
		findList.Reverse();
		return string.Join("/", findList.Select((Organization l) => l.Name));
	}

	public static int GetOrganizationLevel(Guid id, IEnumerable<Organization> organizations)
	{
		if (id == Guid.Empty)
		{
			return 0;
		}
		Organization? child = organizations.SingleOrDefault((Organization l) => l.Id == id);
		List<Organization> list = new List<Organization>();
		FindOrganizationFullPath(child, organizations, list);
		return list.Count;
	}

	public static OrganizationGetDTO? GetPartTree(Guid? orgId, OrganizationGetDTO node)
	{
		if (!orgId.HasValue || orgId.Value == Guid.Empty)
		{
			if (node.Id == Guid.Empty)
			{
				return node;
			}
			return null;
		}
		Guid id = node.Id;
		Guid? guid = orgId;
		if (id == guid)
		{
			return node;
		}
		foreach (OrganizationGetDTO child in node.Children)
		{
			OrganizationGetDTO partTree = GetPartTree(orgId, child);
			if (partTree != null)
			{
				return partTree;
			}
		}
		return null;
	}
}
