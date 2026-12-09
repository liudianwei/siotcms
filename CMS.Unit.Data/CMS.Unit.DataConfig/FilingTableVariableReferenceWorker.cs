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

public class FilingTableVariableReferenceWorker : IVariableReferenceWorker
{
	private const string 数据模块 = "数据模块";

	private const string 归档表触发配置 = "归档表触发配置";

	private const string 归档表字段配置 = "归档表字段配置";

	private readonly IFilingTableService _filingTableService;

	private readonly IFilingTableRepository _filingTableRepository;

	public FilingTableVariableReferenceWorker(IFilingTableService filingTableService, IFilingTableRepository filingTableRepository)
	{
		_filingTableService = filingTableService ?? throw new ArgumentNullException("filingTableService");
		_filingTableRepository = filingTableRepository ?? throw new ArgumentNullException("filingTableRepository");
	}

	public string GetModuleName()
	{
		return "数据模块";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { "归档表触发配置", "归档表字段配置" };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		List<FilingTable> allTable = (await _filingTableService.GetFilingTablesAsync()).ToList();
		return (await FindFieldConfigReference(allTable, variablenNames)).Concat(await FindTriggerConfigReference(allTable, variablenNames)).ToList();
	}

	public async Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		List<FilingTable> allTable = (await _filingTableService.GetFilingTablesAsync()).ToList();
		await RedirectTriggerConfigReference(allTable, variablenNamePairs);
		await RedirectFieldConfigReference(allTable, variablenNamePairs);
	}

	private async Task<List<VariableReferenceRecord>> FindFieldConfigReference(List<FilingTable> allTable, List<string> variablenNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		foreach (FilingTable table in allTable)
		{
			(await _filingTableService.GetFilingTableFieldsAsync(table.Id, queryHeader: false)).ForEach((FilingTableField f) =>
			{
				variablenNames.ForEach((string variablenName) =>
				{
					if (f.AssociatedVariable == variablenName)
					{
						result.Add(new VariableReferenceRecord
						{
							Key = variablenName,
							ModuleName = "数据模块",
							GroupName = table.Name,
							Type = "归档表字段配置",
							LocationDescription = f.FieldName
						});
					}
				});
			});
		}
		return result;
	}

	private async Task<List<VariableReferenceRecord>> FindTriggerConfigReference(List<FilingTable> allTable, List<string> variablenNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		foreach (FilingTable table in allTable)
		{
			(await _filingTableService.GetFilingTableTriggersAsync(table.Id)).ForEach((FilingTableTrigger tg) =>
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
								Type = "归档表触发配置",
								LocationDescription = GetLocationDescription(tg)
							});
						}
					});
				}
			});
		}
		return result;
	}

	private string GetLocationDescription(FilingTableTrigger tg)
	{
		return tg.TriggerType switch
		{
			TriggerType.字段触发 => "字段触发 - 同时满足条件", 
			TriggerType.定时触发 => "定时触发 - 同时满足条件", 
			TriggerType.变量触发 => "变量触发 - 触发动作", 
			_ => string.Empty, 
		};
	}

	private async Task RedirectFieldConfigReference(List<FilingTable> allTable, Dictionary<string, string> variablenNamePairs)
	{
		List<FilingTableField> matchTabelField = new List<FilingTableField>();
		foreach (KeyValuePair<string, string> kv in variablenNamePairs)
		{
			foreach (FilingTable item in allTable)
			{
				(await _filingTableService.GetFilingTableFieldsAsync(item.Id, queryHeader: false)).ForEach((FilingTableField f) =>
				{
					if (f.AssociatedVariable == kv.Key)
					{
						f.AssociatedVariable = kv.Value;
						matchTabelField.Add(f);
					}
				});
			}
		}
		await _filingTableRepository.UpdateFilingTableFieldsAsync(matchTabelField);
	}

	private async Task RedirectTriggerConfigReference(List<FilingTable> allTable, Dictionary<string, string> variablenNamePairs)
	{
		List<FilingTableTrigger> matchTableTrigger = new List<FilingTableTrigger>();
		foreach (FilingTable item in allTable)
		{
			(await _filingTableService.GetFilingTableTriggersAsync(item.Id)).ForEach((FilingTableTrigger tg) =>
			{
				bool isUpdate = false;
				variablenNamePairs.ToList().ForEach((KeyValuePair<string, string> kv) =>
				{
					if (TriggerExpressionHelper.ContainsVariable(tg.Condition, kv.Key))
					{
						tg.Condition = TriggerExpressionHelper.ReplaceVariables(tg.Condition, kv.Key, kv.Value);
						isUpdate = true;
					}
					if (isUpdate)
					{
						matchTableTrigger.Add(tg);
					}
				});
			});
		}
		await _filingTableRepository.UpdateFilingTableTriggersAsync(matchTableTrigger);
	}
}
