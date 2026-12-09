using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Supervisor.Models;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.Services;

public class SettingsService
{
	public const string IsShowBlockError = "isShowBlockError";

	public const string IsFullScreen = "isFullScreen";

	public const string IsFullAllWindow = "isFullAllWindow";

	public const string IsMenu = "isMenu";

	public const string UserSelectDisabled = "userSelectDisabled";

	public const string MulitiScreenSetting = "supervisor-mulitiscreen";

	public const string Table = "view_settings";

	public const string ClickSound = "clickSound";

	public const string ClickSoundEnable = "clickSound-enable";

	public const string ClickSoundValue = "clickSound-fileName";

	public const string SecureAutoLogoutMinute = "secure-auto-logout-minute";

	public const string SecureLogoutTypes = "secure-logout-types";

	public const string SecureLogoutView = "secure-logout-view";

	public ProjectService ProjectService { get; }

	public ILogger<SettingsService> Logger { get; }

	public SettingsService(ILogger<SettingsService> logger, ProjectService projectService)
	{
		Logger = logger;
		ProjectService = projectService;
	}

	private DbConnection CreateConnection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0033: Expected Obj, but got Unknown
		SqliteConnection val = new SqliteConnection(((DbConnectionStringBuilder)new SqliteConnectionStringBuilder
		{
			Pooling = false,
			DataSource = ProjectService.CurrentProject.Path
		}).ConnectionString);
		((DbConnection)val).Open();
		return (DbConnection)val;
	}

	public async Task<List<ViewNode>> ReadViewNodesAsync()
	{
		using DbConnection conn = CreateConnection();
		using DbCommand comm = conn.CreateCommand();
		comm.CommandText = "SELECT id,name FROM `view_nodes` WHERE type=1";
		using DbDataReader dbDataReader = await comm.ExecuteReaderAsync();
		List<ViewNode> list = new List<ViewNode>();
		while (dbDataReader.Read())
		{
			list.Add(new ViewNode
			{
				Id = dbDataReader.GetInt32(0),
				Name = dbDataReader.GetString(1)
			});
		}
		return list;
	}

	public ScreenSetting? ReadSetting()
	{
		string text = Get("supervisor-mulitiscreen");
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<ScreenSetting>(text, ScreenSetting.settingSerializerOptions);
		}
		catch (Exception ex)
		{
			Logger.LogError(ex.ToString());
			return null;
		}
	}

	public void SetAll(SettingModel model)
	{
		Set("isShowBlockError", model.IsShowBlockError.ToString().ToLower());
		Set("isFullScreen", model.IsFullScreen.ToString().ToLower());
		Set("isFullAllWindow", model.IsFullAllWindow.ToString().ToLower());
		Set("isMenu", model.IsMenu.ToString().ToLower());
		Set("userSelectDisabled", model.UserSelectDisabled.ToString().ToLower());
		Set("clickSound-enable", (model.ClickSound?.Enable ?? false).ToString());
		Set("clickSound-fileName", model.ClickSound?.FileName);
		Set("secure-auto-logout-minute", model.LoginSettings?.LogoutMinutes?.ToString() ?? string.Empty);
		Set("secure-logout-types", ((int?)model.LoginSettings?.LogoutTypes/*cast due to constrained. prefix*/).ToString() ?? string.Empty);
		Set("secure-logout-view", model.LoginSettings?.LogoutView?.ToString() ?? string.Empty);
		Save(model.ScreenSetting ?? new ScreenSetting());
	}

	public SettingModel GetAll()
	{
		bool isFullScreen = !bool.TryParse(Get("isFullScreen"), out var result) || result;
		bool isFullAllWindow = !bool.TryParse(Get("isFullAllWindow"), out var result2) || result2;
		bool isMenu = !bool.TryParse(Get("isMenu"), out var result3) || result3;
		bool isShowBlockError = !bool.TryParse(Get("isShowBlockError"), out var result4) || result4;
		bool userSelectDisabled = bool.TryParse(Get("userSelectDisabled"), out var result5) && result5;
		string text = Get("supervisor-mulitiscreen");
		bool enable = bool.TryParse(Get("clickSound-enable"), out var result6) && result6;
		string fileName = Get("clickSound-fileName");
		double? logoutMinutes = (double.TryParse(Get("secure-auto-logout-minute"), out var result7) ? new double?(result7) : ((double?)null));
		LogoutTypes logoutTypes = (Enum.TryParse<LogoutTypes>(Get("secure-logout-types"), out var result8) ? result8 : LogoutTypes.GoHome);
		int? logoutView = (int.TryParse(Get("secure-logout-view"), out var result9) ? new int?(result9) : ((int?)null));
		SettingModel settingModel = new SettingModel
		{
			IsShowBlockError = isShowBlockError,
			IsFullScreen = isFullScreen,
			IsFullAllWindow = isFullAllWindow,
			IsMenu = isMenu,
			UserSelectDisabled = userSelectDisabled,
			ClickSound = new ClickSound
			{
				Enable = enable,
				FileName = fileName
			},
			LoginSettings = new LoginSettings
			{
				LogoutMinutes = logoutMinutes,
				LogoutTypes = logoutTypes,
				LogoutView = logoutView
			}
		};
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				settingModel.ScreenSetting = JsonSerializer.Deserialize<ScreenSetting>(text, ScreenSetting.settingSerializerOptions);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex.ToString());
			}
		}
		return settingModel;
	}

	private string? Get(string key)
	{
		using DbConnection dbConnection = CreateConnection();
		using DbCommand dbCommand = dbConnection.CreateCommand();
		dbCommand.CommandText = $"SELECT value FROM `{"view_settings"}` WHERE `key` = '{key.Replace("'", "''")}'";
		using DbDataReader dbDataReader = dbCommand.ExecuteReader();
		if (dbDataReader.Read())
		{
			return dbDataReader.GetString(dbDataReader.GetOrdinal("value"));
		}
		return null;
	}

	private void Set(string key, string? value)
	{
		key = key.Replace("'", "''");
		value = value?.Replace("'", "''") ?? string.Empty;
		bool flag = false;
		using DbConnection dbConnection = CreateConnection();
		using (DbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.CommandText = $"SELECT 1 FROM `{"view_settings"}` WHERE `key` = '{key}'";
			using DbDataReader dbDataReader = dbCommand.ExecuteReader();
			flag = dbDataReader.Read();
		}
		if (flag)
		{
			using (DbCommand dbCommand2 = dbConnection.CreateCommand())
			{
				dbCommand2.CommandText = $"UPDATE `{"view_settings"}` SET value='{value}',update_time = datetime('now') WHERE `key` = '{key}'";
				dbCommand2.ExecuteNonQuery();
				return;
			}
		}
		using DbCommand dbCommand3 = dbConnection.CreateCommand();
		dbCommand3.CommandText = $"INSERT INTO `{"view_settings"}`(key,value,create_time,update_time) VALUES('{key}','{value}',datetime('now'),datetime('now'))";
		dbCommand3.ExecuteNonQuery();
	}

	public void Save(ScreenSetting screenSetting)
	{
		string value = JsonSerializer.Serialize(screenSetting, ScreenSetting.settingSerializerOptions);
		Set("supervisor-mulitiscreen", value);
	}
}
