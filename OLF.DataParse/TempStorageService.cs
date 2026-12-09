using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Diagnostics.Traces.DuckDB;
using DuckDB.NET.Data;

namespace OLF;

internal class TempStorageService
{
    public IList<string> Files { get; }

    public string Folder { get; }

    public string UnZipFolder { get; }

    private static void CleanFolder(string folder)
    {
        foreach (string item in Directory.EnumerateFileSystemEntries(folder, "*.bin|*.json"))
        {
            if (File.Exists(item))
            {
                try
                {
                    File.Delete(item);
                }
                catch (Exception value)
                {
                    Console.WriteLine(value);
                }
            }
            else if (Directory.Exists(item))
            {
                CleanFolder(item);
            }
        }
    }

    public TempStorageService(string folder, bool clean = true)
    {
        Folder = folder;
        DirectoryInfo directoryInfo = new DirectoryInfo(folder);
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
        }
        else if (clean)
        {
            CleanFolder(folder);
        }

        UnZipFolder = Path.Combine(folder, "ugzip");
        if (!Directory.Exists(UnZipFolder))
        {
            Directory.CreateDirectory(UnZipFolder);
        }

        Files = new List<string>();
    }

    public IEnumerable<TraceReader> EnumerableTraceData()
    {
        string[] array = Files.ToArray();
        foreach (string text in array)
        {
            using DuckDBConnection conn = new DuckDBConnection("Data Source=" + text);
            TraceReader? traceReader = null;
            try
            {
                conn.Open();
                traceReader = new TraceReader(new DuckDBTraceReader(conn), text, Folder);
            }
            catch (Exception value)
            {
                Console.WriteLine(value);
            }

            if (traceReader.HasValue)
            {
                yield return traceReader.Value;
            }
        }
    }

    public void AddDirectoryOrFiles(string path)
    {
        if (File.Exists(path))
        {
            Files.Add(path);
        }
        else if (Directory.Exists(path))
        {
            foreach (string item in Directory.EnumerateFiles(path))
            {
                if (Path.GetExtension(item) == ".gz")
                {
                    using FileStream stream = File.Open(item, FileMode.Open);
                    using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
                    string destPath = Path.Combine(UnZipFolder, Path.GetFileNameWithoutExtension(item));
                    using (FileStream destination = File.Open(destPath, FileMode.Create))
                    {
                        gZipStream.CopyTo(destination);
                    }
                    Files.Add(destPath);
                }
                else if (Path.GetExtension(item) == ".ducktraces")
                {
                    Files.Add(item);
                }
            }
        }
    }
}
