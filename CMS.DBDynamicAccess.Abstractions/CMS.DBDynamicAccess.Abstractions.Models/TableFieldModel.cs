using System;

namespace CMS.DBDynamicAccess.Abstractions.Models;

public class TableFieldModel
{
	public string ColumnName { get; set; } = string.Empty;

	public string DataType { get; set; } = string.Empty;

	public string ColumnKey { get; set; } = string.Empty;

	public bool IsPrimaryKey { get; set; }

	public string? IsNullable { get; set; }

	public Type? ClrType { get; set; }

	public string TableName { get; set; } = string.Empty;
}
