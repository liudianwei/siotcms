using System.Text.Json;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Interaction.Services;

public class CmsService : ICmsService
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	public CmsService(IServiceScopeFactory serviceScopeFactory)
	{
		_serviceScopeFactory = serviceScopeFactory;
	}

	public JsonDocument GetViewDefaultContent()
	{
		using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
		return JsonDocument.Parse(serviceScope.ServiceProvider.GetRequiredService<IViewInfoService>().GetViewDefaultContent());
	}

	public async Task<JsonDocument?> GetViewContentAsync(long id)
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		ViewFullInfo viewFullInfo = await scope.ServiceProvider.GetRequiredService<IViewInfoService>().FindViewAsync(id);
		if (viewFullInfo == null || string.IsNullOrEmpty(viewFullInfo.Content))
		{
			return null;
		}
		return JsonDocument.Parse(viewFullInfo.Content);
	}

	public async Task<bool> SaveViewContentAsync(long id, JsonDocument content)
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		IViewInfoService viewInfoService = scope.ServiceProvider.GetRequiredService<IViewInfoService>();
		ViewFullInfo viewFullInfo = await viewInfoService.FindViewAsync(id);
		if (viewFullInfo == null)
		{
			return false;
		}
		viewFullInfo.Content = content.RootElement.GetRawText();
		return await viewInfoService.UpdateViewAsync(viewFullInfo) > 0;
	}
}
