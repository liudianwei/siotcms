using System;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Providers;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Interaction.Services;

/// <summary>
/// 工具注册表工厂实现
/// </summary>
public class ToolRegistryFactory : IToolRegistryFactory
{
	private readonly ICmsService _cmsService;

	private readonly ISessionManager _sessionManager;

	private readonly ILoggerFactory _loggerFactory;

	public ToolRegistryFactory(ICmsService cmsService, ISessionManager sessionManager, ILoggerFactory loggerFactory)
	{
		_cmsService = cmsService ?? throw new ArgumentNullException("cmsService");
		_sessionManager = sessionManager ?? throw new ArgumentNullException("sessionManager");
		_loggerFactory = loggerFactory ?? throw new ArgumentNullException("loggerFactory");
	}

	/// <summary>
	/// 创建 CMS 模式的工具注册表（包含 CmsToolProvider）
	/// </summary>
	public IToolRegistry CreateCmsRegistry()
	{
		ToolRegistry toolRegistry = new ToolRegistry();
		toolRegistry.RegisterProvider(new CmsToolProvider(_cmsService, _sessionManager));
		return toolRegistry;
	}

	/// <summary>
	/// 创建智能绑定模式的工具注册表（包含 SmartBindingToolProvider）
	/// </summary>
	public IToolRegistry CreateSmartBindingRegistry()
	{
		ToolRegistry toolRegistry = new ToolRegistry();
		toolRegistry.RegisterProvider(new SmartBindingToolProvider(logger: _loggerFactory.CreateLogger<SmartBindingToolProvider>(), sessionManager: _sessionManager, cmsService: _cmsService));
		return toolRegistry;
	}
}
