using System.Collections.Generic;
using System.Text.Json.Serialization;
using Diagnostics.Traces.Models;

namespace OLF;

[JsonSerializable(typeof(List<MetricEntity>))]
internal partial class ListMetricEntityJsonSerializerContext : JsonSerializerContext
{
}

[JsonSerializable(typeof(List<TraceTree>))]
internal partial class ListTraceTreeJsonSerializerContext : JsonSerializerContext
{
}

[JsonSerializable(typeof(List<ExceptionEntity>))]
internal partial class ListExceptionEntityJsonSerializerContext : JsonSerializerContext
{
}

[JsonSerializable(typeof(List<OLFItem>))]
internal partial class OLFItemJsonSerializerContext : JsonSerializerContext
{
}
