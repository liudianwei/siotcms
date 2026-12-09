using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Ao.Lang;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace CMS.DataPersistence.Export.NPOI;

public class CMSTableMergeOptions
{
	public string Id { get; set; }

	public string FieldName { get; set; }

	public string Alias { get; set; }

	public string Label { get; set; }

	public int Width { get; set; }

	public CMSTableAlign Align { get; set; }

	public int? Mode { get; set; }

	public string NameActual
	{
		get
		{
			if (string.IsNullOrEmpty(Alias))
			{
				return FieldName;
			}
			return Alias;
		}
	}

	public List<CMSTableMergeOptions> Children { get; } = new List<CMSTableMergeOptions>();

	public string LabelActual(ILanguageRoot languageRoot)
	{
		string text = Label;
		if (Mode.HasValue && Mode != -1)
		{
			text += "(";
			switch (Mode.Value)
			{
			case 0:
				text += languageRoot["Data:Summary", Array.Empty<object>()];
				break;
			case 1:
				text += languageRoot["Data:Averge", Array.Empty<object>()];
				break;
			case 2:
				text += languageRoot["Data:MinValue", Array.Empty<object>()];
				break;
			case 3:
				text += languageRoot["Data:MaxValue", Array.Empty<object>()];
				break;
			case 4:
				text += languageRoot["Data:Count", Array.Empty<object>()];
				break;
			case 5:
				text += languageRoot["Data:DistinctCount", Array.Empty<object>()];
				break;
			case 6:
				text += languageRoot["Data:FirstValue", Array.Empty<object>()];
				break;
			case 7:
				text += languageRoot["Data:LastValue", Array.Empty<object>()];
				break;
			}
			text += ")";
		}
		return text;
	}

	public int GetDepth()
	{
		int depth = 0;
		CalcDepth(ref depth);
		return depth;
	}

	private void CalcDepth(ref int depth)
	{
		depth++;
		int num = depth;
		foreach (CMSTableMergeOptions child in Children)
		{
			int depth2 = num;
			child.CalcDepth(ref depth2);
			depth = Math.Max(depth2, depth);
		}
	}

	public int GetColumnSpan()
	{
		if (Children.Count == 0)
		{
			return 1;
		}
		int num = 0;
		foreach (CMSTableMergeOptions child in Children)
		{
			num += child.GetColumnSpan();
		}
		return num;
	}

	public void SetRegion(ISheet sheet, int visitRow, int visitCol, int totalDeep, int currentDeep, ILanguageRoot languageRoot)
	{
		int columnSpan = GetColumnSpan();
		if (Children.Count == 0)
		{
			int num = totalDeep - currentDeep;
			if (num > 0)
			{
				for (int i = visitRow; i <= visitRow + num; i++)
				{
					sheet.GetRow(i).GetCell(visitCol).SetCellValue(NameActual);
				}
				sheet.AddMergedRegion(new CellRangeAddress(visitRow, visitRow + num, visitCol, visitCol));
			}
			else
			{
				sheet.GetRow(visitRow).GetCell(visitCol).SetCellValue(NameActual);
			}
			return;
		}
		for (int j = visitCol; j < visitCol + columnSpan; j++)
		{
			sheet.GetRow(visitRow).GetCell(j).SetCellValue(LabelActual(languageRoot));
		}
		sheet.AddMergedRegion(new CellRangeAddress(visitRow, visitRow, visitCol, visitCol + columnSpan - 1));
		int num2 = 0;
		foreach (CMSTableMergeOptions child in Children)
		{
			int columnSpan2 = child.GetColumnSpan();
			child.SetRegion(sheet, visitRow + 1, visitCol + num2, totalDeep, currentDeep + 1, languageRoot);
			num2 += columnSpan2;
		}
	}

	internal static List<List<string>> GetSheetData(ISheet sheet)
	{
		List<List<string>> list = new List<List<string>>();
		for (int i = sheet.FirstRowNum; i < sheet.LastRowNum + 1; i++)
		{
			IRow row = sheet.GetRow(i);
			List<string> list2 = new List<string>();
			for (int j = row.FirstCellNum; j < row.LastCellNum; j++)
			{
				ICell cell = row.GetCell(j);
				list2.Add(cell.ToString());
			}
			list.Add(list2);
		}
		return list;
	}

	public static List<CMSTableMergeOptions> FromWebJson(JsonArray array)
	{
		List<CMSTableMergeOptions> list = new List<CMSTableMergeOptions>();
		foreach (JsonNode item in array)
		{
			list.Add(FromWebJson(item.AsObject()));
		}
		return list;
	}

	public static string GetId(string id)
	{
		int num = id.LastIndexOf('-');
		if (num == -1)
		{
			return id;
		}
		return id.Substring(0, num);
	}

	public static CMSTableMergeOptions FromWebJson(JsonObject json)
	{
		CMSTableMergeOptions cMSTableMergeOptions = new CMSTableMergeOptions();
		cMSTableMergeOptions.Id = GetId(json["id"]?.GetValue<string>());
		cMSTableMergeOptions.FieldName = json["fieldName"]?.GetValue<string>();
		cMSTableMergeOptions.Alias = json["alias"]?.GetValue<string>();
		cMSTableMergeOptions.Label = json["label"]?.GetValue<string>();
		if (double.TryParse(json["width"]?.ToString() ?? "12", out var result))
		{
			cMSTableMergeOptions.Width = (int)result;
		}
		if (int.TryParse(json["mode"]?.ToString(), out var result2))
		{
			cMSTableMergeOptions.Mode = result2;
		}
		cMSTableMergeOptions.Align = (CMSTableAlign)(json["align"]?.GetValue<int>() ?? 0);
		JsonArray jsonArray = json["children"]?.AsArray();
		if (jsonArray != null && jsonArray.Count != 0)
		{
			foreach (JsonNode item2 in jsonArray)
			{
				CMSTableMergeOptions item = FromWebJson(item2.AsObject());
				cMSTableMergeOptions.Children.Add(item);
			}
		}
		return cMSTableMergeOptions;
	}
}
