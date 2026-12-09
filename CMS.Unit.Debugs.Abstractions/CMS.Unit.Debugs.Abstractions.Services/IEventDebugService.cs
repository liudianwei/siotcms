using System.Threading.Tasks;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;

namespace CMS.Unit.Debugs.Abstractions.Services;

/// <summary>
/// 事件调试服务接口.
/// </summary>
public interface IEventDebugService
{
	/// <summary>
	/// 导出.
	/// </summary>
	/// <param name="input"></param>
	/// <returns></returns>
	Task<byte[]> ExportAsync(EventDebugExportInput input);

	/// <summary>
	/// 查询.
	/// </summary>
	/// <param name="input"></param>
	/// <returns></returns>
	Task<EventDebugPageDto> GetListAsync(EventDebugInput input);

	/// <summary>
	/// 统计条数.
	/// </summary>
	/// <param name="input"></param>
	/// <returns></returns>
	Task<long> GetCountAsync(EventDebugExportInput input);
}
