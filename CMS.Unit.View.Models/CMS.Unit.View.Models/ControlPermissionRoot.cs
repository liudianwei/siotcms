using System.Text.Json.Serialization;

namespace CMS.Unit.View.Models;

public class ControlPermissionRoot : ControlPermission
{
	[JsonPropertyName("subs")]
	public ControlPermission[]? Subs { get; set; }
}
