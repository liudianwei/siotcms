using System.Text.Json.Serialization;

namespace CMS.Unit.Connection.Models.Enums.Apis;

/// <summary>
/// HTTP请求方法
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum HttpMethod
{
	Get,
	Post,
	Put,
	Delete
}
