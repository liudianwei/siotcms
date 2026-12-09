using System.IO;

namespace CMS.Plugin.Scripts.ExecutingProviders;

internal static class ScriptLoader
{
	private static readonly string AssemblyPath = Path.GetDirectoryName(typeof(ScriptLoader).Assembly.Location);

	public static string Load(string name)
	{
		string path = Path.Combine(AssemblyPath, "Codes", name + ".csx");
		if (File.Exists(path))
		{
			return File.ReadAllText(path);
		}
		return string.Empty;
	}
}
