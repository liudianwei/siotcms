using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class SiotControlResponse
{
	public string cmd { get; set; }

	public List<SiotControlModel> control { get; set; }
}
