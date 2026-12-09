namespace CMS.Plugin.Interaction.Models;

public class AgentOptions
{
	public const string SectionName = "Agent";

	public string Model { get; set; } = "deepseek-v3.2";

	public string BaseUrl { get; set; } = "https://api.shengyc.com/api/v1";

	/// <summary>
	/// 最大输出 Token 数量
	/// </summary>
	public int MaxOutputTokens { get; set; } = 32768;

	/// <summary>
	/// 请求超时时间（秒）
	/// </summary>
	public int TimeoutSeconds { get; set; } = 600;
}
