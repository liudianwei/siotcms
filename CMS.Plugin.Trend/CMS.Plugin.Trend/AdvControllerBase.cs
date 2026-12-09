using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Trend;

[ApiController]
[TypeFilter(typeof(ExceptionFilter))]
[Route("api/v{version:apiVersion}/trend/[controller]")]
public class AdvControllerBase : ControllerBase
{
}
