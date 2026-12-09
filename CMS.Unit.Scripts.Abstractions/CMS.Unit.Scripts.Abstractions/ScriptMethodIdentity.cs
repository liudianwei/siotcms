namespace CMS.Unit.Scripts.Abstractions;

public readonly struct ScriptMethodIdentity(string group, string method, string generateCode, string descript, string @return, Argument[] methodArguments, string proto)
{
	public string Group { get; } = group;

	public string Method { get; } = method;

	public string GenerateCode { get; } = generateCode;

	public string Proto { get; } = proto;

	public string Descript { get; } = descript;

	public string Return { get; } = @return;

	public Argument[] MethodArguments { get; } = methodArguments;
}
