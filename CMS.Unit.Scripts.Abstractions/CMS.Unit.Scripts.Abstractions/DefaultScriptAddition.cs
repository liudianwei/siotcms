namespace CMS.Unit.Scripts.Abstractions;

public class DefaultScriptAddition : IScriptAddition
{
	public string? Start { get; }

	public string? End { get; }

	public bool SendScripter { get; set; }

	public DefaultScriptAddition(string? start, string? end)
	{
		Start = start;
		End = end;
	}

	public static DefaultScriptAddition ByStart(string start)
	{
		return new DefaultScriptAddition(start, null);
	}

	public static DefaultScriptAddition ByEnd(string end)
	{
		return new DefaultScriptAddition(null, end);
	}

	public string Modify(string script)
	{
		if (!string.IsNullOrEmpty(Start))
		{
			script = Start + "\n" + script;
		}
		if (!string.IsNullOrEmpty(End))
		{
			script = script + "\n" + End;
		}
		return script;
	}
}
