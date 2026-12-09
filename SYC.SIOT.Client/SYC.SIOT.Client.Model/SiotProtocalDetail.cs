using Newtonsoft.Json.Linq;

namespace SYC.SIOT.Client.Model;

public class SiotProtocalDetail : CodeResultBase
{
	public string msg { get; set; }

	public JObject file { get; set; }
}
