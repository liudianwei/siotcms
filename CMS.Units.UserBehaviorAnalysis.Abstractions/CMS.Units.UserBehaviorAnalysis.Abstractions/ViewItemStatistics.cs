using System.Text.Json.Serialization;

namespace CMS.Units.UserBehaviorAnalysis.Abstractions;

public class ViewItemStatistics
{
	[JsonPropertyName("projectEvents")]
	public int ProjectEventCount { get; set; }

	[JsonPropertyName("pageEvents")]
	public int PageEventCount { get; set; }

	[JsonPropertyName("standardComponents")]
	public int StandardComponentCount { get; set; }

	[JsonPropertyName("runningComponents")]
	public int RunningComponentCount { get; set; }

	[JsonPropertyName("chartComponents")]
	public int ChartComponentCount { get; set; }

	[JsonPropertyName("controlComponents")]
	public int ControlComponentCount { get; set; }

	[JsonPropertyName("imgComponents")]
	public int ImageComponentCount { get; set; }
}
