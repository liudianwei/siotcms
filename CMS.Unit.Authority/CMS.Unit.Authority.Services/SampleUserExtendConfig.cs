using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Framework.Models.ObjectExtending;
using CMS.Unit.Authority.Services.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CMS.Unit.Authority.Services;

public class SampleUserExtendConfig : IUserExtendConfig
{
	public List<CMSExtraPropertyConfig> GetExtraPropertyConfigs()
	{
		List<CMSExtraPropertyConfig> list = new List<CMSExtraPropertyConfig>();
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SampleUserExtendConfig.json");
		if (File.Exists(path))
		{
			JToken jToken = JObject.Parse(File.ReadAllText(path)).SelectToken("ExtraPropertyConfigs");
			if (jToken != null)
			{
				list = JsonConvert.DeserializeObject<List<CMSExtraPropertyConfig>>(jToken.ToString());
			}
		}
		return list ?? new List<CMSExtraPropertyConfig>();
	}

	public Task<List<CMSExtraPropertyDataSource>> GetUserExtraPropertyDataSourceAsync(string extraPropertyConfigCode)
	{
		List<CMSExtraPropertyDataSource> list = new List<CMSExtraPropertyDataSource>();
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SampleUserExtendConfig.json");
		if (File.Exists(path))
		{
			JToken jToken = JObject.Parse(File.ReadAllText(path)).SelectToken("ExtraPropertyDataSource." + extraPropertyConfigCode);
			if (jToken != null)
			{
				list = JsonConvert.DeserializeObject<List<CMSExtraPropertyDataSource>>(jToken.ToString());
			}
		}
		return Task.FromResult(list ?? new List<CMSExtraPropertyDataSource>());
	}
}
