namespace CMS.Supervisor.Models;

public class KeyboardSetting
{
	public bool Enabled { get; set; }

	public bool EnterClose { get; set; }

	public bool DisplayRange { get; set; }

	public string Mode { get; set; } = "number";
}
