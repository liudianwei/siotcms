namespace CMS.Framework.Variable.VariableConfig;

public static class CollectModeConvertor
{
	public static string? ToString(CollectMode valueType)
	{
		return valueType switch
		{
			CollectMode.Proactive => "服务运行", 
			CollectMode.Reactive => "页面使用", 
			CollectMode.OnDemand => "按需采集", 
			_ => null, 
		};
	}

	public static CollectMode? FromString(string valueString)
	{
		return valueString switch
		{
			"服务运行" => (CollectMode?)CollectMode.Proactive, 
			"页面使用" => CollectMode.Reactive, 
			"按需采集" => CollectMode.OnDemand, 
			_ => null, 
		};
	}
}
