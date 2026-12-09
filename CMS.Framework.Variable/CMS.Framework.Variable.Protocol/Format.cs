namespace CMS.Framework.Variable.Protocol;

public class Format
{
	public PadLeft? padLeft { get; set; }

	public string? FormatStr(string? value)
	{
		if (value != null && padLeft != null)
		{
			return value.PadLeft(padLeft.totalWidth, padLeft.paddingChar);
		}
		return value;
	}
}
