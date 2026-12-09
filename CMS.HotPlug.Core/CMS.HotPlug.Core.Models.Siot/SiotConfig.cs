using System.Collections.Generic;

namespace CMS.HotPlug.Core.Models.Siot;

public class SiotConfig
{
	public IEnumerable<string>? ZipPackages { get; set; }

	public SiotConfigZipPluginInfo? ZipPluginInfo { get; set; }

	public string? CmsRefPath { get; set; }

	public string? SiotRefPath { get; set; }

	public string? SiotZipRefPath { get; set; }
}
