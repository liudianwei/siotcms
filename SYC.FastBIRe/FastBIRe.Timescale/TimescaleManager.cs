using System.Data.Common;
using System.Threading.Tasks;

namespace FastBIRe.Timescale;

public class TimescaleManager : ITimescaleManager
{
	public string Table { get; }

	public string TimeColumn { get; }

	public string? ChuckTimeInterval { get; set; }

	public int CommandTimeout { get; }

	public TimescaleHelper Helper { get; }

	public DbConnection Connection { get; }

	public TimescaleManager(string table, string timeColumn, DbConnection connection)
		: this(table, timeColumn, TimescaleHelper.Default, connection)
	{
	}

	public TimescaleManager(string table, string timeColumn, TimescaleHelper helper, DbConnection connection)
	{
		Table = table;
		TimeColumn = timeColumn;
		Helper = helper;
		Connection = connection;
	}

	public async Task<bool> CreateHypertableAsync(bool quto)
	{
		string text = (quto ? ("'" + Table + "'") : Table);
		string text2 = (quto ? ("'" + TimeColumn + "'") : TimeColumn);
		string commandText = "SELECT " + Helper.CreateHypertable(text, text2, null, null, if_not_exists: true, chunk_time_interval: ChuckTimeInterval);
		using DbCommand comm = Connection.CreateCommand();
		comm.CommandTimeout = CommandTimeout;
		comm.CommandText = commandText;
		await comm.ExecuteNonQueryAsync();
		return true;
	}

	public async Task<bool> IsHypertableAsync()
	{
		string hypertable = TimescaleViews.GetHypertable(Table, hasMode: true);
		using DbCommand comm = Connection.CreateCommand();
		comm.CommandTimeout = CommandTimeout;
		comm.CommandText = hypertable;
		return await comm.ExecuteScalarAsync() != null;
	}
}
