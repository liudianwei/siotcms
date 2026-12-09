namespace CMS.Unit.Connection.Services.OpcUa;

public class OpcUaSdkVariable
{
	public string NodeName { get; set; }

	public NodeType NodeType { get; set; }

	public string VarName { get; set; }

	public int VarType { get; set; }

	public int VarAccessLevel { get; set; } = 2;

	public int? VarStringLen { get; set; }
}
