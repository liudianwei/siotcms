using System.Collections.Generic;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public class CurveGroupDto : BaseDto
{
	public string Name { get; set; }

	public int SortOrder { get; set; } = 1;

	public bool RealTimeConfigEnabled { get; set; }

	public int RealTimeRenderFreq { get; set; }

	public string RealTimeRenderFreqUnit { get; set; }

	public bool RealTimeSignalEnabled { get; set; }

	public string? RealTimeRenderSignal { get; set; }

	public ESignalRule? RealTimeRenderSignalRule { get; set; }

	public string? RealTimeClearSignal { get; set; }

	public ESignalRule? RealTimeClearSignalRule { get; set; }

	public IEnumerable<CurveDto>? Curves { get; set; }
}
