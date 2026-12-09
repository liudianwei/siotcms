using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.XSSF.UserModel.Extensions;

namespace CMS.DataPersistence.Export.NPOI;

public class CMSTableCellSetting
{
	public int? FontSize { get; set; }

	public string FontFamily { get; set; }

	public Rgba? FontColor { get; set; }

	public Rgba? BackgroundColor { get; set; }

	public Rgba? BorderColor { get; set; }

	public Rgba? ForegroundColor { get; set; }

	public CMSTableBoderStyle BoderStyle { get; set; }

	public int? BorderWidth { get; set; }

	public static double PxToTh(int px)
	{
		return px * 33;
	}

	public XSSFCellStyle GetXSSFCellStyle(XSSFWorkbook book, bool wrap, int? globalFontsize, Rgba? globalFontColor)
	{
		XSSFCellStyle xSSFCellStyle = (XSSFCellStyle)book.CreateCellStyle();
		BorderStyle borderStyle = (xSSFCellStyle.BorderTop = BorderStyle.Thin);
		BorderStyle borderStyle3 = (xSSFCellStyle.BorderRight = borderStyle);
		BorderStyle borderBottom = (xSSFCellStyle.BorderLeft = borderStyle3);
		xSSFCellStyle.BorderBottom = borderBottom;
		if (BorderColor.HasValue)
		{
			XSSFColor color = new XSSFColor(BorderColor.Value.RGBArray);
			xSSFCellStyle.SetBorderColor(BorderSide.TOP, color);
			xSSFCellStyle.SetBorderColor(BorderSide.BOTTOM, color);
			xSSFCellStyle.SetBorderColor(BorderSide.LEFT, color);
			xSSFCellStyle.SetBorderColor(BorderSide.RIGHT, color);
		}
		XSSFFont xSSFFont = (XSSFFont)book.CreateFont();
		int? num = FontSize ?? globalFontsize;
		if (num.HasValue)
		{
			xSSFFont.FontHeightInPoints = num.Value;
		}
		Rgba? rgba = FontColor ?? globalFontColor;
		if (rgba.HasValue)
		{
			xSSFFont.SetColor(new XSSFColor(rgba.Value.RGBArray));
		}
		xSSFCellStyle.SetFont(xSSFFont);
		xSSFCellStyle.WrapText = wrap;
		if (BackgroundColor.HasValue)
		{
			xSSFCellStyle.FillPattern = FillPattern.SolidForeground;
			xSSFCellStyle.SetFillForegroundColor(new XSSFColor(BackgroundColor.Value.RGBArray));
		}
		return xSSFCellStyle;
	}
}
