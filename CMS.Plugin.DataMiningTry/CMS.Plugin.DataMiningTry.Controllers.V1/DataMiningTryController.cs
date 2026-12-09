using CMS.Plugin.DataMiningTry.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.DataMiningTry.Controllers.V1;

[AllowAnonymous]
[ApiController]
[Route("api/v{version:apiVersion}/dataminingtry")]
[ApiVersion("1.0")]
public class DataMiningTryController : ControllerBase
{
	private readonly IDataMiningStore dataMiningStore;

	private readonly DataMiningManager dataMiningManager;

	public DataMiningTryController(IDataMiningStore dataMiningStore, DataMiningManager dataMiningManager)
	{
		this.dataMiningStore = dataMiningStore;
		this.dataMiningManager = dataMiningManager;
	}

	[HttpPost("Start")]
	public IActionResult Start([FromBody] DataMiningSessionConfig config)
	{
		DataMiningSession dataMiningSession = dataMiningManager.CreateSession(config);
		return Ok(dataMiningSession.Id);
	}

	[HttpPost("Stop")]
	public IActionResult Stop(string sessionId, bool store)
	{
		MiningRecordModel value = dataMiningManager.RemoveSession(sessionId, store ? dataMiningStore : null);
		return Ok(value);
	}

	[HttpGet("All")]
	public IActionResult All()
	{
		string[] value = dataMiningStore.All();
		return Ok(value);
	}

	[HttpGet("Clear")]
	public IActionResult Clear()
	{
		dataMiningStore.Clear();
		return Ok();
	}

	[HttpGet("Read")]
	public IActionResult Read([FromQuery] string sessionId)
	{
		MiningRecordModel value = dataMiningStore.Read(sessionId);
		return Ok(value);
	}

	[HttpGet("Analysis")]
	public IActionResult Analysis([FromQuery] string sessionId, [FromQuery] decimal stept)
	{
		MiningRecordModel miningRecordModel = dataMiningStore.Read(sessionId);
		return Ok((miningRecordModel != null) ? miningRecordModel.Analysis(stept) : null);
	}
}
