using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CommandDotNet;
using Spectre.Console;

namespace CMS.Host;

[Command(Description = "The logs command, you can use like linux command to operate log files")]
public class Logs
{
	private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

	[DefaultCommand]
	public void List()
	{
		if (!Directory.Exists(LogPath))
		{
			AnsiConsole.MarkupLine("[yellow]Now is nothing logs[/]");
			return;
		}
		List<string> list = Directory.EnumerateFiles(LogPath, "*", SearchOption.AllDirectories).ToList();
		AnsiConsole.MarkupLine($"[green]Found {list.Count} log file[/]");
		foreach (string item in list)
		{
			AnsiConsole.WriteLine(Path.GetRelativePath(LogPath, item));
		}
	}

	[Command("cat", Description = "Captche the file content")]
	public void Cat([Operand(44, Description = "File name relative to host")] string fn)
	{
		string text = Path.Combine(LogPath, fn);
		if (File.Exists(text))
		{
			AnsiConsole.MarkupLine("[green]Result for file " + text + " content[/]");
			using FileStream stream = File.OpenRead(text);
			using StreamReader streamReader = new StreamReader(stream);
			string text2 = null;
			while ((text2 = streamReader.ReadLine()) != null)
			{
				AnsiConsole.WriteLine(text2);
			}
			return;
		}
		AnsiConsole.MarkupLine("[red]File " + text + " not found![/]");
	}

	[Command("info", Description = "Get log file information")]
	public void Info([Operand(66, Description = "File name relative to host")] string fn)
	{
		string text = Path.Combine(LogPath, fn);
		if (File.Exists(text))
		{
			AnsiConsole.MarkupLine("[green]Result for file " + text + " content[/]");
			long num = 0L;
			using (FileStream fileStream = File.OpenRead(text))
			{
				num = fileStream.Length;
			}
			AnsiConsole.MarkupLine($"Size:{(double)num / 1024.0:F4}KB LastWriteTime:{File.GetLastWriteTime(text):yyyy-MM-dd HH:mm:ss}");
		}
		else
		{
			AnsiConsole.MarkupLine("[red]File " + text + " not found![/]");
		}
	}

	[Command("wc", Description = "Get log file line count")]
	public void Wc([Operand(85, Description = "File name relative to host")] string fn)
	{
		string text = Path.Combine(LogPath, fn);
		if (File.Exists(text))
		{
			AnsiConsole.MarkupLine("[green]Result for file " + text + " content[/]");
			int num = 0;
			using (FileStream stream = File.OpenRead(text))
			{
				using StreamReader streamReader = new StreamReader(stream);
				while (streamReader.ReadLine() != null)
				{
					num++;
				}
			}
			AnsiConsole.WriteLine(num);
		}
		else
		{
			AnsiConsole.MarkupLine("[red]File " + text + " not found![/]");
		}
	}

	[Command("grep", Description = "Regex match log file words or lines")]
	public void Grep([Operand(108, Description = "File name relative to host")] string fn, [Operand(109, Description = "The regex match")] string regex, [Option("ignoreCase", 105, Description = "Is ignore case")] bool ignoreCase, [Option("workMatch", 119, Description = "If true, will make regex arg match line")] bool workMatch = true)
	{
		if (workMatch)
		{
			regex = "(.*?" + regex + ".*)";
		}
		string text = Path.Combine(LogPath, fn);
		if (File.Exists(text))
		{
			string input = File.ReadAllText(text);
			RegexOptions regexOptions = RegexOptions.Multiline;
			if (ignoreCase)
			{
				regexOptions |= RegexOptions.IgnoreCase;
			}
			MatchCollection matchCollection = Regex.Matches(input, regex, regexOptions);
			if (matchCollection.Count != 0)
			{
				AnsiConsole.MarkupLine($"[green]Matched {matchCollection.Count} result[/]");
				{
					foreach (Match item in matchCollection)
					{
						AnsiConsole.MarkupLine("[yellow]Result " + item.Name + "[/]");
						AnsiConsole.WriteLine(item.Value);
					}
					return;
				}
			}
			AnsiConsole.MarkupLine("[yellow]Nothing matched[/]");
		}
		else
		{
			AnsiConsole.MarkupLine("[red]File " + text + " not found![/]");
		}
	}
}
