using System;
using System.Threading.Tasks;
using CMS.Framework.Exceptions;
using CMS.Framework.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CMS.Framework.AOP.Filters;

public class CMSArgumentExceptionFilterAttribute : Attribute, IAsyncExceptionFilter, IFilterMetadata
{
	public Task OnExceptionAsync(ExceptionContext context)
	{
		if (!context.ExceptionHandled && context.Exception is CMSArgumentException)
		{
			CMSArgumentException ex = (CMSArgumentException)context.Exception;
			context.HttpContext.Response.StatusCode = 400;
			context.Result = new JsonResult(new ErrorInfo
			{
				Code = context.HttpContext.Response.StatusCode,
				Msg = ex.Message,
				Exception = null
			});
			context.ExceptionHandled = true;
		}
		return Task.CompletedTask;
	}
}
