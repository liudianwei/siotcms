using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ao.Stock.Querying;
using CMS.DataPersistence.Data;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.DataPersistence.SQL.Sqlkata;
using CMS.Project.Abstractions;
using CMS.Unit.Data.Internal;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CsvHelper;
using Dapper;
using DatabaseSchemaReader;
using DatabaseSchemaReader.DataSchema;
using Microsoft.Extensions.Logging;
using SqlKata;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Services;

public class DBHelper
{
	public IDataRuntimeConfig RuntimeConfig { get; }

	public IProjectAccessor ProjectAccessor { get; }

	public IMethodWrapper Wrapper { get; }

	public AggregationQueryConditionConverter AggregationQueryConditionConverter { get; }

	public IFillingTableConversion FillingTableConversion { get; }

	public IFilingTableRepository FilingTableRepository { get; }

	public Compiler Compiler { get; }

	public ILogger<DBHelper> Logger { get; }

	public DBHelper(IDataRuntimeConfig runtimeConfig, IProjectAccessor projectAccessor, AggregationQueryConditionConverter aggregationQueryConditionConverter, IFillingTableConversion fillingTableConversion, ILogger<DBHelper> logger, IFilingTableRepository filingTableRepository)
	{
		RuntimeConfig = runtimeConfig;
		ProjectAccessor = projectAccessor;
		Wrapper = runtimeConfig.GetMethodWrapper();
		AggregationQueryConditionConverter = aggregationQueryConditionConverter;
		FillingTableConversion = fillingTableConversion;
		FilingTableRepository = filingTableRepository;
		Compiler = RuntimeConfig.CurrentIntangible.Get<Compiler, bool>(input: false);
		Logger = logger;
	}

	private async Task<string> GetDatabaseNameAsync(string tail = "_data")
	{
		return (await ProjectAccessor.GetProjectAsync()).Info.Id + tail;
	}

	public async Task<DbConnection> GetDbConnectionAsync(string tail = "_data")
	{
		string dbName = await GetDatabaseNameAsync(tail);
		return RuntimeConfig.GetDbConnection(dbName);
	}

	public DatabaseTable? GetDDL(DbConnection connection, string tableName)
	{
		return new DatabaseReader(connection)
		{
			Owner = connection.Database
		}.Table(tableName);
	}

	public async Task<Query> GetQueryAsync(Query query, GetDataRequest request)
	{
		MigratorTypeInfo migratorTypeInfo = await FillingTableConversion.GetMigratorTypeAsync(request.DataSetId);
		if (migratorTypeInfo == null)
		{
			throw new Exception("数据集" + request.DataSetId + "不存在");
		}
		request.ReplaceNames(migratorTypeInfo, request.NoAggregation, ignoreDefaultTimeSelect: true);
		MultipleQueryMetadata multipleQueryMetadata = new MultipleQueryMetadata();
		DefaultMetadataVisitor<DefaultQueryContext> metadataVisitor = RuntimeConfig.GetCurrentProvider().GetMetadataVisitor(query);
		IMethodWrapper methodWrapper = RuntimeConfig.GetCurrentProvider().GetMethodWrapper();
		request.AddQuery(multipleQueryMetadata, migratorTypeInfo, methodWrapper, AggregationQueryConditionConverter, ReplyNameModes.FieldNameOrAlias);
		metadataVisitor.Visit(multipleQueryMetadata, metadataVisitor.CreateContext(multipleQueryMetadata));
		return query;
	}

	public async Task ExecuteSqlAsync(string sql)
	{
		using DbConnection db = await GetDbConnectionAsync();
		await db.ExecuteAsync(sql);
	}

	public async Task<IList<IDictionary<string, string?>>> ReadMapAsync(string sql)
	{
		using DbConnection cnn = await GetDbConnectionAsync();
		List<IDictionary<string, string>> list = new List<IDictionary<string, string>>();
		using IDataReader dataReader = cnn.ExecuteReader(sql);
		while (dataReader.Read())
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int k = 0; k < dataReader.FieldCount; k++)
			{
				object obj = dataReader[k];
				string value = obj?.ToString();
				if (obj == DBNull.Value)
				{
					value = null;
				}
				else if (obj is DateTime dateTime)
				{
					value = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
				}
				else if (obj is string text)
				{
					value = text;
				}
				else if (obj is IConvertible convertible)
				{
					value = convertible.ToDecimal(null).ToString("0.####");
				}
				dictionary[dataReader.GetName(k)] = value;
			}
			list.Add(dictionary);
		}
		return list;
	}

	public async Task ImportAsync(string tableName, TextReader reader)
	{
		string dbName = await GetDatabaseNameAsync();
		using DbConnection db = RuntimeConfig.GetDbConnection(dbName);
		await ImportAsync(db, tableName, reader);
	}

	public async Task ExportAsync(string tableName, TextWriter textWriter)
	{
		string dbName = await GetDatabaseNameAsync();
		using DbConnection connection = RuntimeConfig.GetDbConnection(dbName);
		DatabaseTable databaseTable = new DatabaseReader(connection)
		{
			Owner = connection.Database
		}.Table(tableName);
		if (databaseTable == null)
		{
			DataActivity.ExportCsvTableNotFound(Logger, tableName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ExportAsync", 161);
			throw new Exception($"表{connection.Database}.{tableName}不存在");
		}
		string[] colNames = (from x in databaseTable.Columns.Where((DatabaseColumn x) => !x.IsAutoNumber && !x.Name.StartsWith("__$")).ToArray()
			select x.Name).ToArray();
		await ExportAsync(connection, textWriter, tableName, colNames);
	}

	public async Task ExportAsync(string tableName, List<FilingTableField> fields, TextWriter textWriter)
	{
		string dbName = await GetDatabaseNameAsync();
		using DbConnection connection = RuntimeConfig.GetDbConnection(dbName);
		await connection.OpenAsync();
		string[] colNames = (from x in fields
			where x.FieldName != "_id"
			select x.FieldName).ToArray();
		await ExportAsync(connection, textWriter, tableName, colNames);
	}

	private async Task ExportAsync(DbConnection connection, TextWriter textWriter, string tableName, string[] colNames)
	{
		string[] value = colNames.Select((string x) => Wrapper.Quto(x)).ToArray();
		string names = string.Join(",", value);
		CsvWriter writer = new CsvWriter(textWriter, CultureInfo.InvariantCulture);
		for (int num = 0; num < colNames.Length; num++)
		{
			writer.WriteField(colNames[num], shouldQuote: true);
		}
		await writer.NextRecordAsync();
		using DbCommand dbCommand = connection.CreateCommand();
		dbCommand.CommandText = "SELECT " + string.Join(",", names) + " FROM " + Wrapper.Quto(tableName);
		DataActivity.ExportCsvExecutingSql(Logger, dbCommand.CommandText, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ExportAsync", 195);
		int num2 = 0;
		using (DbDataReader dbDataReader = dbCommand.ExecuteReader())
		{
			while (dbDataReader.Read())
			{
				for (int num3 = 0; num3 < dbDataReader.FieldCount; num3++)
				{
					object obj = dbDataReader[num3];
					string field = obj?.ToString();
					if (obj == DBNull.Value)
					{
						field = string.Empty;
					}
					else if (obj is DateTime dateTime)
					{
						field = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
					}
					writer.WriteField(field, shouldQuote: true);
				}
				writer.NextRecord();
				num2++;
			}
		}
		DataActivity.ExportCsvDone(Logger, tableName, num2, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ExportAsync", 219);
	}

	public async Task ExportQueryAsync(GetDataRequest request, TextWriter textWriter)
	{
		request.UpdateRange(ignoreTimestamp: true);
		Query query = new Query(request.DataSetId);
		query = await GetQueryAsync(query, request);
		if (request.Limit.HasValue)
		{
			query = query.Limit(request.Limit.Value);
		}
		string sql = Compiler.Compile(query).ToString();
		IList<IDictionary<string, string?>> data = await ReadMapAsync(sql);
		string dbName = await GetDatabaseNameAsync();
		using DbConnection dbConnection = RuntimeConfig.GetDbConnection(dbName);
		DatabaseTable databaseTable = new DatabaseReader(dbConnection)
		{
			Owner = dbConnection.Database
		}.Table(request.DataSetId);
		if (databaseTable == null)
		{
			DataActivity.ExportCsvTableNotFound(Logger, request.DataSetId, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ExportQueryAsync", 242);
			throw new Exception($"表{dbConnection.Database}.{request.DataSetId}不存在");
		}
		DatabaseColumn[] array = databaseTable.Columns.Where((DatabaseColumn x) => !x.IsAutoNumber && !x.Name.StartsWith("__$")).ToArray();
		string[] value = array.Select((DatabaseColumn x) => Wrapper.Quto(x.Name)).ToArray();
		string.Join(",", value);
		CsvWriter csvWriter = new CsvWriter(textWriter, CultureInfo.InvariantCulture);
		for (int num = 0; num < array.Length; num++)
		{
			csvWriter.WriteField(array[num].Name, shouldQuote: true);
		}
		csvWriter.NextRecord();
		foreach (IDictionary<string, string> item in data)
		{
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				csvWriter.WriteField(item[array[num2].Name], shouldQuote: true);
			}
			csvWriter.NextRecord();
		}
	}

	public async Task ExportQueryAsync(IEnumerable<IDictionary<string, string?>> data, List<MigratorFieldInfo> fields, TextWriter textWriter)
	{
		CsvWriter csvWriter = new CsvWriter(textWriter, CultureInfo.InvariantCulture);
		for (int k = 0; k < fields.Count; k++)
		{
			csvWriter.WriteField(fields[k].Name, shouldQuote: true);
		}
		csvWriter.NextRecord();
		foreach (IDictionary<string, string> datum in data)
		{
			for (int l = 0; l < fields.Count; l++)
			{
				csvWriter.WriteField(datum[fields[l].Name], shouldQuote: true);
			}
			csvWriter.NextRecord();
		}
	}

	public async Task ImportAsync(DbConnection connection, string tableName, TextReader reader)
	{
		DatabaseTable databaseTable = new DatabaseReader(connection)
		{
			Owner = connection.Database
		}.Table(tableName);
		if (databaseTable == null)
		{
			DataActivity.ImportCsvTableNotFound(Logger, tableName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ImportAsync", 295);
			throw new Exception($"表{connection.Database}.{tableName}不存在");
		}
		DatabaseColumn[] useColumns = databaseTable.Columns.Where((DatabaseColumn x) => !x.IsAutoNumber && !x.Name.StartsWith("__$")).ToArray();
		string[] useNames = useColumns.Select((DatabaseColumn x) => Wrapper.Quto(x.Name)).ToArray();
		string names = string.Join(",", useNames);
		Guid fillingTableId = Guid.Parse(tableName);
		FilingTable filingTable = await FilingTableRepository.FindAsync(fillingTableId);
		List<FilingTableField> filingFields = await FilingTableRepository.GetFilingTableFieldsAsync(fillingTableId);
		if (filingTable == null)
		{
			DataActivity.ImportCsvTableNotFound(Logger, tableName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ImportAsync", 307);
			throw new Exception($"基础数据表{connection.Database}.{tableName}不存在");
		}
		FilingTableField uniqueField = null;
		if (!string.IsNullOrWhiteSpace(filingTable.UniqueColumnId))
		{
			uniqueField = filingFields.FirstOrDefault((FilingTableField x) => x.Id == filingTable.UniqueColumnId);
			if (uniqueField == null)
			{
				DataActivity.ImportCsvTableNotFound(Logger, tableName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ImportAsync", 317);
				throw new Exception($"基础数据表{connection.Database}.{tableName}的唯一字段{filingTable.UniqueColumnId}不存在");
			}
		}
		int uniqueIndex = -1;
		IList<string?> uniqueData = null;
		DatabaseColumn uniqueColumn = null;
		if (uniqueField != null)
		{
			string sql = "SELECT " + Wrapper.Quto(uniqueField.FieldName) + " FROM " + Wrapper.Quto(tableName);
			uniqueIndex = Array.IndexOf(useNames, Wrapper.Quto(uniqueField.FieldName));
			uniqueColumn = useColumns[uniqueIndex];
			uniqueData = (from dictionary3 in await ReadMapAsync(sql)
				select dictionary3[uniqueField.FieldName] into value6
				select ValueToStringForImport(uniqueColumn, value6)).ToList();
		}
		var indexValidationColumns = filingFields.Where((FilingTableField x) => x.IsIndex && x.Id != uniqueField?.Id).Select((FilingTableField x) =>
		{
			int num7 = Array.FindIndex(useColumns, (DatabaseColumn databaseColumn) => databaseColumn.Name == x.FieldName);
			if (num7 < 0)
			{
				throw new Exception($"基础数据表{connection.Database}.{tableName}的索引字段{x.FieldName}不存在");
			}
			return new
			{
				Field = x,
				Column = useColumns[num7],
				Index = num7
			};
		}).ToArray();
		Dictionary<string, HashSet<string>> importSeenIndexValues = indexValidationColumns.ToDictionary(x => x.Field.FieldName, _ => new HashSet<string>());
		Dictionary<string, Dictionary<string, HashSet<string>>> existingIndexOwners = indexValidationColumns.ToDictionary(x => x.Field.FieldName, _ => new Dictionary<string, HashSet<string>>());
		Dictionary<string, Dictionary<string, string>> existingRowIndexValuesByUnique = new Dictionary<string, Dictionary<string, string>>();
		if (indexValidationColumns.Length != 0)
		{
			List<string> list = new List<string>();
			if (uniqueField != null)
			{
				list.Add(Wrapper.Quto(uniqueField.FieldName));
			}
			list.AddRange(indexValidationColumns.Select(x => Wrapper.Quto(x.Field.FieldName)));
			using DbCommand command = connection.CreateCommand();
			command.CommandText = "SELECT " + string.Join(",", list) + " FROM " + Wrapper.Quto(tableName);
			using DbDataReader dataReader = await command.ExecuteReaderAsync();
			int dbRowIndex = 0;
			while (await dataReader.ReadAsync())
			{
				string text = $"__db_{dbRowIndex++}";
				Dictionary<string, string> dictionary = null;
				int num = 0;
				if (uniqueField != null && uniqueColumn != null)
				{
					text = DatabaseValueToStringForImport(uniqueColumn, dataReader.GetValue(0));
					dictionary = (existingRowIndexValuesByUnique[text] = new Dictionary<string, string>());
					num = 1;
				}
				for (int num2 = 0; num2 < indexValidationColumns.Length; num2++)
				{
					var anon = indexValidationColumns[num2];
					string text2 = DatabaseValueToStringForImport(anon.Column, dataReader.GetValue(num2 + num));
					if (dictionary != null)
					{
						dictionary[anon.Field.FieldName] = text2;
					}
					if (!(text2 == "NULL"))
					{
						AddIndexValueOwner(existingIndexOwners[anon.Field.FieldName], text2, text);
					}
				}
			}
		}
		int count = 0;
		using DbTransaction trans = await connection.BeginTransactionAsync();
		using (CsvParser csvReader = new CsvParser(reader, CultureInfo.InvariantCulture))
		{
			string head = $"INSERT INTO {Wrapper.Quto(tableName)}({names}) VALUES ";
			Dictionary<string, int> csvHeaders = new Dictionary<string, int>();
			if (!csvReader.Read())
			{
				DataActivity.ImportCsvFileNoData(Logger, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ImportAsync", 420);
				throw new Exception("csv文件没有数据");
			}
			for (int num3 = 0; num3 < csvReader.Count; num3++)
			{
				csvHeaders.Add(csvReader[num3].Trim(' ', '"'), num3);
			}
			while (csvReader.Read())
			{
				if (useNames.Length != csvReader.Count - 1 && useNames.Length != csvReader.Count)
				{
					DataActivity.ImportCsvColumnNotMatch(Logger, useNames.Length, csvReader.Count, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ImportAsync", 435);
					throw new Exception("CSV文件列不匹配");
				}
				string?[] buffer = new string[useNames.Length];
				string text3 = $"'{DateTime.Now:yyyy-MM-dd HH:mm:ss}'";
				for (int num4 = 0; num4 < useColumns.Length; num4++)
				{
					DatabaseColumn col = useColumns[num4];
					if (col.IsAutoNumber)
					{
						continue;
					}
					if (num4 == 0 || num4 == 1)
					{
						buffer[num4] = text3;
						continue;
					}
					if (!csvHeaders.TryGetValue(col.Name, out var _))
					{
						throw new Exception("CSV中找不到列 " + col.Name);
					}
					FilingTableField filingTableField = filingFields.FirstOrDefault((FilingTableField x) => x.FieldName == col.Name);
					string value2 = csvReader[num4];
					if (filingTableField != null && !filingTableField.Nullable && string.IsNullOrWhiteSpace(value2))
					{
						throw new Exception("字段 " + filingTableField.FieldName + " 不能为空");
					}
					buffer[num4] = ValueToStringForImport(col, value2);
				}
				bool isUpdate = false;
				string currentUniqueValue = ((uniqueIndex > -1) ? (buffer[uniqueIndex] ?? "NULL") : null);
				if (uniqueIndex > -1 && uniqueData != null)
				{
					string text4 = currentUniqueValue;
					if (text4 != null && uniqueData.Contains(text4))
					{
						isUpdate = true;
					}
				}
				var array = indexValidationColumns;
				foreach (var anon2 in array)
				{
					string text5 = buffer[anon2.Index] ?? "NULL";
					if (!(text5 == "NULL"))
					{
						if (!importSeenIndexValues[anon2.Field.FieldName].Add(text5))
						{
							throw new Exception($"字段 {anon2.Field.FieldName} 的值 {csvReader[anon2.Index]} 已重复，不能重复导入");
						}
						if (existingIndexOwners[anon2.Field.FieldName].TryGetValue(text5, out var value3) && (!isUpdate || currentUniqueValue == null || value3.Any((string x) => x != currentUniqueValue)))
						{
							throw new Exception($"字段 {anon2.Field.FieldName} 的值 {csvReader[anon2.Index]} 已存在，不能重复导入");
						}
					}
				}
				_ = string.Empty;
				string sql2;
				if (isUpdate)
				{
					StringBuilder stringBuilder = new StringBuilder("UPDATE " + Wrapper.Quto(tableName) + " SET ");
					StringBuilder stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler;
					for (int num6 = 0; num6 < useNames.Length; num6++)
					{
						if (!useColumns[num6].IsAutoNumber)
						{
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder3 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder2);
							handler.AppendFormatted(useNames[num6]);
							handler.AppendLiteral("=");
							handler.AppendFormatted(buffer[num6]);
							handler.AppendLiteral(",");
							stringBuilder3.Append(ref handler);
						}
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(9, 2, stringBuilder2);
					handler.AppendLiteral(" WHERE ");
					handler.AppendFormatted(Wrapper.Quto(uniqueField.FieldName));
					handler.AppendLiteral("=");
					handler.AppendFormatted(buffer[uniqueIndex]);
					handler.AppendLiteral(";");
					stringBuilder4.Append(ref handler);
					sql2 = stringBuilder.ToString();
				}
				else
				{
					sql2 = head + "(" + string.Join(",", buffer) + ")";
				}
				try
				{
					await connection.ExecuteAsync(sql2, null, trans);
					string owner = ((isUpdate && currentUniqueValue != null) ? currentUniqueValue : $"__import_{count}");
					array = indexValidationColumns;
					foreach (var anon3 in array)
					{
						string text6 = buffer[anon3.Index] ?? "NULL";
						if (isUpdate && currentUniqueValue != null)
						{
							if (!existingRowIndexValuesByUnique.TryGetValue(currentUniqueValue, out Dictionary<string, string> value4))
							{
								value4 = new Dictionary<string, string>();
								existingRowIndexValuesByUnique[currentUniqueValue] = value4;
							}
							if (value4.TryGetValue(anon3.Field.FieldName, out var value5) && value5 != "NULL")
							{
								RemoveIndexValueOwner(existingIndexOwners[anon3.Field.FieldName], value5, currentUniqueValue);
							}
							value4[anon3.Field.FieldName] = text6;
						}
						if (text6 != "NULL")
						{
							AddIndexValueOwner(existingIndexOwners[anon3.Field.FieldName], text6, owner);
						}
					}
				}
				catch (Exception)
				{
					DataActivity.ImportCsvFailWithSql(Logger, sql2, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ImportAsync", 557);
					throw;
				}
				count++;
			}
		}
		await trans.CommitAsync();
		DataActivity.ImportCsvCommited(Logger, count, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Units\\Data\\CMS.Unit.Data.Core\\Services\\DBHelper.cs", "ImportAsync", 564);
	}

	public string ValueToStringForImport(DatabaseColumn column, string? value)
	{
		if (value == null)
		{
			return "NULL";
		}
		if (column.DataType.IsString || column.DataType.IsStringClob)
		{
			return WrapString(Wrapper.WrapValue(value)) ?? "NULL";
		}
		if (column.DataType.IsDateTime)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "NULL";
			}
			return Wrapper.WrapValue(DateTime.Parse(value)) ?? "NULL";
		}
		if (string.IsNullOrEmpty(value))
		{
			return "NULL";
		}
		return value;
	}

	public string ValueToStringNoWrap(DatabaseColumn column, string? value)
	{
		if (value == null)
		{
			return "NULL";
		}
		if (column.DataType.IsString || column.DataType.IsStringClob)
		{
			return WrapString(Wrapper.WrapValue(value)) ?? "NULL";
		}
		if (column.DataType.IsDateTime)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "NULL";
			}
			return Wrapper.WrapValue(DateTime.Parse(value)) ?? "NULL";
		}
		if (string.IsNullOrEmpty(value))
		{
			return "NULL";
		}
		return value;
	}

	public string ValueToStringNoWrap(FilingTableField column, string? value)
	{
		if (value == null)
		{
			return "NULL";
		}
		if (column.FieldType == FieldType.文本)
		{
			return WrapString(Wrapper.WrapValue(value)) ?? "NULL";
		}
		if (column.FieldType == FieldType.日期)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "NULL";
			}
			return Wrapper.WrapValue(DateTime.Parse(value)) ?? "NULL";
		}
		if (string.IsNullOrEmpty(value))
		{
			return "NULL";
		}
		return value;
	}

	public string ValueToString(DatabaseColumn column, string? value)
	{
		if (value == null)
		{
			return "NULL";
		}
		if (column.DataType.IsString || column.DataType.IsStringClob)
		{
			return WrapString("'" + value + "'") ?? "NULL";
		}
		if (column.DataType.IsDateTime)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "NULL";
			}
			return Wrapper.WrapValue(DateTime.Parse(value)) ?? "NULL";
		}
		if (string.IsNullOrEmpty(value))
		{
			return "NULL";
		}
		return value ?? "NULL";
	}

	public string ValueToString(FilingTableField column, string? value)
	{
		if (value == null)
		{
			return "NULL";
		}
		if (column.FieldType == FieldType.文本)
		{
			return WrapString("'" + value + "'") ?? "NULL";
		}
		if (column.FieldType == FieldType.日期)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "NULL";
			}
			return Wrapper.WrapValue(DateTime.Parse(value)) ?? "NULL";
		}
		if (string.IsNullOrEmpty(value))
		{
			return "NULL";
		}
		return value ?? "NULL";
	}

	private string WrapString(string? val)
	{
		if (val == null)
		{
			return val;
		}
		if (Wrapper == DefaultMethodWrapper.MySql)
		{
			val = val.Replace("\\", "\\\\");
		}
		val = val.Replace("\n", "\\n");
		if (val.Length > 2 && val.StartsWith('\'') && val.EndsWith('\''))
		{
			string text = val.Substring(1, val.Length - 2);
			val = "'" + text.Replace("'", "''") + "'";
		}
		return val;
	}

	public object? ValueToObject(DatabaseColumn column, string? value)
	{
		if (value == null)
		{
			return null;
		}
		if (column.DataType.IsDateTime)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return DateTime.Parse(value);
		}
		if (column.DataType.IsString || column.DataType.IsStringClob)
		{
			string text = WrapString("'" + value + "'");
			return text.Substring(1, text.Length - 2);
		}
		if (column.DataType.IsInt)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return null;
			}
			value = TryParseNumber(value);
			return long.Parse(value);
		}
		if (column.DataType.IsFloat)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return null;
			}
			value = TryParseNumber(value);
			return decimal.Parse(value);
		}
		if (column.DataType.IsNumeric)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return null;
			}
			value = TryParseNumber(value);
			return decimal.Parse(value);
		}
		return value;
	}

	public object? ValueToObject(FilingTableField column, string? value)
	{
		if (value == null)
		{
			return null;
		}
		if (column.FieldType == FieldType.日期)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return DateTime.Parse(value);
		}
		if (column.FieldType == FieldType.文本)
		{
			string text = WrapString("'" + value + "'");
			return text.Substring(1, text.Length - 2);
		}
		if (column.FieldType == FieldType.数值)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return null;
			}
			value = TryParseNumber(value);
			return decimal.Parse(value);
		}
		return value;
	}

	private string TryParseNumber(string? value)
	{
		if (value == "true")
		{
			return "1";
		}
		if (value == "false")
		{
			return "0";
		}
		return value;
	}

	private static void AddIndexValueOwner(Dictionary<string, HashSet<string>> owners, string value, string owner)
	{
		if (!owners.TryGetValue(value, out HashSet<string> value2))
		{
			value2 = (owners[value] = new HashSet<string>());
		}
		value2.Add(owner);
	}

	private static void RemoveIndexValueOwner(Dictionary<string, HashSet<string>> owners, string value, string owner)
	{
		if (owners.TryGetValue(value, out HashSet<string> value2))
		{
			value2.Remove(owner);
			if (value2.Count == 0)
			{
				owners.Remove(value);
			}
		}
	}

	private string DatabaseValueToStringForImport(DatabaseColumn column, object? value)
	{
		string text = null;
		if (value != null && value != DBNull.Value)
		{
			if (value is DateTime dateTime)
			{
				text = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
			}
			else if (value is string text2)
			{
				text = text2;
			}
			else
			{
				text = ((!(value is IConvertible convertible)) ? value.ToString() : convertible.ToDecimal(null).ToString("0.####"));
			}
		}
		else
		{
			text = null;
		}
		return ValueToStringForImport(column, text);
	}
}
