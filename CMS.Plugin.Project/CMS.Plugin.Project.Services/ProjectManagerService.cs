using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Kata.Copying;
using Ao.Stock.Mirror;
using CMS.Data.Stressing;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Explorer.Plugin.Project.Repositories;
using CMS.Framework.DataPipline;
using CMS.Framework.Repository;
using CMS.Plugin.Project.Models;
using CMS.Project;
using CMS.Project.Abstractions;
using FastBIRe;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Project.Services;

public class ProjectManagerService : IProjectManagerService
{
	private readonly ILogger<ProjectManagerService> _logger;

	private readonly IProjectNodeRepository _nodeRepository;

	private readonly IProjectInfoRepository _infoRepository;

	private readonly IProjectFile _projectFile;

	private readonly IProjectStorage _projectStorage;

	private readonly IDataSourceProvider _dataSourceProvider;

	private readonly IProjectRunner _projectRunner;

	private readonly IProjectUpgradedCache _projectUpgradedCache;

	public ProjectManagerService(IProjectNodeRepository nodeRepository, IProjectInfoRepository infoRepository, IProjectFile projectFile, IProjectStorage projectStorage, IDataSourceProvider dataSourceProvider, ILogger<ProjectManagerService> logger, IProjectRunner projectRunner, IProjectUpgradedCache projectUpgradedCache)
	{
		_nodeRepository = nodeRepository ?? throw new ArgumentNullException("nodeRepository");
		_infoRepository = infoRepository ?? throw new ArgumentNullException("infoRepository");
		_projectFile = projectFile ?? throw new ArgumentNullException("projectFile");
		_projectStorage = projectStorage ?? throw new ArgumentNullException("projectStorage");
		_dataSourceProvider = dataSourceProvider ?? throw new ArgumentNullException("dataSourceProvider");
		_logger = logger ?? throw new ArgumentNullException("logger");
		_projectRunner = projectRunner ?? throw new ArgumentNullException("projectRunner");
		_projectUpgradedCache = projectUpgradedCache ?? throw new ArgumentNullException("projectUpgradedCache");
	}

	public async Task<ProjectFileIDConflictCheckResult> CheckProjectFileIDConflict(string projectFilePath)
	{
		_ = 1;
		try
		{
			if (!File.Exists(projectFilePath))
			{
				throw new Exception("工程文件不存在:" + projectFilePath);
			}
			CMS.Project.Project project = await _projectFile.GetProjectAsync(projectFilePath);
			if (project == null)
			{
				throw new Exception("无效工程文件");
			}
			IEnumerable<CMS.Explorer.Plugin.Project.Models.ProjectInfo> source = await _infoRepository.SearchAsync((CMS.Explorer.Plugin.Project.Models.ProjectInfo p) => p.Identifier == project.Info.Id);
			if (source.Count() > 0)
			{
				return new ProjectFileIDConflictCheckResult
				{
					Result = true,
					ConflictProjectID = source.First().Id
				};
			}
			return new ProjectFileIDConflictCheckResult
			{
				Result = false,
				ConflictProjectID = -1L
			};
		}
		catch (Exception ex)
		{
			throw new Exception("无效工程文件:" + ex.Message);
		}
	}

	public async Task<ProjectNode> CopyProjectNode(ProjectNode projectNode, long rawProjectNodeID, ProjectCopyType copyType)
	{
		await CheckCanCreateNode(projectNode);
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = await _infoRepository.FindAsync(rawProjectNodeID);
		if (projectInfo == null)
		{
			throw new Exception($"工程复制源{rawProjectNodeID}无效");
		}
		return await CopyProject(projectNode, projectInfo.Path, copyType);
	}

	public async Task<ProjectNode> CreateNode(ProjectNode projectNode)
	{
		ProjectNode result = null;
		await CheckCanCreateNode(projectNode);
		switch (projectNode.Type)
		{
		case ProjectNodeType.Directory:
			result = await _nodeRepository.AddAsync(projectNode);
			break;
		case ProjectNodeType.CMS:
			result = await CreateProject(projectNode);
			break;
		case ProjectNodeType.SIoT:
			throw new NotSupportedException();
		}
		return result;
	}

	public async Task DeleteProjectNode(List<long> ids, [FromQuery] bool isDeleteFile)
	{
		foreach (long id in ids)
		{
			CMS.Explorer.Plugin.Project.Models.ProjectInfo info = await _infoRepository.FindAsync(id);
			if (info != null)
			{
				if (isDeleteFile && File.Exists(info.Path))
				{
					File.Delete(info.Path);
				}
				_projectUpgradedCache.Remote(info.Identifier);
				_projectUpgradedCache.SaveCache();
				await _projectStorage.RemoveProjectAsync(info.Identifier);
				await _infoRepository.DeleteAsync(id);
				if (_projectRunner.Current != null && _projectRunner.Current.Info.Id == info.Identifier)
				{
					await _projectRunner.StopAsync();
				}
			}
			await _nodeRepository.DeleteAsync(id);
		}
	}

	public async Task<List<ProjectNodeTreeItem>> GetProjcetNodeTree(long? rootId, string? orderFieldName, bool isOrderByDesc, string? keyWord)
	{
		IQueryable<ProjectNode> source = _nodeRepository.AsQueryable();
		if (!string.IsNullOrEmpty(keyWord))
		{
			source = source.Where((ProjectNode p) => p.Name.Contains(keyWord));
		}
		IOrderedQueryable<ProjectNode> orderQuery = from p in _nodeRepository.AsQueryable()
			orderby p.Type
			select p;
		string text = orderFieldName?.ToLower();
		if (!(text == "updatetime"))
		{
			if (!(text == "name"))
			{
			}
			orderQuery = (isOrderByDesc ? orderQuery.ThenByDescending((ProjectNode p) => p.Name) : orderQuery.ThenBy((ProjectNode p) => p.Name));
		}
		else
		{
			orderQuery = (isOrderByDesc ? orderQuery.ThenByDescending((ProjectNode p) => p.UpdateTime) : orderQuery.ThenBy((ProjectNode p) => p.UpdateTime));
		}
		List<long> matchNodeIDs = (await source.ToListAsync()).Select((ProjectNode p) => p.Id).ToList();
		List<ProjectNodeTreeItem> fullTree = await GetTree(await orderQuery.ToListAsync(), rootId);
		List<ProjectNodeTreeItem> result = null;
		CutTree(fullTree, matchNodeIDs, out var _, ref result);
		return GetTree(result, rootId);
	}

	public async Task<string?> GetPassword(long projectID)
	{
		ProjectNode node = null;
		try
		{
			node = await GetProjectNode(projectID);
			return node.Type switch
			{
				ProjectNodeType.CMS => await _projectFile.GetPasswordAsync(node.Path), 
				_ => throw new NotSupportedException(), 
			};
		}
		catch (Exception obj)
		{
			_logger.LogError($"projdecID:{projectID} node:{node.ToJsonString()} 获取密码时发生异常。{obj.ToJsonString()}");
			return null;
		}
	}

	public async Task<CMS.Project.ProjectInfo?> GetProjectInfo(long projectID)
	{
		ProjectNode node = null;
		try
		{
			node = await GetProjectNode(projectID);
			return node.Type switch
			{
				ProjectNodeType.CMS => await _projectFile.GetProjectInfoAsync(node.Path), 
				_ => throw new NotSupportedException(), 
			};
		}
		catch (Exception obj)
		{
			_logger.LogError($"projdecID:{projectID} node:{node.ToJsonString()} 获取工程信息发生异常。{obj.ToJsonString()}");
			return null;
		}
	}

	public async Task<ProjectNode> GetProjectNode(long nodeID)
	{
		return await _nodeRepository.SingleAsync((ProjectNode p) => p.Id == nodeID);
	}

	public async Task<ProjectNode> ImportLocalProject(string filePath, long? parentID, ImportConflictHandleType importConflictHandleType)
	{
		if (!filePath.EndsWith(".cmsproj"))
		{
			throw new Exception("无效工程路径 " + filePath);
		}
		CMS.Project.Project project = await _projectFile.GetProjectAsync(filePath);
		if (project == null)
		{
			throw new Exception("无效工程路径 " + filePath);
		}
		ProjectNode projectNode = new ProjectNode
		{
			ParentId = parentID,
			Path = project.FilePath,
			Name = project.Name,
			Type = ProjectNodeType.CMS,
			CreateTime = DateTime.Now,
			UpdateTime = DateTime.Now
		};
		CMS.Explorer.Plugin.Project.Models.ProjectInfo sameIDInfo = _infoRepository.AsQueryable().FirstOrDefault((CMS.Explorer.Plugin.Project.Models.ProjectInfo p) => p.Identifier == project.Info.Id);
		ProjectNode result;
		if (sameIDInfo != null)
		{
			if (_projectRunner.Current != null && _projectRunner.Current.Info.Id == project.Info.Id)
			{
				await _projectRunner.StopAsync();
			}
			switch (importConflictHandleType)
			{
			case ImportConflictHandleType.AddAsNewRecord:
			{
				if (sameIDInfo.Path == project.FilePath)
				{
					throw new DuplicateNameException("该工程文件已存在工程列表，工程名：" + sameIDInfo.Name);
				}
				if ((await _infoRepository.SearchAsync((CMS.Explorer.Plugin.Project.Models.ProjectInfo p) => p.Name == projectNode.Name)).Count() > 0)
				{
					ProjectNode projectNode2 = projectNode;
					projectNode2.Name = await GenerateNodeName(projectNode.Name);
				}
				await CheckCanCreateNode(projectNode);
				await _projectFile.GenerateNewProjectIDAsync(projectNode.Path);
				CMS.Project.Project project2 = await _projectFile.GetProjectAsync(projectNode.Path);
				result = await AddNodeRecord(projectNode, project2);
				break;
			}
			case ImportConflictHandleType.Replace_KeepData:
				projectNode.Id = sameIDInfo.Id;
				result = await UpdateProjectNode(projectNode, includeFileOperations: false);
				break;
			case ImportConflictHandleType.Replace_ClearData:
				projectNode.Id = sameIDInfo.Id;
				result = await UpdateProjectNode(projectNode, includeFileOperations: false);
				await ClearProjectRuntimeData(projectNode);
				_projectUpgradedCache.Remote(project.Info.Id);
				_projectUpgradedCache.SaveCache();
				break;
			default:
				throw new NotSupportedException($"不支持的ImportConflictHandleType {importConflictHandleType}");
			}
		}
		else
		{
			result = await AddNodeRecord(projectNode, project);
		}
		return result;
	}

	public async Task<List<ProjectNode>> MoveProjectNode(long? destNodeID, long[] selectNodeIDs)
	{
		if (destNodeID.HasValue && _nodeRepository.Find(destNodeID) == null)
		{
			throw new Exception($"无效的根节点ID{destNodeID}");
		}
		List<ProjectNode> list = FindSelectNodesRoots(await (from p in _nodeRepository.AsQueryable()
			where Enumerable.Contains(selectNodeIDs, p.Id)
			select p).ToListAsync());
		list.ForEach((ProjectNode p) =>
		{
			p.ParentId = destNodeID;
		});
		return (await _nodeRepository.UpdateRangeAsync(list)).ToList();
	}

	public void RemoveRemoteProjectTempFile(string tempFilePath)
	{
		File.Delete(tempFilePath);
	}

	public async Task<string> SaveRemoteProjectFile(IFormFile file, bool isTemp)
	{
		if (Path.GetExtension(file.FileName) != ".cmsproj")
		{
			throw new Exception("无效文件后缀");
		}
		string text = ((!isTemp) ? ProjectConsts.GetDefaultProjectDirPath() : ProjectConsts.GetTempDirectoryPath());
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string path = GenerateFileName(text, file.FileName);
		string filePath = Path.Combine(text, path);
		using (FileStream fs = File.Create(filePath))
		{
			await file.CopyToAsync(fs);
			await fs.FlushAsync();
		}
		return filePath;
	}

	public async Task<ProjectNode> UpdateProjectNode(ProjectNode node, bool includeFileOperations)
	{
		ProjectNode dbNode = await _nodeRepository.FindAsync(node.Id);
		if (dbNode == null)
		{
			throw new Exception("工程管理节点不存在");
		}
		if ((await _nodeRepository.SearchAsync((ProjectNode p) => p.Name == node.Name && p.Id != node.Id)).Count() > 0)
		{
			throw new Exception("工程列表中存在相同名称的节点，请重新输入");
		}
		if (dbNode.Type == ProjectNodeType.CMS)
		{
			CMS.Explorer.Plugin.Project.Models.ProjectInfo info = await _infoRepository.FindAsync(node.Id);
			if (info == null)
			{
				throw new Exception("工程信息不存在");
			}
			CMS.Project.Project project = await _projectFile.GetProjectAsync(info.Path);
			if (includeFileOperations)
			{
				string directoryName = Path.GetDirectoryName(node.Path);
				node.Path = Path.Combine(directoryName, node.Name + ".cmsproj");
				if (dbNode.Path != node.Path)
				{
					if (File.Exists(node.Path))
					{
						throw new Exception("目录下已存在同名工程 " + node.Path);
					}
					try
					{
						File.Copy(project.FilePath, node.Path);
						File.Delete(project.FilePath);
					}
					catch (Exception innerException)
					{
						throw new Exception("更新工程迁移文件路径时发生异常", innerException);
					}
				}
			}
			info.Name = node.Name;
			info.Path = node.Path;
			dbNode.Path = node.Path;
			await _infoRepository.UpdateAsync(info);
			project = await _projectFile.GetProjectAsync(dbNode.Path);
			await _projectStorage.SaveProjectAsync(project.Info.Id, project);
		}
		dbNode.Name = node.Name;
		dbNode.UpdateTime = DateTime.Now;
		await _nodeRepository.UpdateAsync(dbNode);
		return dbNode;
	}

	public async Task<ProjectNode> UpdateProjectFile(long id, bool isKeepOldFile)
	{
		ProjectNode projectNode = await _nodeRepository.FindAsync(id);
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = await _infoRepository.FindAsync(id);
		if (projectNode == null || projectInfo == null)
		{
			throw new Exception($"无效的工程ID {id}");
		}
		if (isKeepOldFile)
		{
			string directoryName = Path.GetDirectoryName(projectInfo.Path);
			string fileName = Path.GetFileName(projectInfo.Path);
			string path = GenerateFileName(directoryName, fileName);
			string text = Path.Combine(directoryName, path);
			File.Copy(projectInfo.Path, text);
			projectInfo.Path = text;
			projectNode.Path = text;
		}
		CMS.Project.Project project = await _projectFile.GetProjectAsync(projectInfo.Path);
		_projectUpgradedCache.Remote(project.Info.Id);
		_projectUpgradedCache.SaveCache();
		await _projectFile.UpgradeAsync(projectInfo.Path);
		await _projectFile.UpdateProjectInfoAsync(projectInfo.Path, CMS.Project.ProjectInfo.UpdateInfo(project.Info));
		await _projectStorage.SaveProjectAsync(project.Info.Id, project);
		ProjectNode result = await _nodeRepository.UpdateAsync(projectNode);
		await _infoRepository.UpdateAsync(projectInfo);
		return result;
	}

	private List<ProjectNode> FindSelectNodesRoots(List<ProjectNode> selectNodes)
	{
		List<long> selectNodesIDs = selectNodes.Select((ProjectNode p) => p.Id).ToList();
		return selectNodes.Where((ProjectNode p) => !p.ParentId.HasValue || !selectNodesIDs.Contains(p.ParentId.Value)).ToList();
	}

	private async Task CheckCanCreateNode(ProjectNode projectNode)
	{
		if ((await _nodeRepository.SearchAsync((ProjectNode p) => p.Name == projectNode.Name)).Count() > 0)
		{
			throw new Exception("工程列表中存在相同名称的节点，请重新输入");
		}
		if (projectNode.Type == ProjectNodeType.CMS)
		{
			if (string.IsNullOrWhiteSpace(projectNode.Path))
			{
				projectNode.Path = ProjectConsts.GetDefaultProjectDirPath();
			}
			if (File.Exists(ProjectConsts.GetProjectFilePath(projectNode.Path, projectNode.Name)))
			{
				throw new Exception("存储路径下已存在重名工程，请重新输入");
			}
		}
	}

	private async Task<ProjectNode> CreateProject(ProjectNode projectNode)
	{
		return await AddNodeRecord(projectNode, await ((IProjectBuilder)new ProjectBuilder(_projectFile)).BuildAsync(projectNode.Path, projectNode.Name));
	}

	private async Task<ProjectNode> CopyProject(ProjectNode projectNode, string rawProjectPath, ProjectCopyType copyType)
	{
		CMS.Project.Project copyProject = await _projectFile.GetProjectAsync(rawProjectPath);
		if (copyProject == null)
		{
			throw new Exception("无效的工程文件路径" + rawProjectPath);
		}
		ProjectBuilder projectBuilder = new ProjectBuilder(_projectFile);
		((IProjectBuilder)projectBuilder).CopyFrom(copyProject);
		CMS.Project.Project newProject = await ((IProjectBuilder)projectBuilder).BuildAsync(projectNode.Path, projectNode.Name);
		if (copyType == ProjectCopyType.ConfigWithRuntime)
		{
			await CopyProjectRuntimeData(copyProject, newProject);
		}
		return await AddNodeRecord(projectNode, newProject);
	}

	private async Task<ProjectNode> AddNodeRecord(ProjectNode node, CMS.Project.Project project)
	{
		node.Path = project.FilePath;
		ProjectNode result = await _nodeRepository.AddAsync(node);
		CMS.Explorer.Plugin.Project.Models.ProjectInfo entity = new CMS.Explorer.Plugin.Project.Models.ProjectInfo
		{
			Id = node.Id,
			Name = node.Name,
			Identifier = project.Info.Id,
			Path = project.FilePath,
			UpdateTime = DateTime.Now
		};
		await _infoRepository.AddAsync(entity);
		await _projectStorage.SaveProjectAsync(project.Info.Id, project);
		return result;
	}

	private async Task CopyProjectRuntimeData(CMS.Project.Project oldProject, CMS.Project.Project newProject)
	{
		if (oldProject == null)
		{
			return;
		}
		if (KnowsDbCode.IsSqlite(_dataSourceProvider.Name))
		{
			string[] projectTails = ProjectSetHelper.GetProjectTails();
			foreach (string text in projectTails)
			{
				string db = oldProject.Info.Id + text;
				string db2 = newProject.Info.Id + text;
				string? filePath = _dataSourceProvider.GetFilePath(db);
				string filePath2 = _dataSourceProvider.GetFilePath(db2);
				File.Copy(filePath, filePath2, overwrite: true);
			}
			return;
		}
		string[] projectTails2 = ProjectSetHelper.GetProjectTails();
		foreach (string item in projectTails2)
		{
			string sourceDatabase = oldProject.Info.Id + item;
			string destDatabase = newProject.Info.Id + item;
			ISQLDatabaseCreateAdapter iSQLDatabaseCreateAdapter = _dataSourceProvider.Get<ISQLDatabaseCreateAdapter, int>(0);
			using (DbConnection createDbConn = _dataSourceProvider.GetDbConnection(string.Empty))
			{
				string sql = iSQLDatabaseCreateAdapter.GenericCreateDatabaseSql(destDatabase);
				await createDbConn.ExecuteNonQueryAsync(sql);
			}
			string database = sourceDatabase;
			string database2 = destDatabase;
			if (KnowsDbCode.IsPostgreSql(_dataSourceProvider.Name))
			{
				database = (database2 = "public");
			}
			using DbConnection destDbConn = _dataSourceProvider.GetDbConnection(sourceDatabase);
			using DbConnection destDbConn2 = _dataSourceProvider.GetDbConnection(destDatabase);
			DelegateSQLDatabaseInfo source = new DelegateSQLDatabaseInfo(database, destDbConn, _dataSourceProvider.GetMethodWrapper());
			DelegateSQLDatabaseInfo destination = new DelegateSQLDatabaseInfo(database2, destDbConn2, _dataSourceProvider.GetMethodWrapper());
			SQLCopying sQLCopying = ((!KnowsDbCode.IsPostgreSql(_dataSourceProvider.Name)) ? new SQLCognateCopying(source, destination) : new SQLCopying(source, destination));
			sQLCopying.CommandTimeout = 300;
			sQLCopying.WithDelete = false;
			sQLCopying.IsSqlserver = KnowsDbCode.IsSqlServer(_dataSourceProvider.Name) && item == "_data";
			await sQLCopying.RunAsync();
		}
	}

	private async Task ClearProjectRuntimeData(ProjectNode projectNode)
	{
		CMS.Explorer.Plugin.Project.Models.ProjectInfo projectInfo = await _infoRepository.FindAsync(projectNode.Id);
		if (projectInfo == null)
		{
			throw new Exception($"未找id为{projectNode.Id}的工程信息");
		}
		string[] array = new string[2]
		{
			projectInfo.Identifier + "_data",
			projectInfo.Identifier + "_runtime"
		};
		if (KnowsDbCode.IsSqlite(_dataSourceProvider.Name))
		{
			string[] array2 = array;
			foreach (string db in array2)
			{
				File.Delete(_dataSourceProvider.GetFilePath(db));
			}
			return;
		}
		using MigrationService migSer = new MigrationService(_dataSourceProvider.GetDbConnection(null));
		migSer.Connection.Open();
		migSer.GetMergeHelper();
		string[] array3 = array;
		foreach (string text in array3)
		{
			try
			{
				string sql = "DROP DATABASE " + text + ";";
				await migSer.ExecuteNonQueryAsync(sql);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.ToString());
			}
		}
	}

	private async Task<List<ProjectNodeTreeItem>> GetTree(List<ProjectNode> nodes, long? parentId = null)
	{
		List<ProjectNodeTreeItem> result = new List<ProjectNodeTreeItem>();
		List<ProjectNode> list = nodes.Where((ProjectNode projectNode) => projectNode.ParentId == parentId || (!parentId.HasValue && projectNode.ParentId == 0)).ToList();
		foreach (ProjectNode p in list)
		{
			CMS.Project.ProjectInfo projectInfo = ((p.Type != ProjectNodeType.CMS || !File.Exists(p.Path)) ? null : (await GetProjectInfo(p.Id)));
			CMS.Project.ProjectInfo projcetInfo = projectInfo;
			string pwd = await GetPassword(p.Id);
			List<ProjectNodeTreeItem> list2 = result;
			ProjectNodeTreeItem projectNodeTreeItem = new ProjectNodeTreeItem
			{
				Name = p.Name,
				Id = p.Id,
				ParentId = parentId,
				Path = p.Path,
				Type = p.Type,
				UpdateTime = p.UpdateTime
			};
			ProjectNodeTreeItem projectNodeTreeItem2 = projectNodeTreeItem;
			projectNodeTreeItem2.Child = await GetTree(nodes, p.Id);
			projectNodeTreeItem.Version = projcetInfo?.Version;
			projectNodeTreeItem.FileAvailableState = projcetInfo != null;
			projectNodeTreeItem.HasPassword = !string.IsNullOrEmpty(pwd);
			list2.Add(projectNodeTreeItem);
		}
		return result;
	}

	private List<ProjectNodeTreeItem> GetTree(List<ProjectNodeTreeItem> nodes, long? parentId = null)
	{
		List<ProjectNodeTreeItem> list = new List<ProjectNodeTreeItem>();
		foreach (ProjectNodeTreeItem item in nodes.Where((ProjectNodeTreeItem p) => p.ParentId == parentId || (!parentId.HasValue && p.ParentId == 0)).ToList())
		{
			list.Add(new ProjectNodeTreeItem
			{
				Name = item.Name,
				Id = item.Id,
				ParentId = item.ParentId,
				Path = item.Path,
				Type = item.Type,
				UpdateTime = item.UpdateTime,
				Child = GetTree(nodes, item.Id),
				Version = item.Version,
				FileAvailableState = item.FileAvailableState,
				HasPassword = item.HasPassword
			});
		}
		return list;
	}

	private void CutTree(List<ProjectNodeTreeItem> fullTree, List<long> matchNodeIDs, out bool isInclude, ref List<ProjectNodeTreeItem> result)
	{
		isInclude = false;
		if (result == null)
		{
			result = new List<ProjectNodeTreeItem>();
		}
		foreach (ProjectNodeTreeItem item in fullTree)
		{
			CutTree(item.Child, matchNodeIDs, out var isInclude2, ref result);
			bool flag = isInclude2 || matchNodeIDs.Contains(item.Id);
			if (flag)
			{
				result.Add(item);
			}
			if (!isInclude)
			{
				isInclude = flag;
			}
			if (item.Child.Any((ProjectNodeTreeItem x) => x.HasPassword))
			{
				item.HasPassword = true;
			}
		}
	}

	/// <summary>
	/// 生成文件名，解决目录下同名冲突
	/// </summary>
	/// <param name="dirPath">文件所在目录</param>
	/// <param name="proposedFileName">拟定的文件名</param>
	/// <returns></returns>
	private string GenerateFileName(string dirPath, string proposedFileName)
	{
		proposedFileName = Path.GetFileNameWithoutExtension(proposedFileName);
		string text = proposedFileName;
		string[] source = (from x in Directory.GetFiles(dirPath, "*.cmsproj")
			select Path.GetFileNameWithoutExtension(x)).ToArray();
		int num = 1;
		while (Enumerable.Contains(source, text))
		{
			text = $"{proposedFileName}-{num}";
			num++;
		}
		return text + ".cmsproj";
	}

	/// <summary>
	/// 生成节点名，解决同名冲突
	/// </summary>
	/// <param name="proposedNodeName">拟定的节点名</param>
	/// <returns></returns>
	private async Task<string> GenerateNodeName(string proposedNodeName)
	{
		string result = proposedNodeName;
		List<string> list = await (from p in _nodeRepository.AsQueryable()
			select p.Name).ToListAsync();
		int num = 1;
		while (list.Contains(result))
		{
			result = $"{proposedNodeName}-{num}";
			num++;
		}
		return result;
	}
}
