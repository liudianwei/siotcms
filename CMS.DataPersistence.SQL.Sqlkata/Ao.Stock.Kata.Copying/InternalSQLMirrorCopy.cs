using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using Ao.Stock.Querying;

namespace Ao.Stock.Kata.Copying;

internal class InternalSQLMirrorCopy : SQLMirrorCopy
{
	private string? nameJoin;

	public bool IsSqlServer { get; set; }

	public InternalSQLMirrorCopy(IDataReader dataReader, IQueryTranslateResult queryTranslateResult, SQLMirrorTarget target, IMethodWrapper methodWrapper)
		: base(dataReader, queryTranslateResult, target, methodWrapper)
	{
	}

	public InternalSQLMirrorCopy(IDataReader dataReader, IQueryTranslateResult queryTranslateResult, SQLMirrorTarget target, IMethodWrapper methodWrapper, int batchSize)
		: base(dataReader, queryTranslateResult, target, methodWrapper, batchSize)
	{
	}

	protected override string GetInsertHeader()
	{
		if (nameJoin == null)
		{
			nameJoin = "(" + string.Join(',', Names.Select((string x) => MethodWrapper.Quto(x))) + ")";
		}
		return "INSERT INTO " + Target.Named + nameJoin + " VALUES ";
	}

	protected override async Task<RowWriteResult<string>> WriteAsync(IEnumerable<IEnumerable<object?>> datas, bool storeWriteResult)
	{
		string script = CompileInsertScript(datas);
		if (script == null)
		{
			return RowWriteResult<string>.Empty;
		}
		if (IsSqlServer)
		{
			script = "SET IDENTITY_INSERT " + Target.Named + " ON;\n" + script;
			script = script + "\n;SET IDENTITY_INSERT " + Target.Named + " OFF;";
		}
		int affectRows = await Target.Connection.ExecuteNonQueryAsync(script);
		return new RowWriteResult<string>(Names, new IQueryTranslateResult[1]
		{
			new QueryTranslateResult(script)
		}, affectRows);
	}
}
