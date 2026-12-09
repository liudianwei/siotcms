namespace CMS.Framework.AspNetCore.Models;

public class RequestInfo
{
	public string? RequestPath { get; set; }

	public string? Method { get; set; }

	public string? RemoteAddress { get; set; }

	public string? TraceIdentifier { get; set; }

	public string? ContentType { get; set; }

	public string? Host { get; set; }
}
