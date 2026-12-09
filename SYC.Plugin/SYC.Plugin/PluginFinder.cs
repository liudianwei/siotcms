using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using McMaster.NETCore.Plugins;
using Microsoft.Extensions.Logging;

namespace SYC.Plugin;

public class PluginFinder
{
	private readonly HashSet<Assembly> _sharedAssemblies = new HashSet<Assembly> { Assembly.GetExecutingAssembly() };

	private readonly HashSet<Assembly> _exportAssemblies = new HashSet<Assembly>();

	private readonly List<PluginLoader> _pluginLoaders = new List<PluginLoader>();

	private ILogger? _logger;

	public PluginFinder()
	{
	}

	public PluginFinder(ILogger logger)
	{
		_logger = logger;
	}

	public void AddPluginsFolder(string pluginsFolderPath)
	{
		AddPluginsFolder(pluginsFolderPath, (PluginConfig config) =>
		{
			config.PreferSharedTypes = true;
		});
	}

	public void AddPluginsFolder(string pluginsFolderPath, Action<PluginConfig> configure)
	{
		if (!Directory.Exists(pluginsFolderPath))
		{
			throw new DirectoryNotFoundException(pluginsFolderPath);
		}
		List<string> list = new List<string>();
		string text = ".deps.json";
		string[] directories = Directory.GetDirectories(pluginsFolderPath);
		for (int i = 0; i < directories.Length; i++)
		{
			foreach (string item2 in Directory.EnumerateFiles(directories[i], "*" + text, SearchOption.AllDirectories))
			{
				string fileName = Path.GetFileName(item2);
				string text2 = Path.Combine(path2: fileName.Substring(0, fileName.LastIndexOf(text)) + ".dll", path1: Path.GetDirectoryName(item2) ?? string.Empty);
				if (File.Exists(text2))
				{
					list.Add(text2);
				}
			}
		}
		foreach (string item3 in list)
		{
			try
			{
				PluginLoader pluginLoader = PluginLoader.CreateFromAssemblyFile(item3, (PluginConfig config) =>
				{
					foreach (Assembly sharedAssembly in _sharedAssemblies)
					{
						config.SharedAssemblies.Add(sharedAssembly.GetName());
					}
					configure(config);
				});
				foreach (Type item4 in from t in pluginLoader.LoadDefaultAssembly().GetTypes()
					where typeof(IPluginShared).IsAssignableFrom(t) && !t.IsAbstract
					select t)
				{
					Assembly[] array = (Activator.CreateInstance(item4) as IPluginShared)?.GetSharedAssemblies();
					if (array != null)
					{
						Assembly[] array2 = array;
						foreach (Assembly assembly in array2)
						{
							string localPath = new Uri(assembly.Location).LocalPath;
							AssemblyLoadContext.Default.LoadFromAssemblyPath(localPath);
							_exportAssemblies.Add(assembly);
						}
						_logger?.LogTrace("Load shared assemblies:\nPath: " + item3 + "\nSharedAssemblies: " + JsonSerializer.Serialize(array.Select((Assembly x) => new { x.FullName, x.Location })));
					}
				}
				pluginLoader.Dispose();
			}
			catch (Exception exception)
			{
				_logger?.LogError(exception, "Load shared assemblies failed");
			}
		}
		foreach (string item5 in list)
		{
			_logger?.LogInformation("Load plugin: " + item5);
			try
			{
				PluginLoader item = PluginLoader.CreateFromAssemblyFile(item5, (PluginConfig config) =>
				{
					configure(config);
				});
				_pluginLoaders.Add(item);
			}
			catch (Exception exception2)
			{
				_logger?.LogError(exception2, "Load plugin failed");
			}
		}
	}

	public IEnumerable<T> Find<T>()
	{
		foreach (PluginLoader pluginLoader in _pluginLoaders)
		{
			IEnumerable<Type> enumerable = from t in pluginLoader.LoadDefaultAssembly().GetTypes()
				where typeof(T).IsAssignableFrom(t) && !t.IsAbstract
				select t;
			foreach (Type item in enumerable)
			{
				object obj = Activator.CreateInstance(item);
				if (obj != null)
				{
					yield return (T)obj;
				}
			}
		}
	}
}
