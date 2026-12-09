using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Unit.Data.Core.Services;

public class QueryJsonConverter : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	private readonly IMultipleLanguageService _multipleLanguageService;

	private readonly string _lang;

	public Utf8JsonWriter JsonWriter { get; }

	public GetDataRequest Request { get; }

	public List<FieldSettings> Fields { get; }

	public bool IsHistory { get; set; }

	public QueryJsonConverter(Utf8JsonWriter jsonWriter, GetDataRequest request, List<FieldSettings> fieldSettings, IMultipleLanguageService multipleLanguageService, string lang)
	{
		JsonWriter = jsonWriter;
		Request = request;
		Fields = fieldSettings;
		_multipleLanguageService = multipleLanguageService;
		_lang = lang;
	}

	public Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		IDataReader dataReader = input.DataReader;
		int count = Fields.Count;
		Utf8JsonWriter jsonWriter = JsonWriter;
		PreWriteInfo[] array = new PreWriteInfo[count];
		for (int i = 0; i < count; i++)
		{
			FieldSettings fieldSettings = Fields[i];
			array[i] = new PreWriteInfo(fieldSettings.ReplaceName, fieldSettings.Name, fieldSettings.GetDataFormats(), fieldSettings.DateTimeFormat, fieldSettings.TimeFormatFetcher, fieldSettings.IsDateTime, fieldSettings.HandleType, fieldSettings.IsMultipleLanguage);
		}
		List<ViewText> multipleLanguages = null;
		if (Fields.Any((FieldSettings x) => x.IsMultipleLanguage))
		{
			multipleLanguages = _multipleLanguageService.GetMultipleLanguagesAsync(CMS.Unit.MultipleLanguage.Models.Enums.MappingType.None, _lang, true).GetAwaiter().GetResult();
		}
		Span<PreWriteInfo> span = array.AsSpan();
		bool flag = true;
		while (dataReader.Read())
		{
			jsonWriter.WriteStartObject();
			if (flag)
			{
				for (int num = 0; num < count; num++)
				{
					PreWriteInfo preWriteInfo = span[num];
					preWriteInfo.Index = dataReader.GetOrdinal(preWriteInfo.ReplaceName);
				}
				flag = false;
			}
			for (int num2 = 0; num2 < count; num2++)
			{
				PreWriteInfo preWriteInfo2 = span[num2];
				object val = dataReader[preWriteInfo2.Index];
				WriteValue(jsonWriter, val, preWriteInfo2, IsHistory, multipleLanguages);
			}
			jsonWriter.WriteEndObject();
		}
		return Task.FromResult((IQueryResult)new EmptyQueryResult(input.TranslateResult));
	}

	public static string? AsString(object? val, DataFormats formats, Func<DateTime, string>? timeFormatter)
	{
		if (val == null || val is DBNull)
		{
			return null;
		}
		if (val is DateTime arg)
		{
			if (timeFormatter == null)
			{
				return arg.ToString("yyyy-MM-dd HH:mm:ss.fff");
			}
			return timeFormatter(arg);
		}
		if (val is string result)
		{
			return result;
		}
		if (val is IConvertible convertible)
		{
			decimal num = convertible.ToDecimal(null);
			return formats switch
			{
				DataFormats.Integer => ((int)num).ToString(), 
				DataFormats.Retain1 => QueryHelper.Round(num, 1), 
				DataFormats.Retain2 => QueryHelper.Round(num, 2), 
				DataFormats.Percentage1 => QueryHelper.Round(num * 100m, 1), 
				DataFormats.Percentage2 => QueryHelper.Round(num * 100m, 2), 
				_ => QueryHelper.TrimZero(val.ToString()), 
			};
		}
		return val.ToString();
	}

	public static void WriteValue(Utf8JsonWriter writer, object? val, PreWriteInfo settings, bool isHistory, List<ViewText>? multipleLanguages = null)
	{
		if (val == null || val is DBNull)
		{
			writer.WriteNull(settings.Name);
			return;
		}
		if (isHistory && val is string && settings.Formats != DataFormats.Auto && decimal.TryParse(val?.ToString(), out var result))
		{
			val = result;
		}
		if (val is DateTime dateTime)
		{
			if (!string.IsNullOrEmpty(settings.TimeFormatter))
			{
				writer.WriteString(settings.Name, dateTime.ToString(settings.TimeFormatter));
				return;
			}
			if (settings.TimeFormat != null)
			{
				settings.TimeFormat(writer, settings.Name, dateTime);
				return;
			}
			Span<char> buffer = stackalloc char[19];
			DateTimeToStringHelper.ToFullString(dateTime, ref buffer);
			writer.WriteString(settings.Name, buffer);
			return;
		}
		string str = val as string;
		if (str != null)
		{
			if (settings.IsDateTime)
			{
				if (settings.TimeFormat == null)
				{
					if (settings.HandleType == TimePartHandleType.Quarter)
					{
						DateTime time = DateTime.Parse(str);
						writer.WriteString(settings.Name, time.Year + "-" + FieldSettings.GetQuarter(time));
					}
					else if (settings.HandleType == TimePartHandleType.Weak)
					{
						DateTime time2 = DateTime.Parse(str);
						writer.WriteString(settings.Name, time2.Year + "-" + FieldSettings.GetWeakStr(time2));
					}
					else
					{
						writer.WriteString(settings.Name, str.AsSpan(0, FieldSettings.CutLength(settings.HandleType)));
					}
				}
				else
				{
					settings.TimeFormat(writer, settings.Name, DateTime.Parse(str));
				}
			}
			else if (settings.IsMultipleLanguage)
			{
				string value = str;
				ViewText viewText = multipleLanguages?.FirstOrDefault((ViewText x) => x.OriginalText == str);
				if (viewText != null)
				{
					value = ((!string.IsNullOrEmpty(viewText.TranslationText)) ? viewText.TranslationText : viewText.OriginalText);
				}
				writer.WriteString(settings.Name, value);
			}
			else
			{
				writer.WriteString(settings.Name, str);
			}
			return;
		}
		if (val is IConvertible convertible)
		{
			try
			{
				decimal num = convertible.ToDecimal(null);
				switch (settings.Formats)
				{
				case DataFormats.Integer:
					writer.WriteNumber(settings.Name, (int)num);
					break;
				case DataFormats.Retain1:
					writer.WriteString(settings.Name, QueryHelper.Round(num, 1));
					break;
				case DataFormats.Retain2:
					writer.WriteString(settings.Name, QueryHelper.Round(num, 2));
					break;
				case DataFormats.Percentage1:
					writer.WriteString(settings.Name, QueryHelper.Round(num * 100m, 1));
					break;
				case DataFormats.Percentage2:
					writer.WriteString(settings.Name, QueryHelper.Round(num * 100m, 2));
					break;
				default:
					writer.WriteNumber(settings.Name, num);
					break;
				}
				return;
			}
			catch (Exception)
			{
				writer.WriteString(settings.Name, convertible.ToString());
				return;
			}
		}
		writer.WriteString(settings.Name, val?.ToString());
	}

	public void Dispose()
	{
	}
}
