using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;

namespace CMS.Plugin.Scripts.Models;

public class DiagnosticJsonConverter : JsonConverter<Diagnostic>
{
	public override Diagnostic? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		throw new NotImplementedException();
	}

	public override void Write(Utf8JsonWriter writer, Diagnostic value, JsonSerializerOptions options)
	{
		WriteDiagnostic(writer, value);
	}

	public static void WriteDiagnostic(Utf8JsonWriter writer, Diagnostic value)
	{
		writer.WriteStartObject();
		writer.WriteString("Id".ToLowerInvariant(), value.Id);
		writer.WriteString("Severity".ToLowerInvariant(), value.Severity.ToString());
		writer.WriteNumber("WarningLevel".ToLowerInvariant(), value.WarningLevel);
		writer.WriteStartObject("Descriptor".ToLowerInvariant());
		writer.WriteString("Id".ToLowerInvariant(), value.Descriptor.Id);
		writer.WriteString("Title".ToLowerInvariant(), value.Descriptor.Title.ToString());
		writer.WriteString("Description".ToLowerInvariant(), value.Descriptor.Description.ToString());
		writer.WriteString("HelpLinkUri".ToLowerInvariant(), value.Descriptor.HelpLinkUri);
		writer.WriteString("Category".ToLowerInvariant(), value.Descriptor.Category);
		writer.WriteString("DefaultSeverity".ToLowerInvariant(), value.Descriptor.DefaultSeverity.ToString());
		writer.WriteStartArray("CustomTags".ToLowerInvariant());
		foreach (string customTag in value.Descriptor.CustomTags)
		{
			writer.WriteStringValue(customTag);
		}
		writer.WriteEndArray();
		writer.WriteEndObject();
		writer.WriteStartObject("Location".ToLowerInvariant());
		WriteLocation(writer, value.Location);
		writer.WriteEndObject();
		writer.WriteStartArray("AdditionalLocations".ToLowerInvariant());
		foreach (Location additionalLocation in value.AdditionalLocations)
		{
			writer.WriteStartObject();
			WriteLocation(writer, additionalLocation);
			writer.WriteEndObject();
		}
		writer.WriteEndArray();
		writer.WriteString("msg", value.ToString());
		writer.WriteEndObject();
	}

	private static void WriteLocation(Utf8JsonWriter writer, Location location)
	{
		FileLinePositionSpan lineSpan = location.GetLineSpan();
		writer.WriteNumber("startLine", lineSpan.StartLinePosition.Line + 1);
		writer.WriteNumber("startIndex", lineSpan.StartLinePosition.Character + 1);
		writer.WriteNumber("endLine", lineSpan.EndLinePosition.Line + 1);
		writer.WriteNumber("endIndex", lineSpan.EndLinePosition.Character + 1);
		writer.WriteString("msg", location.ToString());
	}
}
