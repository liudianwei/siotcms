using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Repository.Abstractions;

namespace CMS.Unit.DataConfig;

public class DataConfigService : IDataConfigService
{
	private readonly IFolderRepository _folderRepository;

	private readonly IFilingTableRepository _filingTableRepository;

	private readonly IAggregateTableRepository _aggregateTableRepository;

	private static readonly Regex _regex = new Regex("[`~!@#$%^&*()\\-+=<>?:\"{}|,.\\/;'\\\\[\\]·~！@#￥%……&*（）——\\-+={}|《》？：“”【】、；‘'，。、]");

	private static readonly Regex _numberRegex = new Regex("^\\d");

	public DataConfigService(IFolderRepository folderRepository, IFilingTableRepository filingTableRepository, IAggregateTableRepository aggregateTableRepository)
	{
		_folderRepository = folderRepository;
		_filingTableRepository = filingTableRepository;
		_aggregateTableRepository = aggregateTableRepository;
	}

	public async Task ReorderAsync(Guid parentId, Guid? exceptChildId = null, int? insertedNum = null)
	{
		IEnumerable<Folder> enumerable = ((!exceptChildId.HasValue) ? (await _folderRepository.FindChildrenAsync(parentId)) : (await _folderRepository.FindChildrenAsync(parentId)).Where((Folder o) =>
		{
			Guid id = o.Id;
			Guid? guid = exceptChildId;
			return id != guid;
		}));
		IEnumerable<Folder> folders = enumerable;
		IEnumerable<FilingTable> enumerable2 = ((!exceptChildId.HasValue) ? (await _filingTableRepository.GetFilingTablesAsync(parentId)) : (await _filingTableRepository.GetFilingTablesAsync(parentId)).Where((FilingTable o) =>
		{
			Guid id = o.Id;
			Guid? guid = exceptChildId;
			return id != guid;
		}));
		IEnumerable<FilingTable> filingTables = enumerable2;
		IEnumerable<AggregateTable> enumerable3 = ((!exceptChildId.HasValue) ? (await _aggregateTableRepository.GetAggregateTablesAsync(parentId)) : (await _aggregateTableRepository.GetAggregateTablesAsync(parentId)).Where((AggregateTable o) =>
		{
			Guid id = o.Id;
			Guid? guid = exceptChildId;
			return id != guid;
		}));
		IEnumerable<AggregateTable> aggregateTables = enumerable3;
		Dictionary<Guid, int> dictionary = folders.ToDictionary((Folder k) => k.Id, (Folder v) => v.Sort);
		Dictionary<Guid, int> dictionary2 = filingTables.ToDictionary((FilingTable k) => k.Id, (FilingTable v) => v.Sort);
		Dictionary<Guid, int> dictionary3 = aggregateTables.ToDictionary((AggregateTable k) => k.Id, (AggregateTable v) => v.Sort);
		Dictionary<Guid, int> dictionary4 = (from o in dictionary.Concat(dictionary2).Concat(dictionary3)
			orderby o.Value
			select o).ToDictionary((KeyValuePair<Guid, int> k) => k.Key, (KeyValuePair<Guid, int> v) => v.Value);
		int num = 0;
		foreach (Guid key in dictionary4.Keys)
		{
			num++;
			if (insertedNum.HasValue && num == insertedNum.Value)
			{
				num++;
			}
			if (dictionary4[key] != num)
			{
				dictionary4[key] = num;
			}
			else
			{
				dictionary4.Remove(key);
			}
		}
		foreach (Guid item in dictionary4.Keys)
		{
			if (dictionary.ContainsKey(item))
			{
				folders.First((Folder x) => x.Id == item).Sort = dictionary4[item];
			}
			else if (dictionary2.ContainsKey(item))
			{
				filingTables.First((FilingTable x) => x.Id == item).Sort = dictionary4[item];
			}
			else if (dictionary3.ContainsKey(item))
			{
				aggregateTables.First((AggregateTable x) => x.Id == item).Sort = dictionary4[item];
			}
		}
		await _folderRepository.UpdateRangeAsync(folders);
		await _filingTableRepository.UpdateRangeAsync(filingTables);
		await _aggregateTableRepository.UpdateRangeAsync(aggregateTables);
	}

	public bool MatchedSpecialCharacters(string str)
	{
		return _regex.IsMatch(str);
	}

	public bool MatchedNumberHead(string str)
	{
		return _numberRegex.IsMatch(str);
	}

	public bool MatchedFunction(string str)
	{
		if (string.IsNullOrWhiteSpace(str))
		{
			return false;
		}
		if ((from o in ProcessingMethods.GetInfos()
			select o.Name).Contains(str))
		{
			return true;
		}
		return false;
	}
}
