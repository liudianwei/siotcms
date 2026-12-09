using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CMS.Supervisor.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CMS.Supervisor.Api;

public static class FrontendLogApi
{
	public static IEndpointRouteBuilder MapFrontendLogApi(this IEndpointRouteBuilder builder)
	{
		builder.MapGroup("/frontendlog").WithTags("FrontendLog").RequireAuthorization()
			.MapPost("/upload", (Func<HttpRequest, IFrontendLogCollectorService, CancellationToken, Task<IResult>>)(async (HttpRequest request, IFrontendLogCollectorService svc, CancellationToken ct) =>
			{
				if (!request.HasFormContentType)
				{
					return Results.BadRequest();
				}
				IFormFile file = (await request.ReadFormAsync(ct)).Files.GetFile("file");
				if (file == null)
				{
					return Results.BadRequest();
				}
				using MemoryStream ms = new MemoryStream();
				await file.CopyToAsync(ms, ct);
				svc.ReceiveUpload(file.FileName, ms.ToArray());
				return Results.Ok();
			}));
		return builder;
	}
}
