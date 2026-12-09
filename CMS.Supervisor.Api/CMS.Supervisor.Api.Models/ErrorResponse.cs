using System.Net;

namespace CMS.Supervisor.Api.Models;

public class ErrorResponse
{
	public HttpStatusCode Code { get; set; }

	public string? Msg { get; set; }

	public static ErrorResponse BadRequest(string? msg)
	{
		return new ErrorResponse
		{
			Code = HttpStatusCode.BadRequest,
			Msg = msg
		};
	}
}
