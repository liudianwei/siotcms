using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;

namespace CMS.Unit.Debugs.Abstractions.Services;

/// <summary>
/// 数据调试服务接口.
/// </summary>
public interface IDataDebugQueueService
{
	/// <summary>
	/// 添加.
	/// </summary>
	/// <param name="dtos"></param>
	/// <param name="async">是否异步</param>
	/// <returns></returns>
	Task AddAsync(List<DataDebugCreateDto> dtos, bool async = true);
}
