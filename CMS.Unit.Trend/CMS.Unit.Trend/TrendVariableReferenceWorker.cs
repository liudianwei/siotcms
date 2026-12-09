using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Attributes;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;

namespace CMS.Unit.Trend;

public class TrendVariableReferenceWorker : IVariableReferenceWorker
{
	private const string _moduleName = "趋势配置";

	private const string _curveGroup = "曲线组";

	private const string _curve = "曲线配置";

	private const string _businessLabel = "业务标签";

	private readonly ICurveGroupRepository _curveGroupRepository;

	private readonly ICurveRepository _curveRepository;

	private readonly ICurveBusinessLabelRepository _curveBusinessLabelRepository;

	public TrendVariableReferenceWorker(ICurveGroupRepository curveGroupRepository, ICurveRepository curveRepository, ICurveBusinessLabelRepository curveBusinessLabelRepository)
	{
		_curveGroupRepository = curveGroupRepository ?? throw new ArgumentNullException("curveGroupRepository");
		_curveRepository = curveRepository ?? throw new ArgumentNullException("curveRepository");
		_curveBusinessLabelRepository = curveBusinessLabelRepository ?? throw new ArgumentNullException("curveBusinessLabelRepository");
	}

	public string GetModuleName()
	{
		return "趋势配置";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { "曲线组", "曲线配置", "业务标签" };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		IEnumerable<CurveGroup> allCurveGroups = await _curveGroupRepository.GetAllAsync();
		IEnumerable<Curve> allCurves = await _curveRepository.GetAllAsync();
		IEnumerable<CurveBusinessLabel> curveBusinessLabels = await _curveBusinessLabelRepository.GetAllAsync();
		foreach (string variableName in variablenNames)
		{
			(List<CurveGroup> CurveGroups, List<Curve> Curves, List<CurveBusinessLabel> CurveBusinessLabels) curve = GetCurve(variableName, allCurveGroups, allCurves, curveBusinessLabels);
			IEnumerable<VariableReferenceRecord> first = curve.CurveGroups.Select((CurveGroup e) => new VariableReferenceRecord
			{
				Key = variableName,
				ModuleName = GetModuleName(),
				GroupName = e.Name,
				Type = "曲线组",
				LocationDescription = e.Name
			});
			IEnumerable<VariableReferenceRecord> second = curve.Curves.Select((Curve e) => new VariableReferenceRecord
			{
				Key = variableName,
				ModuleName = GetModuleName(),
				GroupName = (allCurveGroups.FirstOrDefault((CurveGroup f) => f.Id == e.CurveGroupId)?.Name ?? string.Empty),
				Type = "曲线配置",
				LocationDescription = e.Name
			});
			IEnumerable<VariableReferenceRecord> second2 = curve.CurveBusinessLabels.Select((CurveBusinessLabel e) => new VariableReferenceRecord
			{
				Key = variableName,
				ModuleName = GetModuleName(),
				GroupName = (allCurveGroups.FirstOrDefault((CurveGroup f) => f.Id == e.CurveGroupId)?.Name ?? string.Empty),
				Type = "业务标签",
				LocationDescription = e.Name
			});
			result.AddRange(first.Concat(second).Concat(second2));
		}
		return result;
	}

	[Transactional]
	public async Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		IEnumerable<CurveGroup> allCurveGroups = await _curveGroupRepository.GetAllAsync();
		IEnumerable<Curve> allCurves = await _curveRepository.GetAllAsync();
		IEnumerable<CurveBusinessLabel> allCurveBussinessLabels = await _curveBusinessLabelRepository.GetAllAsync();
		foreach (KeyValuePair<string, string> kv in variablenNamePairs)
		{
			(List<CurveGroup> CurveGroups, List<Curve> Curves, List<CurveBusinessLabel> CurveBusinessLabels) curve = GetCurve(kv.Key, allCurveGroups, allCurves, allCurveBussinessLabels);
			curve.CurveGroups.ForEach((CurveGroup e) =>
			{
				if (e.RealTimeRenderSignal == kv.Key)
				{
					e.RealTimeRenderSignal = kv.Value;
				}
				if (e.RealTimeClearSignal == kv.Key)
				{
					e.RealTimeClearSignal = kv.Value;
				}
			});
			await _curveGroupRepository.UpdateRangeAsync(curve.CurveGroups);
			curve.Curves.ForEach((Curve e) =>
			{
				e.TagName = kv.Value;
			});
			await _curveRepository.UpdateRangeAsync(curve.Curves);
			curve.CurveBusinessLabels.ForEach((CurveBusinessLabel e) =>
			{
				e.TagName = kv.Value;
			});
			await _curveBusinessLabelRepository.UpdateRangeAsync(curve.CurveBusinessLabels);
		}
	}

	private (List<CurveGroup> CurveGroups, List<Curve> Curves, List<CurveBusinessLabel> CurveBusinessLabels) GetCurve(string variableName, IEnumerable<CurveGroup> curveGroups, IEnumerable<Curve> curves, IEnumerable<CurveBusinessLabel> curveBusinessLabels)
	{
		List<CurveGroup> item = curveGroups.Where((CurveGroup e) => e.RealTimeRenderSignal == variableName || e.RealTimeClearSignal == variableName).ToList();
		List<Curve> item2 = curves.Where((Curve e) => e.TagName == variableName).ToList();
		List<CurveBusinessLabel> item3 = curveBusinessLabels.Where((CurveBusinessLabel e) => e.TagName == variableName).ToList();
		return (CurveGroups: item, Curves: item2, CurveBusinessLabels: item3);
	}
}
