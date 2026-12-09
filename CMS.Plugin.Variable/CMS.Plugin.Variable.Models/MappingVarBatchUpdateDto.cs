using CMS.Framework.Variable.VariableConfig;

namespace CMS.Plugin.Variable.Models;

/// <summary>
///
/// </summary>
public class MappingVarBatchUpdateDto : VarBatchUpdateDto<MappingVariableConfig>
{
	/// <summary>
	///
	/// </summary>
	public ReadWriteMode? ReplacedReadWriteMode { get; set; }

	/// <summary>
	///
	/// </summary>
	/// <param name="dto"></param>
	/// <param name="config"></param>
	protected override void UpdateConfig(VarTagUpdateWithHistoricDTO dto, MappingVariableConfig config)
	{
		if (ReplacedReadWriteMode.HasValue)
		{
			config.ReadWriteMode = ReplacedReadWriteMode.Value;
		}
	}
}
