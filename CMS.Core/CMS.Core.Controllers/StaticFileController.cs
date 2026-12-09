using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Core.Controllers;

/// <summary>
/// 静态文件
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class StaticFileController : ControllerBase
{
	public class ExtensionConfig
	{
		public string Base { get; set; } = string.Empty;

		public string?[]? Files { get; set; }

		public JsonElement? Config { get; set; }
	}

	/// <summary>
	/// 获取组件文件
	/// </summary>
	/// <returns>插件信息</returns>
	[HttpGet("widgets")]
	[ProducesResponseType(typeof(string[]), 200)]
	public IActionResult GetWidgets()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "wwwroot", "widgets");
		List<string> list = new List<string>();
		if (Directory.Exists(path))
		{
			string[] directories = Directory.GetDirectories(path);
			foreach (string path2 in directories)
			{
				IEnumerable<string> source = Directory.GetFiles(path2, "index.js").Concat(Directory.GetFiles(path2, "index.*.js"));
				if (source.Any())
				{
					string path3 = source.First();
					list.Add("/widgets/" + Path.GetFileName(path2) + "/" + Path.GetFileName(path3));
				}
			}
		}
		return Ok(list.ToArray());
	}

	/// <summary>
	/// 获取扩展配置
	/// </summary>
	/// <returns></returns>
	[HttpGet("extensions")]
	[ProducesResponseType(typeof(ExtensionConfig[]), 200)]
	public IActionResult GetExtensions()
	{
		string basePath = Path.Combine(AppContext.BaseDirectory, "wwwroot");
		List<ExtensionConfig> list = new List<ExtensionConfig>();
		list.AddRange(FindExtensions(basePath, "widgets"));
		list.AddRange(FindExtensions(basePath, "extensions"));
		return Ok(list);
	}

	private List<ExtensionConfig> FindExtensions(string basePath, string extensions)
	{
		List<ExtensionConfig> results = new List<ExtensionConfig>();
		string path = Path.Combine(basePath, extensions);
		if (!Directory.Exists(path))
		{
			return results;
		}
		Directory.GetDirectories(path).ToList().ForEach((string x) =>
		{
			JsonElement? config = null;
			if (System.IO.File.Exists(Path.Combine(x, "config.json")))
			{
				try
				{
					string json = System.IO.File.ReadAllText(Path.Combine(x, "config.json"));
					config = JsonSerializer.Deserialize<JsonElement>(json);
				}
				catch
				{
				}
			}
			results.Add(new ExtensionConfig
			{
				Base = $"/{extensions}/{Path.GetFileName(x)}/",
				Files = Directory.GetFiles(x).Select(Path.GetFileName).ToArray(),
				Config = config
			});
		});
		return results;
	}
}
