namespace CMS.Unit.Scripts.Abstractions;

public interface IScriptAddition
{
	bool SendScripter { get; }

	string Modify(string script);
}
