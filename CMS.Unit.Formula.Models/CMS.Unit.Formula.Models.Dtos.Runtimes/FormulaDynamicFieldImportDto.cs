using CMS.Unit.Formula.Models.Entities;

namespace CMS.Unit.Formula.Models.Dtos.Runtimes;

public class FormulaDynamicFieldImportDto : FormulaDynamicFieldModel
{
	/// <summary>
	/// 参数名称
	/// </summary>
	public string Name { get; set; } = string.Empty;
}
