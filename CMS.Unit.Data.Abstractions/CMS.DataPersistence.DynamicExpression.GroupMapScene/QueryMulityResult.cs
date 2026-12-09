using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Ao.Stock.Mirror;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class QueryMulityResult
{
	public QueryMulityResultTypes Type { get; set; }

	public string NoDataSetId { get; set; }

	public List<double> QCs { get; set; }

	public List<IQueryTranslateResult> TranslateResults { get; set; }

	public Dictionary<string, QueryMulityResultItem> Items { get; } = new Dictionary<string, QueryMulityResultItem>();

	public WebQueryMulityResult AsWeb(MultipleQueryRequest request)
	{
		string dataSetId = request.Selects.First((SelectRequest x) => x.ForeignKeys == null || x.ForeignKeys.Count == 0).DataSetId;
		QueryMulityResultItem queryMulityResultItem = Items[dataSetId];
		Items.Remove(dataSetId);
		List<WebQueryMulityResultItem> list = new List<WebQueryMulityResultItem>();
		foreach (Dictionary<string, object> item2 in queryMulityResultItem)
		{
			list.Add(new WebQueryMulityResultItem(item2)
			{
				Subs = new Dictionary<string, QueryMulityResultItem>()
			});
		}
		foreach (KeyValuePair<string, QueryMulityResultItem> item in Items)
		{
			foreach (ForeginKeyRequest fk in request.Selects.First((SelectRequest x) => x.DataSetId == item.Key).ForeignKeys)
			{
				list.FirstOrDefault((WebQueryMulityResultItem x) => item.Value.Count != 0 && x[fk.SourceField] == item.Value[0][fk.DestinationField])?.Subs.Add(item.Key, item.Value);
			}
		}
		return new WebQueryMulityResult
		{
			Type = Type,
			NoDataSetId = NoDataSetId,
			QCs = QCs,
			TranslateResults = TranslateResults,
			Data = list
		};
	}

	public static void WriteJson(Utf8JsonWriter writer, QueryMulityResult result)
	{
		writer.WriteNumber("type", (int)result.Type);
		if (result.NoDataSetId != null)
		{
			writer.WriteString("noDataSetId", result.NoDataSetId);
		}
		writer.WriteStartArray("qcs");
		for (int i = 0; i < result.QCs.Count; i++)
		{
			writer.WriteNumberValue(result.QCs[i]);
		}
		writer.WriteEndArray();
		if (result.TranslateResults == null)
		{
			return;
		}
		writer.WriteStartArray("translateResults");
		for (int j = 0; j < result.TranslateResults.Count; j++)
		{
			IQueryTranslateResult queryTranslateResult = result.TranslateResults[j];
			writer.WriteStartObject();
			writer.WriteString("queryString", Encoding.UTF8.GetBytes(queryTranslateResult.QueryString));
			if (queryTranslateResult.Args != null && queryTranslateResult.Args.Count != 0)
			{
				writer.WriteStartObject();
				foreach (KeyValuePair<string, object> arg in queryTranslateResult.Args)
				{
					writer.WriteString(arg.Key, arg.Value?.ToString());
				}
				writer.WriteEndObject();
			}
			writer.WriteEndObject();
		}
		writer.WriteEndArray();
	}
}
