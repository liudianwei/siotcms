using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace CMS.Supervisor.Utils;

public class NeutralHelper
{
	private const string _neutralConfigPath = "neutral";

	private const string _neutralConfigFileName = "config.json";

	private const string _wwwrootConfigFilePath = "host/wwwroot/config.json";

	private const string _wwwrootConfigFileHideHandbookKey = "handbookHidden";

	private const string _defaultStratupImagePath = "ref-bin/client/resources/app/images/start-page.png";

	private const string _defaultUpdateImagePath = "update.png";

	public static void ApplyNeutral()
	{
		NeutralConfig neutralConfig = GetNeutralConfig();
		if (neutralConfig == null)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(neutralConfig.StartupImageFileName))
		{
			string text = Path.Combine(AppContext.BaseDirectory, "neutral", neutralConfig.StartupImageFileName);
			if (File.Exists(text))
			{
				File.Copy(text, "ref-bin/client/resources/app/images/start-page.png", overwrite: true);
			}
		}
		if (!string.IsNullOrWhiteSpace(neutralConfig.UpdateImageFileName))
		{
			string text2 = Path.Combine(AppContext.BaseDirectory, "neutral", neutralConfig.UpdateImageFileName);
			if (File.Exists(text2))
			{
				File.Copy(text2, "update.png", overwrite: true);
			}
		}
		string text3 = Path.Combine(AppContext.BaseDirectory, "host/wwwroot/config.json");
		if (File.Exists(text3))
		{
			SetConfigValue(text3, "handbookHidden", neutralConfig.HideHandbook);
		}
	}

	private static NeutralConfig? GetNeutralConfig()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "neutral", "config.json");
		if (!File.Exists(path))
		{
			return null;
		}
		return JsonSerializer.Deserialize<NeutralConfig>(File.ReadAllText(path));
	}

	private static void SetConfigValue(string configFilePath, string key, object value)
	{
		JsonNode jsonNode = JsonNode.Parse(File.ReadAllText(configFilePath));
		if (value is bool)
		{
			jsonNode[key] = (bool)value;
		}
		else
		{
			if (!(value is string))
			{
				throw new NotSupportedException();
			}
			jsonNode[key] = (string)value;
		}
		string contents = jsonNode.ToString();
		File.WriteAllText(configFilePath, contents);
	}
}
