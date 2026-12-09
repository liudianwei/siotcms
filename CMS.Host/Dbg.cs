using System;
using System.Diagnostics;
using CommandDotNet;
using Spectre.Console;

namespace CMS.Host;

[Command(Description = "Provide some debug command for runtime")]
public class Dbg
{
	[Command("attack", Description = "Will try to launch debugger")]
	public void Attack()
	{
		if (Debugger.Launch())
		{
			AnsiConsole.MarkupLine("[red]Debugger launch fail[/]");
		}
		else
		{
			AnsiConsole.MarkupLine("[green]Debugger launch succeed[/]");
		}
	}

	[Command("attacked", Description = "Get is debugger attacked")]
	public void Attacked()
	{
		if (Debugger.IsAttached)
		{
			AnsiConsole.MarkupLine("[green]Is already attacked[/]");
		}
		else
		{
			AnsiConsole.MarkupLine("[gray]No debugger attacked[/]");
		}
	}

	[Command("gc", Description = "Invoke gc full now")]
	public void Gc([Option('g', "generation", 323)] int? g = null, [Option('m', "mode", 323)] GCCollectionMode mode = GCCollectionMode.Default)
	{
		if (!g.HasValue)
		{
			GC.Collect();
		}
		else
		{
			GC.Collect(g.Value, mode);
		}
		AnsiConsole.MarkupLine("[green]Already call gc[/]");
	}
}
