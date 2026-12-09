using System;
using System.Threading;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;

namespace CMS.Unit.Connection.Models.Dtos.Apis.Executions;

public class ClientModeSession
{
	/// <summary>
	/// 唯一ID
	/// </summary>
	public string ID { get; }

	/// <summary>
	/// 服务配置
	/// </summary>
	public ApiServiceConfigDto ApiServiceConfigDto { get; set; }

	/// <summary>
	/// 接口配置
	/// </summary>
	public ApiConfigDto ApiConfigDto { get; set; }

	/// <summary>
	/// 处理结果
	/// </summary>
	public SessionHandleResult Result { get; set; }

	/// <summary>
	/// 同步事件对象
	/// </summary>
	public AutoResetEvent SyncEventObject { get; set; } = new AutoResetEvent(initialState: false);

	public ClientModeSession(ApiServiceConfigDto apiServiceConfigDto, ApiConfigDto apiConfigDto)
	{
		ApiServiceConfigDto = apiServiceConfigDto;
		ApiConfigDto = apiConfigDto;
		ID = $"{ApiServiceConfigDto.Name}_{ApiConfigDto.Name}_{Guid.NewGuid():N}";
	}
}
