using System;

namespace CMS.Framework.DataPipline.Models;

public class ProcessFlowInfo
{
	public string NodeType { get; set; }

	public string NodeID { get; set; }

	public string FNodeID { get; set; }

	public int StepIndex { get; set; }

	public DateTime AcceptTime { get; set; }

	public DateTime CompleteTime { get; set; }

	public ProcessFlowPayload Payload { get; set; }

	public bool IsBreak { get; set; }

	public bool IsError { get; set; }

	public object ErrorInfo { get; set; }

	public object DebugInfo { get; private set; }

	public bool HasUnhandledDebugInfo
	{
		get
		{
			if (!HasDebugHandled)
			{
				return GetDebugInfo() != null;
			}
			return false;
		}
	}

	private bool HasDebugHandled { get; set; }

	public object? GetDebugInfo(bool markHandeld = true)
	{
		if (markHandeld)
		{
			HasDebugHandled = true;
		}
		return DebugInfo ?? ErrorInfo;
	}

	public void SetDebugInfo(object value)
	{
		DebugInfo = value;
		HasDebugHandled = false;
	}
}
