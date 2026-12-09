using System.Collections.Generic;
using System.Text.Json;
using CMS.Framework.Variable;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 批量修改变量
/// </summary>
public abstract class VarBatchUpdateDto<T>
{
	/// <summary>
	/// 前端的目标数据集
	/// </summary>
	public List<VarTagUpdateWithHistoricDTO>? ClientVariables { get; set; }

	/// <summary>
	/// 被替换文本
	/// </summary>
	public string? TargetText { get; set; }

	/// <summary>
	/// 替换文本
	/// </summary>
	public string? ReplacedText { get; set; }

	/// <summary>
	///
	/// </summary>
	public int? ReplacedVarGroupId { get; set; }

	/// <summary>
	///
	/// </summary>
	public VarBatchUpdateDto<T> Process()
	{
		List<VarTagUpdateWithHistoricDTO>? clientVariables = ClientVariables;
		if (clientVariables != null && clientVariables.Count > 0)
		{
			ProcessBefore();
			ClientVariables.ForEach((VarTagUpdateWithHistoricDTO e) =>
			{
				if (!string.IsNullOrEmpty(TargetText))
				{
					e.Name = e.Name.Replace(TargetText, ReplacedText);
				}
				if (ReplacedVarGroupId.HasValue)
				{
					e.GroupId = ReplacedVarGroupId.Value;
				}
				T val = e.Config.Value.Deserialize<T>(VariableConsts.VariableConfigSerializerOptions);
				UpdateConfig(e, val);
				e.Config = JsonDocument.Parse(JsonSerializer.Serialize(val, new JsonSerializerOptions
				{
					PropertyNamingPolicy = JsonNamingPolicy.CamelCase
				})).RootElement;
			});
		}
		return this;
	}

	/// <summary>
	///
	/// </summary>
	protected virtual void ProcessBefore()
	{
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="dto"></param>
	/// <param name="config"></param>
	protected virtual void UpdateConfig(VarTagUpdateWithHistoricDTO dto, T config)
	{
	}
}
