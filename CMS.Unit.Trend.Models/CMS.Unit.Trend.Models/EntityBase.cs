using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Trend.Models;

public class EntityBase : TimeEntityBase
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public int Id { get; set; }
}
