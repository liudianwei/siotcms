using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Scripts.Models.Entities;

public class ScriptsResource : TimeEntityBase
{
	[Key]
	public string Key { get; set; }

	public string Name { get; set; }

	/// <summary>
	/// 资源类型
	/// </summary>
	public ScriptsResourceType Type { get; set; }

	[Required]
	public byte[] Content { get; set; }
}
