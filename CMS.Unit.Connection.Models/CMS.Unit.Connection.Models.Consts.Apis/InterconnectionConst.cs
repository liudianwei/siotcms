using System;

namespace CMS.Unit.Connection.Models.Consts.Apis;

public class InterconnectionConst
{
	public const string RequestID = "RequestID";

	public const string 数据互联 = "数据互联";

	public const string API接口调用日志 = "API接口调用日志";

	public const string RestResponseResult = "RestResponseResult";

	public const string RestResponseContent = "RestResponseContent";

	public const string RestRequestUrl = "RestRequestUrl";

	public static Guid InterconnectionFolderID = Guid.Parse("de1ea8d3-7491-43f1-a44c-5a74f2bb4458");

	public static Guid InterconnectionAPICallLogTableID = Guid.Parse("177f7a0a-6512-4427-a52c-81362183e7f5");

	public const string ServiceId = "服务ID";

	public const string ServiceName = "服务名称";

	public const string InterfaceId = "接口ID";

	public const string InterfaceName = "接口名称";

	public const string ErrorMessage = "错误消息";

	public const string RequestTime = "请求时间";

	public const string RequestMethod = "请求方法";

	public const string RequestUrl = "请求地址";

	public const string RequestHeaders = "请求Headers";

	public const string RequestContentType = "请求ContentType";

	public const string RequestBody = "请求Body";

	public const string ResponseTime = "响应时间";

	public const string ElapsedTime = "耗时";

	public const string IsNetworkError = "是否网络错误";

	public const string ResponseStatusCode = "响应状态码";

	public const string ResponseHeaders = "响应Headers";

	public const string ResponseContentType = "响应ContentType";

	public const string ResponseBody = "响应Body";
}
