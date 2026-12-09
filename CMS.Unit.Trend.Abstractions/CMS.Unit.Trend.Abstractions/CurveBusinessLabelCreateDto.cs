using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public class CurveBusinessLabelCreateDto
{
	public int CurveGroupId { get; set; }

	public string? Name { get; set; }

	public string? TagName { get; set; }

	public EBusinessLabelType Type { get; private set; }

	public bool IsRealTime { get; set; }

	public bool IsHistory { get; set; }

	public bool IsAttachAnnotation { get; set; }

	public int SortOrder { get; set; }

	public void SetType(EBusinessLabelType? type)
	{
		if (type.HasValue)
		{
			Type = type.Value;
		}
	}
}
