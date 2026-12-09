namespace CMS.Plugin.Interaction.Interfaces;

/// <summary>
/// 工具注册表工厂接口
/// </summary>
public interface IToolRegistryFactory
{
	/// <summary>
	/// 创建 CMS 模式的工具注册表（包含 CmsToolProvider）
	/// </summary>
	IToolRegistry CreateCmsRegistry();

	/// <summary>
	/// 创建智能绑定模式的工具注册表（包含 SmartBindingToolProvider）
	/// </summary>
	IToolRegistry CreateSmartBindingRegistry();
}
