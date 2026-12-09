namespace CMS.Unit.Log.Models;

public class ModuleLogGetDTO : LoginLogGetDTO
{
	public string ModuleName { get; set; }

	public string Target { get; set; }

	public string Type { get; set; }
}
