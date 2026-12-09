using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CommandDotNet;
using SYC.Plugin;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace CMS.Host;

[Command(Description = "Provide some plugins command")]
public class Plugins
{
	[DefaultCommand]
	public void List()
	{
		Table table = new Table();
		table.AddColumns("Id", "Version", "Path");
		foreach (IPluginEntry module in Program.modules)
		{
			Assembly assembly = module.GetType().Assembly;
			IRenderable[] array = new IRenderable[3]
			{
				new Markup(assembly.GetName().Name ?? string.Empty),
				new Markup(assembly.GetName().Version?.ToString() ?? string.Empty),
				null
			};
			string directoryName = Path.GetDirectoryName(assembly.Location);
			array[2] = new Markup("link", new Style(null, null, null, directoryName));
			table.AddRow(array);
		}
		AnsiConsole.Write(table);
	}

	[Command("dep", Description = "Get assembly referenced assemblies")]
	public void Dependency([Operand("n", 613)] string name)
	{
		IPluginEntry pluginEntry = Program.modules.FirstOrDefault((IPluginEntry x) => x.GetType().Assembly.GetName().Name == name);
		if (pluginEntry == null)
		{
			Console.WriteLine("Can't find module " + name);
			return;
		}
		AssemblyName[] referencedAssemblies = pluginEntry.GetType().Assembly.GetReferencedAssemblies();
		Table table = new Table();
		table.AddColumns("Id", "Version");
		AssemblyName[] array = referencedAssemblies;
		foreach (AssemblyName assemblyName in array)
		{
			table.AddRow(new Markup(assemblyName.Name ?? string.Empty), new Markup(assemblyName.Version?.ToString() ?? string.Empty));
		}
		AnsiConsole.Write(table);
	}
}
