using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Runtime.Loader;
using CMS.Environment;
using CMS.Framework.Authorization;
using CommandDotNet;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Spectre.Console;

namespace CMS.Host;

[Command(Description = "Provide some env commands")]
public class Env
{
	private static readonly string LogoText = $"  \r\n   ________  ___________    ____   \r\n  / ____/  |/  / ___/__ \\  / __ \\   Version:    {FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location)?.ProductVersion ?? "Unknown"}\r\n / /   / /|_/ /\\__ \\__/ / / / / /   Env:        {System.Environment.Version}\r\n/ /___/ /  / /___/ / __/_/ /_/ /    OS:         {System.Environment.OSVersion.VersionString}\r\n\\____/_/  /_//____/____(_)____/     System:     {GetSystemInfo()}\r\n\r\n";

	private static string GetSystemInfo()
	{
		try
		{
			if (OperatingSystem.IsWindows())
			{
				ManagementObject managementObject = new ManagementObjectSearcher("SELECT * FROM Win32_Processor").Get().Cast<ManagementObject>().First();
				IEnumerable<ManagementObject> enumerable = new ManagementClass("Win32_ComputerSystem").GetInstances().OfType<ManagementObject>();
				ulong num = 0uL;
				foreach (ManagementObject item in enumerable)
				{
					num += Convert.ToUInt64(item["TotalPhysicalMemory"]);
				}
				return $"{managementObject["Name"]?.ToString()?.Trim()}, {(double)(num / 1024 / 1024) / 1024.0:f5}Gb";
			}
			if (OperatingSystem.IsLinux())
			{
				string path = "/proc/cpuinfo";
				if (File.Exists(path))
				{
					string[] array = File.ReadAllLines(path);
					string value = null;
					ulong num2 = 0uL;
					using (StreamReader streamReader = new StreamReader("/proc/meminfo"))
					{
						string text;
						while ((text = streamReader.ReadLine()) != null)
						{
							if (!text.StartsWith("MemTotal:"))
							{
								continue;
							}
							string[] array2 = text.Split(':');
							if (array2.Length == 2)
							{
								string[] array3 = array2[1].Trim().Split(' ');
								if (array3.Length >= 1 && array3[0].Length > 0)
								{
									num2 = Convert.ToUInt64(array3[0]);
									break;
								}
							}
						}
					}
					string[] array4 = array;
					foreach (string text2 in array4)
					{
						if (text2.StartsWith("model name"))
						{
							value = text2.Split(':')[1].Trim();
						}
						if (string.IsNullOrWhiteSpace(text2))
						{
							break;
						}
					}
					return $"{value}, {(double)(num2 / 1024) / 1024.0:f5}Gb";
				}
			}
			return "Unknow";
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
			return ex.Message;
		}
	}

	internal static void PrintLogo()
	{
		AnsiConsole.WriteLine(LogoText);
	}

	[DefaultCommand]
	public void Info()
	{
		Auth();
		Proc();
		Host();
		Loaded();
	}

	[Command("host", Description = "Get host configuration")]
	public void Host()
	{
		IHost? host = Program._host;
		IWebHostEnvironment webHostEnvironment = ((host != null) ? host.Services.GetRequiredService<IWebHostEnvironment>() : null);
		if (webHostEnvironment != null)
		{
			AnsiConsole.MarkupLine($"\r\nHost info:\r\n    ContentRootPath:        {webHostEnvironment.ContentRootPath}\r\n    WebRootPath:            {webHostEnvironment.WebRootPath}\r\n    EnvironmentName:        {webHostEnvironment.EnvironmentName}\r\n");
		}
	}

	[Command("proc", Description = "Get host process and gc info")]
	public void Proc()
	{
		Process currentProcess = Process.GetCurrentProcess();
		AnsiConsole.MarkupLine($"\r\nProcess info:\r\n    Id:                     {currentProcess.Id}\r\n    VirtualMemorySize64:    {(double)(currentProcess.VirtualMemorySize64 / 1024) / 1024.0}MB\r\n    PrivateMemorySize64:    {(double)(currentProcess.PrivateMemorySize64 / 1024) / 1024.0}MB\r\n    PeakWorkingSet64:       {(double)(currentProcess.PeakWorkingSet64 / 1024) / 1024.0}MB\r\nGC info:\r\n    GC0:                    {GC.CollectionCount(0)}\r\n    GC1:                    {GC.CollectionCount(1)}\r\n    GC2:                    {GC.CollectionCount(2)}\r\n    TotalMemory:            {(double)(GC.GetTotalMemory(forceFullCollection: false) / 1024) / 1024.0}MB\r\n");
	}

	[Command("auth", Description = "Get host auth info, when runned")]
	public void Auth()
	{
		IHost? host = Program._host;
		AppEnvironment appEnvironment = ((host != null) ? host.Services.GetRequiredService<AppEnvironment>() : null);
		if (appEnvironment == null)
		{
			AnsiConsole.MarkupLine("[gray]No app run, must use run to apply auth info[/]");
			return;
		}
		AnsiConsole.MarkupLine($"\r\nRunMode:    {appEnvironment.RunMode}\r\nSN:         {appEnvironment.SN}\r\n");
	}

	[Command("loaded", Description = "Get assembly debug loader loaded")]
	public void Loaded()
	{
		IEnumerable<Assembly> assemblies = AssemblyLoadContext.Default.Assemblies;
		Table table = new Table();
		table.AddColumns("Id", "Version");
		foreach (Assembly item in assemblies)
		{
			AssemblyName name = item.GetName();
			table.AddRow(new Markup(name.Name ?? string.Empty), new Markup(name.Version?.ToString() ?? string.Empty));
		}
		AnsiConsole.Write(table);
	}

	[Command("var", Description = "Get environment variables")]
	public void Var()
	{
		IDictionary environmentVariables = System.Environment.GetEnvironmentVariables();
		IDictionaryEnumerator enumerator = environmentVariables.GetEnumerator();
		List<string> list = new List<string>();
		while (enumerator.MoveNext())
		{
			list.Add($"{enumerator.Key}={enumerator.Value}");
		}
		AnsiConsole.WriteLine(string.Join(", ", list));
	}
}
