using System.Threading.Tasks;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;

namespace CMS.Unit.Debugs.Abstractions.Services;

/// <summary>
/// 数据调试服务接口.
/// </summary>
public interface IDataDebugService
{
	/// <summary>
	/// 查询.
	/// </summary>
	/// <param name="input"></param>
	/// <returns></returns>
	Task<DataDebugPageDto> GetListAsync(DataDebugInput input);

	/// <summary>
	/// 导出.
	/// </summary>
	/// <param name="input"></param>
	/// <returns></returns>
	Task<byte[]> ExportAsync(DataDebugExportInput input);

	/// <summary>
	/// 统计条数.
	/// </summary>
	/// <param name="input"></param>
	/// <returns></returns>
	Task<long> GetCountAsync(DataDebugExportInput input);
}
