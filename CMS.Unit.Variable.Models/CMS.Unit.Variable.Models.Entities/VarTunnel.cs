using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using CMS.Framework.Repository.Entities;
using CMS.Framework.Variable;

namespace CMS.Unit.Variable.Models.Entities;

public class VarTunnel : TimeEntityBase
{
	[Key]
	public int Id { get; set; }

	public int? ParentId { get; set; }

	public int Sort { get; set; }

	public string Name { get; set; }

	public string? Description { get; set; }

	public VariableType Type { get; set; }

	public string? TypeTag { get; set; }

	public JsonElement? Config { get; set; }

	public bool Enable { get; set; } = true;

	public bool IsOutsideTunnel()
	{
		if (Type != VariableType.IO || ParentId.HasValue)
		{
			return Type == VariableType.Share;
		}
		return true;
	}

	public bool IsEndTunnel()
	{
		if (Type == VariableType.IO)
		{
			if (Type == VariableType.IO)
			{
				if (!(TypeTag == "TCP"))
				{
					return TypeTag == "SUB";
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public bool IsSubTunnel()
	{
		if (Type == VariableType.IO && ParentId.HasValue)
		{
			return TypeTag == "SUB";
		}
		return false;
	}

	public bool HasSubTunnel()
	{
		if (Type == VariableType.IO)
		{
			if (!(TypeTag == "COM"))
			{
				return TypeTag == "CNC";
			}
			return true;
		}
		return false;
	}

	public TunnelInfo ToInfo()
	{
		return new TunnelInfo
		{
			Id = Id,
			Name = Name,
			Type = Type,
			Config = Config
		};
	}
}
