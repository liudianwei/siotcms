using System.Collections.Generic;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Models;
using CMS.Unit.View.Models;

namespace CMS.Unit.Authority.Utility;

public static class ClaimTool
{
	public static ClaimKeyDTO ChangeToClaimKeyDto(IEnumerable<OrganizationClaim> claims)
	{
		ClaimKeyDTO claimKeyDTO = new ClaimKeyDTO();
		foreach (OrganizationClaim claim in claims)
		{
			if (claim.ClaimValue == "right")
			{
				claimKeyDTO.Right.Add(claim.ClaimType);
			}
			else
			{
				claimKeyDTO.Left.Add(claim.ClaimType);
			}
		}
		return claimKeyDTO;
	}

	public static ClaimKeyDTO ChangeToClaimKeyDto(IEnumerable<CMSRoleClaim> claims)
	{
		ClaimKeyDTO claimKeyDTO = new ClaimKeyDTO();
		foreach (CMSRoleClaim claim in claims)
		{
			if (claim.ClaimValue == "right")
			{
				claimKeyDTO.Right.Add(claim.ClaimType);
			}
			else
			{
				claimKeyDTO.Left.Add(claim.ClaimType);
			}
		}
		return claimKeyDTO;
	}

	public static ClaimKeyDTO ChangeToClaimKeyDto(IEnumerable<AuthPermissionCollection> permissions)
	{
		ClaimKeyDTO claimKeyDTO = new ClaimKeyDTO();
		foreach (AuthPermissionCollection permission in permissions)
		{
			AuthPermission[] menu = permission.Menu;
			foreach (AuthPermission authPermission in menu)
			{
				claimKeyDTO.Left.Add(authPermission.Key);
			}
			menu = permission.Content;
			foreach (AuthPermission authPermission2 in menu)
			{
				claimKeyDTO.Right.Add(authPermission2.Key);
			}
		}
		return claimKeyDTO;
	}
}
