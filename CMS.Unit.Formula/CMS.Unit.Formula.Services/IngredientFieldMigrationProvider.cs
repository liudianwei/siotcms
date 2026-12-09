using CMS.Unit.DataConfig.Abstractions;
using FastBIRe;

namespace CMS.Unit.Formula.Services;

public class IngredientFieldMigrationProvider : IDataMigrationProvider
{
	public const string Separator = "_";

	public const string FieldIdPrefix = "IGDF_";

	public void Modify(string tableName, TableColumnDefine define)
	{
		string id = define.Id;
		if (string.IsNullOrWhiteSpace(id) || !id.StartsWith("IGDF_") || id.Split("_").Length != 3)
		{
			return;
		}
		string type = define.Type;
		int num = type.LastIndexOf("(");
		if (num > 0)
		{
			int num2 = type.LastIndexOf(")");
			if (num2 >= num)
			{
				define.Length = 50;
				define.Type = type.Substring(0, num + 1) + 50 + type.Substring(num2);
			}
		}
	}
}
