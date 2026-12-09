using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.DataConfig;

public class AggregateTableVariableReferenceWorker : IVariableReferenceWorker
{
	private const string 数据模块 = "数据模块";

	private const string 聚合表触发配置 = "聚合表触发配置";

	private readonly IAggregateTableService _aggregateTableService;

	private readonly IAggregateTableRepository _aggregateTableRepository;

	public AggregateTableVariableReferenceWorker(IAggregateTableService aggregateTableService, IAggregateTableRepository aggregateTableRepository)
	{
		_aggregateTableService = aggregateTableService ?? throw new ArgumentNullException("aggregateTableService");
		_aggregateTableRepository = aggregateTableRepository ?? throw new ArgumentNullException("aggregateTableRepository");
	}

	public string GetModuleName()
	{
		return "数据模块";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { "聚合表触发配置" };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		List<AggregateTable> allTable = (await _aggregateTableService.GetAggregateTablesAsync()).ToList();
		return await FindTriggerConfigReference(allTable, variablenNames);
	}

	public async Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		List<AggregateTable> allTable = (await _aggregateTableService.GetAggregateTablesAsync()).ToList();
		await RedirectTriggerConfigReference(allTable, variablenNamePairs);
	}

	private async Task<List<VariableReferenceRecord>> FindTriggerConfigReference(List<AggregateTable> allTable, List<string> variablenNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		foreach (AggregateTable table in allTable)
		{
			(await _aggregateTableService.GetAggregateTableTriggersAsync(table.Id)).ForEach((AggregateTableTrigger tg) =>
			{
				if (!string.IsNullOrWhiteSpace(tg.Condition))
				{
					variablenNames.ForEach((string variablenName) =>
					{
						if (TriggerExpressionHelper.ContainsVariable(tg.Condition, variablenName))
						{
							result.Add(new VariableReferenceRecord
							{
								Key = variablenName,
								ModuleName = "数据模块",
								GroupName = table.Name,
								Type = "聚合表触发配置",
								LocationDescription = GetLocationDescription(tg)
							});
						}
					});
				}
			});
		}
		return result;
	}

	private string GetLocationDescription(AggregateTableTrigger tg)
	{
		return tg.TriggerType switch
		{
			TriggerType.字段触发 => "字段触发 - 同时满足条件", 
			TriggerType.定时触发 => "定时触发 - 同时满足条件", 
			TriggerType.变量触发 => "变量触发 - 触发动作", 
			_ => string.Empty, 
		};
	}

	private async Task RedirectTriggerConfigReference(List<AggregateTable> allTable, Dictionary<string, string> variablenNamePairs)
	{
		List<AggregateTableTrigger> matchTableTrigger = new List<AggregateTableTrigger>();
		foreach (AggregateTable item in allTable)
		{
			(await _aggregateTableService.GetAggregateTableTriggersAsync(item.Id)).ForEach((AggregateTableTrigger tg) =>
			{
				bool isUpdate = false;
				variablenNamePairs.ToList().ForEach((KeyValuePair<string, string> kv) =>
				{
					if (TriggerExpressionHelper.ContainsVariable(tg.Condition, kv.Key))
					{
						tg.Condition = TriggerExpressionHelper.ReplaceVariables(tg.Condition, kv.Key, kv.Value);
						isUpdate = true;
					}
				});
				if (isUpdate)
				{
					matchTableTrigger.Add(tg);
				}
			});
		}
		await _aggregateTableRepository.UpdateFilingTableTriggersAsync(matchTableTrigger);
	}
}
