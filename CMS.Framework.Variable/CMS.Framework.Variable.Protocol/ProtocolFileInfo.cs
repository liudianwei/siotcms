using System;
using System.IO;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolFileInfo
{
	public ProtocolInfo ProtocolInfo { get; set; }

	public string FilePath { get; set; }

	public DateTime LastWriteTime { get; set; }

	public ProtocolFileInfo(ProtocolInfo protocolInfo, string filePath)
	{
		ProtocolInfo = protocolInfo;
		FilePath = filePath;
		LastWriteTime = File.GetLastWriteTime(filePath);
	}
}
