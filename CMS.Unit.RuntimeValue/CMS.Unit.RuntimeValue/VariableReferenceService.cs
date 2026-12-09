using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue;

public class VariableReferenceService : IVariableReferenceService
{
	private readonly ILogger _logger;

	private readonly IEnumerable<IVariableReferenceWorker> _variableReferenceWorkers;

	public VariableReferenceService(IEnumerable<IVariableReferenceWorker> variableReferenceWorkers, ILogger<VariableReferenceService> logger)
	{
		_variableReferenceWorkers = variableReferenceWorkers ?? throw new ArgumentNullException("variableReferenceWorkers");
		_logger = logger;
	}

	public List<string> GetModuleNameList()
	{
		return _variableReferenceWorkers.Select((IVariableReferenceWorker p) => p.GetModuleName()).Distinct().ToList();
	}

	public List<VariableReferenceTypeItem> GetReferenceTypeList()
	{
		List<VariableReferenceTypeItem> result = new List<VariableReferenceTypeItem>();
		_variableReferenceWorkers.ToList().ForEach((IVariableReferenceWorker p) =>
		{
			string module = p.GetModuleName();
			p.GetReferenceTypeList().ForEach((string t) =>
			{
				result.Add(new VariableReferenceTypeItem
				{
					Module = module,
					Type = t
				});
			});
		});
		return result;
	}

	public Task<List<VariableReferenceRecord>> FindVariableReference(string variablenName)
	{
		return FindVariableReferenceBatch(new List<string> { variablenName });
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReferenceBatch(List<string> variablenNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		if (variablenNames.Count == 0)
		{
			return result;
		}
		_logger.LogTrace($"FindVariableReference Count:{variablenNames.Count}");
		Stopwatch time = new Stopwatch();
		foreach (IVariableReferenceWorker item in _variableReferenceWorkers)
		{
			time.Restart();
			List<VariableReferenceRecord> list = result;
			list.AddRange(await item.FindVariableReference(variablenNames));
			time.Stop();
			_logger.LogTrace($"FindVariableReference:{item.GetType().Name},{time.ElapsedMilliseconds}ms");
		}
		return result;
	}

	public Task RedirectVariableReference(string oldVariableName, string newVariableName)
	{
		return RedirectVariableReferenceBatch(new Dictionary<string, string> { { oldVariableName, newVariableName } });
	}

	public async Task RedirectVariableReferenceBatch(Dictionary<string, string> variablenNamePairs)
	{
		if (variablenNamePairs.Count == 0)
		{
			return;
		}
		_logger.LogTrace($"RedirectVariableReference Count:{variablenNamePairs.Count}");
		Stopwatch time = new Stopwatch();
		foreach (IVariableReferenceWorker item in _variableReferenceWorkers)
		{
			time.Restart();
			await item.RedirectVariableReference(variablenNamePairs);
			time.Stop();
			_logger.LogTrace($"RedirectVariableReference:{item.GetType().Name},{time.ElapsedMilliseconds}ms");
		}
	}
}
