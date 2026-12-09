using System.Collections.Generic;

namespace SYC.SIOT.Client.Model;

public class SiotLogResponse : CodeResultBase
{
	public string cmd { get; set; }

	public List<SiotLogModel> logs { get; set; }

	public string msg { get; set; }
}
