namespace CMS.Unit.Formula.Models.Enums;

/// <summary>
/// 配方动作类型:1-切换到第一个配方,2-切换到上一个配方,3-切换到下一个配方,4-切换到最后一个配方,5-根据配方集名称切换配方,6-根据配方名称切换配方
/// 10-新增配方, 11-保存配方,12-读取配方变量值,13-应用配方,14-创建副本，15-删除，16-更新配方名称
/// </summary>
public enum FormulaActionType
{
	/// <summary>
	/// 切换到第一个配方
	/// </summary>
	ToFirst = 1,
	/// <summary>
	/// 切换到上一个配方
	/// </summary>
	ToPrevious = 2,
	/// <summary>
	/// 切换到下一个配方
	/// </summary>
	ToNext = 3,
	/// <summary>
	/// 切换到最后一个配方
	/// </summary>
	ToLast = 4,
	/// <summary>
	/// 根据配方集名称切换配方
	/// </summary>
	SwitchByFormulaSetName = 5,
	/// <summary>
	/// 根据配方名称切换配方
	/// </summary>
	SwitchByFormulaName = 6,
	/// <summary>
	/// 新增配方
	/// </summary>
	Create = 10,
	/// <summary>
	/// 保存配方
	/// </summary>
	Save = 11,
	/// <summary>
	/// 读取配方变量值
	/// </summary>
	Read = 12,
	/// <summary>
	/// 应用配方
	/// </summary>
	Apply = 13,
	/// <summary>
	/// 创建副本
	/// </summary>
	Copy = 14,
	/// <summary>
	/// 删除配方
	/// </summary>
	Delete = 15,
	/// <summary>
	/// 更新配方名称
	/// </summary>
	UpdateFormulaName = 16
}
