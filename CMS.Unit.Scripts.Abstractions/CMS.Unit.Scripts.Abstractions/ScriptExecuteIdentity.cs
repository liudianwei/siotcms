namespace CMS.Unit.Scripts.Abstractions;

public readonly record struct ScriptExecuteIdentity
{
	public string Namespace { get; }

	public string Method { get; }

	public ScriptExecuteIdentity(string @namespace, string method)
	{
		Namespace = @namespace;
		Method = method;
	}
}
