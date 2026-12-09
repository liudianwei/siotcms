using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;

namespace CMS.Unit.Debugs.Abstractions.Services;

/// <summary>
/// 事件调试服务接口.
/// </summary>
public interface IEventDebugQueueService
{
	/// <summary>
	/// 添加.
	/// </summary>
	/// <param name="dtos"></param>
	/// <param name="async">是否异步</param>
	/// <returns></returns>
	Task AddAsync(List<EventDebugCreateDto> dtos, bool async = true);
}
