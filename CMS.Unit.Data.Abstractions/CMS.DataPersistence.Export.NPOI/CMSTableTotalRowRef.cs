using System.Text.Json.Nodes;

namespace CMS.DataPersistence.Export.NPOI;

public class CMSTableTotalRowRef
{
	public string Id { get; set; }

	public string FieldName { get; set; }

	public string AliasName { get; set; }

	public CMSTableTotalRowMode? Calculation { get; set; }

	public static CMSTableTotalRowRef FromWebJson(JsonObject json)
	{
		string text = json["calculation"]?.ToString();
		return new CMSTableTotalRowRef
		{
			Id = json["id"]?.ToString(),
			FieldName = json["fieldName"]?.ToString(),
			AliasName = json["aliasName"]?.ToString(),
			Calculation = (string.IsNullOrEmpty(text) ? ((CMSTableTotalRowMode?)null) : new CMSTableTotalRowMode?(CMSTableTotalRow.ParseMode(text)))
		};
	}
}
