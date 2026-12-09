namespace CMS.Plugin.InterconnectionConfig.Dtos;

/// <summary>
/// 临时兼容原互联格式的响应数据对象
/// </summary>
public class DataWrapper<TData> where TData : class
{
	/// <summary>
	/// 真实的数据对象
	/// </summary>
	public TData Data { get; init; }

	/// <summary>
	/// 消息，暂时不使用
	/// </summary>
	public string? Message { get; init; }

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="data">数据对象</param>
	/// <param name="message">提示消息</param>
	public DataWrapper(TData data, string? message = null)
	{
		Data = data;
		Message = message;
	}
}
