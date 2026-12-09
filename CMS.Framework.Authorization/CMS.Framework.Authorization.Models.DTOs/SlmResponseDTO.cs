using System.Text.Json.Serialization;
using CMS.Framework.Authorization.Enums;

namespace CMS.Framework.Authorization.Models.DTOs;

public class SlmResponseDTO
{
	[JsonPropertyName("code")]
	public int Code { get; set; }

	[JsonPropertyName("errorMsg")]
	public string? ErrorMsg { get; set; }

	[JsonPropertyName("msg")]
	public string? Msg { get; set; }

	[JsonPropertyName("traceId")]
	public string? TraceId { get; set; }

	public (AuthorizeResult, string?) Check()
	{
		return Code switch
		{
			0 => (AuthorizeResult.Success, Msg), 
			110000 => (AuthorizeResult.InvalidKey, ErrorMsg ?? Msg), 
			110001 => (AuthorizeResult.SecretKeyOccupied, ErrorMsg ?? Msg), 
			_ => (AuthorizeResult.Error, ErrorMsg ?? Msg), 
		};
	}
}
public class SlmResponseDTO<T> : SlmResponseDTO
{
	[JsonPropertyName("data")]
	public T? Data { get; set; }
}
