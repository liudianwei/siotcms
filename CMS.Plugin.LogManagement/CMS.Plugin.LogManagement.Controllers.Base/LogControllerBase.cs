using CMS.Framework.AOP.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.LogManagement.Controllers.Base;

[ApiController]
[ApiVersion("1.0")]
[TypeFilter(typeof(LogExceptionAsyncFilterAttribute))]
[TypeFilter(typeof(CMSArgumentExceptionFilterAttribute))]
[Authorize]
public class LogControllerBase : ControllerBase
{
}
