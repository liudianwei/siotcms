using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using Ao.Stock.Mirror;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.MultipleLanguage.Models;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace CMS.DataPersistence.Export.NPOI;

public class NPOIDataTranslationConverter : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	private readonly List<ViewText> _multipleLanguages;

	private readonly ILanguageRoot _languageRoot;

	private static readonly char[] excelColumnAccept = (from x in Enumerable.Range(0, 26)
		select (char)(65 + x)).ToArray();

	public ISheet Sheet { get; }

	public IWorkbook WorkBook { get; }

	public int StartRow { get; set; }

	public List<FieldSettings> Fields { get; }

	public bool UseReplaceName { get; set; }

	public bool HasHead { get; set; }

	public CMSTableOptions Options { get; set; }

	public GetDataRequest Request { get; set; }

	public Dictionary<string, Dictionary<string, object>> MergeResults { get; set; }

	public NPOIDataTranslationConverter(IWorkbook workBook, ISheet sheet, int startRow, List<FieldSettings> fieldSettings, List<ViewText> multipleLanguages, ILanguageRoot languageRoot)
	{
		Sheet = sheet;
		StartRow = startRow;
		WorkBook = workBook;
		Fields = fieldSettings;
		_multipleLanguages = multipleLanguages;
		_languageRoot = languageRoot;
	}

	public Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		int num = 0;
		HashSet<string> hashSet = new HashSet<string>();
		bool flag = Options != null && Options.ShowSerialNumber;
		int num2 = 1;
		string[] array = null;
		int[] array2 = null;
		if (Options != null && Options.MergeSimilarCell)
		{
			array = new string[Fields.Count];
			array2 = new int[Fields.Count];
		}
		bool flag2 = Options == null || Options.ShowTableHeader;
		int num3 = -1;
		int dataRowStartIndex = -1;
		XSSFCellStyle xSSFCellStyle = Options?.CellSetting.GetXSSFCellStyle((XSSFWorkbook)Sheet.Workbook, Options.WrapText, Options.GlobalFontSize, Options.GlobalFontColor);
		Dictionary<string, DataFormats> dictionary = new Dictionary<string, DataFormats>();
		if (Request != null)
		{
			foreach (SaveDataConfigMeasure measure in Request.Measures)
			{
				string text = measure.Id;
				if (text == null && measure.FieldName == "记录时间")
				{
					text = measure.FieldName;
				}
				if (text != null)
				{
					dictionary[text] = measure.DataFormat;
				}
			}
		}
		IDataFormat dataFormat = WorkBook.CreateDataFormat();
		short format = dataFormat.GetFormat("0");
		short format2 = dataFormat.GetFormat("0.0");
		short format3 = dataFormat.GetFormat("0.00");
		short format4 = dataFormat.GetFormat("0.0%");
		short format5 = dataFormat.GetFormat("0.00%");
		Dictionary<DataFormats, XSSFCellStyle> styles = new Dictionary<DataFormats, XSSFCellStyle>();
		while (input.DataReader.Read())
		{
			if (!HasHead & flag2)
			{
				IRow row = Sheet.CreateRow(StartRow++);
				ICellStyle cellStyle = Options?.MakeHeaderStyle((XSSFWorkbook)Sheet.Workbook);
				int num4 = 0;
				if (flag)
				{
					ICell cell = row.CreateCell(num4++);
					cell.CellStyle = cellStyle;
					cell.SetCellValue(_languageRoot["Data:Sequence", Array.Empty<object>()]);
				}
				for (int i = 0; i < Fields.Count; i++)
				{
					FieldSettings fieldSettings = Fields[i];
					if (!fieldSettings.IgnoreReturn)
					{
						ICell cell2 = row.CreateCell(num4++);
						cell2.CellStyle = cellStyle;
						string text2 = fieldSettings.Name;
						if (!string.IsNullOrEmpty(fieldSettings.AliasName))
						{
							text2 = fieldSettings.AliasName;
						}
						if (!fieldSettings.IsGrouping)
						{
							text2 = text2 + "(" + fieldSettings.RawModeString + ")";
						}
						while (!hashSet.Add(text2))
						{
							text2 += "_";
						}
						cell2.SetCellValue(GetMultiLanguageText(text2, _multipleLanguages));
					}
				}
				if (Options?.MergeOptions != null && Options.MergeOptions.Count != 0)
				{
					int num5 = Options.MergeOptions.Max((CMSTableMergeOptions x) => x.GetDepth()) - 1;
					if (num5 != 0)
					{
						for (int num6 = 0; num6 < num5; num6++)
						{
							IRow row2 = Sheet.CreateRow(StartRow++);
							for (int num7 = 0; num7 < row.Cells.Count; num7++)
							{
								ICell cell3 = row.Cells[num7];
								ICell cell4 = row2.CreateCell(num7);
								cell4.CellStyle = cell3.CellStyle;
								cell4.SetCellValue(cell3.StringCellValue);
							}
						}
						if (flag)
						{
							Sheet.AddMergedRegion(new CellRangeAddress(row.RowNum, row.RowNum + num5, 0, 0));
						}
						new List<MergeRegion>();
						int num8 = (flag ? 1 : 0);
						for (int num9 = 0; num9 < Options.MergeOptions.Count; num9++)
						{
							CMSTableMergeOptions cMSTableMergeOptions = Options.MergeOptions[num9];
							cMSTableMergeOptions.SetRegion(Sheet, row.RowNum, num8, num5, 0, _languageRoot);
							int columnSpan = cMSTableMergeOptions.GetColumnSpan();
							num8 += columnSpan;
						}
					}
				}
				HasHead = true;
			}
			if (num3 == -1 && Options != null && Options.TotalRow.Show && Options.TotalRow.Location == CMSTableTotalRowLocation.Top && Options.TotalRow.Rows.Count != 0)
			{
				num3 = StartRow++;
				StartRow += Options.TotalRow.Rows.Count - 1;
			}
			if (dataRowStartIndex == -1)
			{
				dataRowStartIndex = StartRow + 1;
			}
			int num10 = 0;
			IRow row3 = Sheet.CreateRow(StartRow++);
			if (flag)
			{
				ICell cell5 = row3.CreateCell(num10++);
				cell5.CellStyle = xSSFCellStyle;
				cell5.SetCellValue(num2++);
			}
			for (int num11 = 0; num11 < Fields.Count; num11++)
			{
				FieldSettings fieldSettings2 = Fields[num11];
				if (fieldSettings2.IgnoreReturn)
				{
					continue;
				}
				object obj = ((!UseReplaceName) ? input.DataReader[num11] : input.DataReader[fieldSettings2.ReplaceName]);
				if (obj != null)
				{
					if (obj is DateTime dateTime)
					{
						obj = dateTime.ToString(fieldSettings2.TimeFormat);
					}
					else if (obj is string s && fieldSettings2.IsDateTime)
					{
						obj = DateTime.Parse(s).ToString(fieldSettings2.TimeFormat);
					}
				}
				string text3 = null;
				if (obj is decimal d)
				{
					text3 = Cut(d);
				}
				else
				{
					text3 = obj?.ToString();
					if (fieldSettings2.IsMultipleLanguage)
					{
						text3 = GetMultiLanguageText(text3, _multipleLanguages);
					}
				}
				if (array != null)
				{
					if (num != 0)
					{
						if (array[num11] != text3 && Fields[num11].IsGrouping)
						{
							int num12 = (flag ? 1 : 0);
							if (array2[num11] != row3.RowNum - 1)
							{
								Sheet.AddMergedRegion(new CellRangeAddress(array2[num11], row3.RowNum - 1, num11 + num12, num11 + num12));
							}
							array[num11] = text3;
							array2[num11] = row3.RowNum;
						}
					}
					else
					{
						array[num11] = text3;
						array2[num11] = row3.RowNum;
					}
				}
				ICell cell6 = row3.CreateCell(num10++);
				DataFormats? dataFormats = null;
				if (dictionary.TryGetValue(fieldSettings2.Id ?? fieldSettings2.Name, out var value))
				{
					dataFormats = value;
				}
				if (dataFormats.HasValue && dataFormats != DataFormats.Auto && Options != null)
				{
					XSSFCellStyle xSSFCellStyle2 = Options?.CellSetting.GetXSSFCellStyle((XSSFWorkbook)Sheet.Workbook, Options.WrapText, Options.GlobalFontSize, Options.GlobalFontColor);
					switch (dataFormats.Value)
					{
					case DataFormats.Integer:
						xSSFCellStyle2.SetDataFormat(format);
						break;
					case DataFormats.Retain1:
						xSSFCellStyle2.SetDataFormat(format2);
						break;
					case DataFormats.Retain2:
						xSSFCellStyle2.SetDataFormat(format3);
						break;
					case DataFormats.Percentage1:
						xSSFCellStyle2.SetDataFormat(format4);
						break;
					case DataFormats.Percentage2:
						xSSFCellStyle2.SetDataFormat(format5);
						break;
					}
					cell6.CellStyle = xSSFCellStyle2;
				}
				else
				{
					XSSFCellStyle xSSFCellStyle3 = null;
					xSSFCellStyle3 = ((!dataFormats.HasValue) ? xSSFCellStyle : GetOrCreateCellStyle(dataFormats.Value, styles, format, format2, format3, format4, format5));
					if (xSSFCellStyle3 != null)
					{
						cell6.CellStyle = xSSFCellStyle3;
					}
				}
				if (double.TryParse(text3, out var result))
				{
					cell6.SetCellValue(result);
				}
				else
				{
					cell6.SetCellValue(text3);
				}
			}
			num++;
		}
		if (array != null)
		{
			for (int num13 = 0; num13 < array.Length; num13++)
			{
				if (array2[num13] != Sheet.LastRowNum && Fields[num13].IsGrouping)
				{
					int num14 = (flag ? 1 : 0);
					if (array2[num13] < Sheet.LastRowNum)
					{
						Sheet.AddMergedRegion(new CellRangeAddress(array2[num13], Sheet.LastRowNum, num13 + num14, num13 + num14));
					}
				}
			}
		}
		int endDataRow = StartRow;
		if (Options != null && Options.TotalRow.Show && Options.TotalRow.Location == CMSTableTotalRowLocation.Bottom)
		{
			num3 = StartRow++;
			StartRow += Options.TotalRow.Rows.Count;
		}
		if (num3 != -1)
		{
			XSSFCellStyle xSSFCellStyle4 = (XSSFCellStyle)Options.TotalRow.CreateStyle(WorkBook);
			foreach (CMSTableTotalRowItem row5 in Options.TotalRow.Rows)
			{
				IRow row4 = Sheet.CreateRow(num3);
				ICell cell7 = row4.CreateCell(0);
				cell7.CellStyle = xSSFCellStyle4;
				cell7.SetCellValue(row5.Name);
				if (dataRowStartIndex != -1)
				{
					int num15 = 1;
					int num16 = ((!flag) ? 1 : 0);
					foreach (FieldSettings field in Fields.Skip(num16))
					{
						cell7 = row4.CreateCell(num15);
						cell7.CellStyle = xSSFCellStyle4;
						string range = CreateDataRange(num15);
						CMSTableTotalRowRef refField = row5.Refs.FirstOrDefault((CMSTableTotalRowRef x) => x.Id.StartsWith(field.Id ?? "记录时间"));
						if (refField != null)
						{
							KeyValuePair<string, DataFormats> keyValuePair = dictionary.FirstOrDefault((KeyValuePair<string, DataFormats> x) => refField.Id.StartsWith(x.Key));
							DataFormats? dataFormats2 = ((keyValuePair.Key != null) ? new DataFormats?(keyValuePair.Value) : ((DataFormats?)null));
							if (dataFormats2.HasValue && dataFormats2 != DataFormats.Auto)
							{
								XSSFCellStyle xSSFCellStyle5 = (XSSFCellStyle)xSSFCellStyle4.Clone();
								switch (dataFormats2.Value)
								{
								case DataFormats.Integer:
									xSSFCellStyle5.SetDataFormat(format);
									break;
								case DataFormats.Retain1:
									xSSFCellStyle5.SetDataFormat(format2);
									break;
								case DataFormats.Retain2:
									xSSFCellStyle5.SetDataFormat(format3);
									break;
								case DataFormats.Percentage1:
									xSSFCellStyle5.SetDataFormat(format4);
									break;
								case DataFormats.Percentage2:
									xSSFCellStyle5.SetDataFormat(format5);
									cell7.CellStyle = xSSFCellStyle5;
									break;
								}
								cell7.CellStyle = xSSFCellStyle5;
							}
							CMSTableTotalRowMode mode = refField.Calculation ?? row5.Calculation;
							string excelFormula = Options.TotalRow.GetExcelFormula(mode, range);
							if (!string.IsNullOrEmpty(excelFormula))
							{
								cell7.SetCellFormula("ROUND(" + excelFormula + ",3)");
							}
						}
						num15++;
						num16++;
					}
				}
				num3++;
			}
		}
		if (num != 0 && Options != null)
		{
			if (flag)
			{
				Sheet.SetColumnWidth(0, (int)CMSTableCellSetting.PxToTh(70));
			}
			int num17 = (flag ? 1 : 0);
			for (int num18 = 0; num18 < Fields.Count; num18++)
			{
				int? num19 = Options.ColumnWidth[num18];
				if (num19.HasValue)
				{
					Sheet.SetColumnWidth(num18 + num17, (int)CMSTableCellSetting.PxToTh(num19.Value));
				}
				else
				{
					Sheet.AutoSizeColumn(num18 + num17);
				}
			}
		}
		return Task.FromResult((IQueryResult)new EmptyQueryResult(input.TranslateResult)
		{
			Count = num,
			SupportCount = true
		});
		string CreateDataRange(int column)
		{
			string excelColumnName = GetExcelColumnName(column);
			return $"{excelColumnName}{dataRowStartIndex}:{excelColumnName}{endDataRow}";
		}
	}

	private XSSFCellStyle GetOrCreateCellStyle(DataFormats format, Dictionary<DataFormats, XSSFCellStyle> styles, short @int, short dec1, short dec2, short pre1, short pre2)
	{
		if (styles.TryGetValue(format, out XSSFCellStyle value))
		{
			return value;
		}
		XSSFCellStyle xSSFCellStyle = Options?.CellSetting.GetXSSFCellStyle((XSSFWorkbook)Sheet.Workbook, Options.WrapText, Options.GlobalFontSize, Options.GlobalFontColor);
		if (xSSFCellStyle == null)
		{
			xSSFCellStyle = (XSSFCellStyle)Sheet.Workbook.CreateCellStyle();
		}
		switch (format)
		{
		case DataFormats.Integer:
			xSSFCellStyle.SetDataFormat(@int);
			break;
		case DataFormats.Retain1:
			xSSFCellStyle.SetDataFormat(dec1);
			break;
		case DataFormats.Retain2:
			xSSFCellStyle.SetDataFormat(dec2);
			break;
		case DataFormats.Percentage1:
			xSSFCellStyle.SetDataFormat(pre1);
			break;
		case DataFormats.Percentage2:
			xSSFCellStyle.SetDataFormat(pre2);
			break;
		}
		styles[format] = xSSFCellStyle;
		return xSSFCellStyle;
	}

	private static string GetExcelColumnName(int index)
	{
		if (index < excelColumnAccept.Length)
		{
			return excelColumnAccept[index].ToString();
		}
		return GetExcelColumnName(index / excelColumnAccept.Length) + GetExcelColumnName(index % excelColumnAccept.Length);
	}

	private string Cut(decimal d)
	{
		string text = d.ToString();
		if (text.IndexOf('.') == -1)
		{
			return text;
		}
		text = text.TrimEnd('0');
		if (text.Last() == '.')
		{
			return text.TrimEnd('.');
		}
		return text;
	}

	private static string GetMultiLanguageText(string str, List<ViewText> multipleLanguages)
	{
		string result = str;
		ViewText viewText = multipleLanguages?.FirstOrDefault((ViewText x) => x.OriginalText == str);
		if (viewText != null)
		{
			result = ((!string.IsNullOrEmpty(viewText.TranslationText)) ? viewText.TranslationText : viewText.OriginalText);
		}
		return result;
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
	}
}
