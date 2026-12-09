using System.Text.Json;

namespace CMS.Framework.Variable;

public static class TunnelInfoExtensions
{
	public static TConfig? GetConfig<TConfig>(this TunnelInfo info)
	{
		if (info.Config.HasValue)
		{
			TConfig val = info.Config.Value.Deserialize<TConfig>(VariableConsts.VariableConfigSerializerOptions);
			if (val != null)
			{
				return val;
			}
		}
		return default;
	}
}
