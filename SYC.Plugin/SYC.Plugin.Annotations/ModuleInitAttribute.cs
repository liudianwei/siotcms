using System;
using System.Threading.Tasks;
using Structing.Core;
using Structing.Core.Annotations;

namespace SYC.Plugin.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class ModuleInitAttribute : ReadyModuleAttribute
{
	private static readonly string ModuleInitTypeName = typeof(IModuleInit).FullName;

	public Type? ModuleInitType { get; set; }

	public ModuleInitAttribute()
	{
	}

	public ModuleInitAttribute(Type moduleInitType)
	{
		ModuleInitType = moduleInitType ?? throw new ArgumentNullException("moduleInitType");
	}

	public override Task ReadyAsync(IReadyContext context, Type targetType)
	{
		Type type = ModuleInitType ?? targetType;
		if (type.GetInterface(ModuleInitTypeName) == null)
		{
			throw new ArgumentException($"Type {type} is not implement {ModuleInitTypeName}");
		}
		return ((IModuleInit)Activator.CreateInstance(type)).InitAsync(context);
	}
}
