namespace CMS.Unit.Scripts.Abstractions;

public class ProjectIdScriptAddition : IScriptAddition
{
	public bool SendScripter => false;

	public string Modify(string script)
	{
		return script + "\n public string GetProjectId(){throw null;}";
	}
}
