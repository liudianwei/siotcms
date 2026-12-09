using System.Collections.Generic;

namespace CMS.Plugin.DataMiningTry.Services;

public class VariableErrorRecorder
{
	public string Variable { get; set; }

	public List<ErrorRecorder> Errors { get; set; }

	public int Count => Errors.Count;

	public int Total { get; set; }

	public int Distintcount { get; set; }

	public string Proportion { get; set; }
}
