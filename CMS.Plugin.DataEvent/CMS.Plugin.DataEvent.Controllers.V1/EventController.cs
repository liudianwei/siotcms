using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Unit.StaticStore;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DataEvent.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class EventController : ControllerBase
{
	private const string DefaultKey = "default";

	private readonly EventStoreService<ConfigDbContext> eventStoreService;

	public EventController(EventStoreService<ConfigDbContext> eventStoreService)
	{
		this.eventStoreService = eventStoreService;
	}

	[HttpPost("addorupdate")]
	public async Task<IActionResult> AddOrUpdate([FromBody] string value)
	{
		await eventStoreService.AddOrUpdateAsync("default", value);
		return Ok();
	}

	[HttpGet("get")]
	public async Task<IActionResult> Get()
	{
		return Ok(await eventStoreService.GetAsync("default"));
	}

	[HttpPost("delete")]
	public async Task<IActionResult> Delete()
	{
		return Ok(await eventStoreService.DeleteAsync("default"));
	}
}
