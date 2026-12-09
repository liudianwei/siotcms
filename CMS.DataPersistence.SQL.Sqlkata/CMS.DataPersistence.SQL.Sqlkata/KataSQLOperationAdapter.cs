using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using SqlKata;
using SqlKata.Compilers;
using SqlKata.Execution;

namespace CMS.DataPersistence.SQL.Sqlkata;

public class KataSQLOperationAdapter : IOperationAdapter
{
	internal class OperationTransaction : IOperationTransaction, IDisposable
	{
		public IDbTransaction Transaction;

		public OperationTransaction(IDbTransaction transaction)
		{
			Transaction = transaction;
		}

		public Task CommitAsync()
		{
			Transaction.Commit();
			return Task.CompletedTask;
		}

		public void Dispose()
		{
			Transaction.Dispose();
		}
	}

	public Compiler Compiler { get; set; }

	public DbConnection DbConnection { get; }

	public string TableName { get; }

	public QueryFactory QueryFactory { get; }

	public KataSQLOperationAdapter(DbConnection dbConnection, string tableName, Compiler compiler)
	{
		DbConnection = dbConnection;
		TableName = tableName;
		Compiler = compiler;
		QueryFactory = new QueryFactory(dbConnection, compiler);
		EnsureOpen();
	}

	public void EnsureOpen()
	{
		if (DbConnection.State == ConnectionState.Closed)
		{
			DbConnection.Open();
		}
	}

	public void Clear()
	{
		QueryFactory.Query(TableName).Delete();
	}

	public Task ClearAsync()
	{
		return QueryFactory.Query(TableName).DeleteAsync();
	}

	public IOperationTransaction CreateOperationTransaction(IsolationLevel level)
	{
		return new OperationTransaction(DbConnection.BeginTransaction(level));
	}

	public void Insert(IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values)
	{
		QueryFactory.Query(TableName).Insert(columns, values);
	}

	public void Insert(List<IDictionary<string, object?>> datas)
	{
		QueryFactory.Query(TableName).Insert(datas[0].Keys, datas.Select((IDictionary<string, object> x) => x.Values));
	}

	public Task InsertAsync(IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values)
	{
		return QueryFactory.Query(TableName).InsertAsync(columns, values);
	}

	public Task InsertAsync(List<IDictionary<string, object?>> datas)
	{
		return QueryFactory.Query(TableName).InsertAsync(datas[0].Keys, datas.Select((IDictionary<string, object> x) => x.Values));
	}

	public List<UpdateResult> Update(IList<string> keys, IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values, UpdateOptions? options = null)
	{
		List<IDictionary<string, object>> datas = ColumnRowsHelper.CastToMap(columns, values);
		return Update(keys, datas, options);
	}

	private static bool MapEquals(IDictionary<string, object?> map1, IDictionary<string, object?> map2, IEnumerable<string> ignoreKeys)
	{
		if (map1.Count != map2.Count)
		{
			return false;
		}
		foreach (string key in map1.Keys)
		{
			if (!ignoreKeys.Contains(key) && !map2.Keys.Contains(key))
			{
				return false;
			}
		}
		foreach (KeyValuePair<string, object> item in map1)
		{
			if (!ignoreKeys.Contains(item.Key) && !object.Equals(item.Value, map2[item.Key]))
			{
				return false;
			}
		}
		return true;
	}

	public List<UpdateResult> Update(IList<string> keys, List<IDictionary<string, object?>> datas, UpdateOptions? options = null)
	{
		Query query = QueryFactory.Query(TableName);
		foreach (IDictionary<string, object> data in datas)
		{
			Query orQuery = new Query();
			foreach (string key in keys)
			{
				orQuery = orQuery.Where(key, data[key]);
			}
			query = from _ in query.Or()
				where orQuery
				select _;
		}
		IEnumerable<dynamic> enumerable = query.Get();
		Dictionary<DynamicRowKey, IDictionary<string, object>> dictionary = new Dictionary<DynamicRowKey, IDictionary<string, object>>();
		foreach (object item2 in enumerable)
		{
			IDictionary<string, object> dictionary2 = (IDictionary<string, object>)(dynamic)item2;
			object[] array = new object[keys.Count];
			for (int num = 0; num < keys.Count; num++)
			{
				array[num] = dictionary2[keys[num]];
			}
			dictionary[new DynamicRowKey(array)] = dictionary2;
		}
		List<IDictionary<string, object>> list = new List<IDictionary<string, object>>();
		List<DynamicUpdateInfo> list2 = new List<DynamicUpdateInfo>();
		List<UpdateResult> list3 = new List<UpdateResult>();
		foreach (IDictionary<string, object> data2 in datas)
		{
			object[] array2 = new object[keys.Count];
			for (int num2 = 0; num2 < keys.Count; num2++)
			{
				array2[num2] = data2[keys[num2]];
			}
			if (dictionary.TryGetValue(new DynamicRowKey(array2), out var value))
			{
				if (!MapEquals(value, data2, options?.IgnoreComparer ?? Array.Empty<string>()))
				{
					list2.Add(new DynamicUpdateInfo
					{
						Data = data2,
						Origin = value
					});
					list3.Add(new UpdateResult
					{
						Datas = data2
					});
				}
			}
			else if (options == null || options.AddOrUpdate)
			{
				list.Add(data2);
				list3.Add(new UpdateResult
				{
					Datas = data2
				});
			}
		}
		if (list.Count != 0)
		{
			QueryFactory.Query(TableName).Insert(datas[0].Keys, datas.Select((IDictionary<string, object> x) => x.Values));
		}
		if (list2.Count != 0)
		{
			List<Query> list4 = new List<Query>(list2.Count);
			foreach (DynamicUpdateInfo item in list2.Where((DynamicUpdateInfo x) => x.Data != null && x.Origin != null))
			{
				Query query2 = new Query().From(TableName);
				IEnumerable<string> enumerable2 = item.Data.Keys.Except(options?.KeyColumns ?? Array.Empty<string>()).Except(options?.IgnoreUpdates ?? Array.Empty<string>());
				string[] array3 = options?.KeyColumns ?? Array.Empty<string>();
				foreach (string text in array3)
				{
					query2 = query2.Where(text, item.Origin[text]);
				}
				query2 = query2.AsUpdate(enumerable2, enumerable2.Select((string x) => item.Data[x]));
				list4.Add(query2);
			}
			SqlResult sqlResult = Compiler.Compile(list4);
			QueryFactory.Connection.Execute(sqlResult.Sql, sqlResult.NamedBindings, null, 30);
		}
		return list3;
	}

	public Task<List<UpdateResult>> UpdateAsync(IList<string> keys, IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values, UpdateOptions? options)
	{
		List<IDictionary<string, object>> datas = ColumnRowsHelper.CastToMap(columns, values);
		return Task.FromResult(Update(keys, datas, options));
	}

	public Task<List<UpdateResult>> UpdateAsync(IList<string> keys, List<IDictionary<string, object?>> datas, UpdateOptions options)
	{
		return Task.FromResult(Update(keys, datas[0].Keys, datas.Select((IDictionary<string, object> x) => x.Values), options));
	}
}
