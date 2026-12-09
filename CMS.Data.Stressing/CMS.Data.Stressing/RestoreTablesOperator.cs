using System.Collections.Generic;

namespace CMS.Data.Stressing;

public class RestoreTablesOperator : IRestoreResult
{
	public string Database { get; set; }

	public Dictionary<string, int> TableDataCount { get; set; } = new Dictionary<string, int>();

	public List<string> TableNames { get; set; } = new List<string>();

	public List<string> FailTableNames { get; set; } = new List<string>();

	public int TotalOperatorCount => TableNames?.Count ?? 0;

	public int FailOperatorCount => FailTableNames?.Count ?? 0;

	public virtual string OperatorName => "Restore tables";
}
