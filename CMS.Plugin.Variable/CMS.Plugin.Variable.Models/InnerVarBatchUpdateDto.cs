using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Plugin.Variable.Models;

/// <summary>
///
/// </summary>
public class InnerVarBatchUpdateDto : VarBatchUpdateDto<InnerVariableConfig>
{
	/// <summary>
	/// 数据类型
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	/// 作用域
	/// </summary>
	public VariableScopeType? ScopeType { get; set; }

	/// <summary>
	/// 初始值
	/// </summary>
	public InitValueType? ReplacedInitType { get; set; }

	/// <summary>
	/// 初始值对应的设定值
	/// </summary>
	public string? ReplacedSetValue { get; set; }

	/// <summary>
	///
	/// </summary>
	/// <param name="dto"></param>
	/// <param name="config"></param>
	protected override void UpdateConfig(VarTagUpdateWithHistoricDTO dto, InnerVariableConfig config)
	{
		if (VariableDataTypeConverter.FromTypeIndex(Type) != VariableDataType.None)
		{
			dto.Type = Type;
		}
		if (ScopeType.HasValue)
		{
			config.ScopeType = ScopeType.Value;
		}
		if (ReplacedInitType.HasValue)
		{
			config.InitType = ReplacedInitType.Value;
			switch (ReplacedInitType.Value)
			{
			case InitValueType.None:
			case InitValueType.Exit:
				config.SetValue = null;
				break;
			case InitValueType.Set:
				config.SetValue = ReplacedSetValue;
				break;
			}
		}
	}
}
