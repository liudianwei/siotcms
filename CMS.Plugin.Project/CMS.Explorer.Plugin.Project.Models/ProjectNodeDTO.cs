using System;
using System.IO;

namespace CMS.Explorer.Plugin.Project.Models;

/// <summary>
/// 工程节点内容
/// </summary>
public class ProjectNodeDTO
{
	/// <summary>
	/// 节点ID
	/// </summary>
	public long ID { get; set; }

	/// <summary>
	/// 父节点Id
	/// </summary>
	public long? ParentId { get; set; }

	/// <summary>
	/// 节点名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 工程路径
	/// </summary>
	public string? Path { get; set; }

	/// <summary>
	/// 节点类型
	/// </summary>
	public ProjectNodeType Type { get; set; }

	internal void Check()
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			throw new ArgumentException("工程名不能为空");
		}
		if (Name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
		{
			switch (Type)
			{
			case ProjectNodeType.Directory:
				throw new ArgumentException("文件夹名包含无效特殊字符（\\/:*?\"<>|）");
			case ProjectNodeType.CMS:
			case ProjectNodeType.SIoT:
				throw new ArgumentException("工程名包含无效特殊字符（\\/:*?\"<>|）");
			default:
				throw new NotSupportedException($"无效的ProjectNodeType {Type}");
			}
		}
	}
}
