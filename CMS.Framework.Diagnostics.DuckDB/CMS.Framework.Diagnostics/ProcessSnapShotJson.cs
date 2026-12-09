using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Diagnostics.Helpers.Models;
using Microsoft.Diagnostics.Runtime;

namespace CMS.Framework.Diagnostics;

[JsonSerializable(typeof(ProcessSnapShot))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true)]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.10.11423")]
internal class ProcessSnapShotJson : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<double>? _Double;

	private JsonTypeInfo<ProcessSnapShot>? _ProcessSnapShot;

	private JsonTypeInfo<RuntimeSnapshot>? _RuntimeSnapshot;

	private JsonTypeInfo<ThreadPoolSnapshot>? _ThreadPoolSnapshot;

	private JsonTypeInfo<ThreadPoolSnapshot?>? _NullableThreadPoolSnapshot;

	private JsonTypeInfo<ThreadSnapshot>? _ThreadSnapshot;

	private JsonTypeInfo<ThreadStackFrame>? _ThreadStackFrame;

	private JsonTypeInfo<ClrThreadState>? _ClrThreadState;

	private JsonTypeInfo<IList<ThreadSnapshot>>? _IListThreadSnapshot;

	private JsonTypeInfo<IReadOnlyDictionary<string, double>>? _IReadOnlyDictionaryStringDouble;

	private JsonTypeInfo<IReadOnlyList<ThreadStackFrame>>? _IReadOnlyListThreadStackFrame;

	private JsonTypeInfo<DateTime>? _DateTime;

	private JsonTypeInfo<Version>? _Version;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<int?>? _NullableInt32;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<uint>? _UInt32;

	private JsonTypeInfo<ulong>? _UInt64;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private static readonly JsonEncodedText PropName_cpuUsaged = JsonEncodedText.Encode("cpuUsaged");

	private static readonly JsonEncodedText PropName_runtimeSnapshot = JsonEncodedText.Encode("runtimeSnapshot");

	private static readonly JsonEncodedText PropName_threadUserTime = JsonEncodedText.Encode("threadUserTime");

	private static readonly JsonEncodedText PropName_time = JsonEncodedText.Encode("time");

	private static readonly JsonEncodedText PropName_fileName = JsonEncodedText.Encode("fileName");

	private static readonly JsonEncodedText PropName_version = JsonEncodedText.Encode("version");

	private static readonly JsonEncodedText PropName_threadPool = JsonEncodedText.Encode("threadPool");

	private static readonly JsonEncodedText PropName_threads = JsonEncodedText.Encode("threads");

	private static readonly JsonEncodedText PropName_minThread = JsonEncodedText.Encode("minThread");

	private static readonly JsonEncodedText PropName_maxThread = JsonEncodedText.Encode("maxThread");

	private static readonly JsonEncodedText PropName_idleWorkerThreads = JsonEncodedText.Encode("idleWorkerThreads");

	private static readonly JsonEncodedText PropName_activeWorkerThreads = JsonEncodedText.Encode("activeWorkerThreads");

	private static readonly JsonEncodedText PropName_retiredWorkerThreads = JsonEncodedText.Encode("retiredWorkerThreads");

	private static readonly JsonEncodedText PropName_cpuUtilization = JsonEncodedText.Encode("cpuUtilization");

	private static readonly JsonEncodedText PropName_freeCompletionPorts = JsonEncodedText.Encode("freeCompletionPorts");

	private static readonly JsonEncodedText PropName_totalCompletionPorts = JsonEncodedText.Encode("totalCompletionPorts");

	private static readonly JsonEncodedText PropName_totalThreads = JsonEncodedText.Encode("totalThreads");

	private static readonly JsonEncodedText PropName_osThreadId = JsonEncodedText.Encode("osThreadId");

	private static readonly JsonEncodedText PropName_lockCount = JsonEncodedText.Encode("lockCount");

	private static readonly JsonEncodedText PropName_isGc = JsonEncodedText.Encode("isGc");

	private static readonly JsonEncodedText PropName_state = JsonEncodedText.Encode("state");

	private static readonly JsonEncodedText PropName_isFinalizer = JsonEncodedText.Encode("isFinalizer");

	private static readonly JsonEncodedText PropName_stackBase = JsonEncodedText.Encode("stackBase");

	private static readonly JsonEncodedText PropName_stackLimit = JsonEncodedText.Encode("stackLimit");

	private static readonly JsonEncodedText PropName_isThreadPool = JsonEncodedText.Encode("isThreadPool");

	private static readonly JsonEncodedText PropName_stackFrames = JsonEncodedText.Encode("stackFrames");

	private static readonly JsonEncodedText PropName_stackPointer = JsonEncodedText.Encode("stackPointer");

	private static readonly JsonEncodedText PropName_instructionPointer = JsonEncodedText.Encode("instructionPointer");

	private static readonly JsonEncodedText PropName_stackTrace = JsonEncodedText.Encode("stackTrace");

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<double> Double => _Double ?? (_Double = (JsonTypeInfo<double>)Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<ProcessSnapShot> ProcessSnapShot => _ProcessSnapShot ?? (_ProcessSnapShot = (JsonTypeInfo<ProcessSnapShot>)Options.GetTypeInfo(typeof(ProcessSnapShot)));

	public JsonTypeInfo<RuntimeSnapshot> RuntimeSnapshot => _RuntimeSnapshot ?? (_RuntimeSnapshot = (JsonTypeInfo<RuntimeSnapshot>)Options.GetTypeInfo(typeof(RuntimeSnapshot)));

	public JsonTypeInfo<ThreadPoolSnapshot> ThreadPoolSnapshot => _ThreadPoolSnapshot ?? (_ThreadPoolSnapshot = (JsonTypeInfo<ThreadPoolSnapshot>)Options.GetTypeInfo(typeof(ThreadPoolSnapshot)));

	public JsonTypeInfo<ThreadPoolSnapshot?> NullableThreadPoolSnapshot => _NullableThreadPoolSnapshot ?? (_NullableThreadPoolSnapshot = (JsonTypeInfo<ThreadPoolSnapshot?>)Options.GetTypeInfo(typeof(ThreadPoolSnapshot?)));

	public JsonTypeInfo<ThreadSnapshot> ThreadSnapshot => _ThreadSnapshot ?? (_ThreadSnapshot = (JsonTypeInfo<ThreadSnapshot>)Options.GetTypeInfo(typeof(ThreadSnapshot)));

	public JsonTypeInfo<ThreadStackFrame> ThreadStackFrame => _ThreadStackFrame ?? (_ThreadStackFrame = (JsonTypeInfo<ThreadStackFrame>)Options.GetTypeInfo(typeof(ThreadStackFrame)));

	public JsonTypeInfo<ClrThreadState> ClrThreadState => _ClrThreadState ?? (_ClrThreadState = (JsonTypeInfo<ClrThreadState>)Options.GetTypeInfo(typeof(ClrThreadState)));

	public JsonTypeInfo<IList<ThreadSnapshot>> IListThreadSnapshot => _IListThreadSnapshot ?? (_IListThreadSnapshot = (JsonTypeInfo<IList<ThreadSnapshot>>)Options.GetTypeInfo(typeof(IList<ThreadSnapshot>)));

	public JsonTypeInfo<IReadOnlyDictionary<string, double>> IReadOnlyDictionaryStringDouble => _IReadOnlyDictionaryStringDouble ?? (_IReadOnlyDictionaryStringDouble = (JsonTypeInfo<IReadOnlyDictionary<string, double>>)Options.GetTypeInfo(typeof(IReadOnlyDictionary<string, double>)));

	public JsonTypeInfo<IReadOnlyList<ThreadStackFrame>> IReadOnlyListThreadStackFrame => _IReadOnlyListThreadStackFrame ?? (_IReadOnlyListThreadStackFrame = (JsonTypeInfo<IReadOnlyList<ThreadStackFrame>>)Options.GetTypeInfo(typeof(IReadOnlyList<ThreadStackFrame>)));

	public JsonTypeInfo<DateTime> DateTime => _DateTime ?? (_DateTime = (JsonTypeInfo<DateTime>)Options.GetTypeInfo(typeof(DateTime)));

	public JsonTypeInfo<Version> Version => _Version ?? (_Version = (JsonTypeInfo<Version>)Options.GetTypeInfo(typeof(Version)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<uint> UInt32 => _UInt32 ?? (_UInt32 = (JsonTypeInfo<uint>)Options.GetTypeInfo(typeof(uint)));

	public JsonTypeInfo<ulong> UInt64 => _UInt64 ?? (_UInt64 = (JsonTypeInfo<ulong>)Options.GetTypeInfo(typeof(ulong)));

	public static ProcessSnapShotJson Default { get; } = new ProcessSnapShotJson(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(options, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ProcessSnapShot> Create_ProcessSnapShot(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ProcessSnapShot> jsonTypeInfo))
		{
			JsonObjectInfoValues<ProcessSnapShot> objectInfo = new JsonObjectInfoValues<ProcessSnapShot>
			{
				ObjectCreator = () => new ProcessSnapShot(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ProcessSnapShotPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = ProcessSnapShotSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ProcessSnapShotPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<double> propertyInfo = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProcessSnapShot),
			Converter = null,
			Getter = (object obj) => ((ProcessSnapShot)obj).CpuUsaged,
			Setter = (object obj, double value) =>
			{
				((ProcessSnapShot)obj).CpuUsaged = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuUsaged",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<RuntimeSnapshot> propertyInfo2 = new JsonPropertyInfoValues<RuntimeSnapshot>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProcessSnapShot),
			Converter = null,
			Getter = (object obj) => ((ProcessSnapShot)obj).RuntimeSnapshot,
			Setter = (object obj, RuntimeSnapshot value) =>
			{
				((ProcessSnapShot)obj).RuntimeSnapshot = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RuntimeSnapshot",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<IReadOnlyDictionary<string, double>> propertyInfo3 = new JsonPropertyInfoValues<IReadOnlyDictionary<string, double>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ProcessSnapShot),
			Converter = null,
			Getter = (object obj) => ((ProcessSnapShot)obj).ThreadUserTime,
			Setter = (object obj, IReadOnlyDictionary<string, double>? value) =>
			{
				((ProcessSnapShot)obj).ThreadUserTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ThreadUserTime",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void ProcessSnapShotSerializeHandler(Utf8JsonWriter writer, ProcessSnapShot? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_cpuUsaged, value.CpuUsaged);
		writer.WritePropertyName(PropName_runtimeSnapshot);
		RuntimeSnapshotSerializeHandler(writer, value.RuntimeSnapshot);
		writer.WritePropertyName(PropName_threadUserTime);
		IReadOnlyDictionaryStringDoubleSerializeHandler(writer, value.ThreadUserTime);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RuntimeSnapshot> Create_RuntimeSnapshot(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RuntimeSnapshot> jsonTypeInfo))
		{
			JsonObjectInfoValues<RuntimeSnapshot> objectInfo = new JsonObjectInfoValues<RuntimeSnapshot>
			{
				ObjectCreator = () => default,
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RuntimeSnapshotPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RuntimeSnapshotSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RuntimeSnapshotPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<DateTime> propertyInfo = new JsonPropertyInfoValues<DateTime>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RuntimeSnapshot),
			Converter = null,
			Getter = (object obj) => ((RuntimeSnapshot)obj).Time,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Time",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RuntimeSnapshot),
			Converter = null,
			Getter = (object obj) => ((RuntimeSnapshot)obj).FileName,
			Setter = (object obj, string? value) =>
			{
				Unsafe.Unbox<RuntimeSnapshot>(obj).FileName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FileName",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<Version> propertyInfo3 = new JsonPropertyInfoValues<Version>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RuntimeSnapshot),
			Converter = null,
			Getter = (object obj) => ((RuntimeSnapshot)obj).Version,
			Setter = (object obj, Version? value) =>
			{
				Unsafe.Unbox<RuntimeSnapshot>(obj).Version = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<ThreadPoolSnapshot?> propertyInfo4 = new JsonPropertyInfoValues<ThreadPoolSnapshot?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RuntimeSnapshot),
			Converter = null,
			Getter = (object obj) => ((RuntimeSnapshot)obj).ThreadPool,
			Setter = (object obj, ThreadPoolSnapshot? value) =>
			{
				Unsafe.Unbox<RuntimeSnapshot>(obj).ThreadPool = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ThreadPool",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<IList<ThreadSnapshot>> propertyInfo5 = new JsonPropertyInfoValues<IList<ThreadSnapshot>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RuntimeSnapshot),
			Converter = null,
			Getter = (object obj) => ((RuntimeSnapshot)obj).Threads,
			Setter = (object obj, IList<ThreadSnapshot>? value) =>
			{
				Unsafe.Unbox<RuntimeSnapshot>(obj).Threads = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Threads",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void RuntimeSnapshotSerializeHandler(Utf8JsonWriter writer, RuntimeSnapshot value)
	{
		writer.WriteStartObject();
		JsonEncodedText propName_time = PropName_time;
		RuntimeSnapshot runtimeSnapshot = value;
		writer.WriteString(propName_time, runtimeSnapshot.Time);
		JsonEncodedText propName_fileName = PropName_fileName;
		runtimeSnapshot = value;
		writer.WriteString(propName_fileName, runtimeSnapshot.FileName);
		writer.WritePropertyName(PropName_version);
		runtimeSnapshot = value;
		JsonSerializer.Serialize(writer, runtimeSnapshot.Version, Version);
		writer.WritePropertyName(PropName_threadPool);
		runtimeSnapshot = value;
		JsonSerializer.Serialize(writer, runtimeSnapshot.ThreadPool, NullableThreadPoolSnapshot);
		writer.WritePropertyName(PropName_threads);
		runtimeSnapshot = value;
		IListThreadSnapshotSerializeHandler(writer, runtimeSnapshot.Threads);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ThreadPoolSnapshot> Create_ThreadPoolSnapshot(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ThreadPoolSnapshot> jsonTypeInfo))
		{
			JsonObjectInfoValues<ThreadPoolSnapshot> objectInfo = new JsonObjectInfoValues<ThreadPoolSnapshot>
			{
				ObjectCreator = () => default,
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ThreadPoolSnapshotPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = ThreadPoolSnapshotSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ThreadPoolSnapshotPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).MinThread,
			Setter = (object obj, int value) =>
			{
				Unsafe.Unbox<ThreadPoolSnapshot>(obj).MinThread = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MinThread",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).MaxThread,
			Setter = (object obj, int value) =>
			{
				Unsafe.Unbox<ThreadPoolSnapshot>(obj).MaxThread = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MaxThread",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).IdleWorkerThreads,
			Setter = (object obj, int value) =>
			{
				Unsafe.Unbox<ThreadPoolSnapshot>(obj).IdleWorkerThreads = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IdleWorkerThreads",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).ActiveWorkerThreads,
			Setter = (object obj, int value) =>
			{
				Unsafe.Unbox<ThreadPoolSnapshot>(obj).ActiveWorkerThreads = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ActiveWorkerThreads",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).RetiredWorkerThreads,
			Setter = (object obj, int value) =>
			{
				Unsafe.Unbox<ThreadPoolSnapshot>(obj).RetiredWorkerThreads = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RetiredWorkerThreads",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).CpuUtilization,
			Setter = (object obj, int value) =>
			{
				Unsafe.Unbox<ThreadPoolSnapshot>(obj).CpuUtilization = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuUtilization",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).FreeCompletionPorts,
			Setter = (object obj, int value) =>
			{
				Unsafe.Unbox<ThreadPoolSnapshot>(obj).FreeCompletionPorts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FreeCompletionPorts",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).TotalCompletionPorts,
			Setter = (object obj, int value) =>
			{
				Unsafe.Unbox<ThreadPoolSnapshot>(obj).TotalCompletionPorts = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TotalCompletionPorts",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int?> propertyInfo9 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadPoolSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadPoolSnapshot)obj).TotalThreads,
			Setter = null,
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TotalThreads",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		return array;
	}

	private void ThreadPoolSnapshotSerializeHandler(Utf8JsonWriter writer, ThreadPoolSnapshot value)
	{
		writer.WriteStartObject();
		JsonEncodedText propName_minThread = PropName_minThread;
		ThreadPoolSnapshot threadPoolSnapshot = value;
		writer.WriteNumber(propName_minThread, threadPoolSnapshot.MinThread);
		JsonEncodedText propName_maxThread = PropName_maxThread;
		threadPoolSnapshot = value;
		writer.WriteNumber(propName_maxThread, threadPoolSnapshot.MaxThread);
		JsonEncodedText propName_idleWorkerThreads = PropName_idleWorkerThreads;
		threadPoolSnapshot = value;
		writer.WriteNumber(propName_idleWorkerThreads, threadPoolSnapshot.IdleWorkerThreads);
		JsonEncodedText propName_activeWorkerThreads = PropName_activeWorkerThreads;
		threadPoolSnapshot = value;
		writer.WriteNumber(propName_activeWorkerThreads, threadPoolSnapshot.ActiveWorkerThreads);
		JsonEncodedText propName_retiredWorkerThreads = PropName_retiredWorkerThreads;
		threadPoolSnapshot = value;
		writer.WriteNumber(propName_retiredWorkerThreads, threadPoolSnapshot.RetiredWorkerThreads);
		JsonEncodedText propName_cpuUtilization = PropName_cpuUtilization;
		threadPoolSnapshot = value;
		writer.WriteNumber(propName_cpuUtilization, threadPoolSnapshot.CpuUtilization);
		JsonEncodedText propName_freeCompletionPorts = PropName_freeCompletionPorts;
		threadPoolSnapshot = value;
		writer.WriteNumber(propName_freeCompletionPorts, threadPoolSnapshot.FreeCompletionPorts);
		JsonEncodedText propName_totalCompletionPorts = PropName_totalCompletionPorts;
		threadPoolSnapshot = value;
		writer.WriteNumber(propName_totalCompletionPorts, threadPoolSnapshot.TotalCompletionPorts);
		writer.WritePropertyName(PropName_totalThreads);
		threadPoolSnapshot = value;
		JsonSerializer.Serialize(writer, threadPoolSnapshot.TotalThreads, NullableInt32);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ThreadPoolSnapshot?> Create_NullableThreadPoolSnapshot(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ThreadPoolSnapshot?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<ThreadPoolSnapshot>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ThreadPoolSnapshot?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ThreadSnapshot> Create_ThreadSnapshot(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ThreadSnapshot> jsonTypeInfo))
		{
			JsonObjectInfoValues<ThreadSnapshot> objectInfo = new JsonObjectInfoValues<ThreadSnapshot>
			{
				ObjectCreator = () => default,
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ThreadSnapshotPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = ThreadSnapshotSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ThreadSnapshotPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<uint> propertyInfo = new JsonPropertyInfoValues<uint>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).OSThreadId,
			Setter = (object obj, uint value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).OSThreadId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OSThreadId",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<uint> propertyInfo2 = new JsonPropertyInfoValues<uint>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).LockCount,
			Setter = (object obj, uint value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).LockCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LockCount",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).IsGc,
			Setter = (object obj, bool value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).IsGc = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsGc",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<ClrThreadState> propertyInfo4 = new JsonPropertyInfoValues<ClrThreadState>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).State,
			Setter = (object obj, ClrThreadState value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).IsFinalizer,
			Setter = (object obj, bool value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).IsFinalizer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsFinalizer",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<ulong> propertyInfo6 = new JsonPropertyInfoValues<ulong>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).StackBase,
			Setter = (object obj, ulong value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).StackBase = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StackBase",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<ulong> propertyInfo7 = new JsonPropertyInfoValues<ulong>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).StackLimit,
			Setter = (object obj, ulong value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).StackLimit = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StackLimit",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).IsThreadPool,
			Setter = (object obj, bool value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).IsThreadPool = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsThreadPool",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<IReadOnlyList<ThreadStackFrame>> propertyInfo9 = new JsonPropertyInfoValues<IReadOnlyList<ThreadStackFrame>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadSnapshot),
			Converter = null,
			Getter = (object obj) => ((ThreadSnapshot)obj).StackFrames,
			Setter = (object obj, IReadOnlyList<ThreadStackFrame>? value) =>
			{
				Unsafe.Unbox<ThreadSnapshot>(obj).StackFrames = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StackFrames",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		return array;
	}

	private void ThreadSnapshotSerializeHandler(Utf8JsonWriter writer, ThreadSnapshot value)
	{
		writer.WriteStartObject();
		JsonEncodedText propName_osThreadId = PropName_osThreadId;
		ThreadSnapshot threadSnapshot = value;
		writer.WriteNumber(propName_osThreadId, threadSnapshot.OSThreadId);
		JsonEncodedText propName_lockCount = PropName_lockCount;
		threadSnapshot = value;
		writer.WriteNumber(propName_lockCount, threadSnapshot.LockCount);
		JsonEncodedText propName_isGc = PropName_isGc;
		threadSnapshot = value;
		writer.WriteBoolean(propName_isGc, threadSnapshot.IsGc);
		writer.WritePropertyName(PropName_state);
		threadSnapshot = value;
		JsonSerializer.Serialize(writer, threadSnapshot.State, ClrThreadState);
		JsonEncodedText propName_isFinalizer = PropName_isFinalizer;
		threadSnapshot = value;
		writer.WriteBoolean(propName_isFinalizer, threadSnapshot.IsFinalizer);
		JsonEncodedText propName_stackBase = PropName_stackBase;
		threadSnapshot = value;
		writer.WriteNumber(propName_stackBase, threadSnapshot.StackBase);
		JsonEncodedText propName_stackLimit = PropName_stackLimit;
		threadSnapshot = value;
		writer.WriteNumber(propName_stackLimit, threadSnapshot.StackLimit);
		JsonEncodedText propName_isThreadPool = PropName_isThreadPool;
		threadSnapshot = value;
		writer.WriteBoolean(propName_isThreadPool, threadSnapshot.IsThreadPool);
		writer.WritePropertyName(PropName_stackFrames);
		threadSnapshot = value;
		IReadOnlyListThreadStackFrameSerializeHandler(writer, threadSnapshot.StackFrames);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ThreadStackFrame> Create_ThreadStackFrame(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ThreadStackFrame> jsonTypeInfo))
		{
			JsonObjectInfoValues<ThreadStackFrame> objectInfo = new JsonObjectInfoValues<ThreadStackFrame>
			{
				ObjectCreator = () => default,
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ThreadStackFramePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = ThreadStackFrameSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ThreadStackFramePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<ulong> propertyInfo = new JsonPropertyInfoValues<ulong>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadStackFrame),
			Converter = null,
			Getter = (object obj) => ((ThreadStackFrame)obj).StackPointer,
			Setter = (object obj, ulong value) =>
			{
				Unsafe.Unbox<ThreadStackFrame>(obj).StackPointer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StackPointer",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<ulong> propertyInfo2 = new JsonPropertyInfoValues<ulong>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadStackFrame),
			Converter = null,
			Getter = (object obj) => ((ThreadStackFrame)obj).InstructionPointer,
			Setter = (object obj, ulong value) =>
			{
				Unsafe.Unbox<ThreadStackFrame>(obj).InstructionPointer = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "InstructionPointer",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThreadStackFrame),
			Converter = null,
			Getter = (object obj) => ((ThreadStackFrame)obj).StackTrace,
			Setter = (object obj, string? value) =>
			{
				Unsafe.Unbox<ThreadStackFrame>(obj).StackTrace = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StackTrace",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void ThreadStackFrameSerializeHandler(Utf8JsonWriter writer, ThreadStackFrame value)
	{
		writer.WriteStartObject();
		JsonEncodedText propName_stackPointer = PropName_stackPointer;
		ThreadStackFrame threadStackFrame = value;
		writer.WriteNumber(propName_stackPointer, threadStackFrame.StackPointer);
		JsonEncodedText propName_instructionPointer = PropName_instructionPointer;
		threadStackFrame = value;
		writer.WriteNumber(propName_instructionPointer, threadStackFrame.InstructionPointer);
		JsonEncodedText propName_stackTrace = PropName_stackTrace;
		threadStackFrame = value;
		writer.WriteString(propName_stackTrace, threadStackFrame.StackTrace);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ClrThreadState> Create_ClrThreadState(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ClrThreadState> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ClrThreadState>(options, JsonMetadataServices.GetEnumConverter<ClrThreadState>(options));
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<IList<ThreadSnapshot>> Create_IListThreadSnapshot(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IList<ThreadSnapshot>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IList<ThreadSnapshot>> collectionInfo = new JsonCollectionInfoValues<IList<ThreadSnapshot>>
			{
				ObjectCreator = null,
				SerializeHandler = IListThreadSnapshotSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIListInfo<IList<ThreadSnapshot>, ThreadSnapshot>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IListThreadSnapshotSerializeHandler(Utf8JsonWriter writer, IList<ThreadSnapshot>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			ThreadSnapshotSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<IReadOnlyDictionary<string, double>> Create_IReadOnlyDictionaryStringDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyDictionary<string, double>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyDictionary<string, double>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyDictionary<string, double>>
			{
				ObjectCreator = () => new Dictionary<string, double>(),
				SerializeHandler = IReadOnlyDictionaryStringDoubleSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIReadOnlyDictionaryInfo<IReadOnlyDictionary<string, double>, string, double>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyDictionaryStringDoubleSerializeHandler(Utf8JsonWriter writer, IReadOnlyDictionary<string, double>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, double> item in value)
		{
			writer.WriteNumber(item.Key, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<IReadOnlyList<ThreadStackFrame>> Create_IReadOnlyListThreadStackFrame(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<IReadOnlyList<ThreadStackFrame>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<IReadOnlyList<ThreadStackFrame>> collectionInfo = new JsonCollectionInfoValues<IReadOnlyList<ThreadStackFrame>>
			{
				ObjectCreator = null,
				SerializeHandler = IReadOnlyListThreadStackFrameSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateIEnumerableInfo<IReadOnlyList<ThreadStackFrame>, ThreadStackFrame>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void IReadOnlyListThreadStackFrameSerializeHandler(Utf8JsonWriter writer, IReadOnlyList<ThreadStackFrame>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		foreach (ThreadStackFrame item in value)
		{
			ThreadStackFrameSerializeHandler(writer, item);
		}
		writer.WriteEndArray();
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

	private JsonTypeInfo<Version> Create_Version(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Version> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<Version>(options, JsonMetadataServices.VersionConverter);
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

	private JsonTypeInfo<uint> Create_UInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<uint> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<uint>(options, JsonMetadataServices.UInt32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ulong> Create_UInt64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ulong> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ulong>(options, JsonMetadataServices.UInt64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public ProcessSnapShotJson()
		: base(null)
	{
	}

	public ProcessSnapShotJson(JsonSerializerOptions options)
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
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(ProcessSnapShot))
		{
			return Create_ProcessSnapShot(options);
		}
		if (type == typeof(RuntimeSnapshot))
		{
			return Create_RuntimeSnapshot(options);
		}
		if (type == typeof(ThreadPoolSnapshot))
		{
			return Create_ThreadPoolSnapshot(options);
		}
		if (type == typeof(ThreadPoolSnapshot?))
		{
			return Create_NullableThreadPoolSnapshot(options);
		}
		if (type == typeof(ThreadSnapshot))
		{
			return Create_ThreadSnapshot(options);
		}
		if (type == typeof(ThreadStackFrame))
		{
			return Create_ThreadStackFrame(options);
		}
		if (type == typeof(ClrThreadState))
		{
			return Create_ClrThreadState(options);
		}
		if (type == typeof(IList<ThreadSnapshot>))
		{
			return Create_IListThreadSnapshot(options);
		}
		if (type == typeof(IReadOnlyDictionary<string, double>))
		{
			return Create_IReadOnlyDictionaryStringDouble(options);
		}
		if (type == typeof(IReadOnlyList<ThreadStackFrame>))
		{
			return Create_IReadOnlyListThreadStackFrame(options);
		}
		if (type == typeof(DateTime))
		{
			return Create_DateTime(options);
		}
		if (type == typeof(Version))
		{
			return Create_Version(options);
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
		if (type == typeof(uint))
		{
			return Create_UInt32(options);
		}
		if (type == typeof(ulong))
		{
			return Create_UInt64(options);
		}
		return null;
	}
}
