using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace FastBIRe.Timescale;

public class TimescaleHelper
{
	public static readonly TimescaleHelper Default = new TimescaleHelper();

	public string AddJob(string proc, string schedule_interval, string? config = null, string? initial_start = null, bool? scheduled = null, string? check_config = null, string? fixed_schedule = null, string? timezone = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(config))
		{
			list.Add("config => " + config);
		}
		if (!string.IsNullOrEmpty(initial_start))
		{
			list.Add("initial_start => " + initial_start);
		}
		if (scheduled.HasValue)
		{
			list.Add("scheduled => " + BoolToString(scheduled));
		}
		if (!string.IsNullOrEmpty(check_config))
		{
			list.Add("check_config => " + check_config);
		}
		if (!string.IsNullOrEmpty(fixed_schedule))
		{
			list.Add("fixed_schedule => " + fixed_schedule);
		}
		if (!string.IsNullOrEmpty(timezone))
		{
			list.Add("timezone => " + timezone);
		}
		string text = "add_job(" + proc + "," + schedule_interval;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AlterJob(string job_id, string? schedule_interval = null, string? max_runtime = null, string? max_retries = null, string? retry_period = null, bool? scheduled = null, string? config = null, string? next_start = null, bool? if_exists = null, string? check_config = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(schedule_interval))
		{
			list.Add("schedule_interval => " + schedule_interval);
		}
		if (!string.IsNullOrEmpty(max_runtime))
		{
			list.Add("max_runtime => " + max_runtime);
		}
		if (!string.IsNullOrEmpty(max_retries))
		{
			list.Add("max_retries => " + max_retries);
		}
		if (!string.IsNullOrEmpty(retry_period))
		{
			list.Add("retry_period => " + retry_period);
		}
		if (scheduled.HasValue)
		{
			list.Add("scheduled => " + BoolToString(scheduled));
		}
		if (!string.IsNullOrEmpty(config))
		{
			list.Add("config => " + config);
		}
		if (!string.IsNullOrEmpty(next_start))
		{
			list.Add("next_start => " + next_start);
		}
		if (if_exists.HasValue)
		{
			list.Add("if_exists => " + BoolToString(if_exists));
		}
		if (!string.IsNullOrEmpty(check_config))
		{
			list.Add("check_config => " + check_config);
		}
		string text = "alter_job(" + job_id;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DeleteJob(string job_id)
	{
		return "delete_job(" + job_id + ")";
	}

	public string RunJob(string job_id)
	{
		return "run_job(" + job_id + ")";
	}

	public string TimescaledbPreRestore()
	{
		return "timescaledb_pre_restore()";
	}

	public string TimescaledbPostRestore()
	{
		return "timescaledb_post_restore()";
	}

	public string GetTelemetryReport()
	{
		return "get_telemetry_report()";
	}

	public string AddCompressionPolicy(string hypertable, string compress_after, string schedule_interval, string initial_start, string timezone)
	{
		return $"add_compression_policy({hypertable},{compress_after},{schedule_interval},{initial_start},{timezone})";
	}

	public string RemoveCompressionPolicy(string hypertable, bool? if_exists = null)
	{
		List<string> list = new List<string>(0);
		if (if_exists.HasValue)
		{
			list.Add("if_exists => " + BoolToString(if_exists));
		}
		string text = "remove_compression_policy(" + hypertable;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string CompressChunk(string hypertable, bool? if_not_compressed = null)
	{
		List<string> list = new List<string>(0);
		if (if_not_compressed.HasValue)
		{
			list.Add("if_not_compressed => " + BoolToString(if_not_compressed));
		}
		string text = "compress_chunk(" + hypertable;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DecompressChunk(string chunk_name, bool? if_compressed = null)
	{
		List<string> list = new List<string>(0);
		if (if_compressed.HasValue)
		{
			list.Add("if_compressed => " + BoolToString(if_compressed));
		}
		string text = "decompress_chunk(" + chunk_name;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string RecompressChunk(string chunk, bool? if_not_compressed = null)
	{
		List<string> list = new List<string>(0);
		if (if_not_compressed.HasValue)
		{
			list.Add("if_not_compressed => " + BoolToString(if_not_compressed));
		}
		string text = "recompress_chunk(" + chunk;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string HypertableCompressionStats(string hypertable)
	{
		return "hypertable_compression_stats(" + hypertable + ")";
	}

	public string ChunkCompressionStats(string hypertable)
	{
		return "chunk_compression_stats(" + hypertable + ")";
	}

	public string CreateContinuousAggregate(string viewName, string query, bool? materialized_only = null, bool? create_group_indexes = null, bool? finalized = null, bool if_not_exists = true, bool noData = false)
	{
		List<string> list = new List<string>();
		if (materialized_only.HasValue)
		{
			list.Add("timescaledb.materialized_only = " + BoolToString(materialized_only));
		}
		if (create_group_indexes.HasValue)
		{
			list.Add("timescaledb.create_group_indexes = " + BoolToString(create_group_indexes));
		}
		if (finalized.HasValue)
		{
			list.Add("timescaledb.finalized = " + BoolToString(finalized));
		}
		string value = string.Empty;
		if (list.Count != 0)
		{
			value = "," + string.Join(",", list);
		}
		return $"\nCREATE MATERIALIZED VIEW {(if_not_exists ? "IF NOT EXISTS" : string.Empty)} \"{viewName}\"\nWITH (timescaledb.continuous{value}) AS \n{query}\nWITH {(noData ? "NO" : string.Empty)} DATA\n";
	}

	public string AlterContinuousAggregate(string viewName, bool? materialized_only = null, bool? create_group_indexes = null, bool? finalized = null)
	{
		List<string> list = new List<string>();
		if (materialized_only.HasValue)
		{
			list.Add("timescaledb.materialized_only = " + BoolToString(materialized_only));
		}
		if (create_group_indexes.HasValue)
		{
			list.Add("timescaledb.create_group_indexes = " + BoolToString(create_group_indexes));
		}
		if (finalized.HasValue)
		{
			list.Add("timescaledb.finalized = " + BoolToString(finalized));
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		return $"ALTER MATERIALIZED VIEW {viewName} SET ({string.Join(",", list)})";
	}

	public string DropContinuousAggregate(string viewName)
	{
		return "DROP MATERIALIZED VIEW " + viewName;
	}

	public string RefreshContinuousAggregate(string continuous_aggregate, string window_start, string window_end)
	{
		return $"refresh_continuous_aggregate({continuous_aggregate},{window_start},{window_end})";
	}

	public string AddContinuousAggregatePolicy(string continuous_aggregate, string? start_offset = null, string? end_offset = null, string? schedule_interval = null, string? initial_start = null, string? timezone = null, bool? if_not_exists = null)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(start_offset))
		{
			list.Add("start_offset=> " + start_offset);
		}
		else
		{
			list.Add("start_offset=> null");
		}
		if (!string.IsNullOrEmpty(end_offset))
		{
			list.Add("end_offset=> " + end_offset);
		}
		else
		{
			list.Add("end_offset=> null");
		}
		if (!string.IsNullOrEmpty(schedule_interval))
		{
			list.Add("schedule_interval=> " + schedule_interval);
		}
		if (!string.IsNullOrEmpty(initial_start))
		{
			list.Add("initial_start=> " + initial_start);
		}
		if (!string.IsNullOrEmpty(timezone))
		{
			list.Add("timezone=> " + timezone);
		}
		if (if_not_exists.HasValue)
		{
			list.Add("if_not_exists= " + BoolToString(if_not_exists));
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		string text = "add_continuous_aggregate_policy(" + continuous_aggregate;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AddPolicies(string relation, bool? if_not_exists = null, string? refresh_start_offset = null, string? refresh_end_offset = null, string? compress_after = null, string? drop_after = null)
	{
		List<string> list = new List<string>();
		if (if_not_exists.HasValue)
		{
			list.Add("if_not_exists=> " + BoolToString(if_not_exists));
		}
		if (!string.IsNullOrEmpty(refresh_start_offset))
		{
			list.Add("refresh_start_offset=> " + refresh_start_offset);
		}
		if (!string.IsNullOrEmpty(refresh_end_offset))
		{
			list.Add("refresh_end_offset => " + refresh_end_offset);
		}
		if (!string.IsNullOrEmpty(compress_after))
		{
			list.Add("compress_after => " + compress_after);
		}
		if (!string.IsNullOrEmpty(drop_after))
		{
			list.Add("drop_after => " + drop_after);
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		string text = "timescaledb_experimental.add_policies(" + relation;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AlterPolicies(string relation, bool? if_not_exists = null, string? refresh_start_offset = null, string? refresh_end_offset = null, string? compress_after = null, string? drop_after = null)
	{
		List<string> list = new List<string>();
		if (if_not_exists.HasValue)
		{
			list.Add("if_not_exists=> " + BoolToString(if_not_exists));
		}
		if (!string.IsNullOrEmpty(refresh_start_offset))
		{
			list.Add("refresh_start_offset=> " + refresh_start_offset);
		}
		if (!string.IsNullOrEmpty(refresh_end_offset))
		{
			list.Add("refresh_end_offset => " + refresh_end_offset);
		}
		if (!string.IsNullOrEmpty(compress_after))
		{
			list.Add("compress_after => " + compress_after);
		}
		if (!string.IsNullOrEmpty(drop_after))
		{
			list.Add("drop_after => " + drop_after);
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		string text = "timescaledb_experimental.alter_policies(" + relation;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string ShowPolicies(string relation)
	{
		return "timescaledb_experimental.show_policies(" + relation + ")";
	}

	public string RemoveContinuousAggregatePolicy(string continuous_aggregate, bool? if_exists = null)
	{
		List<string> list = new List<string>();
		if (if_exists.HasValue)
		{
			list.Add("if_exists = " + BoolToString(if_exists));
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		string text = "remove_continuous_aggregate_policy(" + continuous_aggregate;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string CaggMigrate(string cagg, bool? @override = null, bool? drop_old = null)
	{
		List<string> list = new List<string>();
		if (@override.HasValue)
		{
			list.Add("override = " + BoolToString(@override));
		}
		if (drop_old.HasValue)
		{
			list.Add("drop_old = " + BoolToString(drop_old));
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		string text = "cagg_migrate(" + cagg;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string CaggMigrate(string relation, bool? if_exists = null, string? policy_names = null)
	{
		List<string> list = new List<string>();
		if (if_exists.HasValue)
		{
			list.Add("if_exists = " + BoolToString(if_exists));
		}
		if (!string.IsNullOrEmpty(policy_names))
		{
			list.Add("policy_names = " + policy_names);
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		string text = "timescaledb_experimental.remove_policies(" + relation;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string RemoveAllPolicies(string relation, bool? if_exists = null)
	{
		List<string> list = new List<string>();
		if (if_exists.HasValue)
		{
			list.Add("if_exists = " + BoolToString(if_exists));
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		string text = "timescaledb_experimental.remove_all_policies(" + relation;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static string BoolToString(bool? b)
	{
		if (b != true)
		{
			return "false";
		}
		return "true";
	}

	public string CreateInterval(int value, DateTimeUnit unit)
	{
		string value2 = string.Empty;
		switch (unit)
		{
		case DateTimeUnit.Year:
			value2 = "year";
			break;
		case DateTimeUnit.Month:
			value2 = "month";
			break;
		case DateTimeUnit.Day:
			value2 = "day";
			break;
		case DateTimeUnit.Hour:
			value2 = "hour";
			break;
		case DateTimeUnit.Minute:
			value2 = "minute";
			break;
		case DateTimeUnit.Second:
			value2 = "second";
			break;
		case DateTimeUnit.Week:
			value2 = "week";
			break;
		case DateTimeUnit.Quarter:
			value *= 3;
			value2 = "months";
			break;
		}
		return $"INTERVAL '{value} {value2}'";
	}

	public string AddRetentionPolicy(string relation, string drop_after, string? initial_start = null, string? timezone = null, bool? if_not_exists = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(initial_start))
		{
			list.Add("initial_start => " + initial_start);
		}
		if (!string.IsNullOrEmpty(timezone))
		{
			list.Add("timezone => " + timezone);
		}
		if (if_not_exists.HasValue)
		{
			list.Add("if_not_exists => " + BoolToString(if_not_exists));
		}
		string text = "add_retention_policy(" + relation + "," + drop_after;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string RemoveRetentionPolicy(string relation)
	{
		return "remove_retention_policy(" + relation + ")";
	}

	public string CreateDistributedHypertable(string relation, string time_column_name, string? partitioning_column = null, string? number_partitions = null, string? associated_schema_name = null, string? associated_table_prefix = null, string? chunk_time_interval = null, bool? create_default_indexes = null, bool? if_not_exists = null, string? partitioning_func = null, bool? migrate_data = null, bool? time_partitioning_func = null, bool? replication_factor = null, bool? data_nodes = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(partitioning_column))
		{
			list.Add("partitioning_column => " + partitioning_column);
		}
		if (!string.IsNullOrEmpty(number_partitions))
		{
			list.Add("number_partitions => " + number_partitions);
		}
		if (!string.IsNullOrEmpty(associated_schema_name))
		{
			list.Add("associated_schema_name => " + associated_schema_name);
		}
		if (!string.IsNullOrEmpty(associated_table_prefix))
		{
			list.Add("associated_table_prefix => " + associated_table_prefix);
		}
		if (!string.IsNullOrEmpty(chunk_time_interval))
		{
			list.Add("chunk_time_interval => " + chunk_time_interval);
		}
		if (create_default_indexes.HasValue)
		{
			list.Add("create_default_indexes => " + BoolToString(create_default_indexes));
		}
		if (if_not_exists.HasValue)
		{
			list.Add("if_not_exists => " + BoolToString(if_not_exists));
		}
		if (!string.IsNullOrEmpty(partitioning_func))
		{
			list.Add("partitioning_func => " + partitioning_func);
		}
		if (migrate_data.HasValue)
		{
			list.Add("migrate_data => " + BoolToString(migrate_data));
		}
		if (time_partitioning_func.HasValue)
		{
			list.Add("time_partitioning_func => " + BoolToString(time_partitioning_func));
		}
		if (replication_factor.HasValue)
		{
			list.Add("replication_factor => " + BoolToString(replication_factor));
		}
		if (data_nodes.HasValue)
		{
			list.Add("data_nodes => " + BoolToString(data_nodes));
		}
		string text = "create_distributed_hypertable(" + relation + "," + time_column_name;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AddDataNode(string node_name, string host, string? database = null, string? port = null, bool? if_not_exists = null, string? bootstrap = null, string? password = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(database))
		{
			list.Add("database => " + database);
		}
		if (!string.IsNullOrEmpty(port))
		{
			list.Add("port => " + port);
		}
		if (if_not_exists.HasValue)
		{
			list.Add("if_not_exists => " + BoolToString(if_not_exists));
		}
		if (!string.IsNullOrEmpty(bootstrap))
		{
			list.Add("bootstrap => " + bootstrap);
		}
		if (!string.IsNullOrEmpty(password))
		{
			list.Add("password => " + password);
		}
		string text = "add_data_node(" + node_name + "," + host;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AttachDataNode(string node_name, string hypertable, string? repartition = null, bool? if_not_attached = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(repartition))
		{
			list.Add("repartition => " + repartition);
		}
		if (if_not_attached.HasValue)
		{
			list.Add("if_not_attached => " + BoolToString(if_not_attached));
		}
		string text = "attach_data_node(" + node_name + "," + hypertable;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AlterDataNode(string node_name, string? host = null, string? database = null, string? port = null, bool? available = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(host))
		{
			list.Add("host => " + host);
		}
		if (!string.IsNullOrEmpty(database))
		{
			list.Add("database => " + database);
		}
		if (!string.IsNullOrEmpty(port))
		{
			list.Add("port => " + port);
		}
		if (available.HasValue)
		{
			list.Add("available => " + BoolToString(available));
		}
		string text = "alter_data_node(" + node_name;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DetachDataNode(string node_name, string? hypertable = null, bool? if_attached = null, bool? force = null, bool? repartition = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(hypertable))
		{
			list.Add("hypertable => " + hypertable);
		}
		if (if_attached.HasValue)
		{
			list.Add("if_attached => " + BoolToString(if_attached));
		}
		if (force.HasValue)
		{
			list.Add("force => " + BoolToString(force));
		}
		if (repartition.HasValue)
		{
			list.Add("repartition => " + BoolToString(repartition));
		}
		string text = "detach_data_node(" + node_name;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DeleteDataNode(string node_name, bool? if_exists = null, bool? force = null, bool? repartition = null)
	{
		List<string> list = new List<string>(0);
		if (if_exists.HasValue)
		{
			list.Add("if_exists => " + BoolToString(if_exists));
		}
		if (force.HasValue)
		{
			list.Add("force => " + BoolToString(force));
		}
		if (repartition.HasValue)
		{
			list.Add("repartition => " + BoolToString(repartition));
		}
		string text = "delete_data_node(" + node_name;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DistributedExec(string query, string? node_list = null, bool? transactional = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(node_list))
		{
			list.Add("node_list => " + node_list);
		}
		if (transactional.HasValue)
		{
			list.Add("transactional => " + BoolToString(transactional));
		}
		string text = "distributed_exec(" + query;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string SetNumberPartitions(string hypertable, string number_partitions, string? dimension_name = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(dimension_name))
		{
			list.Add("dimension_name => " + dimension_name);
		}
		string text = "set_number_partitions(" + hypertable + "," + number_partitions;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string SetReplicationFactor(string hypertable, string replication_factor)
	{
		return $"set_replication_factor({hypertable},{replication_factor})";
	}

	public string CopyChunk(string chunk, string source_node, string destination_node)
	{
		return $"timescaledb_experimental.copy_chunk({chunk},{source_node},{destination_node})";
	}

	public string MoveChunk(string chunk, string source_node, string destination_node)
	{
		return $"timescaledb_experimental.move_chunk({chunk},{source_node},{destination_node})";
	}

	public string CleanupCopyChunkOperation(string operation_id)
	{
		return "timescaledb_experimental.cleanup_copy_chunk_operation(" + operation_id + ")";
	}

	public string CreateDistributedRestorePoint(string name)
	{
		return "create_distributed_restore_point(" + name + ")";
	}

	public string AsapMmooth(string ts, string value, string resolution)
	{
		return $"asap_smooth({ts},{value},{resolution})";
	}

	public string GpLttb(string ts, string value, string resolution, string? gapsize = null)
	{
		string value2 = ((gapsize == null) ? string.Empty : ("," + gapsize));
		return $"gp_lttb({ts},{value},{resolution}{value2})";
	}

	public string Lttb(string ts, string value, string resolution)
	{
		return $"lttb({ts},{value},{resolution})";
	}

	public string FreqAgg(string min_freq, string value)
	{
		return $"freq_agg({min_freq},{value})";
	}

	public string McvAgg(string n, string value, string? skew = null)
	{
		string value2 = ((skew == null) ? string.Empty : ("," + skew));
		return $"mcv_agg({n},{value}{value2})";
	}

	public string MaxFrequency(string agg, string value)
	{
		return $"max_frequency({agg},{value})";
	}

	public string MinFrequency(string agg, string value)
	{
		return $"min_frequency({agg},{value})";
	}

	public string Topn(string agg, string n)
	{
		return $"topn({agg},{n})";
	}

	public string CountMinSketch(string values, string error, string probability)
	{
		return $"count_min_sketch({values},{error},{probability})";
	}

	public string ApproxCount(string item, string agg)
	{
		return $"approx_count({item},{agg})";
	}

	public string ApproximateRowCount(string relation)
	{
		return "approximate_row_count(" + relation + ")";
	}

	public string First(string value, string time)
	{
		return $"first({value},{time})";
	}

	public string Last(string value, string time)
	{
		return $"last({value},{time})";
	}

	public string Last(string value, string min, string max, string nbuckets)
	{
		return $"histogram({value},{min},{max},{nbuckets})";
	}

	public string TimeBucket(string bucket_width, string ts, string? timezone = null, string? origin = null, string? offset = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(timezone))
		{
			list.Add("timezone => " + timezone);
		}
		if (!string.IsNullOrEmpty(origin))
		{
			list.Add("origin => " + origin);
		}
		if (!string.IsNullOrEmpty(offset))
		{
			list.Add("offset => " + offset);
		}
		string text = "time_bucket(" + bucket_width + "," + ts;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string TimeBucketng(string bucket_width, string ts, string? origin = null, string? timezone = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(origin))
		{
			list.Add("origin => " + origin);
		}
		if (!string.IsNullOrEmpty(timezone))
		{
			list.Add("timezone => " + timezone);
		}
		string text = "timescaledb_experimental.time_bucket_ng(" + bucket_width + "," + ts;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DaysInMonth(string date)
	{
		return "days_in_month(" + date + ")";
	}

	public string DaysInMonth(string metric, string reference_date, string days)
	{
		return $"month_normalize({metric},{reference_date},{days})";
	}

	public string Hyperloglog(string buckets, string value)
	{
		return $"hyperloglog({buckets},{value})";
	}

	public string ApproxCountDistinct(string value)
	{
		return "toolkit_experimental.approx_count_distinct(" + value + ")";
	}

	public string DistinctCount(string hyperloglog)
	{
		return "distinct_count(" + hyperloglog + ")";
	}

	public string StdError(string hyperloglog)
	{
		return "stderror(" + hyperloglog + ")";
	}

	public string Rollup(string hyperloglog)
	{
		return "rollup(" + hyperloglog + ")";
	}

	public string SaturatingAdd(string x, string y)
	{
		return $"saturating_add({x},{y})";
	}

	public string SaturatingAddPos(string x, string y)
	{
		return $"saturating_add_pos({x},{y})";
	}

	public string SaturatingMul(string x, string y)
	{
		return $"saturating_mul({x},{y})";
	}

	public string SaturatingSub(string x, string y)
	{
		return $"saturating_sub({x},{y})";
	}

	public string SaturatingSubPos(string x, string y)
	{
		return $"saturating_sub_pos({x},{y})";
	}

	public string StatsAgg(string value)
	{
		return "stats_agg(" + value + ")";
	}

	public string Average(string summary)
	{
		return "average(" + summary + ")";
	}

	public string Kurtosis(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "kurtosis(" + summary + text + ")";
	}

	public string NumVals(string summary)
	{
		return "num_vals(" + summary + ")";
	}

	public string Skewness(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "skewness(" + summary + text + ")";
	}

	public string Stddev(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "stddev(" + summary + text + ")";
	}

	public string Sum(string summary)
	{
		return "sum(" + summary + ")";
	}

	public string Variance(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "variance(" + summary + text + ")";
	}

	public string Rolling(string ss)
	{
		return "rolling(" + ss + ")";
	}

	public string StatsAgg(string x, string y)
	{
		return $"stats_agg({x},{y})";
	}

	public string AverageY(string summary)
	{
		return "average_y(" + summary + ")";
	}

	public string AverageX(string summary)
	{
		return "average_x(" + summary + ")";
	}

	public string Corr(string summary)
	{
		return "corr(" + summary + ")";
	}

	public string Covariance(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "covariance(" + summary + text + ")";
	}

	public string DeterminationCoeff(string summary)
	{
		return "determination_coeff(" + summary + ")";
	}

	public string Intercept(string summary)
	{
		return "intercept(" + summary + ")";
	}

	public string KurtosisY(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "kurtosis_y(" + summary + text + ")";
	}

	public string KurtosisX(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "kurtosis_x(" + summary + text + ")";
	}

	public string SkewnessY(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "skewness_y(" + summary + text + ")";
	}

	public string SkewnessX(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "skewness_x(" + summary + text + ")";
	}

	public string Slope(string summary)
	{
		return "slope(" + summary + ")";
	}

	public string StddevY(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "stddev_y(" + summary + text + ")";
	}

	public string StddevX(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "stddev_x(" + summary + text + ")";
	}

	public string SumY(string summary)
	{
		return "sum_y(" + summary + ")";
	}

	public string SumX(string summary)
	{
		return "sum_x(" + summary + ")";
	}

	public string VarianceY(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "variance_y(" + summary + text + ")";
	}

	public string VarianceX(string summary, string? method = null)
	{
		string text = ((method == null) ? string.Empty : ("," + method));
		return "variance_x(" + summary + text + ")";
	}

	public string XIntercept(string summary)
	{
		return "x_intercept(" + summary + ")";
	}

	public string MinN(string value, string capacity)
	{
		return $"min_n({value},{capacity})";
	}

	public string IntoArray(string agg)
	{
		return "into_array(" + agg + ")";
	}

	public string IntoValues(string agg)
	{
		return "into_values(" + agg + ")";
	}

	public string IntoValues(string agg, string dummy)
	{
		return $"into_values({agg},{dummy})";
	}

	public string MaxN(string value, string capacity)
	{
		return $"max_n({value},{capacity})";
	}

	public string MinNBy(string value, string data, string capacity)
	{
		return $"min_n_by({value},{data},{capacity})";
	}

	public string MaxNBy(string value, string data, string capacity)
	{
		return $"max_n_by({value},{data},{capacity})";
	}

	public string CandlestickAgg(string ts, string price, string volume)
	{
		return $"candlestick_agg({ts},{price},{volume})";
	}

	public string Candlestick(string ts, string open, string high, string low, string close, string volume)
	{
		return $"candlestick({ts},{open},{high},{low},{close},{volume})";
	}

	public string Close(string candlestick)
	{
		return "close(" + candlestick + ")";
	}

	public string CloseTime(string candlestick)
	{
		return "close_time(" + candlestick + ")";
	}

	public string High(string candlestick)
	{
		return "high(" + candlestick + ")";
	}

	public string HighTime(string candlestick)
	{
		return "high_time(" + candlestick + ")";
	}

	public string Low(string candlestick)
	{
		return "low(" + candlestick + ")";
	}

	public string LowTime(string candlestick)
	{
		return "low_time(" + candlestick + ")";
	}

	public string Open(string candlestick)
	{
		return "open(" + candlestick + ")";
	}

	public string OpenTime(string candlestick)
	{
		return "open_time(" + candlestick + ")";
	}

	public string Volume(string candlestick)
	{
		return "volume(" + candlestick + ")";
	}

	public string Vwap(string candlestick)
	{
		return "vwap(" + candlestick + ")";
	}

	public string TimeBucketGapfill(string bucket_width, string time, string? timezone = null, string? initial_start = null, string? start = null, string? finish = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(timezone))
		{
			list.Add("timezone => " + timezone);
		}
		if (!string.IsNullOrEmpty(initial_start))
		{
			list.Add("initial_start => " + initial_start);
		}
		if (!string.IsNullOrEmpty(start))
		{
			list.Add("start => " + start);
		}
		if (!string.IsNullOrEmpty(finish))
		{
			list.Add("finish => " + finish);
		}
		string text = "time_bucket_gapfill(" + bucket_width + "," + time;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string Interpolate(string value, string? prev = null, string? next = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(prev))
		{
			list.Add("prev => " + prev);
		}
		if (!string.IsNullOrEmpty(next))
		{
			list.Add("next => " + next);
		}
		string text = "interpolate(" + value;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string Locf(string value, string? prev = null, bool? treat_null_as_missing = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(prev))
		{
			list.Add("prev => " + prev);
		}
		if (treat_null_as_missing.HasValue)
		{
			list.Add("treat_null_as_missing => " + BoolToString(treat_null_as_missing));
		}
		string text = "locf(" + value;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string Uddsketch(string size, string max_error, string value)
	{
		return $"uddsketch({size},{max_error},{value})";
	}

	public string PercentileAgg(string value)
	{
		return "percentile_agg(" + value + ")";
	}

	public string ApproxPercentile(string percentile, string uddsketch)
	{
		return $"approx_percentile({percentile},{uddsketch})";
	}

	public string ApproxPercentileArray(string percentiles, string uddsketch)
	{
		return $"approx_percentile_array({percentiles},{uddsketch})";
	}

	public string ApproxPercentileRank(string value, string sketch)
	{
		return $"approx_percentile_rank({value},{sketch})";
	}

	public string Error(string sketch)
	{
		return "error(" + sketch + ")";
	}

	public string Mean(string sketch)
	{
		return "mean(" + sketch + ")";
	}

	public string Tdigest(string buckets, string value)
	{
		return $"tdigest({buckets},{value})";
	}

	public string CounterAgg(string ts, string value, string? bounds = null)
	{
		string value2 = ((bounds == null) ? string.Empty : ("," + bounds));
		return $"counter_agg({ts},{value}{value2})";
	}

	public string CounterZeroTime(string summary)
	{
		return "counter_zero_time(" + summary + ")";
	}

	public string Delta(string summary)
	{
		return "delta(" + summary + ")";
	}

	public string ExtrapolatedDelta(string summary, string method)
	{
		return $"extrapolated_delta({summary},{method})";
	}

	public string ExtrapolatedRate(string summary, string method)
	{
		return $"extrapolated_rate({summary},{method})";
	}

	public string FirstTime(string cs)
	{
		return "first_time(" + cs + ")";
	}

	public string FirstVal(string cs)
	{
		return "first_val(" + cs + ")";
	}

	public string IdeltaLeft(string summary)
	{
		return "idelta_left(" + summary + ")";
	}

	public string IdeltaRight(string summary)
	{
		return "idelta_left(" + summary + ")";
	}

	public string InterpolatedDelta(string summary, string start, string interval, string? prev = null, string? next = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(prev))
		{
			list.Add("prev => " + prev);
		}
		if (!string.IsNullOrEmpty(next))
		{
			list.Add("next => " + next);
		}
		string text = $"interpolated_delta({summary},{start},{interval}";
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string InterpolatedRate(string summary, string start, string interval, string? prev = null, string? next = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(prev))
		{
			list.Add("prev => " + prev);
		}
		if (!string.IsNullOrEmpty(next))
		{
			list.Add("next => " + next);
		}
		string text = $"interpolated_rate({summary},{start},{interval}";
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string IrateLeft(string summary)
	{
		return "irate_left(" + summary + ")";
	}

	public string IrateRight(string summary)
	{
		return "irate_right(" + summary + ")";
	}

	public string LastTime(string cs)
	{
		return "last_time(" + cs + ")";
	}

	public string LastVal(string cs)
	{
		return "last_val(" + cs + ")";
	}

	public string NumChanges(string summary)
	{
		return "num_changes(" + summary + ")";
	}

	public string NumElements(string summary)
	{
		return "num_elements(" + summary + ")";
	}

	public string NumResets(string summary)
	{
		return "num_resets(" + summary + ")";
	}

	public string Rate(string summary)
	{
		return "rate(" + summary + ")";
	}

	public string TimeDelta(string summary)
	{
		return "time_delta(" + summary + ")";
	}

	public string WithBounds(string summary, string bounds)
	{
		return $"with_bounds({summary},{bounds})";
	}

	public string GaugeAgg(string ts, string value, string? bounds = null)
	{
		string value2 = ((bounds == null) ? string.Empty : ("," + bounds));
		return $"gauge_agg({ts},{value}{value2})";
	}

	public string TimeWeight(string method, string ts, string value)
	{
		return $"time_weight({method},{ts},{value})";
	}

	public string Integral(string tws, string? unit = null)
	{
		string value = ((unit == null) ? string.Empty : ("," + unit));
		return $"integral({tws},{value})";
	}

	public string InterpolatedIntegral(string tws, string start, string interval, string? prev = null, string? next = null, string? unit = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(prev))
		{
			list.Add("prev => " + prev);
		}
		if (!string.IsNullOrEmpty(next))
		{
			list.Add("next => " + next);
		}
		if (!string.IsNullOrEmpty(unit))
		{
			list.Add("unit => " + unit);
		}
		string text = $"interpolated_integral({tws},{start},{interval}";
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string ShowChunks(string tableName, string? older_than = null, string? newer_than = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(older_than))
		{
			list.Add("older_than => " + older_than);
		}
		if (!string.IsNullOrEmpty(newer_than))
		{
			list.Add("newer_than => " + newer_than);
		}
		string text = "show_chunks(" + tableName;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DropChunks(string tableName, string? older_than = null, string? newer_than = null, bool? verbose = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(older_than))
		{
			list.Add("older_than => " + older_than);
		}
		if (!string.IsNullOrEmpty(newer_than))
		{
			list.Add("newer_than => " + newer_than);
		}
		if (verbose.HasValue)
		{
			list.Add("verbose => " + BoolToString(verbose));
		}
		string text = "drop_chunks(" + tableName;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string ReorderChunks(string chunk, string? index = null, bool? verbose = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(index))
		{
			list.Add("index => " + index);
		}
		if (verbose.HasValue)
		{
			list.Add("verbose => " + BoolToString(verbose));
		}
		string text = "reorder_chunk(" + chunk;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string MoveChunks(string chunk, string destination_tablespace, string index_destination_tablespace, string? reorder_index = null, bool? verbose = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(reorder_index))
		{
			list.Add("reorder_index => " + reorder_index);
		}
		if (verbose.HasValue)
		{
			list.Add("verbose => " + BoolToString(verbose));
		}
		string text = $"move_chunk({chunk},{destination_tablespace},{index_destination_tablespace}";
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AddReorderPolicy(string hypertable, string index_name, string initial_start, string timezone, string? if_not_exists = null, bool? verbose = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(if_not_exists))
		{
			list.Add("if_not_exists => " + if_not_exists);
		}
		if (verbose.HasValue)
		{
			list.Add("verbose => " + BoolToString(verbose));
		}
		string text = $"add_reorder_policy({hypertable},{index_name},{initial_start},{timezone}";
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string RemoveReorderPolicy(string hypertable, bool? if_exists = null)
	{
		List<string> list = new List<string>(0);
		if (if_exists.HasValue)
		{
			list.Add("if_exists => " + BoolToString(if_exists));
		}
		string text = "remove_reorder_policy(" + hypertable;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AttachTablespace(string tablespace, string hypertable, bool? if_not_attached = null)
	{
		List<string> list = new List<string>(0);
		if (if_not_attached.HasValue)
		{
			list.Add("if_not_attached => " + BoolToString(if_not_attached));
		}
		string text = "remove_reorder_policy(" + tablespace + "," + hypertable;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DetachTablespace(string tablespace, string? hypertable = null, bool? if_attached = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(hypertable))
		{
			list.Add("hypertable => " + hypertable);
		}
		if (if_attached.HasValue)
		{
			list.Add("if_attached => " + BoolToString(if_attached));
		}
		string text = "detach_tablespace(" + tablespace;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string DetachTablespaces(string tablespace)
	{
		return "detach_tablespaces(" + tablespace + ")";
	}

	public string ShowTablespaces(string hypertable)
	{
		return "show_tablespaces(" + hypertable + ")";
	}

	public string SetChunkTimeInterval(string hypertable, string chunk_time_interval)
	{
		return $"set_chunk_time_interval({hypertable},{chunk_time_interval})";
	}

	public string SetIntegerNowFunc(string main_table, string integer_now_func, bool? replace_if_exists = null)
	{
		List<string> list = new List<string>(0);
		if (replace_if_exists.HasValue)
		{
			list.Add("replace_if_exists => " + BoolToString(replace_if_exists));
		}
		string text = "set_integer_now_func(" + main_table + "," + integer_now_func;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string AddDimension(string hypertable, string column_name, string? number_partitions = null, string? chunk_time_interval = null, string? partitioning_func = null, bool? if_not_exists = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(number_partitions))
		{
			list.Add("number_partitions => " + number_partitions);
		}
		if (!string.IsNullOrEmpty(chunk_time_interval))
		{
			list.Add("chunk_time_interval => " + chunk_time_interval);
		}
		if (!string.IsNullOrEmpty(partitioning_func))
		{
			list.Add("partitioning_func => " + partitioning_func);
		}
		if (if_not_exists.HasValue)
		{
			list.Add("if_not_exists => " + BoolToString(if_not_exists));
		}
		string text = "add_dimension(" + hypertable + "," + column_name;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}

	public string HypertableSize(string hypertable)
	{
		return "hypertable_size(" + hypertable + ")";
	}

	public string HypertableDetailedSize(string hypertable)
	{
		return "hypertable_detailed_size(" + hypertable + ")";
	}

	public string HypertableIndexSize(string hypertable)
	{
		return "hypertable_index_size(" + hypertable + ")";
	}

	public string ChunksDetailedSize(string hypertable)
	{
		return "chunks_detailed_size(" + hypertable + ")";
	}

	public string CreateHypertable(string tableName, string timeColumn, string? partitioning_column = null, string? number_partitions = null, string? chunk_time_interval = null, bool? create_default_indexes = null, bool? if_not_exists = null, string? partitioning_func = null, string? associated_schema_name = null, string? associated_table_prefix = null, string? migrate_data = null, string? time_partitioning_func = null, string? replication_factor = null, string? data_nodes = null, bool? distributed = null)
	{
		List<string> list = new List<string>(0);
		if (!string.IsNullOrEmpty(partitioning_column))
		{
			list.Add("partitioning_column => " + partitioning_column);
		}
		if (!string.IsNullOrEmpty(number_partitions))
		{
			list.Add("number_partitions => " + number_partitions);
		}
		if (!string.IsNullOrEmpty(chunk_time_interval))
		{
			list.Add("chunk_time_interval => " + chunk_time_interval);
		}
		if (create_default_indexes.HasValue)
		{
			list.Add("create_default_indexes => " + BoolToString(create_default_indexes));
		}
		if (if_not_exists.HasValue)
		{
			list.Add("if_not_exists => " + BoolToString(if_not_exists));
		}
		if (!string.IsNullOrEmpty(associated_schema_name))
		{
			list.Add("associated_schema_name => " + associated_schema_name);
		}
		if (!string.IsNullOrEmpty(associated_table_prefix))
		{
			list.Add("associated_table_prefix => " + associated_table_prefix);
		}
		if (!string.IsNullOrEmpty(partitioning_func))
		{
			list.Add("partitioning_func => " + partitioning_func);
		}
		if (!string.IsNullOrEmpty(migrate_data))
		{
			list.Add("migrate_data => " + migrate_data);
		}
		if (!string.IsNullOrEmpty(time_partitioning_func))
		{
			list.Add("time_partitioning_func => " + time_partitioning_func);
		}
		if (!string.IsNullOrEmpty(replication_factor))
		{
			list.Add("replication_factor => " + replication_factor);
		}
		if (!string.IsNullOrEmpty(data_nodes))
		{
			list.Add("data_nodes => " + data_nodes);
		}
		if (distributed.HasValue)
		{
			list.Add("distributed => " + BoolToString(distributed));
		}
		string text = "create_hypertable(" + tableName + "," + timeColumn;
		if (list.Count != 0)
		{
			text = text + "," + string.Join(",", list);
		}
		return text + ")";
	}
}
