using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Plugin.Project.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Project.Abstractions;

public interface IProjectManagerService
{
	/// <summary>
	/// 创建节点
	/// </summary>
	/// <returns></returns>
	Task<ProjectNode> CreateNode(ProjectNode projectNode);

	/// <summary>
	/// 复制工程节点
	/// </summary>
	/// <returns></returns>
	Task<ProjectNode> CopyProjectNode(ProjectNode projectNode, long rawProjectNodeID, ProjectCopyType copyType);

	/// <summary>
	/// 检查工程文件ID是否冲突
	/// </summary>
	/// <param name="tempFilePath">待检查的工程文件临时目录</param>
	/// <returns>true:存在冲突 false:不存在冲突</returns>
	Task<ProjectFileIDConflictCheckResult> CheckProjectFileIDConflict(string tempFilePath);

	/// <summary>
	/// 保存远端工程文件
	/// </summary>
	/// <returns></returns>
	Task<string> SaveRemoteProjectFile(IFormFile file, bool isTemp);

	/// <summary>
	/// 删除远端工程临时文件
	/// </summary>
	/// <param name="tempFilePath">临时文件路径</param>
	/// <returns></returns>
	void RemoveRemoteProjectTempFile(string tempFilePath);

	/// <summary>
	/// 导入本地工程
	/// </summary>
	/// <returns></returns>
	Task<ProjectNode> ImportLocalProject(string filePath, long? parentID, ImportConflictHandleType importConflictHandleType);

	/// <summary>
	/// 删除节点
	/// </summary>
	/// <param name="ids"></param>
	/// <param name="isDeleteFile"></param>
	Task DeleteProjectNode(List<long> ids, [FromQuery] bool isDeleteFile);

	/// <summary>
	/// 修改节点
	/// </summary>
	/// <param name="node"></param>
	/// <param name="replaceFilePath">遇到路径变更时是否替换工程文件，true:包含文件操作（按节点名生成新文件名，将原文件重命名），false:只是根据传入的路径更新节点指向的文件</param>
	/// <returns></returns>
	Task<ProjectNode> UpdateProjectNode(ProjectNode node, bool includeFileOperations);

	/// <summary>
	/// 升级工程文件
	/// </summary>
	/// <returns></returns>
	Task<ProjectNode> UpdateProjectFile(long id, bool isKeepOldFile);

	/// <summary>
	/// 移动节点
	/// </summary>
	/// <returns></returns>
	Task<List<ProjectNode>> MoveProjectNode(long? destNodeID, long[] selectNodeIDs);

	/// <summary>
	/// 获取节点
	/// </summary>
	/// <param name="projectID"></param>
	/// <returns></returns>
	Task<ProjectNode> GetProjectNode(long nodeID);

	/// <summary>
	/// 获取工程信息
	/// </summary>
	/// <param name="projectID"></param>
	/// <returns></returns>
	Task<ProjectInfo?> GetProjectInfo(long projectID);

	/// <summary>
	/// 获取工程管理树
	/// </summary>
	/// <returns></returns>
	Task<List<ProjectNodeTreeItem>> GetProjcetNodeTree(long? rootId, string? orderFieldName, bool isOrderByDesc, string? keyWord);
}
