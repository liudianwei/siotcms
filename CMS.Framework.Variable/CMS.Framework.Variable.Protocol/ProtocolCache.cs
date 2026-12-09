using System;
using System.Linq;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolCache
{
	public ProtocolInfo[] Protocols { get; private set; } = Array.Empty<ProtocolInfo>();

	public ProtocolInfo GetProtocol(string key)
	{
		return Protocols.First((ProtocolInfo x) => x.Key == key);
	}

	public string? GetProtocolType(string key)
	{
		return Protocols.FirstOrDefault((ProtocolInfo x) => x.Key == key)?.Type;
	}

	public bool LoadFromPath(string path)
	{
		Protocols = (from x in ProtocolFinder.Find(path)
			select x.ProtocolInfo).ToArray();
		return true;
	}
}
