using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using Diagnostics.Traces.Models;

namespace OLF.DataParse;

internal class Program
{
    private static int Main(string[] args)
    {
        bool hasError = false;
        string storePath = args[0];
        TempStorageService tempStorageService = new TempStorageService(storePath);
        List<OLFItem> list = new List<OLFItem>();

        foreach (string item in args.Skip(1))
        {
            Console.WriteLine("Adding " + item + "...");
            tempStorageService.AddDirectoryOrFiles(item);
        }

        Console.WriteLine("Now start convert trace datas.....");
        foreach (TraceReader reader in tempStorageService.EnumerableTraceData())
        {
            Console.WriteLine("Now converting " + reader.FilePath + "...");
            try
            {
                string treePath = reader.GetReExtensionsFilePath(".tree");
                Console.WriteLine("Tree path " + treePath);
                string metricsPath = reader.GetReExtensionsFilePath(".metrics");
                Console.WriteLine("Metrics path " + metricsPath);
                string exceptionsPath = reader.GetReExtensionsFilePath(".exceptions");
                Console.WriteLine("Exceptions path " + exceptionsPath);
                string threadStackPath = reader.GetReExtensionsFilePath(".threadstack");
                Console.WriteLine("ThreadStack path " + threadStackPath);

                reader.SerailizeTreesToFile(treePath);
                reader.SerailizeExceptionsToFile(exceptionsPath);
                reader.SerailizeThreadStackToFile(threadStackPath);

                Console.WriteLine("Now fetching counters...");
                List<CounterItem> counterTables = reader.GetCounterTables(storePath);
                Console.WriteLine("Counter tables [" + string.Join(",", counterTables.Select(x => x.Name)) + "]");

                OLFItem olfItem = new OLFItem
                {
                    RawFileName = reader.FileName,
                    RawFilePath = reader.FilePath,
                    ExceptionFileName = Path.GetRelativePath(storePath, exceptionsPath),
                    MetricFileName = Path.GetRelativePath(storePath, metricsPath),
                    TreeFileName = Path.GetRelativePath(storePath, treePath),
                    ThreadStackFileName = Path.GetRelativePath(storePath, threadStackPath),
                    ActivityCount = reader.TraceData.Acvtities.Sum(x => x.Value.Count),
                    ExceptionCount = reader.TraceData.Exceptions.Sum(x => x.Value.Count),
                    MetricCount = reader.Metrics.Count,
                    ActivityFailCount = reader.TraceTree.Count(x => x.Activity.Status == ActivityStatusCode.Error),
                    Counters = counterTables
                };

                if (olfItem.ActivityCount != 0)
                {
                    olfItem.LeftActivityTime = reader.TraceTree.Min(x => x.Activity.StartTimeUtc);
                    olfItem.RightActivityTime = reader.TraceTree.Max(x => x.Activity.StartTimeUtc);
                }

                list.Add(olfItem);
            }
            catch (Exception value)
            {
                Console.WriteLine(value);
            }
            finally
            {
                GC.Collect();
            }
        }

        string rootPath = Path.Combine(storePath, "root.json");
        Console.WriteLine("Root path " + rootPath);
        using (FileStream utf8Json = File.Open(rootPath, FileMode.Create))
        {
            JsonSerializer.Serialize(utf8Json, list, TraceReader.serializerOptions);
        }

        Console.WriteLine("All done!");
        return hasError ? 1 : 0;
    }
}
