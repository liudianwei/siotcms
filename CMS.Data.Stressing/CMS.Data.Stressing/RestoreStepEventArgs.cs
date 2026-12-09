using System;

namespace CMS.Data.Stressing;

public class RestoreStepEventArgs : EventArgs
{
	public string Id { get; }

	public string Name { get; }

	public string Msg { get; }

	public DateTime Time { get; }

	public RestoreStepEventArgs(string id, string name, string msg, DateTime time)
	{
		Id = id;
		Name = name;
		Msg = msg;
		Time = time;
	}
}
