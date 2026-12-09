using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace CMS.DataPersistence.Export.NPOI;

public class CMSTableOptions
{
	public bool ShowTableHeader { get; set; }

	public bool ShowColumnWidthAdjustList { get; set; }

	public bool ShowSerialNumber { get; set; }

	public bool WrapText { get; set; }

	public bool MergeSimilarCell { get; set; }

	public int? HeaderFontSize { get; set; }

	public string HeaderFontFamily { get; set; }

	public Rgba? HeaderFontColor { get; set; }

	public Rgba? HeaderBackgroundColor { get; set; }

	public CMSTableAlign HeaderAlign { get; set; }

	public CMSTableCellSetting CellSetting { get; set; }

	public CMSTableTotalRow TotalRow { get; set; }

	public int?[] ColumnWidth { get; set; }

	public int? GlobalFontSize { get; set; }

	public Rgba? GlobalFontColor { get; set; }

	public List<CMSTableMergeOptions> MergeOptions { get; set; }

	public static int? ParseFontSize(string fontSize)
	{
		if (fontSize == null)
		{
			return null;
		}
		if (int.TryParse(fontSize.TrimEnd('p', 'x'), out var result))
		{
			return result;
		}
		return null;
	}

	public static CMSTableBoderStyle ParserBoderStyle(string input)
	{
		return CMSTableBoderStyle.Solid;
	}

	public static CMSTableAlign ParseAlign(string input)
	{
		if ("left".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableAlign.Left;
		}
		if ("right".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableAlign.Right;
		}
		return CMSTableAlign.Center;
	}

	public ICellStyle MakeHeaderStyle(XSSFWorkbook book)
	{
		XSSFCellStyle xSSFCellStyle = (XSSFCellStyle)book.CreateCellStyle();
		BorderStyle borderStyle = (xSSFCellStyle.BorderTop = BorderStyle.Thin);
		BorderStyle borderStyle3 = (xSSFCellStyle.BorderRight = borderStyle);
		BorderStyle borderBottom = (xSSFCellStyle.BorderLeft = borderStyle3);
		xSSFCellStyle.BorderBottom = borderBottom;
		if (CellSetting.BorderColor.HasValue)
		{
			XSSFColor color = new XSSFColor(CellSetting.BorderColor.Value.RGBArray);
			xSSFCellStyle.SetBorderColor(BorderSide.TOP, color);
			xSSFCellStyle.SetBorderColor(BorderSide.BOTTOM, color);
			xSSFCellStyle.SetBorderColor(BorderSide.LEFT, color);
			xSSFCellStyle.SetBorderColor(BorderSide.RIGHT, color);
		}
		xSSFCellStyle.Alignment = HorizontalAlignment.Center;
		xSSFCellStyle.VerticalAlignment = VerticalAlignment.Center;
		XSSFFont xSSFFont = (XSSFFont)book.CreateFont();
		if (HeaderFontSize.HasValue)
		{
			xSSFFont.FontHeightInPoints = HeaderFontSize.Value;
		}
		if (HeaderBackgroundColor.HasValue)
		{
			XSSFColor fillForegroundColor = new XSSFColor(HeaderBackgroundColor.Value.RGBArray);
			xSSFCellStyle.FillPattern = FillPattern.SolidForeground;
			xSSFCellStyle.SetFillForegroundColor(fillForegroundColor);
		}
		if (HeaderFontColor.HasValue)
		{
			xSSFFont.SetColor(new XSSFColor(HeaderFontColor.Value.RGBArray));
		}
		xSSFCellStyle.SetFont(xSSFFont);
		xSSFCellStyle.WrapText = WrapText;
		switch (HeaderAlign)
		{
		case CMSTableAlign.Left:
			xSSFCellStyle.Alignment = HorizontalAlignment.Left;
			break;
		case CMSTableAlign.Center:
			xSSFCellStyle.Alignment = HorizontalAlignment.Center;
			break;
		case CMSTableAlign.Right:
			xSSFCellStyle.Alignment = HorizontalAlignment.Right;
			break;
		}
		return xSSFCellStyle;
	}

	public static CMSTableOptions FromWebJson(JsonObject json)
	{
		CMSTableOptions cMSTableOptions = new CMSTableOptions();
		cMSTableOptions.ShowSerialNumber = json["tableBodyOption"]["showSerialNumber"].GetValue<bool>();
		cMSTableOptions.MergeSimilarCell = json["tableBodyOption"]["mergeSimilarCell"].GetValue<bool>();
		cMSTableOptions.ShowTableHeader = json["tableHeaderOption"]["showTableHeader"].GetValue<bool>();
		cMSTableOptions.WrapText = json["tableBodyOption"]["wrap"].GetValue<bool>();
		cMSTableOptions.HeaderAlign = ParseAlign(json["tableHeaderStyle"]["textAlign"].GetValue<string>());
		cMSTableOptions.HeaderFontSize = ParseFontSize(json["tableHeaderStyle"]["fontSize"].GetValue<string>());
		cMSTableOptions.HeaderFontFamily = json["tableHeaderStyle"]["fontFamily"].GetValue<string>();
		cMSTableOptions.HeaderFontColor = Rgba.ParseColor(json["tableHeaderStyle"]["color"].GetValue<string>());
		cMSTableOptions.HeaderBackgroundColor = Rgba.ParseColor(json["tableHeaderStyle"]["backgroundColor"].GetValue<string>());
		cMSTableOptions.CellSetting = new CMSTableCellSetting
		{
			FontSize = ParseFontSize(json["tableBodyStyle"]["fontSize"].GetValue<string>()),
			FontFamily = json["tableBodyStyle"]["fontFamily"].GetValue<string>(),
			FontColor = Rgba.ParseColor(json["tableBodyStyle"]["color"].GetValue<string>()),
			BackgroundColor = Rgba.ParseColor(json["tableBodyStyle"]["backgroundColor"].GetValue<string>()),
			BoderStyle = ParserBoderStyle(json["tableBodyStyle"]["borderStyle"].GetValue<string>()),
			BorderColor = Rgba.ParseColor(json["tableBodyStyle"]["borderColor"].GetValue<string>()),
			BorderWidth = ParseFontSize(json["tableBodyStyle"]["borderWidth"].GetValue<string>())
		};
		cMSTableOptions.MergeOptions = CMSTableMergeOptions.FromWebJson((JsonArray)json["tableOption"]["tableColumnList"]);
		cMSTableOptions.TotalRow = CMSTableTotalRow.FromWebJson(json["totalRowOption"].AsObject());
		JsonArray jsonArray = json["tableOption"]["columnOptionList"].AsArray();
		cMSTableOptions.ColumnWidth = new int?[jsonArray.Count];
		for (int i = 0; i < jsonArray.Count; i++)
		{
			if (double.TryParse(jsonArray[i].AsObject()["width"]?.ToString(), out var result))
			{
				cMSTableOptions.ColumnWidth[i] = (int)result;
			}
		}
		return cMSTableOptions;
	}
}
