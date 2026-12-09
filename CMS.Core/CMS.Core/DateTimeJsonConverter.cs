using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CMS.Core;

internal class DateTimeJsonConverter : JsonConverter<DateTime>
{
	public static readonly DateTimeJsonConverter Instance = new DateTimeJsonConverter();

	public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		throw new NotImplementedException();
	}

	public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToString("G"));
	}
}
