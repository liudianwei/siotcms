namespace CMS.Unit.Scripts.Abstractions;

public class ExecutingScriptAddition : IScriptAddition
{
	public bool SendScripter => false;

	public string Modify(string script)
	{
		return script + "\n public string[] Execute(string @namespace,string method, string[] args){throw null;}";
	}
}
