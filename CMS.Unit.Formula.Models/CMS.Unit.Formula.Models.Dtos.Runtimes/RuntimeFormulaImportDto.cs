using System.Collections.Generic;

namespace CMS.Unit.Formula.Models.Dtos.Runtimes;

/// <summary>
/// 配方导入DTO
/// </summary>
public class RuntimeFormulaImportDto
{
	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 成分值
	/// </summary>
	public List<FormulaDynamicFieldImportDto> DynamicFields { get; set; } = new List<FormulaDynamicFieldImportDto>();
}
