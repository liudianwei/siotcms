using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading;
using Diagnostics.Traces.DuckDB;
using Diagnostics.Traces.Models;
using DuckDB.NET.Data;

namespace OLF;

internal struct TraceReader(DuckDBTraceReader reader, string filePath, string fileFolder)
{
    private static int nameIndex = 0;

    internal static readonly JsonSerializerOptions serializerOptions = new JsonSerializerOptions
    {
        TypeInfoResolverChain =
        {
            ListMetricEntityJsonSerializerContext.Default,
            ListTraceTreeJsonSerializerContext.Default,
            ListExceptionEntityJsonSerializerContext.Default,
            OLFItemJsonSerializerContext.Default
        },
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly int nameCurrentIndex = Interlocked.Increment(ref nameIndex);

    private List<MetricEntity>? metrics = null;

    private TraceData? traceData = null;

    private List<TraceTree>? traceTree = null;

    public DuckDBConnection Connection => Reader.Connection;

    public DuckDBTraceReader Reader { get; } = reader;

    public string FilePath { get; } = filePath;

    public string FileFolder { get; } = fileFolder;

    public readonly string FileName => Path.GetFileName(FilePath);

    public TraceData TraceData
    {
        get
        {
            if (traceData == null)
            {
                IEnumerable<AcvtityEntity> activities = Reader.ReadActivities("SELECT * FROM \"activities\"");
                IEnumerable<LogEntity> logs = Reader.ReadLogs("SELECT * FROM \"logs\"");
                IEnumerable<ExceptionEntity> exceptions = Reader.ReadExceptions("SELECT * FROM \"exceptions\"");
                traceData = TraceData.Create(logs, activities, exceptions);
            }
            return traceData;
        }
    }

    public List<TraceTree> TraceTree
    {
        get
        {
            if (traceTree == null)
            {
                traceTree = TraceData.BuildTrees();
            }
            return traceTree;
        }
    }

    public List<MetricEntity> Metrics
    {
        get
        {
            if (metrics == null)
            {
                metrics = Reader.ReadMetrics().ToList();
            }
            return metrics;
        }
    }

    public string GetReExtensionsFilePath(string suffix, bool useIndexName = true)
    {
        string fileName = useIndexName
            ? $"F{nameIndex}{suffix}"
            : (Path.GetFileNameWithoutExtension(FileName) + suffix);
        fileName += ".bin";
        return Path.Combine(FileFolder, fileName);
    }

    public void SerailizeTreesToFile(string path)
    {
        SerailizeToFile(path, TraceTree);
    }

    public void SerailizeExceptionsToFile(string path)
    {
        SerailizeToFile(path, TraceData.Exceptions.Values.SelectMany(x => x).ToList());
    }

    public void SerailizeThreadStackToFile(string path)
    {
        using FileStream stream = File.Open(path, FileMode.Create);
        string json = GetThreadStacks().ToJsonString(new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        using StreamWriter streamWriter = new StreamWriter(stream);
        streamWriter.Write(json);
    }

    public JsonArray GetThreadStacks()
    {
        JsonArray jsonArray = new JsonArray();
        bool hasThreadsTable = false;
        using (DuckDBCommand cmd = Connection.CreateCommand())
        {
            cmd.CommandText = "SHOW TABLES;";
            using DuckDBDataReader dbReader = cmd.ExecuteReader();
            while (dbReader.Read())
            {
                string tableName = dbReader.GetString(0);
                if ("threads".Equals(tableName, StringComparison.OrdinalIgnoreCase))
                {
                    hasThreadsTable = true;
                    break;
                }
            }
        }

        if (!hasThreadsTable)
        {
            return jsonArray;
        }

        using DuckDBCommand selectCmd = Connection.CreateCommand();
        selectCmd.CommandText = "SELECT v FROM threads;";
        using DuckDBDataReader reader2 = selectCmd.ExecuteReader();
        while (reader2.Read())
        {
            using GZipStream utf8Json = new GZipStream((UnmanagedMemoryStream)reader2[0], CompressionMode.Decompress);
            JsonNode? item = JsonNode.Parse(utf8Json);
            jsonArray.Add(item);
        }

        return jsonArray;
    }

    public List<CounterItem> GetCounterTables(string rootFolder)
    {
        List<CounterItem> result = new List<CounterItem>();
        List<string> counterTables = new List<string>();
        using (DuckDBCommand cmd = Connection.CreateCommand())
        {
            cmd.CommandText = "SHOW TABLES;";
            using DuckDBDataReader dbReader = cmd.ExecuteReader();
            while (dbReader.Read())
            {
                string tableName = dbReader.GetString(0);
                if (tableName.EndsWith("_counter"))
                {
                    counterTables.Add(tableName);
                }
            }
        }

        foreach (string tableName in counterTables)
        {
            CounterItem counterItem = new CounterItem
            {
                Name = tableName,
                Columns = new List<string>()
            };
            result.Add(counterItem);

            using DuckDBCommand cmd = Connection.CreateCommand();
            cmd.CommandText = "SELECT min(ts),max(ts) from \"" + tableName + "\";";
            using (DuckDBDataReader timeReader = cmd.ExecuteReader())
            {
                if (timeReader.Read())
                {
                    counterItem.StartTime = timeReader.GetDateTime(0);
                    counterItem.EndTime = timeReader.GetDateTime(1);
                }
            }

            cmd.CommandText = "DESCRIBE \"" + tableName + "\";";
            using (DuckDBDataReader descReader = cmd.ExecuteReader())
            {
                while (descReader.Read())
                {
                    counterItem.Columns.Add(descReader.GetString(0));
                }
            }

            cmd.CommandText = "SELECT COUNT(*) FROM \"" + tableName + "\";";
            counterItem.Count = (long)Convert.ChangeType(cmd.ExecuteScalar(), typeof(long))!;

            string outPath = GetReExtensionsFilePath("." + tableName + ".json");
            counterItem.FileName = Path.GetRelativePath(rootFolder, outPath);
            cmd.CommandText = $"COPY(FROM \"{tableName}\") TO '{outPath}' (FORMAT JSON, ARRAY true,overwrite_or_ignore true);";
            cmd.ExecuteNonQuery();
        }

        return result;
    }

    private static void SerailizeToFile<T>(string path, T value)
    {
        using FileStream utf8Json = File.Open(path, FileMode.Create);
        JsonSerializer.Serialize(utf8Json, value, serializerOptions);
    }
}
