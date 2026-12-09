using System.Collections.Generic;

namespace CMS.Supervisor.Models;

public class SettingModel
{
	public bool IsShowBlockError { get; set; } = true;

	public bool IsFullScreen { get; set; } = true;

	public bool IsFullAllWindow { get; set; }

	public bool IsMenu { get; set; } = true;

	public bool IsShowChartHighFrequencyRefreshFlag { get; set; } = true;

	public bool UserSelectDisabled { get; set; }

	public ScreenSetting? ScreenSetting { get; set; }

	public ClickSound? ClickSound { get; set; }

	public LoginSettings? LoginSettings { get; set; }

	public KeyboardSetting? VirtualKeyboard { get; set; }

	public IDictionary<string, double>? I18NFontScales { get; set; }

	public int LogRemainDays { get; set; }

	public int ScrollBarSize { get; set; }

	public int PermissionMode { get; set; }
}
