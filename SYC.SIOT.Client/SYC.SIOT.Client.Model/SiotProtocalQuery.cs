using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class SiotProtocalQuery : CodeResultBase
{
	public string msg { get; set; }

	public List<SiotProtocalFile> files { get; set; }
}
