using CMS.Framework.Variable;

namespace CMS.Unit.Connection.Services.OpcUa;

public class VariableCacheItem
{
	public int Id { get; set; }

	public string Name { get; set; }

	public VariableDataType DataType { get; set; }
}
