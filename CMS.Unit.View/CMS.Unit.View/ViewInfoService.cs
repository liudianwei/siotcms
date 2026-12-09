using System;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;

namespace CMS.Unit.View;

public class ViewInfoService : IViewInfoService
{
	public const string DefaultViewContent = "{\"body\":{\"id\":\"{{id}}\",\"name\":\"画布\",\"tagName\":\"\",\"style\":{\"width\":\"1920px\",\"height\":\"1080px\",\"backgroundColor\":\"#fff\"},\"langStyleMap\":{},\"is\":\"\",\"props\":{},\"paramsConfig\":{},\"blocks\":[],\"childNodes\":[],\"permission\":false,\"locked\":false,\"aspectRatioLocked\":false,\"animations\":[]}}";

	private readonly IViewInfoRepository _infoRepository;

	private readonly IViewNodeRepository _nodeRepository;

	public ViewInfoService(IViewInfoRepository infoRepository, IViewNodeRepository nodeRepository)
	{
		_infoRepository = infoRepository;
		_nodeRepository = nodeRepository;
	}

	public string GetViewDefaultContent()
	{
		char[] array = new char[6];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = "abcdefghijklmnopqrstuvwxyz0123456789"[Random.Shared.Next("abcdefghijklmnopqrstuvwxyz0123456789".Length)];
		}
		string text = new string(array);
		string newValue = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + text;
		return "{\"body\":{\"id\":\"{{id}}\",\"name\":\"画布\",\"tagName\":\"\",\"style\":{\"width\":\"1920px\",\"height\":\"1080px\",\"backgroundColor\":\"#fff\"},\"langStyleMap\":{},\"is\":\"\",\"props\":{},\"paramsConfig\":{},\"blocks\":[],\"childNodes\":[],\"permission\":false,\"locked\":false,\"aspectRatioLocked\":false,\"animations\":[]}}".Replace("{{id}}", newValue);
	}

	public async Task<ViewFullInfo> FindViewAsync(long id)
	{
		ViewInfo info = await _infoRepository.FindAsync(id);
		ViewNode viewNode = await _nodeRepository.FindAsync(id);
		string text = info?.Content ?? string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			text = GetViewDefaultContent();
		}
		return new ViewFullInfo
		{
			Id = id,
			Name = (viewNode?.Name ?? string.Empty),
			Content = text,
			Permissions = info?.Permissions,
			Statistics = info?.Statistics,
			UpdateTime = (info?.UpdateTime ?? DateTime.Now),
			CreateTime = (info?.CreateTime ?? DateTime.Now),
			HasEvent = (info?.HasEvent == true)
		};
	}

	public async Task<long> UpdateViewAsync(ViewInfo viewInfo)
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
