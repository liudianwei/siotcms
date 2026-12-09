using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CMS.Framework.Models;

public class ExceptionReport
{
	public DateTime When { get; } = DateTime.Now;

	public string? Message { get; set; }

	public string Type { get; set; }

	public List<StackFrameData> CallStack { get; set; } = new List<StackFrameData>();

	public ExceptionReport? InnerException { get; set; }

	public ExceptionReport(Exception ex)
	{
		Message = ex.Message;
		Type = ex.GetType().Name;
		StackFrame[] source = new StackTrace(ex, fNeedFileInfo: true).GetFrames() ?? Array.Empty<StackFrame>();
		CallStack.AddRange(from frame in source
			where !string.IsNullOrEmpty(frame.GetFileName())
			select new StackFrameData(frame));
		InnerException = ex.InnerException?.CreateReport();
	}
}
