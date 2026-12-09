using System;

namespace CMS.Unit.Connection.Models.Dtos.Apis;

public interface IDto
{
	/// <summary>
	/// 主键标识
	/// </summary>
	Guid Id { get; set; }
}
