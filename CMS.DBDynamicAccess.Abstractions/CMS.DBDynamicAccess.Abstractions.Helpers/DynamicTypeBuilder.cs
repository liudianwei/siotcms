using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace CMS.DBDynamicAccess.Abstractions.Helpers;

public static class DynamicTypeBuilder
{
	public static Type CreateType(string typeName, Dictionary<string, Type> properties, Dictionary<string, CustomAttributeBuilder> attributeBuilders)
	{
		TypeBuilder typeBuilder = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("DynamicAssembly"), AssemblyBuilderAccess.Run).DefineDynamicModule("DynamicModule").DefineType(typeName, TypeAttributes.Public);
		foreach (KeyValuePair<string, Type> property in properties)
		{
			CustomAttributeBuilder attributeBuilder = (attributeBuilders.ContainsKey(property.Key) ? attributeBuilders[property.Key] : null);
			CreateProperty(typeBuilder, property.Key, property.Value, attributeBuilder);
		}
		return typeBuilder.CreateType();
	}

	private static void CreateProperty(TypeBuilder typeBuilder, string propertyName, Type propertyType, CustomAttributeBuilder? attributeBuilder = null)
	{
		FieldBuilder field = typeBuilder.DefineField("_" + propertyName, propertyType, FieldAttributes.Private);
		PropertyBuilder propertyBuilder = typeBuilder.DefineProperty(propertyName, PropertyAttributes.HasDefault, propertyType, null);
		MethodBuilder methodBuilder = typeBuilder.DefineMethod("get_" + propertyName, MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName, propertyType, Type.EmptyTypes);
		ILGenerator iLGenerator = methodBuilder.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldfld, field);
		iLGenerator.Emit(OpCodes.Ret);
		MethodBuilder methodBuilder2 = typeBuilder.DefineMethod("set_" + propertyName, MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName, null, new Type[1] { propertyType });
		ILGenerator iLGenerator2 = methodBuilder2.GetILGenerator();
		iLGenerator2.Emit(OpCodes.Ldarg_0);
		iLGenerator2.Emit(OpCodes.Ldarg_1);
		iLGenerator2.Emit(OpCodes.Stfld, field);
		iLGenerator2.Emit(OpCodes.Ret);
		propertyBuilder.SetGetMethod(methodBuilder);
		propertyBuilder.SetSetMethod(methodBuilder2);
		if (attributeBuilder != null)
		{
			propertyBuilder.SetCustomAttribute(attributeBuilder);
		}
	}

	public static bool IsTypeExists(string typeName)
	{
		return !(Type.GetType(typeName) == null);
	}

	public static object CreateObjectWithProperties(Type type, IDictionary<string, object?> propertyValues)
	{
		if (type == null)
		{
			throw new ArgumentNullException("动态创建对象失败，类型不能为null");
		}
		object obj = Activator.CreateInstance(type);
		if (obj != null)
		{
			foreach (KeyValuePair<string, object> propertyValue in propertyValues)
			{
				PropertyInfo property = type.GetProperty(propertyValue.Key);
				if (property != null && property.CanWrite)
				{
					property.SetValue(obj, propertyValue.Value);
				}
			}
		}
		return obj;
	}

	public static object ObjectPropertiesSet(object instance, IDictionary<string, object?> propertyValues)
	{
		if (instance == null)
		{
			throw new Exception("动态对象设置属性失败，对象不能为null");
		}
		Type type = instance.GetType();
		if (instance != null)
		{
			foreach (KeyValuePair<string, object> propertyValue in propertyValues)
			{
				PropertyInfo property = type.GetProperty(propertyValue.Key);
				if (property != null && property.CanWrite)
				{
					property.SetValue(instance, propertyValue.Value);
				}
			}
		}
		return instance;
	}
}
