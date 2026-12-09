using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;

namespace CMS.Unit.DataConfig;

public class FolderService : IFolderService
{
	private readonly IFolderRepository _folderRepository;

	private readonly IFilingTableRepository _filingTableRepository;

	private readonly IAggregateTableRepository _aggregateTableRepository;

	private readonly IFilingTableService _filingTableService;

	private readonly IAggregateTableService _aggregateTableService;

	private readonly IDataConfigService _dataConfigService;

	public FolderService(IFolderRepository folderRepository, IFilingTableRepository filingTableRepository, IAggregateTableRepository aggregateTableRepository, IFilingTableService filingTableService, IAggregateTableService aggregateTableService, IDataConfigService dataConfigService)
	{
		_folderRepository = folderRepository;
		_filingTableRepository = filingTableRepository;
		_aggregateTableRepository = aggregateTableRepository;
		_filingTableService = filingTableService;
		_aggregateTableService = aggregateTableService;
		_dataConfigService = dataConfigService;
	}

	public async Task<IEnumerable<Folder>> GetFoldersAsync()
	{
		return await _folderRepository.GetAllAsync();
	}

	public async Task<List<Folder>> GetFolderChildrenAsync(Guid id)
	{
		return await _folderRepository.FindChildrenAsync(id);
	}

	public async Task<List<Guid>> DeleteFolderAsync(Guid id)
	{
		return await DeleteFolderRecursionAsync(id);
	}

	public async Task<Folder?> RenameFolderAsync(Guid id, string name)
	{
		Folder folder = await _folderRepository.FindAsync(id);
		if (folder != null)
		{
			folder.Name = name;
			await _folderRepository.UpdateAsync(folder);
		}
		return folder;
	}

	public async Task<Folder> AddFolderAsync(Guid parentId, string name, int sort, Action<Folder>? settings = null)
	{
		Folder folderParent = await _folderRepository.FindAsync(parentId);
		if (parentId != Guid.Empty && folderParent == null)
		{
			throw new Exception("Parent folder is not found!");
		}
		await _dataConfigService.ReorderAsync(parentId, null, sort);
		Folder folder = new Folder
		{
			Id = Guid.NewGuid(),
			Name = name,
			Level = ((folderParent != null) ? (folderParent.Level + 1) : 0),
			ParentId = parentId,
			CreateDateTime = DateTime.Now,
			Sort = sort
		};
		settings?.Invoke(folder);
		await _folderRepository.AddAsync(folder);
		return folder;
	}

	public async Task<Folder?> CreateReplicasAsync(Guid folderId)
	{
		return await CreateReplicasRecursionAsync(folderId);
	}

	public async Task Sort(NodeType nodeType, Guid id, int sort, Guid? parentId = null)
	{
		if (parentId.HasValue && parentId == id)
		{
			return;
		}
		switch (nodeType)
		{
		case NodeType.Folder:
		{
			Folder folder = await _folderRepository.FindAsync(id);
			if (folder == null)
			{
				break;
			}
			if (parentId.HasValue)
			{
				bool loop = false;
				for (Folder parentFolder = await _folderRepository.FindAsync(parentId.Value); parentFolder != null; parentFolder = await _folderRepository.FindAsync(parentFolder.ParentId))
				{
					if (parentFolder.Id == id)
					{
						loop = true;
						break;
					}
				}
				if (loop)
				{
					Folder parentFolder = await _folderRepository.FindAsync(parentId.Value);
					if (parentFolder != null)
					{
						parentFolder.ParentId = folder.ParentId;
						parentFolder.Sort = folder.Sort;
						folder.ParentId = parentId.Value;
						await _dataConfigService.ReorderAsync(folder.ParentId, folder.Id, sort);
						folder.Sort = sort;
						await _folderRepository.UpdateRangeAsync(new Folder[2] { parentFolder, folder });
					}
				}
				else
				{
					Guid prevParentId = folder.ParentId;
					folder.ParentId = parentId.Value;
					await _dataConfigService.ReorderAsync(folder.ParentId, folder.Id, sort);
					folder.Sort = sort;
					await _folderRepository.UpdateAsync(folder);
					await _dataConfigService.ReorderAsync(prevParentId);
				}
			}
			else
			{
				await _dataConfigService.ReorderAsync(folder.ParentId, folder.Id, sort);
				folder.Sort = sort;
				await _folderRepository.UpdateAsync(folder);
			}
			break;
		}
		case NodeType.FilingTable:
		case NodeType.Business:
		{
			FilingTable filingTable = await _filingTableRepository.FindAsync(id);
			if (filingTable != null)
			{
				if (parentId.HasValue)
				{
					filingTable.FolderId = parentId.Value;
				}
				await _dataConfigService.ReorderAsync(filingTable.FolderId, filingTable.Id, sort);
				filingTable.Sort = sort;
				await _filingTableRepository.UpdateAsync(filingTable);
			}
			break;
		}
		case NodeType.AggregateTable:
		{
			AggregateTable aggregateTable = await _aggregateTableRepository.FindAsync(id);
			if (aggregateTable != null)
			{
				if (parentId.HasValue)
				{
					aggregateTable.FolderId = parentId.Value;
				}
				await _dataConfigService.ReorderAsync(aggregateTable.FolderId, aggregateTable.Id, sort);
				aggregateTable.Sort = sort;
				await _aggregateTableRepository.UpdateAsync(aggregateTable);
			}
			break;
		}
		}
	}

	private async Task<List<Guid>> DeleteFolderRecursionAsync(Guid folderId, int iteration = 0)
	{
		List<Guid> deleted = new List<Guid>();
		if (iteration > 5)
		{
			return deleted;
		}
		Folder folder = await _folderRepository.FindAsync(folderId);
		if (folder != null)
		{
			foreach (Folder item in await _folderRepository.FindChildrenAsync(folderId))
			{
				IEnumerable<Guid> first = deleted;
				deleted = first.Concat(await DeleteFolderRecursionAsync(item.Id, iteration + 1)).ToList();
			}
			foreach (FilingTable item2 in await _filingTableService.GetFilingTablesAsync(folder.Id))
			{
				IEnumerable<Guid> first = deleted;
				deleted = first.Concat(await _filingTableService.DeleteFilingTableAsync(item2)).ToList();
			}
			deleted.Add(folder.Id);
			await _folderRepository.DeleteAsync(folder);
		}
		return deleted;
	}

	private async Task<Folder?> CreateReplicasRecursionAsync(Guid folderId, Guid? parentId = null, int iteration = 0)
	{
		if (iteration > 5)
		{
			return null;
		}
		Folder folder = await _folderRepository.FindAsync(folderId);
		if (folder == null)
		{
			throw new Exception("Folder is not found!");
		}
		List<FilingTable> filingTables = await _filingTableService.GetFilingTablesAsync(folderId);
		List<AggregateTable> aggregateTables = await _aggregateTableService.GetAggregateTablesAsync(folderId);
		Folder folder2 = new Folder
		{
			Id = Guid.NewGuid(),
			CreateDateTime = DateTime.Now
		};
		Folder folder3 = folder2;
		folder3.Name = await GeneReplicasNameAsync(folder.Name);
		folder2.Level = folder.Level;
		folder2.ParentId = parentId ?? folder.ParentId;
		folder2.OperationMode = folder.OperationMode;
		folder2.OperationTypes = folder.OperationTypes;
		Folder replicasFolder = folder2;
		await _folderRepository.AddAsync(replicasFolder);
		foreach (FilingTable item in filingTables)
		{
			await _filingTableService.CreateReplicasAsync(item.Id, replicasFolder.Id);
		}
		foreach (AggregateTable item2 in aggregateTables)
		{
			await _aggregateTableService.CreateReplicasAsync(item2.Id, replicasFolder.Id);
		}
		foreach (Folder item3 in await _folderRepository.FindChildrenAsync(folder.Id))
		{
			await CreateReplicasRecursionAsync(item3.Id, replicasFolder.Id, iteration + 1);
		}
		return replicasFolder;
	}

	private async Task<string> GeneReplicasNameAsync(string folderName)
	{
		int num = folderName.LastIndexOf('-');
		string text = folderName;
		int result = num + 1;
		string text2 = text.Substring(result, folderName.Length - result);
		if (num > 0 && text2.Length == 4 && int.TryParse(text2, out result))
		{
			folderName = folderName.Substring(0, num);
		}
		IEnumerable<string> source = (await _folderRepository.GetFoldersFuzzyAsync(folderName)).Select((Folder o) => o.Name);
		int num2 = 1;
		string text3 = folderName + "-" + num2.ToString().PadLeft(4, '0');
		while (num2 < 10000 && source.Contains(text3))
		{
			num2++;
			text3 = folderName + "-" + num2.ToString().PadLeft(4, '0');
		}
		return text3;
	}
}
