using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Repository.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.Connection;

public class ConnectionVariableReferenceWorker : IVariableReferenceWorker
{
	private const string ModuleName = "集成互联";

	private const string FilterTypeName = "筛选";

	private const string MappingTypeName = "映射关系";

	private const string CloudVariableTypeName = "云变量";

	private readonly IConnectionItemRepository _connectionItemRepository;

	private readonly ITableItemRepository _tableItemRepository;

	private readonly ICloudVariableItemRepository _cloudVariableItemRepository;

	public ConnectionVariableReferenceWorker(IConnectionItemRepository connectionItemRepository, ITableItemRepository tableItemRepository, ICloudVariableItemRepository cloudVariableItemRepository)
	{
		_connectionItemRepository = connectionItemRepository;
		_tableItemRepository = tableItemRepository;
		_cloudVariableItemRepository = cloudVariableItemRepository;
	}

	public string GetModuleName()
	{
		return "集成互联";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { "筛选", "映射关系", "云变量" };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		IEnumerable<ConnectionItem> allConnectionItem = await _connectionItemRepository.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<TableItem> enumerable = await _tableItemRepository.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<VariableReferenceRecord> results = new List<VariableReferenceRecord>();
		foreach (TableItem tableItem in enumerable)
		{
			foreach (string variablenName in variablenNames)
			{
				if (tableItem.Detail != null)
				{
					string groupName = allConnectionItem.FirstOrDefault((ConnectionItem o) => o.Id == tableItem.ConnectionItemId)?.Name ?? string.Empty;
					string name = tableItem.Name;
					ICollection<ICollection<TableItemDetailFilter>>? filters = tableItem.Detail.Filters;
					if (filters != null && filters.Any((ICollection<TableItemDetailFilter> o) => o.Any((TableItemDetailFilter p) => p.IsVariable && variablenName.Equals(p.Operand))))
					{
						results.Add(new VariableReferenceRecord
						{
							Key = variablenName,
							ModuleName = "集成互联",
							GroupName = groupName,
							Type = "筛选",
							LocationDescription = name
						});
					}
					if (tableItem.Detail.Mapping?.IoMappings?.Any((TableItemDetailIOMapping o) => variablenName.Equals(o.RelativeVariable)) == true || tableItem.Detail.Mapping?.InnerMappings?.Any((TableItemDetailInnerMapping o) => variablenName.Equals(o.RelativeVariable)) == true || tableItem.Detail.Mapping?.SystemMappings?.Any((TableItemDetailSystemMapping o) => variablenName.Equals(o.RelativeVariable)) == true)
					{
						results.Add(new VariableReferenceRecord
						{
							Key = variablenName,
							ModuleName = "集成互联",
							GroupName = groupName,
							Type = "映射关系",
							LocationDescription = name
						});
					}
				}
			}
		}
		return results.Concat(await FindCloudVariableReference(allConnectionItem, variablenNames).ConfigureAwait(continueOnCapturedContext: false)).ToList();
	}

	public async Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		IEnumerable<TableItem> enumerable = await _tableItemRepository.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false);
		foreach (TableItem item in enumerable)
		{
			foreach (KeyValuePair<string, string> variablenNamePair in variablenNamePairs)
			{
				if (item.Detail == null)
				{
					continue;
				}
				if (item.Detail.Filters != null)
				{
					foreach (ICollection<TableItemDetailFilter> filter in item.Detail.Filters)
					{
						foreach (TableItemDetailFilter item2 in filter)
						{
							if (item2.IsVariable && variablenNamePair.Key.Equals(item2.Operand))
							{
								item2.Operand = variablenNamePair.Value;
							}
						}
					}
				}
				if (item.Detail.Mapping?.IoMappings != null)
				{
					foreach (TableItemDetailIOMapping ioMapping in item.Detail.Mapping.IoMappings)
					{
						if (variablenNamePair.Key.Equals(ioMapping.RelativeVariable))
						{
							ioMapping.RelativeVariable = variablenNamePair.Value;
						}
					}
				}
				if (item.Detail.Mapping?.InnerMappings != null)
				{
					foreach (TableItemDetailInnerMapping innerMapping in item.Detail.Mapping.InnerMappings)
					{
						if (variablenNamePair.Key.Equals(innerMapping.RelativeVariable))
						{
							innerMapping.RelativeVariable = variablenNamePair.Value;
						}
					}
				}
				if (item.Detail.Mapping?.SystemMappings == null)
				{
					continue;
				}
				foreach (TableItemDetailSystemMapping systemMapping in item.Detail.Mapping.SystemMappings)
				{
					if (variablenNamePair.Key.Equals(systemMapping.RelativeVariable))
					{
						systemMapping.RelativeVariable = variablenNamePair.Value;
					}
				}
			}
		}
		await _tableItemRepository.UpdateRangeAsync(enumerable).ConfigureAwait(continueOnCapturedContext: false);
		await RedirectCloudVariableReference(variablenNamePairs).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<List<VariableReferenceRecord>> FindCloudVariableReference(IEnumerable<ConnectionItem> allConnectionItem, List<string> variablenNames)
	{
		List<CloudVariableItem> allCloudVariable = _cloudVariableItemRepository.GetAllAsync().Result.ToList();
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		variablenNames.ForEach((string variablenName) =>
		{
			allCloudVariable.ForEach((CloudVariableItem t) =>
			{
				if (t.VariableName == variablenName)
				{
					string groupName = allConnectionItem.FirstOrDefault((ConnectionItem o) => o.Id == t.ConnectionItemId)?.Name ?? string.Empty;
					result.Add(new VariableReferenceRecord
					{
						Key = variablenName,
						ModuleName = "集成互联",
						GroupName = groupName,
						Type = "云变量",
						LocationDescription = t.CouldName
					});
				}
			});
		});
		return result;
	}

	public async Task RedirectCloudVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		List<CloudVariableItem> allItem = _cloudVariableItemRepository.GetAllAsync().Result.ToList();
		variablenNamePairs.ToList().ForEach((KeyValuePair<string, string> kv) =>
		{
			allItem.ForEach((CloudVariableItem f) =>
			{
				if (f.VariableName == kv.Key)
				{
					f.VariableName = kv.Value;
				}
			});
		});
		await _cloudVariableItemRepository.UpdateRangeAsync(allItem).ConfigureAwait(continueOnCapturedContext: false);
	}
}
