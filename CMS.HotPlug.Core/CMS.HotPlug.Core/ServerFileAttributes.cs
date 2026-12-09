using System;

namespace CMS.HotPlug.Core;

public struct ServerFileAttributes
{
	public string Name { get; set; }

	public string Url { get; set; }

	public DateTime LastModified { get; set; }

	public string Version { get; set; }
}
