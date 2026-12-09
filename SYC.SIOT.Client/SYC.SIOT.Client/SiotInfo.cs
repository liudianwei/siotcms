using System;

namespace SYC.SIOT.Client;

public class SiotInfo
{
	public string SN { get; set; }

	public string IP { get; set; }

	public string Version { get; set; }

	public bool AuthPermanent { get; set; }

	public DateTime AuthTime { get; set; }

	public ulong AuthValue { get; set; }
}
