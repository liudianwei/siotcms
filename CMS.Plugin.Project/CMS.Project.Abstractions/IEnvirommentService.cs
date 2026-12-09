using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Explorer.Plugin.Project.Models;

namespace CMS.Project.Abstractions;

/// <summary>
/// 环境服务
/// </summary>
public interface IEnvirommentService
{
	/// <summary>
	/// 设置环境信息
	/// </summary>
	/// <param name="infos"></param>
	void SaveEnvirommentInfos(List<EnvirommentInfo> infos);

	/// <summary>
	/// 获取环境信息
	/// </summary>
	/// <returns></returns>
	List<EnvirommentInfo> GetEnvirommentInfos();

	/// <summary>
	/// 下发
	/// </summary>
	/// <param name="downloadInfo">下发内容</param>
	/// <returns></returns>
	Task<string> DistributeAsync(DistributeInfo downloadInfo);

	/// <summary>
	/// 解决冲突
	/// </summary>
	/// <param name="msg">解决内容</param>
	/// <returns></returns>
	Task<string> ResolveConflictAsync(int envirommentId, Dictionary<string, int> msg, string? password);

	/// <summary>
	/// 测试连接
	/// </summary>
	/// <param name="envirommentId">环境id</param>
	/// <returns></returns>
	Task TestAsync(int envirommentId);
}
