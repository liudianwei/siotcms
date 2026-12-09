using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.DataPersistence.Export.NPOI;

public class CsvDataTranslationConverter : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	private readonly List<ViewText> _multipleLanguages;

	public TextWriter Writer { get; }

	public int StartRow { get; set; }

	public List<FieldSettings> Fields { get; }

	public bool UseReplaceName { get; set; }

	public bool HasHead { get; set; }

	public CsvDataTranslationConverter(TextWriter writer, int startRow, List<FieldSettings> fieldSettings, List<ViewText> multipleLanguages)
	{
		Writer = writer;
		StartRow = startRow;
		Fields = fieldSettings;
		_multipleLanguages = multipleLanguages;
	}

	private string ConvertCsvText(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		return "\"" + input.Replace("\"", "\"\"") + "\"";
	}

	public Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		int num = 0;
		HashSet<string> hashSet = new HashSet<string>();
		while (input.DataReader.Read())
		{
			if (!HasHead)
			{
				List<string> list = new List<string>();
				for (int i = 0; i < Fields.Count; i++)
				{
					FieldSettings fieldSettings = Fields[i];
					if (!fieldSettings.IgnoreReturn)
					{
						string text = fieldSettings.Name;
						while (!hashSet.Add(text))
						{
							text += "_";
						}
						list.Add(GetMultiLanguageText(text, _multipleLanguages));
					}
				}
				HasHead = true;
				Writer.WriteLine(string.Join(",", list.Select(ConvertCsvText)));
			}
			List<string> list2 = new List<string>();
			for (int j = 0; j < Fields.Count; j++)
			{
				FieldSettings fieldSettings2 = Fields[j];
				if (fieldSettings2.IgnoreReturn)
				{
					continue;
				}
				object obj = ((!UseReplaceName) ? input.DataReader[j] : input.DataReader[fieldSettings2.ReplaceName]);
				if (obj != null)
				{
					if (obj is DateTime dateTime)
					{
						obj = dateTime.ToString(fieldSettings2.TimeFormat);
					}
					else if (obj is string s && fieldSettings2.IsDateTime)
					{
						obj = DateTime.Parse(s).ToString(fieldSettings2.TimeFormat);
					}
					else if (obj is string str && fieldSettings2.IsMultipleLanguage)
					{
						obj = GetMultiLanguageText(str, _multipleLanguages);
					}
				}
				if (obj is decimal d)
				{
					list2.Add(Cut(d));
				}
				else
				{
					list2.Add(obj?.ToString());
				}
			}
			Writer.WriteLine(string.Join(",", list2.Select(ConvertCsvText)));
			num++;
		}
		return Task.FromResult((IQueryResult)new EmptyQueryResult(input.TranslateResult)
		{
			Count = num,
			SupportCount = true
		});
	}

	private string Cut(decimal d)
	{
		string text = d.ToString();
		if (text.IndexOf('.') == -1)
		{
			return text;
		}
		text = text.TrimEnd('0');
		if (text.Last() == '.')
		{
			return text.TrimEnd('.');
		}
		return text;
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
