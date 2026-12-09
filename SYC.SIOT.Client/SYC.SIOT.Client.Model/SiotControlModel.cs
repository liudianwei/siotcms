namespace SYC.SIOT.Client.Model;

public class SiotControlModel
{
	public string requestId { get; set; }

	public string remoteHost { get; set; }

	public string devices { get; set; }

	public int requestType { get; set; }

	public string variables { get; set; }

	public long reqTimestamp { get; set; }

	public string reqMsg { get; set; }

	public int parseReqMsgTime { get; set; }

	public int execReqTime { get; set; }

	public int makeResMsgTime { get; set; }

	public string resMsg { get; set; }

	public string url { get; set; }

	public long resTimestamp { get; set; }

	public int result { get; set; }
}
