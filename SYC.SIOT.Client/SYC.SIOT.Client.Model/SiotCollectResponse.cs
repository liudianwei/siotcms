using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class SiotCollectResponse
{
	public string cmd { get; set; }

	public Dictionary<string, SiotPdu> collect { get; set; }
}
