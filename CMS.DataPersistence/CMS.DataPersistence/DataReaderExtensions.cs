using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.DataPersistence;

public static class DataReaderExtensions
{
	public static DataSet ToDataSet(this IDataReader input, List<FieldSettings> settings, List<ViewText> multipleLanguages, string? tableName = null, bool useReplaceName = false, int startIndex = 0)
	{
		DataSet dataSet = new DataSet();
		DataTable dataTable = new DataTable(tableName);
		foreach (FieldSettings setting in settings)
		{
			string name = setting.Name;
			int num = dataTable.Columns.OfType<DataColumn>().Count((DataColumn x) => x.ColumnName.TrimEnd('_') == name);
			if (num > 0)
			{
				name += new string('_', num);
			}
			dataTable.Columns.Add(GetMultiLanguageText(name, multipleLanguages), typeof(object));
		}
		dataSet.Tables.Add(dataTable);
		while (input.Read())
		{
			DataRow dataRow = dataTable.NewRow();
			for (int num2 = startIndex; num2 < settings.Count + startIndex; num2++)
			{
				FieldSettings fieldSettings = settings[num2 - startIndex];
				object obj = ((!useReplaceName) ? input[num2 - startIndex] : input[fieldSettings.ReplaceName]);
				if (obj is DateTime arg)
				{
					obj = fieldSettings.TimeFormatFetcher(fieldSettings.Name, arg);
				}
				else if (obj is string s && fieldSettings.IsDateTime)
				{
					obj = fieldSettings.TimeFormatFetcher(fieldSettings.Name, DateTime.Parse(s));
				}
				if (obj is string str && fieldSettings.IsMultipleLanguage)
				{
					obj = GetMultiLanguageText(str, multipleLanguages);
				}
				dataRow[num2 - startIndex] = obj;
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataSet;
	}

	private static string GetMultiLanguageText(string str, List<ViewText> multipleLanguages)
	{
		string result = str;
		ViewText viewText = multipleLanguages?.FirstOrDefault((ViewText x) => x.OriginalText == str);
		if (viewText != null)
		{
			result = ((!string.IsNullOrEmpty(viewText.TranslationText)) ? viewText.TranslationText : viewText.OriginalText);
		}
		return result;
	}
}
