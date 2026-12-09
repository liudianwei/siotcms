using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class MultipleQueryRequest : WhereRequest
{
	public List<MultipleQueryField>? FieldList { get; set; }

	public List<MultipleQueryFieldRelaction>? FieldRelaction { get; set; }

	public List<MulipleQueryLimit>? Limits { get; set; }

	public int? Limit { get; set; }

	public int? SubLimit { get; set; } = 100;

	public DateTime? HistoryStartTime { get; set; }

	public DateTime? HistoryEndTime { get; set; }

	public List<SelectRequest>? Selects { get; set; }

	public HashSet<string>? FuncStrings { get; } = new HashSet<string>();

	public string ReplaceName(string id)
	{
		foreach (MultipleQueryField field in FieldList)
		{
			if (field.Id == id)
			{
				return field.Name;
			}
		}
		foreach (MultipleQueryFieldRelaction item in FieldRelaction)
		{
			if (item.Sub.Id == id)
			{
				return item.Sub.Name;
			}
			if (item.Main.Id == id)
			{
				return item.Main.Name;
			}
		}
		return id;
	}

	public void Fill(bool isHistory)
	{
		if (FieldList != null)
		{
			foreach (MultipleQueryField field in FieldList)
			{
				if (field.DataSet != null && !string.IsNullOrEmpty(field.DataSet.SpecialId))
				{
					if (field.DataSet.SpecialId == "history")
					{
						field.DataSet.Id = "history";
					}
					else if (field.DataSet.SpecialId == "realtime")
					{
						field.DataSet.Id = "realtime";
					}
				}
			}
			IEnumerable<IGrouping<string, MultipleQueryField>> enumerable = from x in FieldList
				group x by x.DataSet.Id;
			if (Selects == null)
			{
				Selects = new List<SelectRequest>();
			}
			foreach (IGrouping<string, MultipleQueryField> item3 in enumerable)
			{
				Selects.Add(new SelectRequest
				{
					Fields = item3.Select((MultipleQueryField x) => (!((x.Id == "记录时间") & isHistory)) ? x.Id : "ts").ToList(),
					DataSetId = item3.Key
				});
			}
		}
		if (FieldRelaction != null)
		{
			foreach (MultipleQueryFieldRelaction item in FieldRelaction)
			{
				if (isHistory)
				{
					if (item.Main?.Id == "记录时间")
					{
						item.Main.Id = "ts";
					}
					if (item.Sub?.Id == "记录时间")
					{
						item.Sub.Id = "ts";
					}
				}
				SelectRequest selectRequest = Selects.FirstOrDefault((SelectRequest x) => x.DataSetId == item.Sub.DataSet.Id);
				if (selectRequest != null)
				{
					if (selectRequest.ForeignKeys == null)
					{
						selectRequest.ForeignKeys = new List<ForeginKeyRequest>();
					}
					selectRequest.ForeignKeys.Add(new ForeginKeyRequest
					{
						SourceDataSetId = item.Main.DataSet.Id,
						DestinationField = item.Sub.Id,
						SourceField = item.Main.Id,
						DestinationFieldFunc = item.Sub.Formula?.Replace("[", string.Empty).Replace("]", string.Empty),
						SourceFieldFunc = item.Main.Formula?.Replace("[", string.Empty).Replace("]", string.Empty)
					});
					if (!selectRequest.Fields.Contains(item.Sub.Name) && !string.IsNullOrWhiteSpace(item.Sub.Id))
					{
						selectRequest.Fields.Add(item.Sub.Id);
					}
				}
				SelectRequest selectRequest2 = Selects.FirstOrDefault((SelectRequest x) => x.DataSetId == item.Main.DataSet.Id);
				if (selectRequest2 != null && !selectRequest2.Fields.Contains(item.Main.Name) && !string.IsNullOrWhiteSpace(item.Main.Id))
				{
					selectRequest2.Fields.Add(item.Main.Id);
				}
			}
		}
		if (Limits != null)
		{
			foreach (MulipleQueryLimit item2 in Limits)
			{
				SelectRequest selectRequest3 = Selects.FirstOrDefault((SelectRequest x) => x.DataSetId == item2.DataSetId);
				if (selectRequest3 != null)
				{
					selectRequest3.Limit = item2.Limit;
				}
			}
		}
		foreach (SelectRequest select in Selects)
		{
			select.Fields = (from x in @select.Fields.Distinct()
				where !string.IsNullOrWhiteSpace(x)
				select x).ToList();
		}
	}

	public void Prepare()
	{
		FieldRelaction.RemoveAll((MultipleQueryFieldRelaction x) => string.IsNullOrEmpty(x.Main.DataSet.Id) || string.IsNullOrEmpty(x.Sub.DataSet.Id));
		int num = 0;
		List<SelectRequest> removes = Selects.Where((SelectRequest x) => x.ForeignKeys == null || x.ForeignKeys.Count == 0).Skip(1).ToList();
		Selects.RemoveAll((SelectRequest x) => removes.Contains(x));
		foreach (string item in (from x in Selects.Where((SelectRequest x) => x.ForeignKeys != null).SelectMany((SelectRequest x) => x.ForeignKeys)
			select x.SourceDataSetId).Distinct().ToList())
		{
			if (!Selects.Any((SelectRequest x) => x.DataSetId == item))
			{
				Selects.Add(new SelectRequest
				{
					DataSetId = item,
					Fields = new List<string>(0)
				});
			}
		}
		IEnumerable<string> second = Selects.Where((SelectRequest x) => x.ForeignKeys != null).SelectMany((SelectRequest x) => x.ForeignKeys.Select((ForeginKeyRequest y) => y.SourceField));
		SelectRequest selectRequest = Selects.Where((SelectRequest x) => x.ForeignKeys == null).First();
		selectRequest.Fields = selectRequest.Fields.Concat(second).Distinct().ToList();
		foreach (SelectRequest select in Selects)
		{
			if (select.ForeignKeys == null)
			{
				continue;
			}
			IEnumerable<string> second2 = from x in @select.ForeignKeys
				select x.DestinationField into x
				where !string.IsNullOrWhiteSpace(x)
				select x;
			foreach (ForeginKeyRequest foreignKey in select.ForeignKeys)
			{
				if (!string.IsNullOrEmpty(foreignKey.SourceFieldFunc))
				{
					FuncStrings.Add(foreignKey.SourceFieldFunc);
				}
				if (!string.IsNullOrEmpty(foreignKey.DestinationFieldFunc))
				{
					FuncStrings.Add(foreignKey.DestinationFieldFunc);
				}
			}
			select.Fields = (from x in @select.Fields.Concat(second2)
				where !string.IsNullOrWhiteSpace(x)
				select x).Distinct().ToList();
		}
		foreach (SelectRequest item2 in Selects)
		{
			item2.Alias = "D" + num;
			item2.AliasFields = (from x in item2.Fields
				where !string.IsNullOrWhiteSpace(x)
				select item2.Alias + "_" + x).ToList();
			num++;
			if (item2.ForeignKeys == null)
			{
				continue;
			}
			foreach (ForeginKeyRequest foreignKey2 in item2.ForeignKeys)
			{
				foreignKey2.SourceAlias = "F" + num;
				num++;
				foreignKey2.DestAlias = "F" + num;
				num++;
			}
		}
		foreach (SelectRequest select2 in Selects)
		{
			select2.Fields = select2.Fields.Where((string x) => !string.IsNullOrWhiteSpace(x)).ToList();
		}
	}
}
