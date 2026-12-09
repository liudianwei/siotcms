namespace CMS.Plugin.DataConfig.Models;

public class SetCacheConfigDTO
{
	/// <summary>
	/// 启用实时缓存
	/// </summary>
	public bool EnableCache { get; set; }

	/// <summary>
	/// 缓存数量上限
	/// </summary>
	public int QuantityLimit { get; set; }

	/// <summary>
	/// 时间跨度上限
	/// </summary>
	public int TimeSpanLimit { get; set; }

	/// <summary>
	/// 时间跨度上限单位
	/// Unknow = 0, 秒= 1, 分 = 2, 时 = 3, 天 = 4
	/// </summary>
	public int TimeSpanLimitUnit { get; set; }

	/// <summary>
	/// 缓存清除
	/// </summary>
	public string? ClearCache { get; set; }
}
