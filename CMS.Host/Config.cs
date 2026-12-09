using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CommandDotNet;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Spectre.Console;

namespace CMS.Host;

[Command(Description = "Provide some configuration methods")]
public class Config
{
	[DefaultCommand]
	public void Lookup([Option('f', 531)] bool onlyFile = true, [Option('m', 531)] string? match = null)
	{
		if (!Program.CheckAndPrintIsRunning())
		{
			return;
		}
		IConfigurationRoot configurationRoot = (IConfigurationRoot)Program._host.Services.GetRequiredService<IConfiguration>();
		foreach (IConfigurationProvider provider in configurationRoot.Providers)
		{
			if (!(provider is FileConfigurationProvider fileConfigurationProvider))
			{
				if (!onlyFile)
				{
					AnsiConsole.MarkupLine($"{provider} has {provider.GetChildKeys(null, string.Empty)}");
				}
			}
			else if (string.IsNullOrEmpty(match) || Regex.IsMatch(fileConfigurationProvider.Source.Path, match))
			{
				string text = fileConfigurationProvider.Source.Path;
				if (fileConfigurationProvider.Source.FileProvider is PhysicalFileProvider physicalFileProvider)
				{
					text = Path.Combine(physicalFileProvider.Root, text);
				}
				AnsiConsole.MarkupLine($"{text} with Optional:{fileConfigurationProvider.Source.Optional} ReloadOnChange:{fileConfigurationProvider.Source.ReloadOnChange}");
			}
		}
	}

	[Command("find")]
	public void Find([Operand(559)] string match, [Option('i', 559)] bool ignoreCase = true)
	{
		if (!Program.CheckAndPrintIsRunning())
		{
			return;
		}
		IConfigurationRoot configuration = (IConfigurationRoot)Program._host.Services.GetRequiredService<IConfiguration>();
		foreach (KeyValuePair<string, string> item in from x in configuration.AsEnumerable()
			where x.Key.StartsWith(match, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)
			select x)
		{
			AnsiConsole.WriteLine(item.Key + "=" + (item.Value ?? string.Empty));
		}
	}

	[Command("get")]
	public void Get([Operand(571)] string[] keys)
	{
		if (Program.CheckAndPrintIsRunning())
		{
			IConfigurationRoot configurationRoot = (IConfigurationRoot)Program._host.Services.GetRequiredService<IConfiguration>();
			foreach (string text in keys)
			{
				AnsiConsole.WriteLine(text + "=" + (configurationRoot[text] ?? string.Empty));
			}
		}
	}

	[Command("set")]
	public void Get([Operand(583)] string key, [Operand(583)] string value)
	{
		if (Program.CheckAndPrintIsRunning())
		{
			IConfigurationRoot configurationRoot = (IConfigurationRoot)Program._host.Services.GetRequiredService<IConfiguration>();
			string text = configurationRoot[key];
			configurationRoot[key] = value;
			AnsiConsole.MarkupLine($"Alread set config {key} from [red]{text ?? string.Empty}[/] to [green]{value}[/]");
		}
	}
}
