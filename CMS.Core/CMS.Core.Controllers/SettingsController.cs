using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Supervisor.Models;
using CMS.Unit.View.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace CMS.Core.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class SettingsController : ControllerBase
{
	public const string IsShowBlockError = "isShowBlockError";

	public const string IsFullScreen = "isFullScreen";

	public const string IsFullAllWindow = "isFullAllWindow";

	public const string IsMenu = "isMenu";

	public const string IsShowChartHighFrequencyRefreshFlag = "isShowChartHighFrequencyRefreshFlag";

	public const string UserSelectDisabled = "userSelectDisabled";

	public const string ScreenSetting = "supervisor-mulitiscreen";

	public const string ClickSound = "clickSound";

	public const string ClickSoundEnable = "clickSound-enable";

	public const string ClickSoundValue = "clickSound-fileName";

	public const string SecureAutoLogout = "secure-auto-logout";

	public const string SecureAutoLogoutMinute = "secure-auto-logout-minute";

	public const string SecureLogoutTypes = "secure-logout-types";

	public const string SecureLogoutView = "secure-logout-view";

	public const string LogRemainDays = "logRemainDays";

	public const string ScrollBarSize = "scrollBarSize";

	public const string I18NFontScales = "i18nFontScales";

	public const string KeyboardEnabled = "keyboard-enabled";

	public const string KeyboardEnterClose = "keyboard-enterClose";

	public const string KeyboardDisplayRange = "keyboard-displayRange";

	public const string KeyboardMode = "keyboard-mode";

	private static readonly JsonSerializerSettings SettingSerializerOptions = new JsonSerializerSettings
	{
		ContractResolver = new CamelCasePropertyNamesContractResolver()
	};

	private static readonly SemaphoreSlim SetLocker = new SemaphoreSlim(1, 1);

	[HttpGet("get")]
	public async Task<IActionResult> Get([FromQuery] string projectId, [FromQuery] string key, [FromServices] IProjectStorage projectStorage, [FromServices] IServiceScopeFactory serviceScopeFactory)
	{
		CMS.Project.Project project = null;
		if (!string.IsNullOrEmpty(projectId))
		{
			project = await projectStorage.GetProjectAsync(projectId);
		}
		using IServiceScope scope = serviceScopeFactory.CreateScope();
		if (project != null)
		{
			scope.ServiceProvider.GetRequiredService<IProjectContext>().Project = project;
		}
		ConfigDbContext requiredService = scope.ServiceProvider.GetRequiredService<ConfigDbContext>();
		return Ok(await GetAsync(requiredService, key));
	}

	[HttpPost("set")]
	public async Task<IActionResult> Set([FromQuery] string projectId, [FromQuery] string key, [FromServices] IProjectStorage projectStorage, [FromServices] IServiceScopeFactory serviceScopeFactory)
	{
		string value = await new StreamReader(Request.Body).ReadToEndAsync();
		CMS.Project.Project project = null;
		if (!string.IsNullOrEmpty(projectId))
		{
			project = await projectStorage.GetProjectAsync(projectId);
		}
		using IServiceScope scope = serviceScopeFactory.CreateScope();
		if (project != null)
		{
			scope.ServiceProvider.GetRequiredService<IProjectContext>().Project = project;
		}
		ConfigDbContext requiredService = scope.ServiceProvider.GetRequiredService<ConfigDbContext>();
		await SetAsync(requiredService, key, value);
		return Ok();
	}

	[HttpGet("getconfig")]
	[HttpGet("getall")]
	public async Task<IActionResult> Gets([FromQuery] string projectId, [FromServices] IProjectStorage projectStorage, [FromServices] IServiceScopeFactory serviceScopeFactory)
	{
		CMS.Project.Project project = null;
		if (!string.IsNullOrEmpty(projectId))
		{
			project = await projectStorage.GetProjectAsync(projectId);
		}
		using IServiceScope scope = serviceScopeFactory.CreateScope();
		if (project != null)
		{
			scope.ServiceProvider.GetRequiredService<IProjectContext>().Project = project;
		}
		ConfigDbContext dbc = scope.ServiceProvider.GetRequiredService<ConfigDbContext>();
		bool isShowBlockError = !bool.TryParse(await GetAsync(dbc, "isShowBlockError"), out var result) || result;
		bool isFullScreen = !bool.TryParse(await GetAsync(dbc, "isFullScreen"), out var result2) || result2;
		bool isFullAllWindow = !bool.TryParse(await GetAsync(dbc, "isFullAllWindow"), out var result3) || result3;
		bool isMenu = !bool.TryParse(await GetAsync(dbc, "isMenu"), out var result4) || result4;
		bool isShowChartHighFrequencyRefreshFlag = !bool.TryParse(await GetAsync(dbc, "isShowChartHighFrequencyRefreshFlag"), out var result5) || result5;
		bool userSelectDisabled = bool.TryParse(await GetAsync(dbc, "userSelectDisabled"), out var result6) && result6;
		string screenSetting = await GetAsync(dbc, "supervisor-mulitiscreen");
		bool clickSoundEnable = bool.TryParse(await GetAsync(dbc, "clickSound-enable"), out var result7) && result7;
		string clickSoundValue = (await GetAsync(dbc, "clickSound-fileName")) ?? string.Empty;
		bool enableAutoLogout = bool.TryParse(await GetAsync(dbc, "secure-auto-logout"), out var result8) && result8;
		double? logoutMinutes = (double.TryParse(await GetAsync(dbc, "secure-auto-logout-minute"), out var result9) ? new double?(result9) : new double?(60.0));
		LogoutTypes logoutTypes = (Enum.TryParse<LogoutTypes>(await GetAsync(dbc, "secure-logout-types"), out var result10) ? result10 : LogoutTypes.GoHome);
		int? logoutView = (int.TryParse(await GetAsync(dbc, "secure-logout-view"), out var result11) ? new int?(result11) : ((int?)null));
		int logRemainDays = (int.TryParse(await GetAsync(dbc, "logRemainDays"), out var result12) ? result12 : 7);
		int scrollBarSize = (int.TryParse(await GetAsync(dbc, "scrollBarSize"), out var result13) ? result13 : 8);
		int permissionMode = (int.TryParse(await GetAsync(dbc, "permissionMode"), out var result14) ? result14 : 0);
		bool keyboardEnabled = bool.TryParse(await GetAsync(dbc, "keyboard-enabled"), out var result15) && result15;
		bool keyboardEnterClose = bool.TryParse(await GetAsync(dbc, "keyboard-enterClose"), out var result16) && result16;
		bool keyboardDisplayRange = bool.TryParse(await GetAsync(dbc, "keyboard-displayRange"), out var result17) && result17;
		string keyboardMode = (await GetAsync(dbc, "keyboard-mode")) ?? "number";
		string value = await GetAsync(dbc, "i18nFontScales");
		Dictionary<string, double> i18NFontScales;
		if (string.IsNullOrEmpty(value))
		{
			i18NFontScales = new Dictionary<string, double>();
		}
		else
		{
			try
			{
				i18NFontScales = JsonConvert.DeserializeObject<Dictionary<string, double>>(value, SettingSerializerOptions);
			}
			catch
			{
				i18NFontScales = new Dictionary<string, double>();
			}
		}
		SettingModel value2 = new SettingModel
		{
			IsShowBlockError = isShowBlockError,
			IsFullAllWindow = isFullAllWindow,
			IsFullScreen = isFullScreen,
			IsMenu = isMenu,
			IsShowChartHighFrequencyRefreshFlag = isShowChartHighFrequencyRefreshFlag,
			UserSelectDisabled = userSelectDisabled,
			ScreenSetting = (string.IsNullOrEmpty(screenSetting) ? new ScreenSetting() : JsonConvert.DeserializeObject<ScreenSetting>(screenSetting, SettingSerializerOptions)),
			ClickSound = new ClickSound
			{
				Enable = clickSoundEnable,
				FileName = clickSoundValue
			},
			LoginSettings = new LoginSettings
			{
				EnableAutoLogout = enableAutoLogout,
				LogoutMinutes = logoutMinutes,
				LogoutTypes = logoutTypes,
				LogoutView = logoutView
			},
			VirtualKeyboard = new KeyboardSetting
			{
				Enabled = keyboardEnabled,
				EnterClose = keyboardEnterClose,
				DisplayRange = keyboardDisplayRange,
				Mode = keyboardMode
			},
			LogRemainDays = logRemainDays,
			ScrollBarSize = scrollBarSize,
			PermissionMode = permissionMode,
			I18NFontScales = i18NFontScales
		};
		return Ok(value2);
	}

	[HttpPost("setconfig")]
	[HttpPost("setall")]
	public async Task<IActionResult> Sets([FromServices] ConfigDbContext dbContext)
	{
		JObject obj = JObject.Parse(await new StreamReader(Request.Body).ReadToEndAsync());
		await SetIfExistsAsync("isShowBlockError", "true");
		await SetIfExistsAsync("isFullScreen", "true");
		await SetIfExistsAsync("isMenu", "true");
		await SetIfExistsAsync("isShowChartHighFrequencyRefreshFlag", "true");
		await SetIfExistsAsync("supervisor-mulitiscreen", null, "screenSetting");
		await SetIfExistsAsync("isFullAllWindow", "true");
		await SetIfExistsAsync("userSelectDisabled", "false");
		await SetIfExistsAsync("logRemainDays", "7");
		await SetIfExistsAsync("scrollBarSize", "8");
		await SetIfExistsAsync("permissionMode", "0");
		JToken jToken = obj["clickSound"];
		if (jToken != null)
		{
			bool flag = jToken.Value<bool>("enable");
			string value = jToken.Value<string>("fileName");
			await SetAsync(dbContext, "clickSound-enable", flag.ToString());
			await SetAsync(dbContext, "clickSound-fileName", value ?? string.Empty);
		}
		JToken jToken2 = obj["loginSettings"];
		if (jToken2 != null)
		{
			bool flag2 = jToken2.Value<bool>("enableAutoLogout");
			double? logoutMinute = jToken2.Value<double?>("logoutMinutes");
			int logoutTypes = jToken2.Value<int>("logoutTypes");
			int? logoutView = jToken2.Value<int?>("logoutView");
			await SetAsync(dbContext, "secure-auto-logout", flag2.ToString());
			await SetAsync(dbContext, "secure-auto-logout-minute", logoutMinute?.ToString() ?? string.Empty);
			await SetAsync(dbContext, "secure-logout-types", logoutTypes.ToString());
			await SetAsync(dbContext, "secure-logout-view", logoutView?.ToString() ?? string.Empty);
		}
		JToken jToken3 = obj["virtualKeyboard"];
		if (jToken3 != null)
		{
			bool flag3 = jToken3.Value<bool>("enabled");
			bool keyboardEnterClose = jToken3.Value<bool>("enterClose");
			bool keyboardDisplayRange = jToken3.Value<bool>("displayRange");
			string value = jToken3.Value<string>("mode");
			await SetAsync(dbContext, "keyboard-enabled", flag3.ToString());
			await SetAsync(dbContext, "keyboard-enterClose", keyboardEnterClose.ToString());
			await SetAsync(dbContext, "keyboard-displayRange", keyboardDisplayRange.ToString());
			await SetAsync(dbContext, "keyboard-mode", value ?? string.Empty);
		}
		JToken jToken4 = obj["i18NFontScales"];
		if (jToken4 != null)
		{
			string value2 = jToken4.ToString();
			await SetAsync(dbContext, "i18nFontScales", value2);
		}
		return Ok();
		Task SetIfExistsAsync(string name, string? @default, string? key = null)
		{
			return SetAsync(dbContext, name, (obj[key ?? name]?.ToString() ?? @default) ?? string.Empty);
		}
	}

	private async Task<string?> GetAsync(ConfigDbContext dbContext, string key)
	{
		return (await (from x in dbContext.Set<ViewSettings>()
			where x.Key == key
			select x).FirstOrDefaultAsync())?.Value;
	}

	private async Task SetAsync(ConfigDbContext dbContext, string key, string value)
	{
		await SetLocker.WaitAsync();
		try
		{
			ViewSettings viewSettings = await (from x in dbContext.Set<ViewSettings>()
				where x.Key == key
				select x).FirstOrDefaultAsync();
			if (viewSettings == null)
			{
				ViewSettings entity = new ViewSettings
				{
					Key = key,
					Value = value,
					CreateTime = DateTime.Now,
					UpdateTime = DateTime.Now
				};
				dbContext.Set<ViewSettings>().Add(entity);
			}
			else
			{
				viewSettings.Value = value;
			}
			await dbContext.SaveChangesAsync();
		}
		finally
		{
			SetLocker.Release();
		}
	}
}
