using CMS.Plugin.Variable.Models.AutoTag;

namespace CMS.Plugin.Variable.Utils;

internal class SiotAutoTagResult
{
	public bool Result { get; set; }

	public string? Message { get; set; }

	public AutoTagInfo? AutoTagInfo { get; set; }
}
