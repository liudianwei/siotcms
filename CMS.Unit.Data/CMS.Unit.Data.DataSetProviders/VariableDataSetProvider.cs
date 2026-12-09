using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Framework.Variable;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Data.DataSetProviders;

public abstract class VariableDataSetProvider : IDataSetProvider
{
	private readonly IVarTagRepository _tagRepository;

	protected readonly Dictionary<string, VariableInfo> VarMap = new Dictionary<string, VariableInfo>();

	public abstract string Key { get; }

	public abstract string Name { get; }

	public abstract int Order { get; set; }

	public abstract IEnumerable<ProviderOperationType> Operations { get; }

	protected Func<string, VariableInfo> GetVar => (string x) =>
	{
		switch (x)
		{
		case "_time":
		case "-1":
		case "记录时间":
			return new VariableInfo
			{
				Name = x,
				DataType = VariableDataType.DateTime,
				Type = VariableType.None
			};
		default:
			return VarMap[x];
		}
	};

	protected VariableDataSetProvider(IVarTagRepository tagRepository)
	{
		_tagRepository = tagRepository;
	}

	public Task<IEnumerable<DataSetNode>> GetDataTableTreeAsync()
	{
		return Task.FromResult((IEnumerable<DataSetNode>)new List<DataSetNode>());
	}

	public Task<IEnumerable<DataFieldDto>> GetDataFieldsAsync(string dataSetId)
	{
		return Task.FromResult((IEnumerable<DataFieldDto>)new List<DataFieldDto>());
	}

	public async Task<MigratorTypeInfo> GetMigratorTypeInfoAsync(GetDataRequest request)
	{
		return await GetMigratorTypeInfoFromHistoryAsync(request);
	}

	public Task<IEnumerable<IDictionary<string, object?>>?> QueryOriginalAsync(string dataSetId, int limit, int skip = 0)
	{
		throw new NotSupportedException();
	}

	public abstract Task<GetDataResultBack?> QueryDataAsync(GetDataRequest request, Action<MigratorTypeInfo, QueryExecuteContext>? action = null, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId);

	public abstract Task<WebQueryMulityResult> QueryMulityAsync(MultipleQueryRequest multipleQuery);

	public abstract Task<QueryColumnResult?> QueryColumnAsync(string dataSetId, string fieldName, int? limit, bool distinct);

	public Task<IEnumerable<IDictionary<string, string?>>> SelectAsync(GetDataRequest request)
	{
		throw new NotSupportedException();
	}

	public Task<int> InsertAsync(string dataSetId, IDictionary<string, string?> data)
	{
		throw new NotSupportedException();
	}

	public Task<int> UpdateAsync(UpdateRequest request)
	{
		throw new NotSupportedException();
	}

	public Task<int> DeleteAsync(GetDataRequest request)
	{
		throw new NotSupportedException();
	}

	protected async Task<VariableInfo?> FindTagAsync(int id)
	{
		return (await _tagRepository.AsQueryable().FirstOrDefaultAsync((VarTag x) => x.Id == id))?.ToInfo();
	}

	protected async Task FindVarsAsync(IEnumerable<string> fields)
	{
		foreach (string item in fields)
		{
			if (!VarMap.ContainsKey(item) && int.TryParse(item, out var result))
			{
				VariableInfo variableInfo = await FindTagAsync(result);
				if (variableInfo != null)
				{
					VarMap.Add(item, variableInfo);
					VarMap.Add(variableInfo.Name, variableInfo);
				}
			}
		}
	}

	protected async Task<MigratorTypeInfo> GetMigratorTypeInfoFromHistoryAsync(GetDataRequest request)
	{
		List<string> refNames = new List<string>();
		refNames.AddRange(request.Measures.Select((SaveDataConfigMeasure x) => x.FieldName));
		refNames.AddRange(request.Dimensions.Select((DimensionConfig x) => x.FieldName));
		refNames.AddRange(GetFilterNames(request.Filters));
		List<MigratorFieldInfo> infos = new List<MigratorFieldInfo>();
		await FindVarsAsync(refNames.Distinct());
		foreach (string item2 in refNames.Distinct())
		{
			if (VarMap.TryGetValue(item2, out VariableInfo value))
			{
				infos.Add(new MigratorFieldInfo(value.Id.ToString(), value.Name, FieldType.Unknow, HandleType.Unknow));
			}
		}
		return new MigratorTypeInfo(infos);
		IEnumerable<string> GetFilterNames(List<GetDataRequestFilters> filter)
		{
			if (filter != null && filter.Count != 0)
			{
				foreach (GetDataRequestFilters item in request.Filters)
				{
					yield return item.FieldName;
					if (item.InnerFilters != null && item.InnerFilters.Count != 0)
					{
						foreach (string filterName in GetFilterNames(item.InnerFilters))
						{
							yield return filterName;
						}
					}
				}
			}
		}
	}

	protected void ReplaceName(GetDataRequest request)
	{
		foreach (SaveDataConfigMeasure measure in request.Measures)
		{
			measure.Id = measure.FieldName;
			if (int.TryParse(measure.Id, out var result))
			{
				VariableInfo result2 = FindTagAsync(result).GetAwaiter().GetResult();
				if (result2 != null)
				{
					measure.FieldName = result2.Name;
				}
			}
		}
	}
}
