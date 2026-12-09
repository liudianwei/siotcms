using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CMS.Framework.Variable.Protocol;

public static class ProtocolFinder
{
	public static ProtocolFileInfo[] Find(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new DirectoryNotFoundException(path);
		}
		Dictionary<string, ProtocolFileInfo> dictionary = new Dictionary<string, ProtocolFileInfo>();
		string[] files = Directory.GetFiles(path, "*.json", SearchOption.TopDirectoryOnly);
		foreach (string text in files)
		{
			try
			{
				ProtocolInfo protocolInfo = JsonSerializer.Deserialize<ProtocolInfo>(File.ReadAllText(text), new JsonSerializerOptions
				{
					ReadCommentHandling = JsonCommentHandling.Skip
				});
				if (protocolInfo == null)
				{
					continue;
				}
				if (dictionary.ContainsKey(protocolInfo.Key))
				{
					if (dictionary[protocolInfo.Key].LastWriteTime < File.GetLastWriteTime(text))
					{
						dictionary[protocolInfo.Key] = new ProtocolFileInfo(protocolInfo, text);
					}
				}
				else
				{
					dictionary.Add(protocolInfo.Key, new ProtocolFileInfo(protocolInfo, text));
				}
			}
			catch
			{
			}
		}
		return dictionary.Values.ToArray();
	}
}
