using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Core;

internal class ReceivedEntityJsonConverter : JsonConverter<IVariableValue>
{
	public override IVariableValue? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		throw new NotImplementedException();
	}

	public override void Write(Utf8JsonWriter writer, IVariableValue value, JsonSerializerOptions options)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		if (!value.DataQuality.HasValue)
		{
			writer.WriteNull("dataQuality");
		}
		else
		{
			writer.WriteNumber("dataQuality", (int)value.DataQuality.Value);
		}
		if (!value.UpdateTime.HasValue)
		{
			writer.WriteNull("updateTime");
		}
		else
		{
			writer.WriteString("updateTime", value.UpdateTime.Value.ToString("G"));
		}
		WriteJson(writer, value.Tag, value.Value);
		writer.WriteEndObject();
	}

	private void WriteJson(Utf8JsonWriter writer, VariableInfo? tag, object? value)
	{
		if (value == null)
		{
			writer.WriteNull("value");
		}
		else if (tag != null)
		{
			if (VariableDataType.Bool.HasFlag(tag.DataType) && value is bool value2)
			{
				writer.WriteBoolean("value", value2);
			}
			else if (VariableDataType.IntegerTypes.HasFlag(tag.DataType) && value is decimal value3)
			{
				writer.WriteNumber("value", value3);
			}
			else if (tag.DataType == VariableDataType.Float && value is float num)
			{
				if (float.IsNaN(num) || float.IsInfinity(num))
				{
					writer.WriteNull("value");
				}
				else
				{
					writer.WriteNumber("value", num);
				}
			}
			else if (tag.DataType == VariableDataType.Double && value is double num2)
			{
				if (double.IsNaN(num2) || double.IsInfinity(num2))
				{
					writer.WriteNull("value");
				}
				else
				{
					writer.WriteNumber("value", num2);
				}
			}
			else
			{
				writer.WriteString("value", tag.ToDisplayString(value));
			}
		}
		else
		{
			writer.WriteString("value", value?.ToString());
		}
	}
}
