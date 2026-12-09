using System;

namespace Microsoft.Extensions.Configuration;

public static class ConfigurationExtensions
{
	public static string GetRequiredValue(this IConfiguration configuration, string name)
	{
		return configuration[name] ?? throw new InvalidOperationException("Configuration missing value for: " + ((configuration is IConfigurationSection configurationSection) ? (configurationSection.Path + ":" + name) : name));
	}
}
