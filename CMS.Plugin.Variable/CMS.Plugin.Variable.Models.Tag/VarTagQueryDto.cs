using CMS.Framework.Variable;

namespace CMS.Plugin.Variable.Models.Tag;

/// <summary>
/// 查询结果
/// </summary>
public class VarTagQueryDto
{
	/// <summary>
	/// 变量结果
	/// </summary>
	public VariableQueryInfo[] Result { get; set; }
}
