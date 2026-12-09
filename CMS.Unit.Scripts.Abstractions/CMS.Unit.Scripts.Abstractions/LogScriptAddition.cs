namespace CMS.Unit.Scripts.Abstractions;

public class LogScriptAddition : IScriptAddition
{
	public bool SendScripter => false;

	public string Modify(string script)
	{
		return script + "\npublic void Info(object message){}public void Warn(object message){}public void Error(object message){}public void Debug(object message){}public void Critical(object message){}public void Trace(object message){}";
	}
}
