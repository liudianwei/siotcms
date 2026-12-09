using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.View.Models.Entities;

public class ViewResource : TimeEntityBase
{
	[Key]
	public string Key { get; set; }

	public string Name { get; set; }

	/// <summary>
	/// 资源类型
	/// </summary>
	public ViewResourceType Type { get; set; }

	[Required]
	public byte[] Content { get; set; }
}
