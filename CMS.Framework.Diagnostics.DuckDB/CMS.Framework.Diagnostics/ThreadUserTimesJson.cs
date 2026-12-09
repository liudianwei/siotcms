using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Diagnostics.Helpers;

namespace CMS.Framework.Diagnostics;

[JsonSerializable(typeof(IReadOnlyDictionary<int, IThreadUserTime>))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true)]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.10.11423")]
internal class ThreadUserTimesJson : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<double>? _Double;

	private JsonTypeInfo<IThreadUserTime>? _IThreadUserTime;

	private JsonTypeInfo<IReadOnlyDictionary<int, IThreadUserTime>>? _IReadOnlyDictionaryInt32IThreadUserTime;

	private JsonTypeInfo<TimeSpan>? _TimeSpan;

	private JsonTypeInfo<int>? _Int32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private static readonly JsonEncodedText PropName_lastTotalTime = JsonEncodedText.Encode("lastTotalTime");

	private static readonly JsonEncodedText PropName_lastCpuUsaged = JsonEncodedText.Encode("lastCpuUsaged");

	public JsonTypeInfo<double> Double => _Double ?? (_Double = (JsonTypeInfo<double>)Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<IThreadUserTime> IThreadUserTime => _IThreadUserTime ?? (_IThreadUserTime = (JsonTypeInfo<IThreadUserTime>)Options.GetTypeInfo(typeof(IThreadUserTime)));

	public JsonTypeInfo<IReadOnlyDictionary<int, IThreadUserTime>> IReadOnlyDictionaryInt32IThreadUserTime => _IReadOnlyDictionaryInt32IThreadUserTime ?? (_IReadOnlyDictionaryInt32IThreadUserTime = (JsonTypeInfo<IReadOnlyDictionary<int, IThreadUserTime>>)Options.GetTypeInfo(typeof(IReadOnlyDictionary<int, IThreadUserTime>)));

	public JsonTypeInfo<TimeSpan> TimeSpan => _TimeSpan ?? (_TimeSpan = (JsonTypeInfo<TimeSpan>)Options.GetTypeInfo(typeof(TimeSpan)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)Options.GetTypeInfo(typeof(int)));

	public static ThreadUserTimesJson Default { get; } = new ThreadUserTimesJson(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(options, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<IThreadUserTime> Create_IThreadUserTime(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IThreadUserTime> jsonTypeInfo))
		{
			JsonObjectInfoValues<IThreadUserTime> objectInfo = new JsonObjectInfoValues<IThreadUserTime>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => IThreadUserTimePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = IThreadUserTimeSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] IThreadUserTimePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<TimeSpan> propertyInfo = new JsonPropertyInfoValues<TimeSpan>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = true,
			DeclaringType = typeof(IThreadUserTime),
			Converter = null,
			Getter = (object obj) => ((IThreadUserTime)obj).LastTotalTime,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastTotalTime",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<double> propertyInfo2 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = true,
			DeclaringType = typeof(IThreadUserTime),
			Converter = null,
			Getter = (object obj) => ((IThreadUserTime)obj).LastCpuUsaged,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastCpuUsaged",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void IThreadUserTimeSerializeHandler(Utf8JsonWriter writer, IThreadUserTime? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_lastTotalTime);
		JsonSerializer.Serialize(writer, value.LastTotalTime, TimeSpan);
		writer.WriteNumber(PropName_lastCpuUsaged, value.LastCpuUsaged);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<IReadOnlyDictionary<int, IThreadUserTime>> Create_IReadOnlyDictionaryInt32IThreadUserTime(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyDictionary<int, IThreadUserTime>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyDictionary<int, IThreadUserTime>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyDictionary<int, IThreadUserTime>>
			{
				ObjectCreator = () => new Dictionary<int, IThreadUserTime>(),
				SerializeHandler = null
			};
			jsonTypeInfo = JsonMetadataServices.CreateIReadOnlyDictionaryInfo<IReadOnlyDictionary<int, IThreadUserTime>, int, IThreadUserTime>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<TimeSpan> Create_TimeSpan(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TimeSpan> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TimeSpan>(options, JsonMetadataServices.TimeSpanConverter);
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

	public ThreadUserTimesJson()
		: base(null)
	{
	}

	public ThreadUserTimesJson(JsonSerializerOptions options)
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

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(IThreadUserTime))
		{
			return Create_IThreadUserTime(options);
		}
		if (type == typeof(IReadOnlyDictionary<int, IThreadUserTime>))
		{
			return Create_IReadOnlyDictionaryInt32IThreadUserTime(options);
		}
		if (type == typeof(TimeSpan))
		{
			return Create_TimeSpan(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		return null;
	}
}
