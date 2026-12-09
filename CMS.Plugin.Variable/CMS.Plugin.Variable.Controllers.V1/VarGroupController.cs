using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CMS.ConfigDb.UnitOfWork;
using CMS.Plugin.Variable.Models;
using CMS.Plugin.Variable.Models.Group;
using CMS.Project.Abstractions;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/tunnel/{tunnelId:int}/group")]
[ApiVersion("1.0")]
public class VarGroupController : ControllerBase
{
	private readonly IVariableConfigService _configService;

	private readonly IVariableQueryService _queryService;

	private readonly IProjectServiceRunner _runner;

	public VarGroupController(IVariableConfigService configService, IVariableQueryService queryService, IProjectServiceRunner runner)
	{
		_configService = configService;
		_queryService = queryService;
		_runner = runner;
	}

	/// <summary>
	/// 获取所有变量组
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesDefaultResponseType(typeof(VarGroup[]))]
	public async Task<IActionResult> GetGroups(int tunnelId)
	{
		return Ok(await _queryService.FindGroupListAsync(tunnelId));
	}

	/// <summary>
	/// 获取变量组
	/// </summary>
	/// <param name="tunnelId"></param>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet("{id}")]
	[ProducesDefaultResponseType(typeof(VarGroup))]
	public async Task<IActionResult> GetGroup(int tunnelId, int id)
	{
		VarGroup varGroup = await _queryService.FindGroupAsync(id);
		if (varGroup == null)
		{
			return NotFound();
		}
		if (varGroup.TunnelId != tunnelId)
		{
			return BadRequest();
		}
		return Ok(varGroup);
	}

	/// <summary>
	/// 新建变量组
	/// </summary>
	/// <returns></returns>
	[HttpPost]
	[ProducesDefaultResponseType(typeof(VarGroup))]
	public async Task<IActionResult> CreateGroup(int tunnelId, VarGroupCreateDto group, [FromServices] ConfigDbUnitOfWork unitOfWork)
	{
		VarTunnel tunnel = await _queryService.FindTunnelAsync(tunnelId);
		if (tunnel == null)
		{
			return NotFound();
		}
		CheckResult checkResult = group.Check(null, tunnelId, await _queryService.FindGroupListAsync(tunnelId));
		if (!checkResult.Result)
		{
			return BadRequest(checkResult.Message);
		}
		await unitOfWork.BeginAsync();
		try
		{
			VarGroup newGroup = await _configService.AddGroupAsync(new VarGroup
			{
				TunnelId = tunnel.Id,
				Name = group.Name
			});
			bool hasCopy = false;
			if (group.CopyConfig != null)
			{
				VarCopyConfig copyConfig = group.CopyConfig;
				VarGroup varGroup = await _queryService.FindGroupAsync(copyConfig.CopyFromId);
				if (varGroup == null)
				{
					throw new ArgumentNullException("CopyFromId");
				}
				(bool, string) tuple = await CopyTagsToGroupAsync(newGroup.Id, varGroup.Id, copyConfig);
				if (!tuple.Item1)
				{
					throw new ArgumentException(tuple.Item2);
				}
				hasCopy = true;
			}
			await unitOfWork.CommitAsync();
			if (hasCopy)
			{
				await _runner.ReloadVariableServiceAsync();
			}
			return Ok(newGroup);
		}
		catch (Exception ex)
		{
			await unitOfWork.RollBackAsync();
			return BadRequest(new
			{
				code = 400,
				msg = ex.Message
			});
		}
	}

	/// <summary>
	/// 复制变量组变量
	/// </summary>
	/// <param name="groupId"></param>
	/// <param name="copyGroupId"></param>
	/// <param name="copyConfig"></param>
	/// <returns></returns>
	private async Task<(bool, string?)> CopyTagsToGroupAsync(int groupId, int copyGroupId, VarCopyConfig copyConfig)
	{
		IVariableQueryService queryService = _queryService;
		int? groupId2 = copyGroupId;
		List<VarTag> addTags = (await queryService.FindTagListAsync(null, groupId2)).Select((VarTag x) => new VarTag
		{
			GroupId = groupId,
			TunnelId = x.TunnelId,
			Name = x.Name,
			DataType = x.DataType,
			DataTypeRefId = x.DataTypeRefId,
			Description = x.Description,
			Type = x.Type,
			Config = x.Config
		}).ToList();
		try
		{
			switch (copyConfig.Rule)
			{
			case VarCopyRule.Replace:
				foreach (VarTag item in addTags)
				{
					item.Name = Regex.Replace(item.Name, copyConfig.OldValue, copyConfig.NewValue);
				}
				break;
			case VarCopyRule.AddPrefix:
				foreach (VarTag item2 in addTags)
				{
					item2.Name = copyConfig.NewValue + item2.Name;
				}
				break;
			case VarCopyRule.AddSuffix:
				foreach (VarTag item3 in addTags)
				{
					item3.Name += copyConfig.NewValue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return (false, "生成变量失败：" + ex.Message);
		}
		if (addTags.Count > 0)
		{
			VarTag[] source = await _queryService.FindTagListAsync();
			string[] tagAddNames = addTags.Select((VarTag x) => x.Name).ToArray();
			if ((from x in tagAddNames
				group x by x).Any((IGrouping<string, string> x) => x.Count() > 1) || source.Any((VarTag p) => Enumerable.Contains(tagAddNames, p.Name.Trim())))
			{
				return (false, "生成变量存在重复变量名");
			}
			await _configService.AddTagsAsync(addTags.ToArray());
		}
		return (true, null);
	}

	/// <summary>
	/// 修改变量组
	/// </summary>
	/// <returns></returns>
	[HttpPut("{id}")]
	[ProducesDefaultResponseType(typeof(VarGroup))]
	public async Task<IActionResult> UpdateGroup(int tunnelId, int id, VarGroupDto group)
	{
		if (await _queryService.FindTunnelAsync(tunnelId) == null)
		{
			return NotFound();
		}
		VarGroup dbGroup = await _queryService.FindGroupAsync(id);
		if (dbGroup == null)
		{
			return BadRequest();
		}
		VarGroup[] existGroups = await _queryService.FindGroupListAsync(tunnelId);
		CheckResult checkResult = group.Check(id, tunnelId, existGroups);
		if (!checkResult.Result)
		{
			return BadRequest(checkResult.Message);
		}
		dbGroup.Name = group.Name;
		VarGroup result = await _configService.UpdateGroupAsync(dbGroup);
		await _runner.ReloadVariableServiceAsync();
		return Ok(result);
	}

	/// <summary>
	/// 删除变量组节点
	/// </summary>
	/// <returns></returns>
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteGroup(int tunnelId, int id, [FromServices] ConfigDbUnitOfWork unitOfWork)
	{
		await unitOfWork.BeginAsync();
		try
		{
			await _configService.DeleteGroupAsync(id);
			await unitOfWork.CommitAsync();
		}
		catch (Exception)
		{
			await unitOfWork.RollBackAsync();
			throw;
		}
		await _runner.ReloadVariableServiceAsync();
		return Ok();
	}
}
