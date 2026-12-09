using System.ComponentModel;

namespace SYC.SIOT.Client.Model;

public class SiotLogModel
{
	public int level { get; set; }

	public long timestamp { get; set; }

	[Description("模块")]
	public string module { get; set; }

	[Description("子模块")]
	public string subModule { get; set; }

	[Description("内容")]
	public string msg { get; set; }
}
