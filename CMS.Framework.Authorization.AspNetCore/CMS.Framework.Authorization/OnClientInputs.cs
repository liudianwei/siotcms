using System.Text.Json;

namespace CMS.Framework.Authorization;

public class OnClientInputs
{
	public string Type { get; set; }

	public JsonDocument Params { get; set; }

	public string CallbackId { get; set; }
}
