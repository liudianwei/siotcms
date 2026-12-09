using System;
using System.Collections.Generic;

namespace CMS.Unit.ScheduledTask.Abstractions;

public class ActionExecutorTrack
{
	private bool _successed = true;

	public Dictionary<string, object> Context { get; private set; } = new Dictionary<string, object>();

	public int Type { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; private set; }

	public List<string>? Exception { get; private set; }

	public string Title { get; private set; }

	public object? Input { get; private set; }

	public object? Output { get; private set; }

	public bool WriteToDataDebug { get; private set; }

	public bool Successed
	{
		get
		{
			if (Exception != null)
			{
				return false;
			}
			return _successed;
		}
		set
		{
			_successed = value;
		}
	}

	public ActionExecutorTrack(string title, int type = 0)
	{
		SetTitle(title);
		StartTime = DateTime.Now;
		Type = type;
	}

	public ActionExecutorTrack SetException(string ex)
	{
		if (Exception == null)
		{
			Exception = new List<string>();
		}
		Exception.Add(ex);
		return this;
	}

	public ActionExecutorTrack SetInput(object? input)
	{
		Input = input;
		return this;
	}

	public ActionExecutorTrack SetOutput(object? output)
	{
		Output = output;
		return this;
	}

	public ActionExecutorTrack SetWarningOutput(string? warning)
	{
		Output = new Dictionary<string, object> { { "警告", warning } };
		return this;
	}

	public ActionExecutorTrack End()
	{
		EndTime = DateTime.Now;
		return this;
	}

	public ActionExecutorTrack EnabledWriteToDataDebug()
	{
		WriteToDataDebug = true;
		return this;
	}

	public ActionExecutorTrack SetTitle(string title)
	{
		Title = title;
		return this;
	}

	public ActionExecutorTrack Fail()
	{
		Successed = false;
		return this;
	}
}
