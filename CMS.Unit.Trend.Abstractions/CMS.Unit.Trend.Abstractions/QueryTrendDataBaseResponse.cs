using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend.Abstractions;

public class QueryTrendDataBaseResponse
{
	public List<BLDataTimeRangeDto>? BLDateTimeRange { get; set; }

	public List<ArchivingTimeRangeDto>? ArchivingDataTimeRange { get; set; }

	public Dictionary<DateTime, Dictionary<string, object?>>? ArchivingData { get; set; }

	public SqlDebugInfos SqlDebugInfos { get; set; } = new SqlDebugInfos();

	public Dictionary<CurveBusinessLabelDto, List<AdditionalLabelDto>>? AdditionalLabelInfo { get; set; }

	public Dictionary<string, ArchiveSetting?>? Settings { get; set; }

	public void ToWriter(Utf8JsonWriter writer)
	{
		writer.WriteStartObject();
		ToWriter(writer, AdditionalLabelInfo);
		ToWriter(writer, ArchivingData);
		writer.WriteStartObject("Traces");
		ToWriter(writer, BLDateTimeRange);
		ToWriter(writer, ArchivingDataTimeRange);
		ToWriter(writer, SqlDebugInfos);
		writer.WriteEndObject();
		writer.WriteStartObject("infos");
		ToWriter(writer, Settings);
		writer.WriteEndObject();
		writer.WriteEndObject();
	}

	private void ToWriter(Utf8JsonWriter writer, Dictionary<string, ArchiveSetting?>? settings)
	{
		if (settings == null || settings.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, ArchiveSetting> setting in settings)
		{
			writer.WriteStartObject(setting.Key);
			if (setting.Value != null)
			{
				writer.WriteNumber("archiveType", (int)setting.Value.ArchiveType);
			}
			else
			{
				writer.WriteNull("archiveType");
			}
			writer.WriteEndObject();
		}
	}

	private void ToWriter(Utf8JsonWriter writer, List<SqlDebugInfo> list)
	{
		if (list == null || !list.Any())
		{
			return;
		}
		writer.WriteStartArray("SQLExecutionInfo");
		foreach (SqlDebugInfo item in list.OrderBy((SqlDebugInfo e) => e.ExecuteTime))
		{
			writer.WriteStartObject();
			writer.WriteString("SQL", item.SQL);
			writer.WriteNumber("Cost", item.Cost);
			writer.WriteEndObject();
		}
		writer.WriteEndArray();
	}

	private void ToWriter(Utf8JsonWriter writer, List<ArchivingTimeRangeDto>? list)
	{
		if (list == null || !list.Any())
		{
			return;
		}
		writer.WriteStartArray("ArchivingDataTimeRange");
		foreach (ArchivingTimeRangeDto item in list.OrderBy((ArchivingTimeRangeDto e) => e.From))
		{
			writer.WriteStartObject();
			writer.WriteString("From", item.From);
			writer.WriteString("To", item.To);
			writer.WriteEndObject();
		}
		writer.WriteEndArray();
	}

	private void ToWriter(Utf8JsonWriter writer, List<BLDataTimeRangeDto>? list)
	{
		if (list == null || !list.Any())
		{
			return;
		}
		writer.WriteStartArray("BusinessLabelDataTimeRange");
		foreach (BLDataTimeRangeDto item in list.OrderBy((BLDataTimeRangeDto e) => e.From))
		{
			writer.WriteStartObject();
			writer.WriteString("Data", item.Data);
			writer.WriteString("From", item.From);
			if (item.To.HasValue)
			{
				writer.WriteString("To", item.To.Value);
			}
			writer.WriteNumber("MinId", item.MinId);
			if (item.MaxId.HasValue)
			{
				writer.WriteNumber("MaxId", item.MaxId.Value);
			}
			writer.WriteEndObject();
		}
		writer.WriteEndArray();
	}

	private void ToWriter(Utf8JsonWriter writer, Dictionary<CurveBusinessLabelDto, List<AdditionalLabelDto>>? dic)
	{
		if (dic == null || !dic.Any())
		{
			return;
		}
		List<ArchivingTimeRangeDto>? archivingDataTimeRange = ArchivingDataTimeRange;
		if (archivingDataTimeRange == null || !archivingDataTimeRange.Any())
		{
			return;
		}
		DateTime minDT = ArchivingDataTimeRange.Min((ArchivingTimeRangeDto e) => e.From);
		DateTime maxDT = ArchivingDataTimeRange.Max((ArchivingTimeRangeDto e) => e.To);
		writer.WriteStartObject("additionals");
		foreach (KeyValuePair<CurveBusinessLabelDto, List<AdditionalLabelDto>> item in dic)
		{
			writer.WriteStartArray(item.Key.Name);
			foreach (AdditionalLabelDto item2 in from e in item.Value
				orderby e.DateTime
				where e.DateTime >= minDT && e.DateTime <= maxDT
				select e)
			{
				writer.WriteStartObject();
				writer.WriteNumber("DateTime", DtoUtil.DateTimeToTimeStampMs(item2.DateTime));
				object value = item2.Value;
				if (value == null || value == DBNull.Value)
				{
					writer.WriteNull("Value");
				}
				else
				{
					switch (item.Key.Type)
					{
					case EBusinessLabelType.Time:
						writer.WriteString("Value", (DateTime)item2.Value);
						break;
					case EBusinessLabelType.Value:
						writer.WriteNumber("Value", (decimal)item2.Value);
						break;
					default:
						writer.WriteString("Value", item2.Value.ToString());
						break;
					}
				}
				writer.WriteEndObject();
			}
			writer.WriteEndArray();
		}
		writer.WriteEndObject();
	}

	private void ToWriter(Utf8JsonWriter writer, Dictionary<DateTime, Dictionary<string, object?>>? dic)
	{
		if (dic == null || !dic.Any())
		{
			return;
		}
		writer.WriteStartArray("values");
		foreach (KeyValuePair<DateTime, Dictionary<string, object>> item in dic.OrderBy((KeyValuePair<DateTime, Dictionary<string, object>> e) => e.Key))
		{
			writer.WriteStartObject();
			writer.WriteNumber("记录时间", DtoUtil.DateTimeToTimeStampMs(item.Key));
			foreach (KeyValuePair<string, object> item2 in item.Value)
			{
				writer.WriteString(item2.Key, item2.Value?.ToString());
			}
			writer.WriteEndObject();
		}
		writer.WriteEndArray();
	}
}
