using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Log.Models;

namespace CMS.Plugin.RuntimeVariable;

[JsonSerializable(typeof(DeviceLogAddDTO))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.10.46610")]
internal class DeviceLogAddDTOContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<LogType>? _LogType;

	private JsonTypeInfo<DeviceLogAddDTO>? _DeviceLogAddDTO;

	private JsonTypeInfo<Dictionary<string, string>>? _DictionaryStringString;

	private JsonTypeInfo<DateTime>? _DateTime;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<int?>? _NullableInt32;

	private JsonTypeInfo<string>? _String;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions();

	private static readonly JsonEncodedText PropName_Source = JsonEncodedText.Encode("Source");

	private static readonly JsonEncodedText PropName_Device = JsonEncodedText.Encode("Device");

	private static readonly JsonEncodedText PropName_Group = JsonEncodedText.Encode("Group");

	private static readonly JsonEncodedText PropName_TagName = JsonEncodedText.Encode("TagName");

	private static readonly JsonEncodedText PropName_TagDataType = JsonEncodedText.Encode("TagDataType");

	private static readonly JsonEncodedText PropName_PreTagValue = JsonEncodedText.Encode("PreTagValue");

	private static readonly JsonEncodedText PropName_CurrentTagValue = JsonEncodedText.Encode("CurrentTagValue");

	private static readonly JsonEncodedText PropName_TagDescription = JsonEncodedText.Encode("TagDescription");

	private static readonly JsonEncodedText PropName_Page = JsonEncodedText.Encode("Page");

	private static readonly JsonEncodedText PropName_Component = JsonEncodedText.Encode("Component");

	private static readonly JsonEncodedText PropName_Event = JsonEncodedText.Encode("Event");

	private static readonly JsonEncodedText PropName_DynamicParams = JsonEncodedText.Encode("DynamicParams");

	private static readonly JsonEncodedText PropName_UserName = JsonEncodedText.Encode("UserName");

	private static readonly JsonEncodedText PropName_Type = JsonEncodedText.Encode("Type");

	private static readonly JsonEncodedText PropName_RecordTime = JsonEncodedText.Encode("RecordTime");

	/// <summary>
	/// Defines the source generated JSON serialization contract metadata for a given type.
	/// </summary>
	public JsonTypeInfo<LogType> LogType => _LogType ?? (_LogType = (JsonTypeInfo<LogType>)Options.GetTypeInfo(typeof(LogType)));

	/// <summary>
	/// Defines the source generated JSON serialization contract metadata for a given type.
	/// </summary>
	public JsonTypeInfo<DeviceLogAddDTO> DeviceLogAddDTO => _DeviceLogAddDTO ?? (_DeviceLogAddDTO = (JsonTypeInfo<DeviceLogAddDTO>)Options.GetTypeInfo(typeof(DeviceLogAddDTO)));

	/// <summary>
	/// Defines the source generated JSON serialization contract metadata for a given type.
	/// </summary>
	public JsonTypeInfo<Dictionary<string, string>> DictionaryStringString => _DictionaryStringString ?? (_DictionaryStringString = (JsonTypeInfo<Dictionary<string, string>>)Options.GetTypeInfo(typeof(Dictionary<string, string>)));

	/// <summary>
	/// Defines the source generated JSON serialization contract metadata for a given type.
	/// </summary>
	public JsonTypeInfo<DateTime> DateTime => _DateTime ?? (_DateTime = (JsonTypeInfo<DateTime>)Options.GetTypeInfo(typeof(DateTime)));

	/// <summary>
	/// Defines the source generated JSON serialization contract metadata for a given type.
	/// </summary>
	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)Options.GetTypeInfo(typeof(int)));

	/// <summary>
	/// Defines the source generated JSON serialization contract metadata for a given type.
	/// </summary>
	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	/// <summary>
	/// Defines the source generated JSON serialization contract metadata for a given type.
	/// </summary>
	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	/// <summary>
	/// The default <see cref="T:System.Text.Json.Serialization.JsonSerializerContext" /> associated with a default <see cref="T:System.Text.Json.JsonSerializerOptions" /> instance.
	/// </summary>
	public static DeviceLogAddDTOContext Default { get; } = new DeviceLogAddDTOContext(new JsonSerializerOptions(s_defaultOptions));

	/// <summary>
	/// The source-generated options associated with this context.
	/// </summary>
	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<LogType> Create_LogType(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<LogType> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LogType>(options, JsonMetadataServices.GetEnumConverter<LogType>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<DeviceLogAddDTO> Create_DeviceLogAddDTO(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DeviceLogAddDTO> jsonTypeInfo))
		{
			JsonObjectInfoValues<DeviceLogAddDTO> objectInfo = new JsonObjectInfoValues<DeviceLogAddDTO>
			{
				ObjectCreator = () => new DeviceLogAddDTO(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => DeviceLogAddDTOPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = DeviceLogAddDTOSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] DeviceLogAddDTOPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).Source,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).Source = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Source",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).Device,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).Device = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Device",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).Group,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).Group = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Group",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).TagName,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).TagName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TagName",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int?> propertyInfo5 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).TagDataType,
			Setter = (object obj, int? value) =>
			{
				((DeviceLogAddDTO)obj).TagDataType = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TagDataType",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).PreTagValue,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).PreTagValue = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PreTagValue",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).CurrentTagValue,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).CurrentTagValue = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CurrentTagValue",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).TagDescription,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).TagDescription = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TagDescription",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).Page,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).Page = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Page",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).Component,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).Component = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Component",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).Event,
			Setter = (object obj, string? value) =>
			{
				((DeviceLogAddDTO)obj).Event = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Event",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo12 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(DeviceLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((DeviceLogAddDTO)obj).DynamicParams,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((DeviceLogAddDTO)obj).DynamicParams = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DynamicParams",
			JsonPropertyName = null
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<string> propertyInfo13 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((LoginLogAddDTO)obj).UserName,
			Setter = (object obj, string? value) =>
			{
				((LoginLogAddDTO)obj).UserName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UserName",
			JsonPropertyName = null
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<LogType> propertyInfo14 = new JsonPropertyInfoValues<LogType>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((LoginLogAddDTO)obj).Type,
			Setter = (object obj, LogType value) =>
			{
				((LoginLogAddDTO)obj).Type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = null
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<DateTime> propertyInfo15 = new JsonPropertyInfoValues<DateTime>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(LoginLogAddDTO),
			Converter = null,
			Getter = (object obj) => ((LoginLogAddDTO)obj).RecordTime,
			Setter = (object obj, DateTime value) =>
			{
				((LoginLogAddDTO)obj).RecordTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RecordTime",
			JsonPropertyName = null
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		return array;
	}

	private void DeviceLogAddDTOSerializeHandler(Utf8JsonWriter writer, DeviceLogAddDTO? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_Source, value.Source);
		writer.WriteString(PropName_Device, value.Device);
		writer.WriteString(PropName_Group, value.Group);
		writer.WriteString(PropName_TagName, value.TagName);
		writer.WritePropertyName(PropName_TagDataType);
		JsonSerializer.Serialize(writer, value.TagDataType, NullableInt32);
		writer.WriteString(PropName_PreTagValue, value.PreTagValue);
		writer.WriteString(PropName_CurrentTagValue, value.CurrentTagValue);
		writer.WriteString(PropName_TagDescription, value.TagDescription);
		writer.WriteString(PropName_Page, value.Page);
		writer.WriteString(PropName_Component, value.Component);
		writer.WriteString(PropName_Event, value.Event);
		writer.WritePropertyName(PropName_DynamicParams);
		DictionaryStringStringSerializeHandler(writer, value.DynamicParams);
		writer.WriteString(PropName_UserName, value.UserName);
		writer.WritePropertyName(PropName_Type);
		JsonSerializer.Serialize(writer, value.Type, LogType);
		writer.WriteString(PropName_RecordTime, value.RecordTime);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, string>> Create_DictionaryStringString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, string>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, string>>
			{
				ObjectCreator = () => new Dictionary<string, string>(),
				SerializeHandler = DictionaryStringStringSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, string>, string, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringStringSerializeHandler(Utf8JsonWriter writer, Dictionary<string, string>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, string> item in value)
		{
			writer.WriteString(item.Key, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<DateTime> Create_DateTime(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<DateTime> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<DateTime>(options, JsonMetadataServices.DateTimeConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int?> Create_NullableInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<int>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	/// <inheritdoc />
	public DeviceLogAddDTOContext()
		: base(null)
	{
	}

	/// <inheritdoc />
	public DeviceLogAddDTOContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter jsonConverter = options.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(type))
			{
				return ExpandConverter(type, jsonConverter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory jsonConverterFactory)
		{
			converter = jsonConverterFactory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	/// <inheritdoc />
	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(LogType))
		{
			return Create_LogType(options);
		}
		if (type == typeof(DeviceLogAddDTO))
		{
			return Create_DeviceLogAddDTO(options);
		}
		if (type == typeof(Dictionary<string, string>))
		{
			return Create_DictionaryStringString(options);
		}
		if (type == typeof(DateTime))
		{
			return Create_DateTime(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(int?))
		{
			return Create_NullableInt32(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		return null;
	}
}
