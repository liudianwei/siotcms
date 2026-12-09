namespace CMS.Framework.Variable.VariableConfig;

public class InnerVariableConfig
{
	public VariableScopeType ScopeType { get; set; }

	public InitValueType InitType { get; set; }

	public string? SetValue { get; set; }

	public string? ExitValue { get; set; }

	public ReadWriteMode ReadWriteMode { get; set; }
}
