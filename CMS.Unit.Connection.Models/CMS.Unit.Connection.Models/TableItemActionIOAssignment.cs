using CMS.Framework.Variable;

namespace CMS.Unit.Connection.Models;

/// <summary>
/// 外部变量
/// </summary>
/// <param name="displayName">展示列名</param>
/// <param name="RelativeVariable">变量名</param>
/// <param name="DataType">数据类型</param>
public record TableItemActionIOAssignment(string displayName, string RelativeVariable, VariableDataType DataType);
