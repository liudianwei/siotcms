using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Plugin.Project.Models;
using CMS.Project;
using CMS.Project.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Explorer.Plugin.Project.Controllers.V1;

/// <summary>
/// 工程节点控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/project/[controller]")]
[ApiVersion("1.0")]
public class NodeController : ControllerBase
{
	private readonly IProjectManagerService _projectManagerService;

	public NodeController(IProjectManagerService projectManagerService)
	{
		_projectManagerService = projectManagerService ?? throw new ArgumentNullException("projectManagerService");
	}

	/// <summary>
	/// 新增工程管理节点
	/// </summary>
	/// <param name="node">节点信息</param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(long), 200)]
	public async Task<IActionResult> CreateNode([FromForm] ProjectNodeDTO node)
	{
		node.Check();
		return Ok((await _projectManagerService.CreateNode(new ProjectNode
		{
			ParentId = node.ParentId,
			Path = node.Path,
			Name = node.Name,
			Type = node.Type,
			CreateTime = DateTime.Now,
			UpdateTime = DateTime.Now
		})).Id);
	}

	/// <summary>
	/// 检查远端工程文件ID是否冲突
	/// </summary>
	/// <param name="file">远端工程文件</param>
	/// <returns></returns>
	[HttpPost("CheckRemoteProjectFileIDConflict")]
	[ProducesResponseType(typeof(long), 200)]
	public async Task<IActionResult> CheckRemoteProjectFileIDConflict(IFormFile file)
	{
		string tempFilePath = await _projectManagerService.SaveRemoteProjectFile(file, isTemp: true);
		ProjectFileIDConflictCheckResult value = await _projectManagerService.CheckProjectFileIDConflict(tempFilePath);
		_projectManagerService.RemoveRemoteProjectTempFile(tempFilePath);
		return Ok(value);
	}

	/// <summary>
	/// 检查本地工程文件ID是否冲突
	/// </summary>
	/// <param name="localFilePath">本地工程文件路径</param>
	/// <returns></returns>
	[HttpPost("CheckLocalProjectFileIDConflict")]
	[ProducesResponseType(typeof(long), 200)]
	public async Task<IActionResult> CheckLocalProjectFileIDConflict([FromForm] string localFilePath)
	{
		return Ok(await _projectManagerService.CheckProjectFileIDConflict(localFilePath));
	}

	/// <summary>
	/// 导入远端工程文件
	/// </summary>
	/// <param name="parentID">所属父节点ID</param>
	/// <param name="file">远端工程文件</param>
	/// <param name="importConflictHandleType">导入冲突处理类型</param>
	/// <returns></returns>
	[HttpPost("ImportRemoteProject")]
	[ProducesResponseType(typeof(ProjectNode), 200)]
	public async Task<IActionResult> ImportRemoteProject(IFormFile file, [FromForm] long? parentID, [FromForm] ImportConflictHandleType importConflictHandleType)
	{
		string filePath = await _projectManagerService.SaveRemoteProjectFile(file, isTemp: false);
		return Ok(await _projectManagerService.ImportLocalProject(filePath, parentID, importConflictHandleType));
	}

	/// <summary>
	/// 导入本地工程文件
	/// </summary>
	/// <param name="localFilePath">本地工程文件路径</param>
	/// <param name="importConflictHandleType">导入冲突处理类型</param>
	/// <returns></returns>
	[HttpPost("ImportLocalProject")]
	[ProducesResponseType(typeof(ProjectNode), 200)]
	public async Task<IActionResult> ImportLocalProject([FromForm] string localFilePath, [FromForm] long? parentID, [FromForm] ImportConflictHandleType importConflictHandleType)
	{
		return Ok(await _projectManagerService.ImportLocalProject(localFilePath, parentID, importConflictHandleType));
	}

	/// <summary>
	/// 复制工程节点
	/// </summary>
	/// <param name="node">新节点信息</param>
	/// <param name="rawProjectNodeID">原始工程节点ID</param>
	/// <param name="copyType">复制类型</param>
	/// <returns></returns>
	[HttpPost("CopyProjectNode")]
	[ProducesResponseType(typeof(long), 200)]
	public async Task<IActionResult> CopyProjectNode([FromForm] ProjectNodeDTO node, [FromForm] long rawProjectNodeID, [FromForm] ProjectCopyType copyType)
	{
		node.Check();
		return Ok((await _projectManagerService.CopyProjectNode(new ProjectNode
		{
			ParentId = node.ParentId,
			Path = node.Path,
			Name = node.Name,
			Type = node.Type,
			UpdateTime = DateTime.Now
		}, rawProjectNodeID, copyType)).Id);
	}

	/// <summary>
	/// 获取工程节点树
	/// </summary>
	/// <returns></returns>
	[HttpGet("tree")]
	[ProducesResponseType(typeof(List<ProjectNodeTreeItem>), 200)]
	public async Task<IActionResult> GetNodeTree([FromQuery] long? rootId, [FromQuery] string? orderFieldName, [FromQuery] bool isOrderByDesc, [FromQuery] string? keyWord)
	{
		return Ok(await _projectManagerService.GetProjcetNodeTree(rootId, orderFieldName, isOrderByDesc, keyWord));
	}

	/// <summary>
	/// 获取节点
	/// </summary>
	/// <param name="id">节点ID</param>
	/// <returns></returns>
	[HttpGet("{id}")]
	[ProducesResponseType(typeof(ProjectNode), 200)]
	public async Task<IActionResult> GetNode(long id)
	{
		ProjectNode projectNode = await _projectManagerService.GetProjectNode(id);
		if (projectNode == null)
		{
			return NotFound();
		}
		return Ok(projectNode);
	}

	/// <summary>
	/// 批量删除节点
	/// </summary>
	/// <param name="ids"></param>
	/// <param name="isDeleteFile"></param>
	/// <returns></returns>
	[HttpPut("DeleteNodes")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteNodes([FromForm] List<long> ids, [FromForm] bool isDeleteFile)
	{
		await _projectManagerService.DeleteProjectNode(ids, isDeleteFile);
		return Ok();
	}

	/// <summary>
	/// 更新节点
	/// </summary>
	/// <param name="node"></param>
	/// <returns></returns>
	[HttpPut("UpdateNode")]
	[ProducesResponseType(typeof(ProjectNode), 200)]
	public async Task<IActionResult> UpdateNode([FromForm] ProjectNodeDTO node)
	{
		node.Check();
		return Ok(await _projectManagerService.UpdateProjectNode(new ProjectNode
		{
			Id = node.ID,
			ParentId = node.ParentId,
			Path = node.Path,
			Name = node.Name,
			Type = node.Type,
			UpdateTime = DateTime.Now
		}, includeFileOperations: true));
	}

	/// <summary>
	/// 批量移动节点
	/// </summary>
	/// <param name="destNodeID"></param>
	/// <param name="selectRoots"></param>
	/// <returns></returns>
	[HttpPut("MoveProjectNodes")]
	[ProducesResponseType(typeof(ProjectNode), 200)]
	public async Task<IActionResult> MoveProjectNodes([FromForm] long? destNodeID, [FromForm] long[] selectNodeIDs)
	{
		return Ok(await _projectManagerService.MoveProjectNode(destNodeID, selectNodeIDs));
	}

	/// <summary>
	/// 升级工程文件
	/// </summary>
	/// <param name="id">工程节点ID</param>
	/// <param name="isKeepOldFile">是否保留低版本工程文件</param>
	/// <returns></returns>
	[HttpPut("UpdateProjectFile")]
	[ProducesResponseType(typeof(ProjectNode), 200)]
	public async Task<IActionResult> UpdateProjectFile([FromForm] long id, [FromForm] bool isKeepOldFile)
	{
		return Ok(await _projectManagerService.UpdateProjectFile(id, isKeepOldFile));
	}

	/// <summary>
	/// 获取当前程序版本
	/// 用于比对工程版本，决定是否需要迁移升级配置数据库
	/// </summary>
	/// <returns></returns>
	[HttpGet("GetCurrentVersion")]
	public async Task<IActionResult> GetCurrentVersion()
	{
		return Ok(ProjectConsts.GetVersionFromAssembly());
	}
}
