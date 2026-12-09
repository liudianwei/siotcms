using Google.Protobuf.Reflection;

namespace CMS.SIOT;

public enum SIOTChannelResponseCode
{
	[OriginalName("Success")]
	Success = 0,
	/// <summary>
	///             重复的traceid
	/// </summary>
	[OriginalName("DuplicateTraceId")]
	DuplicateTraceId = 1,
	/// <summary>
	///             请求已超时
	/// </summary>
	[OriginalName("RequestCancel")]
	RequestCancel = 2,
	/// <summary>
	///             未知异常
	/// </summary>
	[OriginalName("Unknow")]
	Unknow = 9999
}
