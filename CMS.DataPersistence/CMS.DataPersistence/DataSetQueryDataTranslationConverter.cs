using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.DataPersistence;

public class DataSetQueryDataTranslationConverter : IAsyncConverter<ReaderWithTranslateResult, IQueryResult>
{
	private readonly List<ViewText> _multipleLanguages;

	public DataSet DataSet { get; }

	public string? TableName { get; }

	public List<FieldSettings> FieldSettings { get; }

	public bool UseReplaceName { get; set; }

	public int StartIndex { get; set; }

	public DataSetQueryDataTranslationConverter(string? tableName, List<FieldSettings> fieldSettings, DataSet dataSet, List<ViewText> multipleLanguages)
	{
		DataSet = dataSet ?? throw new ArgumentNullException("dataSet");
		_multipleLanguages = multipleLanguages;
		TableName = tableName;
		FieldSettings = fieldSettings;
		DataSet = dataSet ?? new DataSet();
	}

	public Task<IQueryResult> ConvertAsync(ReaderWithTranslateResult input, CancellationToken token = default(CancellationToken))
	{
		using DataSet dataSet = input.DataReader.ToDataSet(FieldSettings, _multipleLanguages, TableName, UseReplaceName, StartIndex);
		CopyTables(dataSet, DataSet);
		return Task.FromResult((IQueryResult)new DataSetQueryResult(dataSet)
		{
			TranslateResult = input.TranslateResult
		});
	}

	private static void CopyTables(DataSet source, DataSet dest)
	{
		DataTable[] array = source.Tables.OfType<DataTable>().ToArray();
		foreach (DataTable table in array)
		{
			DataTable dataTable = dest.Tables.OfType<DataTable>().FirstOrDefault((DataTable x) => x.TableName == table.TableName);
			if (dataTable == null)
			{
				source.Tables.Remove(table);
				dest.Tables.Add(table);
				continue;
			}
			foreach (DataRow item in table.Rows.OfType<DataRow>().ToList())
			{
				dataTable.ImportRow(item);
			}
		}
	}

	public virtual void Dispose()
	{
	}
}
