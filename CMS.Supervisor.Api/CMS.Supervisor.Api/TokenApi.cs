using System;
using System.IO;
using System.Net;
using CMS.Supervisor.Api.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace CMS.Supervisor.Api;

public static class TokenApi
{
	public static IEndpointRouteBuilder MapTokenApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/token").WithTags("Token");
		endpoints.MapGet("/verify", new Func<string, Results<Ok, BadRequest<ErrorResponse>>>(VerifyToken));
		endpoints.MapGet("/exist", new Func<Ok<bool>>(ExistToken));
		return app;
	}

	/// <summary>
	/// 是否存在Token
	/// </summary>
	/// <returns></returns>
	public static Ok<bool> ExistToken()
	{
		return TypedResults.Ok(File.Exists(AppConsts.AccessTokenFilePath));
	}

	/// <summary>
	/// 校验Token
	/// </summary>
	/// <param name="token">密码Hash</param>
	/// <returns></returns>
	public static Results<Ok, BadRequest<ErrorResponse>> VerifyToken(string token)
	{
		if (File.Exists(AppConsts.AccessTokenFilePath))
		{
			if (File.ReadAllText(AppConsts.AccessTokenFilePath).ToLower() != token.ToLower())
			{
				return TypedResults.BadRequest(new ErrorResponse
				{
					Code = HttpStatusCode.BadRequest,
					Msg = "密码不匹配"
				});
			}
			return TypedResults.Ok();
		}
		return TypedResults.BadRequest(new ErrorResponse
		{
			Code = HttpStatusCode.BadRequest,
			Msg = "密码未启用"
		});
	}
}
