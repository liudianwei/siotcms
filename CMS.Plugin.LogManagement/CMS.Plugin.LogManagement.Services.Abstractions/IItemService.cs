using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Plugin.LogManagement.Services.Abstractions;

/// <summary>
/// 日志查询项服务
/// </summary>
public interface IItemService
{
	/// <summary>
	/// 获得设备选择列表
	/// </summary>
	/// <returns></returns>
	Task<IEnumerable<DeviceItem>> GetDeviceItems();

	/// <summary>
	/// 获得模块选择列表
	/// </summary>
	/// <returns></returns>
	Task<IEnumerable<KeyValuePair<string, string>>> GetModuleItems();
}
