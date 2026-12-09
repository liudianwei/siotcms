using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace CMS.Supervisor.Api;

public static class UpdateApi
{
	private static UpdateTaskResponse? _updateProgress;

	private static Task? _updateTask;

	private static CancellationTokenSource? _updateTaskCancellationTokenSource;

	public static IEndpointRouteBuilder MapUpdateApi(this IEndpointRouteBuilder app)
	{
		RouteGroupBuilder endpoints = app.MapGroup("/update").WithTags("Update").RequireAuthorization();
		endpoints.MapGet("/check/testnewest", new Func<Ok<UpdateCheckResponse>>(UpdateTest));
		endpoints.MapGet("/check", new Func<Ok<UpdateCheckResponse>>(UpdateCheck));
		endpoints.MapPost("/start", new Func<Ok>(UpdateStart));
		endpoints.MapPost("/cancel", new Func<Ok>(UpdateCancel));
		endpoints.MapGet("/status", new Func<Ok<UpdateTaskResponse>>(UpdateStatus));
		endpoints.MapPost("/upload", new Func<IFormFile, Task<Results<Ok<UploadUpdatePackageResponse>, BadRequest<ErrorResponse>>>>(UploadPackage)).DisableAntiforgery();
		return app;
	}

	/// <summary>
	/// 上传离线更新包（zip）
	/// </summary>
	public static async Task<Results<Ok<UploadUpdatePackageResponse>, BadRequest<ErrorResponse>>> UploadPackage(IFormFile updateFile)
	{
		if (updateFile == null)
		{
			return TypedResults.BadRequest(ErrorResponse.BadRequest(LanguageManager.Instance.Root["Updater:Api:UploadNoFile", Array.Empty<object>()]));
		}
		if (!string.Equals(Path.GetExtension(updateFile.FileName), ".zip", StringComparison.OrdinalIgnoreCase))
		{
			return TypedResults.BadRequest(new ErrorResponse
			{
				Code = HttpStatusCode.BadRequest,
				Msg = LanguageManager.Instance.Root["Updater:Api:InvalidFileType", Array.Empty<object>()]
			});
		}
		string text = Path.Combine(AppContext.BaseDirectory, "temp");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string fileName = Path.GetFileName(updateFile.FileName);
		string finalFileName = (fileName.StartsWith("cms", StringComparison.OrdinalIgnoreCase) ? fileName : ("CMS-" + fileName));
		string path = Path.Combine(text, finalFileName);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		await using (FileStream stream = File.OpenWrite(path))
		{
			await updateFile.CopyToAsync(stream);
		}
		return TypedResults.Ok(new UploadUpdatePackageResponse
		{
			FileName = finalFileName,
			Size = updateFile.Length
		});
	}

	/// <summary>
	/// 更新检测（测试专用，返回已是最新提示，后续不保留）
	/// </summary>
	/// <returns></returns>
	public static Ok<UpdateCheckResponse> UpdateTest()
	{
		return TypedResults.Ok(new UpdateCheckResponse
		{
			Content = "当前软件版本已是最新版本"
		});
	}

	/// <summary>
	/// 更新检测
	/// </summary>
	/// <returns></returns>
	public static Ok<UpdateCheckResponse> UpdateCheck()
	{
		return TypedResults.Ok(new UpdateCheckResponse
		{
			Updateable = true,
			Content = "<html>\r\n<head>\r\n    <header>\r\n        <style>\r\n            * {\r\n                color: white;\r\n            }\r\n        </style>\r\n    </header>\r\n</head>\r\n<body style=\"margin: 0;\">\r\n    <style>\r\n        * {\r\n            color: white;\r\n            line-height: 27px;\r\n        }\r\n\r\n        .content {\r\n            color: #C6C6C6\r\n        }\r\n    </style>\r\n<div style=\"margin: 20px 0 0 0\"><span style=\"vertical-align: middle;\">V2.6.0版本说明 </span><img style=\"height:20px\"\r\n    src=\"https://alipic.lanhuapp.com/psh4wrbxoo1fhzqjiz6s3fcecadne7fuc7f604a982-3602-481b-b61e-8d6c1b24a0eb\"></img>\r\n</div>\r\n    <div style=\"margin: 20px 0 0 5px;\">2024-01-08</div>\r\n    <div class=\"content\" style=\"margin:10px 10px 0 5px;\">\r\n        【优化】数采升级，大幅提升数据采集下发的通讯效率及系统稳定性<br />【新增】远程运维，支持通过云萃VPN工具建立连接通道，实现PLC程序远程修改下发<br />【新增】IO变量静态仿真，支持在PLC离线状态下预调试工程<br />【新增】组件自定义参数，主要用于设备物模型的数据传递，提高重复画面组态效率<br />【新增】互联数据库\"断点缓存”，即连接断开期间将未成功更新的数据缓存，并在连接恢复时重新发送<br />【新增】支持印度尼西亚系统语言，并可自定义语言包、翻译系统文本导入使用<br />【优化】软件在线更新，交互体验更流畅<br />【优化】组件名称自动增序且唯一，以便快速识别组件<br />【优化】组件样式动作，支持更细致的样式控制<br />【优化】事件动作交互配置，体验更加合理高效<br />【优化】事件逻辑控制，可通过\"情形判断”和\"如果...否则”，快速配置多种条件情形，即if...else与switch...case<br />【优化】变量和报警事件，支持自动初始化，提高配置效率<br />【优化】事件异常标记，帮助用户快速定位至问题事件<br />【修复】已知问题<br />\r\n    </div>\r\n</body>\r\n</html>"
		});
	}

	/// <summary>
	/// 开始更新
	/// </summary>
	/// <returns></returns>
	public static Ok UpdateStart()
	{
		_updateProgress = new UpdateTaskResponse();
		if (_updateTaskCancellationTokenSource != null)
		{
			_updateTaskCancellationTokenSource.Cancel();
		}
		_updateTaskCancellationTokenSource = new CancellationTokenSource();
		_updateTask = Task.Run(async () =>
		{
			DateTime startTime = DateTime.Now;
			while ((DateTime.Now - startTime).TotalSeconds < 30.0 && !_updateTaskCancellationTokenSource.IsCancellationRequested)
			{
				await Task.Delay(1000);
				if (_updateProgress != null)
				{
					_updateProgress.Progress++;
				}
			}
			if (_updateProgress != null && !_updateTaskCancellationTokenSource.IsCancellationRequested)
			{
				_updateProgress.Progress = 100;
				_updateProgress.Finished = true;
			}
		}, _updateTaskCancellationTokenSource.Token);
		return TypedResults.Ok();
	}

	/// <summary>
	/// 取消更新
	/// </summary>
	/// <returns></returns>
	public static Ok UpdateCancel()
	{
		if (_updateTaskCancellationTokenSource != null)
		{
			_updateTaskCancellationTokenSource.Cancel();
		}
		_updateTask = null;
		_updateProgress = null;
		return TypedResults.Ok();
	}

	/// <summary>
	/// 更新进度查询
	/// </summary>
	/// <returns></returns>
	public static Ok<UpdateTaskResponse> UpdateStatus()
	{
		if (_updateProgress == null)
		{
			return TypedResults.Ok(new UpdateTaskResponse());
		}
		return TypedResults.Ok(_updateProgress);
	}
}
