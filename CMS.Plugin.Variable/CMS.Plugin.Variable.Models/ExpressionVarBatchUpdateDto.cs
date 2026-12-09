using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Plugin.Variable.Models;

/// <summary>
///
/// </summary>
public class ExpressionVarBatchUpdateDto : VarBatchUpdateDto<ExpressionVariableConfig>
{
	/// <summary>
	/// 数据类型
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	///
	/// </summary>
	/// <param name="dto"></param>
	/// <param name="config"></param>
	protected override void UpdateConfig(VarTagUpdateWithHistoricDTO dto, ExpressionVariableConfig config)
	{
		if (VariableDataTypeConverter.FromTypeIndex(Type) != VariableDataType.None)
		{
			dto.Type = Type;
		}
	}
}
