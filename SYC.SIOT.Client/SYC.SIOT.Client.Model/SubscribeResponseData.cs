using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class SubscribeResponseData
{
	public SiotReadWriteCodeResult Code { get; set; }

	public IDictionary<string, SioSubscribeCodeResult> results { get; set; }
}
