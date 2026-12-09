using System.Collections.Generic;

namespace CMS.Unit.Log.Models;

public class LogModuleKey
{
	public static List<string> LogModuleKeyList { get; } = new List<string> { "ModuleKey:userManagement", "ModuleKey:organization", "ModuleKey:roleClaim", "ModuleKey:userClaim", "ModuleKey:loginLog", "ModuleKey:deviceLog", "ModuleKey:moduleLog", "ModuleKey:formulaLog", "ModuleKey:shift" };
}
