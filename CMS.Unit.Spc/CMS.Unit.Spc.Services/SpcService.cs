using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Extensions.Variable;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Core.Services;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Spc.Abstractions.Services;
using CMS.Unit.Spc.Calculators;
using CMS.Unit.Spc.Calculators.AbilityAnalyzes;
using CMS.Unit.Spc.Calculators.ControlChartAnalyzes;
using CMS.Unit.Spc.Helpers;
using CMS.Unit.Spc.Models.Dtos;
using CMS.Unit.Spc.Models.Enums;
using MathNet.Numerics.Statistics;
using Microsoft.Extensions.Logging;
using Quartz.Util;

namespace CMS.Unit.Spc.Services;

public class SpcService : ISpcService
{
	private readonly IDataSetProviderFactory _queryService;

	private readonly VariableService _variableService;

	private readonly ILogger<SpcService> _logger;

	public SpcService(IDataSetProviderFactory queryService, VariableService variableService, ILogger<SpcService> logger)
	{
		_queryService = queryService;
		_variableService = variableService;
		_logger = logger;
	}

	public async Task<CapabilityHistogramDto> AnalyzeCapabilityHistogramAsync(SpcRequest request)
	{
		DataFormats dataFormat = GetDataFormat(request);
		SPCDataDto spcData = await GetDataAsync(request);
		int value = request.Spc.SubGroupCapacity.Value;
		if (value > 25)
		{
			request.Spc.SubGroupCapacity = 25;
		}
		BasicAbilityAnalyzeCalculator calculator;
		if ((value == 1 && spcData.Datas.Count < 2) || (value > 1 && spcData.Datas.Count < value))
		{
			calculator = new EmptyAbilityAnalyzeCalculator();
			await WriteCapability(calculator, request.OutputVariables);
			return ToCapabilityHistogramDto(calculator.DistributionPlot, dataFormat);
		}
		calculator = GetAbilityCalculator(request.Spc, spcData.Datas);
		await WriteCapability(calculator, request.OutputVariables);
		CapabilityHistogramDto capabilityHistogramDto = ToCapabilityHistogramDto(calculator.DistributionPlot, dataFormat);
		capabilityHistogramDto.Copy(spcData);
		return capabilityHistogramDto;
	}

	public async Task<ControlChartDto> AnalyzeControlChartAsync(SpcRequest request)
	{
		ControlChartDto dto = new ControlChartDto();
		SPCDataDto spcData = await GetDataAsync(request);
		int value = request.Spc.SubGroupCapacity.Value;
		if ((value == 1 && spcData.Datas.Count < 2) || (value > 1 && spcData.Datas.Count < value))
		{
			await WriteControlChart(dto, request.OutputVariables);
			return dto;
		}
		ControlChartType? controlChartType = request.Spc.ControlChartType;
		if (!controlChartType.HasValue)
		{
			controlChartType = ((value == 1) ? ControlChartType.I : ControlChartType.Xbar);
		}
		DataFormats dataFormat = GetDataFormat(request);
		BasicChartCalculator chartCalculator = GetChartCalculator(request.Spc, spcData.Datas);
		switch (controlChartType.Value)
		{
		case ControlChartType.I:
			dto.UCL = chartCalculator.UCLx;
			dto.CL = chartCalculator.Mean;
			dto.LCL = chartCalculator.LCLx;
			dto.XAxis = Enumerable.Range(1, spcData.Datas.Count).Select((Func<int, double>)((int x) => x)).ToList();
			foreach (double data in spcData.Datas)
			{
				dto.YAxis.Add(FormatDecimalPlaces(data, dataFormat));
			}
			break;
		case ControlChartType.MR:
			dto.UCL = chartCalculator.UCLmrs;
			dto.CL = chartCalculator.MRSMean;
			dto.LCL = chartCalculator.LCLmrs;
			dto.XAxis = Enumerable.Range(1, spcData.Datas.Count).Select((Func<int, double>)((int x) => x)).ToList();
			dto.YAxis.Add(null);
			foreach (double mRSRange in chartCalculator.MRSRanges)
			{
				dto.YAxis.Add(FormatDecimalPlaces(mRSRange, dataFormat));
			}
			break;
		case ControlChartType.Xbar:
			dto.UCL = chartCalculator.UCLx;
			dto.CL = chartCalculator.Mean;
			dto.LCL = chartCalculator.LCLx;
			dto.XAxis = Enumerable.Range(1, chartCalculator.SubgroupMeans.Count).Select((Func<int, double>)((int x) => x)).ToList();
			foreach (double subgroupMean in chartCalculator.SubgroupMeans)
			{
				dto.YAxis.Add(FormatDecimalPlaces(subgroupMean, dataFormat));
			}
			break;
		case ControlChartType.RS:
			dto.UCL = chartCalculator.UCLmrs;
			dto.CL = chartCalculator.MRSMean;
			dto.LCL = chartCalculator.LCLmrs;
			dto.XAxis = Enumerable.Range(1, chartCalculator.SubgroupMeans.Count).Select((Func<int, double>)((int x) => x)).ToList();
			foreach (double mRSRange2 in chartCalculator.MRSRanges)
			{
				dto.YAxis.Add(FormatDecimalPlaces(mRSRange2, dataFormat));
			}
			break;
		}
		await WriteControlChart(dto, request.OutputVariables);
		dto.Copy(spcData);
		return dto;
	}

	public async Task<XyAxisDto> AnalyzeRunChartAsync(SpcRequest request)
	{
		XyAxisDto dto = new XyAxisDto();
		SPCDataDto sPCDataDto = await GetDataAsync(request);
		DataFormats dataFormat = GetDataFormat(request);
		for (int i = 0; i < sPCDataDto.Datas.Count; i++)
		{
			dto.XAxis.Add(i + 1);
			dto.YAxis.Add(FormatDecimalPlaces(sPCDataDto.Datas[i], dataFormat));
		}
		dto.Copy(sPCDataDto);
		return dto;
	}

	public async Task<XyAxisDto> AnalyzeSampleDistributionAsync(SpcRequest request)
	{
		XyAxisDto dto = new XyAxisDto();
		SPCDataDto sPCDataDto = await GetDataAsync(request);
		if (sPCDataDto.Datas.Count < request.Spc.SubGroupCapacity.Value)
		{
			return dto;
		}
		DataFormats dataFormat = GetDataFormat(request);
		List<List<double>> list = SplitGroups(sPCDataDto.Datas, request.Spc.SubGroupCapacity.Value);
		for (int i = 0; i < list.Count; i++)
		{
			foreach (double item in list[i])
			{
				dto.XAxis.Add(i + 1);
				dto.YAxis.Add(FormatDecimalPlaces(item, dataFormat));
			}
		}
		dto.Copy(sPCDataDto);
		return dto;
	}

	public async Task<NormalProbabilityDto> AnalyzeNormalProbabilityAsync(SpcRequest request)
	{
		NormalProbabilityDto dto = new NormalProbabilityDto();
		SPCDataDto spcData = await GetDataAsync(request);
		if (spcData.Datas.Count < 2)
		{
			await WriteNormalProbability(dto, request.OutputVariables);
			return dto;
		}
		NormalProbabilityCalculator normalProbabilityCalculator = new NormalProbabilityCalculator(spcData.Datas);
		if (double.IsNaN(normalProbabilityCalculator.AD))
		{
			normalProbabilityCalculator.AD = 0.0;
		}
		if (double.IsNaN(normalProbabilityCalculator.P))
		{
			normalProbabilityCalculator.P = 0.0;
		}
		DataFormats dataFormat = GetDataFormat(request);
		dto.AD = RoundHelper.Round2(normalProbabilityCalculator.AD);
		dto.P = RoundHelper.Round2(normalProbabilityCalculator.P);
		dto.XAxis = normalProbabilityCalculator.XAxis;
		dto.YAxis = normalProbabilityCalculator.YAxis.Select((double d) => FormatDecimalPlaces(d, dataFormat)).ToList();
		dto.TheoryXAxis = normalProbabilityCalculator.TheoryXAxis;
		dto.LowerXAxis = normalProbabilityCalculator.LowerXAxis;
		dto.UpperXAxis = normalProbabilityCalculator.UpperXAxis;
		await WriteNormalProbability(dto, request.OutputVariables);
		dto.Copy(spcData);
		return dto;
	}

	public async Task<CapabilityIntervalDto> AnalyzeCapabilityIntervalAsync(SpcRequest request)
	{
		CapabilityIntervalDto dto = new CapabilityIntervalDto();
		SPCDataDto spcData = await GetDataAsync(request);
		if (spcData.Datas.Count == 0)
		{
			return dto;
		}
		int? subGroupCapacity = request.Spc.SubGroupCapacity;
		if (subGroupCapacity.Value > 25)
		{
			request.Spc.SubGroupCapacity = 25;
		}
		if ((subGroupCapacity == 1 && spcData.Datas.Count < 2) || (subGroupCapacity > 1 && spcData.Datas.Count < subGroupCapacity))
		{
			return dto;
		}
		BasicAbilityAnalyzeCalculator abilityCalculator = GetAbilityCalculator(request.Spc, spcData.Datas);
		dto.WithinGroup.CL = abilityCalculator.MeanValue;
		dto.WithinGroup.UCL = abilityCalculator.MeanValue + 1.96 * abilityCalculator.WithinGroupStaDev / Math.Sqrt(abilityCalculator.SampleCount);
		dto.WithinGroup.LCL = abilityCalculator.MeanValue - 1.96 * abilityCalculator.WithinGroupStaDev / Math.Sqrt(abilityCalculator.SampleCount);
		dto.Overall.CL = abilityCalculator.MeanValue;
		dto.Overall.UCL = abilityCalculator.MeanValue + 1.96 * abilityCalculator.OverallStaDev / Math.Sqrt(abilityCalculator.SampleCount);
		dto.Overall.LCL = abilityCalculator.MeanValue - 1.96 * abilityCalculator.OverallStaDev / Math.Sqrt(abilityCalculator.SampleCount);
		await WriteCapability(abilityCalculator, request.OutputVariables);
		dto.Copy(spcData);
		return dto;
	}

	private async Task<SPCDataDto> GetDataAsync(SpcRequest request)
	{
		SPCDataDto result = new SPCDataDto();
		if (!request.Spc.SubGroupCapacity.HasValue || request.Spc.SubGroupCapacity.Value < 1)
		{
			request.Spc.SubGroupCapacity = 1;
		}
		bool needReverse = false;
		if (request.SampleNumber.HasValue && request.SampleNumber.Value > 0 && !request.SortField.IsNullOrWhiteSpace())
		{
			needReverse = true;
			request.Measures.Add(new SaveDataConfigMeasure
			{
				FieldName = request.SortField,
				Order = 1,
				Sort = Sorts.Descending,
				Mode = AggregationMode.None
			});
			if (request.Limit > request.SampleNumber)
			{
				request.Limit = request.SampleNumber;
			}
		}
		request.UpdateRange();
		if (!request.WindowNoApplyAllMeasures)
		{
			request.WindowApplyAllMeasure();
		}
		GetDataResultBack getDataResultBack = await _queryService.QueryDataAsync(request, (MigratorTypeInfo _, QueryExecuteContext context) =>
		{
			context.SetDataConverter(new QuerySingleListConverter());
		});
		result.QC = getDataResultBack.QC;
		result.QueryTranslateResults = getDataResultBack.QueryTranslateResults;
		foreach (object item in getDataResultBack.Result)
		{
			if (item != null && double.TryParse(item.ToString(), out var result2))
			{
				result.Datas.Add(result2);
			}
		}
		if (needReverse)
		{
			result.Datas.Reverse();
		}
		return result;
	}

	private DataFormats GetDataFormat(SpcRequest request)
	{
		if (request.Measures == null || request.Measures.Count == 0)
		{
			return DataFormats.Auto;
		}
		return request.Measures[0].DataFormat;
	}

	private BasicAbilityAnalyzeCalculator GetAbilityCalculator(SpcParameters spc, List<double> dataList)
	{
		int value = spc.SubGroupCapacity.Value;
		if (value == 1)
		{
			return new IMRAbilityAnalyzeCalculator(dataList, spc.USL, spc.LSL, spc.TargetValue, 1.0);
		}
		if (value < 9)
		{
			return new XbarRAbilityAnalyzeCalculator(SplitGroups(dataList, value), spc.USL, spc.LSL, spc.TargetValue, value);
		}
		return new XbarSAbilityAnalyzeCalculator(SplitGroups(dataList, value), spc.USL, spc.LSL, spc.TargetValue, value);
	}

	private List<List<double>> SplitGroups(List<double> dataList, int subGroupCapacity)
	{
		List<List<double>> list = new List<List<double>>();
		for (int i = 0; i < dataList.Count; i += subGroupCapacity)
		{
			list.Add(dataList.Skip(i).Take(subGroupCapacity).ToList());
		}
		if (list.Last().Count < subGroupCapacity)
		{
			list.RemoveAt(list.Count - 1);
		}
		return list;
	}

	private async Task WriteCapability(BasicAbilityAnalyzeCalculator calculator, OutputVariables variables)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (!string.IsNullOrWhiteSpace(variables.SampleCount))
		{
			dictionary[variables.SampleCount] = calculator.SampleCount;
		}
		if (!string.IsNullOrWhiteSpace(variables.Mean))
		{
			dictionary[variables.Mean] = calculator.MeanValue;
		}
		if (!string.IsNullOrWhiteSpace(variables.Max))
		{
			dictionary[variables.Max] = calculator.MaxValue;
		}
		if (!string.IsNullOrWhiteSpace(variables.Min))
		{
			dictionary[variables.Min] = calculator.MinValue;
		}
		if (!string.IsNullOrWhiteSpace(variables.WithinGroupStaDev))
		{
			dictionary[variables.WithinGroupStaDev] = calculator.WithinGroupStaDev;
		}
		if (!string.IsNullOrWhiteSpace(variables.OverallStaDev))
		{
			dictionary[variables.OverallStaDev] = calculator.OverallStaDev;
		}
		if (!string.IsNullOrWhiteSpace(variables.Ca))
		{
			AddRoundValueOrDefault(dictionary, variables.Ca, calculator.Ca);
		}
		if (!string.IsNullOrWhiteSpace(variables.Cp))
		{
			AddRoundValueOrDefault(dictionary, variables.Cp, calculator.Cp);
		}
		if (!string.IsNullOrWhiteSpace(variables.CPL))
		{
			AddRoundValueOrDefault(dictionary, variables.CPL, calculator.CPL);
		}
		if (!string.IsNullOrWhiteSpace(variables.CPU))
		{
			AddRoundValueOrDefault(dictionary, variables.CPU, calculator.CPU);
		}
		if (!string.IsNullOrWhiteSpace(variables.Cpk))
		{
			AddRoundValueOrDefault(dictionary, variables.Cpk, calculator.Cpk);
		}
		if (!string.IsNullOrWhiteSpace(variables.WithinGroupPPM))
		{
			if (calculator.WithinGroupPPM.HasValue)
			{
				dictionary[variables.WithinGroupPPM] = RoundHelper.Round0(calculator.WithinGroupPPM.Value);
			}
			else
			{
				dictionary[variables.WithinGroupPPM] = 0;
			}
		}
		if (!string.IsNullOrWhiteSpace(variables.Pp))
		{
			AddRoundValueOrDefault(dictionary, variables.Pp, calculator.Pp);
		}
		if (!string.IsNullOrWhiteSpace(variables.PPL))
		{
			AddRoundValueOrDefault(dictionary, variables.PPL, calculator.PPL);
		}
		if (!string.IsNullOrWhiteSpace(variables.PPU))
		{
			AddRoundValueOrDefault(dictionary, variables.PPU, calculator.PPU);
		}
		if (!string.IsNullOrWhiteSpace(variables.Ppk))
		{
			AddRoundValueOrDefault(dictionary, variables.Ppk, calculator.Ppk);
		}
		if (!string.IsNullOrWhiteSpace(variables.Cpm))
		{
			AddRoundValueOrDefault(dictionary, variables.Cpm, calculator.Cpm);
		}
		if (!string.IsNullOrWhiteSpace(variables.OverallPPM))
		{
			if (calculator.OverallPPM.HasValue)
			{
				dictionary[variables.OverallPPM] = RoundHelper.Round0(calculator.OverallPPM.Value);
			}
			else
			{
				dictionary[variables.OverallPPM] = 0;
			}
		}
		await WriteValues(dictionary, "SPC能力");
	}

	private void AddRoundValueOrDefault(Dictionary<string, object?> values, string key, double? value)
	{
		if (value.HasValue)
		{
			values[key] = RoundHelper.Round2(value.Value);
		}
		else
		{
			values[key] = 0;
		}
	}

	private BasicChartCalculator GetChartCalculator(SpcParameters spc, List<double> dataList)
	{
		int value = spc.SubGroupCapacity.Value;
		if (value == 1)
		{
			return new IMRChartCalculator(dataList);
		}
		if (value < 9)
		{
			return new XbarRChartCalculator(SplitGroups(dataList, value));
		}
		return new XbarSChartCalculator(SplitGroups(dataList, value));
	}

	private string FormatDecimalPlaces(double value, DataFormats format)
	{
		return QueryJsonConverter.AsString(value, format, null);
	}

	private async Task WriteControlChart(ControlChartDto dto, OutputVariables variables)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (!string.IsNullOrWhiteSpace(variables.UCL))
		{
			dictionary[variables.UCL] = dto.UCL;
		}
		if (!string.IsNullOrWhiteSpace(variables.LCL))
		{
			dictionary[variables.LCL] = dto.LCL;
		}
		if (!string.IsNullOrWhiteSpace(variables.CL))
		{
			dictionary[variables.CL] = dto.CL;
		}
		await WriteValues(dictionary, "SPC控制图");
	}

	private async Task WriteNormalProbability(NormalProbabilityDto dto, OutputVariables variables)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (!string.IsNullOrWhiteSpace(variables.AD))
		{
			dictionary[variables.AD] = RoundHelper.Round2(dto.AD);
		}
		if (!string.IsNullOrWhiteSpace(variables.P))
		{
			dictionary[variables.P] = RoundHelper.Round2(dto.P);
		}
		await WriteValues(dictionary, "SPC正态概率图");
	}

	private async Task WriteValues(Dictionary<string, object?> values, string category)
	{
		if (values.Count == 0)
		{
			_logger.LogInformation("{Category}需要发送的变量为空", category);
			return;
		}
		try
		{
			ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await _variableService.WriteValueAsync(values);
			if (_logger.IsEnabled(LogLevel.Information))
			{
				string text = string.Join(", ", values.Select((KeyValuePair<string, object> x) => $"{x.Key}={x.Value}"));
				_logger.LogInformation("{Category}变量已发送[{Code}]：{Content}", category, readWriteResult.Code, text);
			}
		}
		catch (Exception exception)
		{
			string text2 = string.Join(", ", values.Select((KeyValuePair<string, object> x) => $"{x.Key}={x.Value}"));
			_logger.LogError(exception, "{Category}变量发送出错：{Content}", category, text2);
		}
	}

	private CapabilityHistogramDto ToCapabilityHistogramDto(DistributionPlotDto plot, DataFormats format)
	{
		return new CapabilityHistogramDto
		{
			USL = plot.USL,
			LSL = plot.LSL,
			TargetValue = plot.TargetValue,
			XInterval = plot.XInterval,
			XAxis = plot.XAxis,
			DottedLineYAxis = plot.DottedLineYAxis,
			SolidLineYAxis = plot.SolidLineYAxis,
			YAxis = plot.YAxis.Select((double d) => FormatDecimalPlaces(d, format)).ToList()
		};
	}

	public async Task<IDictionary<string, IntervalChartItemDto>> AnalyzeIntervalChartAsync(GetProviderDataRequest request)
	{
		bool hasDimension = request.Dimensions.Length != 0;
		if (hasDimension)
		{
			DimensionConfig dimensionConfig = request.Dimensions[0];
			SaveDataConfigMeasure item = new SaveDataConfigMeasure
			{
				Id = dimensionConfig.Id,
				FieldName = dimensionConfig.FieldName,
				AliasName = dimensionConfig.AliasName,
				Mode = AggregationMode.None
			};
			request.Measures.Add(item);
		}
		request.UpdateRange();
		if (!request.WindowNoApplyAllMeasures)
		{
			request.WindowApplyAllMeasure();
		}
		string[] measureNames = request.Measures.Select((SaveDataConfigMeasure m) => m.FieldName).ToArray();
		GetDataResultBack getDataResultBack = await _queryService.QueryDataAsync(request, (MigratorTypeInfo _, QueryExecuteContext context) =>
		{
			context.SetDataConverter(new QueryDictionaryListConverter(measureNames));
		});
		List<IDictionary<string, object>> list = new List<IDictionary<string, object>>();
		foreach (IDictionary<string, object> item2 in getDataResultBack.Result)
		{
			list.Add(item2);
		}
		Dictionary<string, List<double>> dictionary = ((!hasDimension) ? SplitWithoutDimension(list, measureNames) : SplitWithDimension(list, measureNames));
		Dictionary<string, IntervalChartItemDto> dictionary2 = new Dictionary<string, IntervalChartItemDto>();
		foreach (KeyValuePair<string, List<double>> item3 in dictionary)
		{
			dictionary2[item3.Key] = CalculateInterval(item3.Value);
		}
		return dictionary2;
	}

	private Dictionary<string, List<double>> SplitWithDimension(List<IDictionary<string, object?>> dataList, string[] measureNames)
	{
		string key = measureNames[0];
		string key2 = measureNames[1];
		Dictionary<string, List<double>> dictionary = new Dictionary<string, List<double>>();
		foreach (IDictionary<string, object> data in dataList)
		{
			object obj = data[key];
			string text = data[key2]?.ToString();
			if (text == null)
			{
				text = string.Empty;
			}
			if (double.TryParse(obj?.ToString(), out var result))
			{
				if (!dictionary.ContainsKey(text))
				{
					dictionary[text] = new List<double>();
				}
				dictionary[text].Add(result);
			}
		}
		return dictionary;
	}

	private Dictionary<string, List<double>> SplitWithoutDimension(List<IDictionary<string, object?>> dataList, string[] measureNames)
	{
		Dictionary<string, List<double>> dictionary = new Dictionary<string, List<double>>();
		string[] array = measureNames;
		foreach (string key in array)
		{
			dictionary[key] = new List<double>();
		}
		foreach (IDictionary<string, object> data in dataList)
		{
			array = measureNames;
			foreach (string key2 in array)
			{
				if (double.TryParse(data[key2]?.ToString(), out var result))
				{
					dictionary[key2].Add(result);
				}
			}
		}
		return dictionary;
	}

	private IntervalChartItemDto CalculateInterval(List<double> data)
	{
		IntervalChartItemDto intervalChartItemDto = new IntervalChartItemDto();
		if (data.Count == 0)
		{
			return intervalChartItemDto;
		}
		if (data.Count == 1)
		{
			double lCL = (intervalChartItemDto.UCL = (intervalChartItemDto.CL = data[0]));
			intervalChartItemDto.LCL = lCL;
			return intervalChartItemDto;
		}
		double num3 = data.Average();
		double num4 = data.StandardDeviation();
		double uCL = num3 + 1.96 * num4 / Math.Sqrt(data.Count);
		double lCL2 = num3 - 1.96 * num4 / Math.Sqrt(data.Count);
		intervalChartItemDto.CL = num3;
		intervalChartItemDto.UCL = uCL;
		intervalChartItemDto.LCL = lCL2;
		return intervalChartItemDto;
	}
}
