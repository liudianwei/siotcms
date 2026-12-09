using System.Diagnostics;

namespace CMS.Framework.Models;

public class StackFrameData
{
	public string? Assembly { get; set; }

	public string? FileName { get; init; }

	public string? Method { get; init; }

	public int LineNumber { get; init; }

	public StackFrameData(StackFrame stackFrame)
	{
		Assembly = stackFrame.GetMethod()?.GetType().Assembly.GetName().Name;
		FileName = stackFrame.GetFileName();
		Method = stackFrame.GetMethod()?.Name;
		LineNumber = stackFrame.GetFileLineNumber();
	}

	public override string ToString()
	{
		return $"File: {FileName}\r\nMethod: {Method}\r\nLine: {LineNumber}";
	}
}
