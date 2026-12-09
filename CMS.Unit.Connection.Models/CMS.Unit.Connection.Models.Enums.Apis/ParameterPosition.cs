using System.Text.Json.Serialization;

namespace CMS.Unit.Connection.Models.Enums.Apis;

/// <summary>
/// API参数位置
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ParameterPosition
{
	/// <summary>
	/// Header参数
	/// </summary>
	Header,
	/// <summary>
	/// URL路径参数
	/// </summary>
	Path,
	/// <summary>
	/// URL查询参数
	/// </summary>
	Query,
	/// <summary>
	/// Body参数
	/// </summary>
	Body
}
