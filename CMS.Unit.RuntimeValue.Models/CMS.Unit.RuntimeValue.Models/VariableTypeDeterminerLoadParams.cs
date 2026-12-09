using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue.Models.Entities;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Unit.RuntimeValue.Models;

public class VariableTypeDeterminerLoadParams
{
	public VarTag[] Tags { get; }

	public VarGroup[] Groups { get; }

	public VarTunnel[] Tunnels { get; }

	public VarData[] Data { get; }

	public IReadOnlyDictionary<int, VarGroup>? GroupMap { get; }

	public IReadOnlyDictionary<int, VarTunnel>? TunnelMap { get; }

	public VariableTypeDeterminerLoadParams(VarTag[] tags, VarGroup[] groups, VarTunnel[] tunnels, VarData[] data)
	{
		Tags = tags;
		Groups = groups;
		Tunnels = tunnels;
		Data = data;
		GroupMap = Groups.ToDictionary((VarGroup x) => x.Id);
		TunnelMap = Tunnels.ToDictionary((VarTunnel x) => x.Id);
	}

	public VariableInfo[] GetVariableInfos(VariableType type)
	{
		return (from x in Tags
			where x.Type == type
			select x.ToInfo()).ToArray();
	}

	public Dictionary<TunnelInfo, IReadOnlyList<VariableInfo>> GetVariableTunnelInfos(VariableType type)
	{
		return (from x in Tunnels
			where x.Type == type
			select x.ToInfo()).ToDictionary((Func<TunnelInfo, TunnelInfo>)((TunnelInfo x) => x), (Func<TunnelInfo, IReadOnlyList<VariableInfo>>)((TunnelInfo x) => (from varTag in Tags
			where varTag.TunnelId == x.Id
			select varTag.ToInfo()).ToList()));
	}
}
