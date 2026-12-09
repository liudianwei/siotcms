using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models.Enums;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Data.DataSetProviders;

public class DataSetProviderFactory : IDataSetProviderFactory
{
	private static readonly string[] ReservedKeys = new string[4] { "data", "realtime", "history", "connection" };

	private readonly List<IDataSetProvider> _providers;

	private readonly ILogger<DataSetProviderFactory> _logger;

	public DataSetProviderFactory(IEnumerable<IDataSetProvider> providers, ILogger<DataSetProviderFactory> logger)
	{
		_providers = GetCleanProviders(providers);
		_logger = logger;
	}

	public IDataSetProvider GetProvider(string? key, string dataSetId)
	{
		return GetInnerProvider(key, dataSetId);
	}

	public IEnumerable<DataSetProviderDto> GetProviderDtos()
	{
		return _providers.Select((IDataSetProvider p) => new DataSetProviderDto
		{
			Id = p.Key,
			Name = p.Name,
			Operations = p.Operations
		}).ToList();
	}

	public async Task<IEnumerable<DataSetNode>> GetDataSetTreeAsync(string? key = null)
	{
		return await GetInnerProvider(key).GetDataTableTreeAsync();
	}

	public async Task<IEnumerable<DataFieldDto>> GetDataFieldsAsync(string? key, string dataSetId)
	{
		return await GetInnerProvider(key, dataSetId).GetDataFieldsAsync(dataSetId);
	}

	public async Task<MigratorTypeInfo> GetMigratorTypeInfoAsync(GetProviderDataRequest request)
	{
		return await GetInnerProvider(request.ProviderKey, request.DataSetId).GetMigratorTypeInfoAsync(request);
	}

	public async Task<IEnumerable<IDictionary<string, object?>>?> QueryOriginalAsync(string? key, string dataSetId, int limit, int skip = 0)
	{
		return await GetInnerProvider(key, dataSetId).QueryOriginalAsync(dataSetId, limit, skip);
	}

	public async Task<GetDataResultBack?> QueryDataAsync(GetProviderDataRequest request, Action<MigratorTypeInfo, QueryExecuteContext>? action = null, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId)
	{
		return await GetInnerProvider(request.ProviderKey, request.DataSetId, ProviderOperationType.DiagramQuery).QueryDataAsync(request, action, replyNameMode);
	}

	public async Task<WebQueryMulityResult> QueryMulityAsync(ProviderMultipleQueryRequest multipleQuery)
	{
		string text = multipleQuery.Selects.FirstOrDefault()?.DataSetId;
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("request");
		}
		return await GetInnerProvider(multipleQuery.ProviderKey, text, ProviderOperationType.Report).QueryMulityAsync(multipleQuery);
	}

	public async Task<QueryColumnResult?> QueryColumnAsync(string? key, string tableId, string fieldName, int? limit, bool distinct)
	{
		return await GetInnerProvider(key, tableId, ProviderOperationType.DiagramQuery).QueryColumnAsync(tableId, fieldName, limit, distinct);
	}

	public async Task<IEnumerable<IDictionary<string, string?>>> SelectAsync(GetProviderDataRequest request)
	{
		return await GetInnerProvider(request.ProviderKey, request.DataSetId, ProviderOperationType.EventAction).SelectAsync(request);
	}

	public async Task<int> InsertAsync(string? key, string dataSetId, IDictionary<string, string?> data)
	{
		return await GetInnerProvider(key, dataSetId, ProviderOperationType.EventAction).InsertAsync(dataSetId, data);
	}

	public async Task<int> UpdateAsync(UpdateProviderRequest request)
	{
		return await GetInnerProvider(request.ProviderKey, request.Request.DataSetId, ProviderOperationType.EventAction).UpdateAsync(request);
	}

	public async Task<int> DeleteAsync(GetProviderDataRequest request)
	{
		return await GetInnerProvider(request.ProviderKey, request.DataSetId, ProviderOperationType.EventAction).DeleteAsync(request);
	}

	private IDataSetProvider GetInnerProvider(string? key, ProviderOperationType? operation = null)
	{
		string providerKey = key;
		if (string.IsNullOrWhiteSpace(providerKey))
		{
			providerKey = "data";
		}
		IDataSetProvider dataSetProvider = _providers.FirstOrDefault((IDataSetProvider p) => p.Key.Equals(providerKey, StringComparison.OrdinalIgnoreCase));
		if (dataSetProvider == null)
		{
			_logger.LogError("未找到数据表提供者 {ProviderKey}", providerKey);
			throw new KeyNotFoundException(key);
		}
		if (operation.HasValue && dataSetProvider.Operations.All((ProviderOperationType o) => o != operation))
		{
			throw new NotSupportedException($"数据集提供者 {dataSetProvider.Name} 不支持 {operation.ToString()} 操作");
		}
		return dataSetProvider;
	}

	private IDataSetProvider GetInnerProvider(string? key, string tableId, ProviderOperationType? operation = null)
	{
		string key2 = key;
		if (string.IsNullOrWhiteSpace(key))
		{
			long result;
			if (SpecialDatasetName.IsHistory(tableId))
			{
				key2 = "history";
			}
			else if (SpecialDatasetName.IsRealTime(tableId))
			{
				key2 = "realtime";
			}
			else if (long.TryParse(tableId, out result))
			{
				key2 = "connection";
			}
		}
		return GetInnerProvider(key2, operation);
	}

	private List<IDataSetProvider> GetCleanProviders(IEnumerable<IDataSetProvider> providers)
	{
		List<IDataSetProvider> list = new List<IDataSetProvider>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (IDataSetProvider provider in providers)
		{
			if (IsPedestalProvider(provider))
			{
				list.Add(provider);
				continue;
			}
			if (string.IsNullOrWhiteSpace(provider.Key))
			{
				_logger.LogWarning("数据表提供者 {ProviderName} 的 Key 不能为空", provider.Name);
				continue;
			}
			if (Enumerable.Contains(ReservedKeys, provider.Key.ToLowerInvariant()))
			{
				_logger.LogWarning("数据表提供者 {ProviderName} 的 Key {Key} 是保留关键字，不能使用", provider.Name, provider.Key);
				continue;
			}
			if (!hashSet.Add(provider.Key))
			{
				_logger.LogWarning("数据表提供者 {ProviderName} 的 Key {Key} 已经存在，不能重复使用", provider.Name, provider.Key);
				continue;
			}
			if (provider.Order < 1)
			{
				provider.Order = 1;
			}
			list.Add(provider);
		}
		return list.OrderBy((IDataSetProvider p) => p.Order).ToList();
	}

	private bool IsPedestalProvider(IDataSetProvider provider)
	{
		Assembly assembly = provider.GetType().Assembly;
		if (assembly.FullName == null)
		{
			return false;
		}
		if (assembly.FullName.StartsWith("CMS.Unit."))
		{
			return true;
		}
		return false;
	}
}
