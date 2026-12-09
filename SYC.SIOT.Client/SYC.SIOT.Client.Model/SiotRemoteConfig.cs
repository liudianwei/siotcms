namespace SYC.SIOT.Client.Model;

public class SiotRemoteConfig
{
	public string NodeId { get; set; }

	public string NodeName { get; set; }

	public string Server { get; set; }

	public string VerifyCode { get; set; }

	public bool UseEncry { get; set; }

	public bool UseCompress { get; set; }

	public bool IsEnabled { get; set; }

	public string NetworkCard { get; set; }
}
