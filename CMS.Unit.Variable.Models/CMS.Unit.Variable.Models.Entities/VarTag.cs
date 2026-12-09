using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using CMS.Framework.Repository.Entities;
using CMS.Framework.Variable;

namespace CMS.Unit.Variable.Models.Entities;

public class VarTag : TimeEntityBase
{
	[Key]
	public int Id { get; set; }

	public int TunnelId { get; set; }

	public int? GroupId { get; set; }

	public int Sort { get; set; }

	public string Name { get; set; }

	public string? Description { get; set; }

	public VariableType Type { get; set; }

	public JsonElement? Config { get; set; }

	public VariableDataType DataType { get; set; }

	public int? DataTypeRefId { get; set; }

	public VariableRefTypeContent? DataTypeRefContent { get; set; }

	public VariableScopeType ScopeType { get; set; }

	public VariableInfo ToInfo()
	{
		return new VariableInfo
		{
			Id = Id,
			DataType = DataType,
			Name = Name,
			Type = Type,
			Config = Config,
			Description = Description,
			ScopeType = ScopeType
		};
	}

	public VariableQueryInfo ToQueryInfo()
	{
		return new VariableQueryInfo
		{
			Id = Id,
			Name = Name,
			TunnelType = Type,
			Type = ((DataType == VariableDataType.Object) ? DataTypeRefId : VariableDataTypeConverter.ToTypeIndex(DataType)),
			TypeContent = DataTypeRefContent,
			Config = Config,
			Description = Description,
			ScopeType = ScopeType
		};
	}
}
