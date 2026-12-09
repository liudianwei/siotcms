using System;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Browser;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Data.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserBehaviorAnalysisController : ControllerBase
{
	private readonly IUserBehaviorAnalysisRecorder _recorder;

	public UserBehaviorAnalysisController(IUserBehaviorAnalysisRecorder recorder)
	{
		_recorder = recorder ?? throw new ArgumentNullException("recorder");
	}

	[HttpPost]
	public IActionResult WriteLog(UserBehaviorAnalysisLog line)
	{
		_recorder.WriteLog(line);
		return Ok();
	}
}
