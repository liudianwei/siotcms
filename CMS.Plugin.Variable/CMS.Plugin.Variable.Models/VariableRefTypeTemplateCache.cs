using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using CMS.Framework.Variable;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 变量引用类型模板缓存
/// </summary>
public class VariableRefTypeTemplateCache
{
	private readonly string _cacheFilePath;

	private readonly Dictionary<int, VariableRefTypeTemplate> _cache;

	private static readonly Lazy<VariableRefTypeTemplateCache> _instance = new Lazy<VariableRefTypeTemplateCache>(() => new VariableRefTypeTemplateCache());

	/// <summary>
	/// 实例
	/// </summary>
	public static VariableRefTypeTemplateCache Instance => _instance.Value;

	/// <summary>
	/// 变量引用类型模板缓存
	/// </summary>
	/// <param name="cacheDirectory"></param>
	public VariableRefTypeTemplateCache(string cacheDirectory = "cache")
	{
		_cacheFilePath = Path.Combine(cacheDirectory, "var_ref_type_templates.json");
		_cache = LoadCache();
	}

	/// <summary>
	/// 获取模板
	/// </summary>
	public VariableRefTypeTemplate? Get(int key)
	{
		if (!_cache.TryGetValue(key, out VariableRefTypeTemplate value))
		{
			return null;
		}
		return value;
	}

	/// <summary>
	/// 设置模板
	/// </summary>
	public void Set(int key, VariableRefTypeTemplate template)
	{
		_cache[key] = template;
		SaveCache();
	}

	/// <summary>
	/// 是否包含指定键
	/// </summary>
	public bool ContainsKey(int key)
	{
		return _cache.ContainsKey(key);
	}

	private Dictionary<int, VariableRefTypeTemplate> LoadCache()
	{
		try
		{
			if (File.Exists(_cacheFilePath))
			{
				return JsonSerializer.Deserialize<Dictionary<int, VariableRefTypeTemplate>>(File.ReadAllText(_cacheFilePath)) ?? new Dictionary<int, VariableRefTypeTemplate>();
			}
		}
		catch
		{
		}
		return new Dictionary<int, VariableRefTypeTemplate>();
	}

	private void SaveCache()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(_cacheFilePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonSerializer.Serialize(_cache);
			File.WriteAllText(_cacheFilePath, contents);
		}
		catch
		{
		}
	}
}
