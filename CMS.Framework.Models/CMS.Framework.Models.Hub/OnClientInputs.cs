using System.Text.Json;

namespace CMS.Framework.Models.Hub;

public class OnClientInputs
{
	public string Type { get; set; }

	public JsonElement Params { get; set; }

	public string CallbackId { get; set; }
}
