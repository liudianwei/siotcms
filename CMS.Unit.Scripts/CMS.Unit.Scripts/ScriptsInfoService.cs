using System;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models;
using CMS.Unit.Scripts.Models.Entities;
using CMS.Unit.Scripts.Repository.Abstractions;
using CMS.Unit.View.Models;

namespace CMS.Unit.Scripts;

public class ScriptsInfoService : IScriptsInfoService
{
	private readonly IScriptsInfoRepository _infoRepository;

	private readonly IScriptsNodeRepository _nodeRepository;

	public ScriptsInfoService(IScriptsInfoRepository infoRepository, IScriptsNodeRepository nodeRepository)
	{
		_infoRepository = infoRepository;
		_nodeRepository = nodeRepository;
	}

	public async Task<ScriptsFullInfo> FindViewAsync(long id)
	{
		ScriptsInfo info = await _infoRepository.FindAsync(id);
		ScriptsNode scriptsNode = await _nodeRepository.FindAsync(id);
		return new ScriptsFullInfo
		{
			Id = id,
			Name = (scriptsNode?.Name ?? string.Empty),
			Content = (info?.Content ?? string.Empty),
			Permissions = info?.Permissions,
			Statistics = info?.Statistics,
			UpdateTime = (info?.UpdateTime ?? DateTime.Now),
			CreateTime = (info?.CreateTime ?? DateTime.Now),
			HasEvent = (info?.HasEvent == true)
		};
	}

	public async Task<long> UpdateViewAsync(ScriptsInfo viewInfo)
	{
		if (viewInfo.Permissions != null && JsonSerializer.Deserialize<ControlPermissionRoot[]>(viewInfo.Permissions) == null)
		{
			throw new ArgumentException("Permissions");
		}
		if (await _infoRepository.FindAsync(viewInfo.Id) != null)
		{
			await _infoRepository.UpdateAsync(viewInfo);
		}
		else
		{
			await _infoRepository.AddAsync(viewInfo);
		}
		return viewInfo.Id;
	}
}
