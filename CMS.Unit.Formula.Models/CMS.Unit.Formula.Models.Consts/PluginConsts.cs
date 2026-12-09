using System.Collections.Generic;

namespace CMS.Unit.Formula.Models.Consts;

/// <summary>
/// 插件静态属性
/// </summary>
public static class PluginConsts
{
	/// <summary>
	/// 配方系统变量
	/// </summary>
	public static IDictionary<string, string> SystemVariables = new Dictionary<string, string>
	{
		{ "Formula_CurrentPosition", "Formula:SysVarDesc:Formula_CurrentPosition" },
		{ "Formula_CurrentTemplateName", "Formula:SysVarDesc:Formula_CurrentTemplateName" },
		{ "Formula_CurrentName", "Formula:SysVarDesc:Formula_CurrentName" },
		{ "Formula_Value", "Formula:SysVarDesc:Formula_Value" }
	};

	/// <summary>
	/// 当前应用配方系统变量
	/// </summary>
	public const string CurrentApplyFormula = "Formula_CurrentPosition";

	/// <summary>
	/// 当前编辑配方集名称系统变量
	/// </summary>
	public const string CurrentEditorFormulaSetName = "Formula_CurrentTemplateName";

	/// <summary>
	/// 当前编辑配方名称系统变量
	/// </summary>
	public const string CurrentEditorFormulaName = "Formula_CurrentName";

	/// <summary>
	/// 当前编辑配方成分系统变量前缀
	/// </summary>
	public const string CurrentEditorFormulaIngredientPrefix = "Formula_Value";

	/// <summary>
	/// 模版数据初始化标识
	/// 利用配方应用记录表来判断项目是否执行过模版数据初始化，通过配方名称字段是否是【模版配方数据初始化标识】来进行约定
	/// </summary>
	public const string TemplateFormulaInitTag = "模版配方数据初始化标识";

	/// <summary>
	/// 配方参数表配方值字段长度
	/// </summary>
	public const int ParameterFieldLength = 50;
}
