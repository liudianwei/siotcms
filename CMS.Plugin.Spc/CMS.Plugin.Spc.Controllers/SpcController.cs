using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Spc.Abstractions.Services;
using CMS.Unit.Spc.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Spc.Controllers;

/// <summary>
/// SPC控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class SpcController : ControllerBase
{
	private readonly ISpcService _spcService;

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="spcService">SPC服务</param>
	public SpcController(ISpcService spcService)
	{
		_spcService = spcService;
	}

	/// <summary>
	/// 能力直方图分析
	/// </summary>
	/// <param name="request">请求参数</param>
	/// <returns>IActionResult</returns>
	[HttpPost("capability-histogram")]
	[ProducesResponseType(typeof(IEnumerable<CapabilityHistogramDto>), 200)]
	public async Task<IActionResult> AbilityAnalyze([FromBody] SpcRequest request)
	{
		return Ok(await _spcService.AnalyzeCapabilityHistogramAsync(request));
	}

	/// <summary>
	/// 控制图分析
	/// </summary>
	/// <param name="request">请求参数</param>
	/// <returns>IActionResult</returns>
	[HttpPost("control-chart")]
	[ProducesResponseType(typeof(ControlChartDto), 200)]
	public async Task<IActionResult> ControlChart([FromBody] SpcRequest request)
	{
		return Ok(await _spcService.AnalyzeControlChartAsync(request));
	}

	/// <summary>
	/// 运行图分析
	/// </summary>
	/// <param name="request">请求参数</param>
	/// <returns>IActionResult</returns>
	[HttpPost("run-chart")]
	[ProducesResponseType(typeof(XyAxisDto), 200)]
	public async Task<IActionResult> RunChart([FromBody] SpcRequest request)
	{
		return Ok(await _spcService.AnalyzeRunChartAsync(request));
	}

	/// <summary>
	/// 样本分布图分析
	/// </summary>
	/// <param name="request">请求参数</param>
	/// <returns>IActionResult</returns>
	[HttpPost("sample-distribution-plot")]
	[ProducesResponseType(typeof(XyAxisDto), 200)]
	public async Task<IActionResult> SampleDistributionPlot([FromBody] SpcRequest request)
	{
		return Ok(await _spcService.AnalyzeSampleDistributionAsync(request));
	}

	/// <summary>
	/// 正态概率图分析
	/// </summary>
	/// <param name="request">请求参数</param>
	/// <returns>IActionResult</returns>
	[HttpPost("normal-probability-plot")]
	[ProducesResponseType(typeof(NormalProbabilityDto), 200)]
	public async Task<IActionResult> NormalProbabilityPlot([FromBody] SpcRequest request)
	{
		return Ok(await _spcService.AnalyzeNormalProbabilityAsync(request));
	}

	/// <summary>
	/// 能力区间图分析
	/// </summary>
	/// <param name="request">请求参数</param>
	/// <returns>IActionResult</returns>
	[HttpPost("capability-interval-chart")]
	[ProducesResponseType(typeof(CapabilityIntervalDto), 200)]
	public async Task<IActionResult> CapabilityIntervalChart([FromBody] SpcRequest request)
	{
		return Ok(await _spcService.AnalyzeCapabilityIntervalAsync(request));
	}

	/// <summary>
	/// 区间图分析
	/// </summary>
	/// <param name="request">请求参数</param>
	/// <returns>IActionResult</returns>
	[HttpPost("interval-chart")]
	public async Task<IActionResult> IntervalChart([FromBody] GetProviderDataRequest request)
	{
		return Ok(await _spcService.AnalyzeIntervalChartAsync(request));
	}
}
