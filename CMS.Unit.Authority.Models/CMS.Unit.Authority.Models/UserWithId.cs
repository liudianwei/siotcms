using System;

namespace CMS.Unit.Authority.Models;

public class UserWithId : UserAddDTO
{
	/// <summary>
	/// 主键
	/// </summary>
	public Guid Id { get; set; }

	public UserWithId()
	{
	}

	public UserWithId(UserAddDTO dto)
	{
		Name = dto.Name;
		UserName = dto.UserName;
		RoleIds = dto.RoleIds;
		OrganizationId = dto.OrganizationId;
		Identity = dto.Identity;
		Password = dto.Password;
		PhoneNumber = dto.PhoneNumber;
		Email = dto.Email;
		CardNumber = dto.CardNumber;
		ExtraProperties = dto.ExtraProperties;
	}

	public UserWithId(UserUpdateDTO dto)
	{
		Name = dto.Name;
		UserName = dto.UserName;
		RoleIds = dto.RoleIds;
		OrganizationId = dto.OrganizationId;
		PhoneNumber = dto.PhoneNumber;
		Email = dto.Email;
		CardNumber = dto.CardNumber;
		ExtraProperties = dto.ExtraProperties;
	}
}
