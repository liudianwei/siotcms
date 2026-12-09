using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace CMS.DataPersistence.Export.NPOI;

public class CMSTableTotalRow
{
	public bool Show { get; set; }

	public CMSTableTotalRowLocation Location { get; set; }

	public Rgba? TotalBackgroundColor { get; set; }

	public int? FontSize { get; set; }

	public Rgba? Color { get; set; }

	public List<CMSTableTotalRowItem> Rows { get; set; }

	public ICellStyle CreateStyle(IWorkbook book)
	{
		XSSFCellStyle xSSFCellStyle = (XSSFCellStyle)book.CreateCellStyle();
		xSSFCellStyle.VerticalAlignment = VerticalAlignment.Center;
		xSSFCellStyle.Alignment = HorizontalAlignment.Left;
		if (TotalBackgroundColor.HasValue)
		{
			xSSFCellStyle.FillPattern = FillPattern.SolidForeground;
			xSSFCellStyle.SetFillForegroundColor(new XSSFColor(TotalBackgroundColor.Value.RGBArray));
		}
		XSSFFont xSSFFont = (XSSFFont)book.CreateFont();
		if (Color.HasValue)
		{
			XSSFColor color = new XSSFColor(Color.Value.RGBArray);
			xSSFFont.SetColor(color);
		}
		if (FontSize.HasValue)
		{
			xSSFFont.FontHeightInPoints = FontSize.Value;
		}
		xSSFCellStyle.SetFont(xSSFFont);
		return xSSFCellStyle;
	}

	public string GetExcelFormula(CMSTableTotalRowMode mode, string range)
	{
		return mode switch
		{
			CMSTableTotalRowMode.Sum => "SUM(" + range + ")", 
			CMSTableTotalRowMode.Average => "AVERAGE(" + range + ")", 
			CMSTableTotalRowMode.Max => "MAX(" + range + ")", 
			CMSTableTotalRowMode.Min => "MIN(" + range + ")", 
			CMSTableTotalRowMode.Median => "MEDIAN(" + range + ")", 
			CMSTableTotalRowMode.Variance => "VARP(" + range + ")", 
			CMSTableTotalRowMode.Deviation => "STDEVP(" + range + ")", 
			_ => string.Empty, 
		};
	}

	public static CMSTableTotalRowMode ParseMode(string input)
	{
		if ("sum".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableTotalRowMode.Sum;
		}
		if ("average".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableTotalRowMode.Average;
		}
		if ("max".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableTotalRowMode.Max;
		}
		if ("min".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableTotalRowMode.Min;
		}
		if ("median".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableTotalRowMode.Median;
		}
		if ("deviation".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableTotalRowMode.Deviation;
		}
		if ("variance".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableTotalRowMode.Variance;
		}
		"hidden".Equals(input, StringComparison.OrdinalIgnoreCase);
		return CMSTableTotalRowMode.Hidden;
	}

	private static CMSTableTotalRowLocation ParseLocation(string input)
	{
		if ("top".Equals(input, StringComparison.OrdinalIgnoreCase))
		{
			return CMSTableTotalRowLocation.Top;
		}
		return CMSTableTotalRowLocation.Bottom;
	}

	public static CMSTableTotalRow FromWebJson(JsonObject json)
	{
		int result;
		return new CMSTableTotalRow
		{
			Show = (json["show"]?.GetValue<bool>() ?? false),
			Location = ParseLocation(json["location"]?.ToString()),
			TotalBackgroundColor = Rgba.ParseColor(json["totalBackgroundColor"]?.ToString()),
			FontSize = (int.TryParse(json["fontSize"]?.ToString(), out result) ? new int?(result) : ((int?)null)),
			Color = Rgba.ParseColor(json["color"]?.ToString()),
			Rows = (from x in json["rows"].AsArray()
				select CMSTableTotalRowItem.FromWebJson(x.AsObject())).ToList()
		};
	}
}
