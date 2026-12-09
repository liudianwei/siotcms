using System;
using System.Text.Json;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Data.Core.Services;

public class PreWriteInfo
{
	public string ReplaceName;

	public string Name;

	public DataFormats Formats;

	public bool IsDateTime;

	public TimePartHandleType HandleType;

	public string TimeFormatter;

	public Action<Utf8JsonWriter, string, DateTime> TimeFormat;

	public Func<string, DateTime, string> DateTimeWriter;

	public int Index;

	public bool IsMultipleLanguage;

	public ReadOnlySpan<char> NameSpan => Name;

	public PreWriteInfo(string replaceName, string name, DataFormats formats, Action<Utf8JsonWriter, string, DateTime> timeFormat, Func<string, DateTime, string> dateTimeWriter, bool isDateTime, TimePartHandleType handleType, bool isMultipleLanguage = false)
	{
		ReplaceName = replaceName;
		Name = name;
		Formats = formats;
		TimeFormat = timeFormat;
		DateTimeWriter = dateTimeWriter;
		IsDateTime = isDateTime;
		HandleType = handleType;
		IsMultipleLanguage = isMultipleLanguage;
	}
}
