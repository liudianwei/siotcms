using System.Collections.Generic;
using System.Text.Json;

namespace CMS.Supervisor.Models;

public class ScreenSetting
{
	public static readonly JsonSerializerOptions settingSerializerOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public const string TypeHomeScreen = "homeScreen";

	public const string TypeAllScreen = "allScreen";

	public const string TypecustomScreen = "customScreen";

	public const string AdapterModeAuto = "auto";

	public const string AdapterModeDefault = "default";

	public const string AdapterModeWidth = "width";

	public const string AdapterModeHeight = "height";

	public string? Type { get; set; } = "homeScreen";

	public HomeScreen? HomeScreen { get; set; } = new HomeScreen();

	public FullAllWindow? AllScreen { get; set; } = new FullAllWindow();

	public List<ScreenCustomScreenItem> CustomScreen { get; set; } = new List<ScreenCustomScreenItem>();
}
