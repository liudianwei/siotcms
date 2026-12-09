using System;
using System.Collections.Generic;
using System.Linq;
using Structing.Core;

namespace SYC.Plugin;

public static class PluginExtensions
{
	public static PluginCollection GetPluginCollection(this PluginFinder finder)
	{
		PluginCollection pluginCollection = new PluginCollection();
		foreach (IPluginEntry item in finder.Find<IPluginEntry>())
		{
			pluginCollection.Add(item);
		}
		return pluginCollection;
	}

	public static IEnumerable<IPluginEntry> GetAllPlugin(this IPluginEntry entry)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		return GetAll(entry);
	}

	private static IEnumerable<T> GetAll<T>(T entry) where T : IModuleEntry
	{
		IEnumerable<T> ms = new T[1] { entry };
		while (ms.Any())
		{
			foreach (T item in ms)
			{
				yield return item;
			}
			ms = ms.Where((T x) => x is IEnumerable<T>).SelectMany((T x) => (IEnumerable<T>)(object)x);
		}
	}
}
