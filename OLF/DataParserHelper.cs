using System;
using System.Diagnostics;
using System.IO;

namespace OLF;

internal static class DataParserHelper
{
    public static void RunDataParse(string storePath, string[] inputPaths)
    {
        string exePath = Path.Combine(AppContext.BaseDirectory, "OLF.DataParse") + ".exe";
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = exePath,
            CreateNoWindow = false,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            RedirectStandardInput = true
        };
        startInfo.ArgumentList.Add(storePath);
        foreach (string item in inputPaths)
        {
            startInfo.ArgumentList.Add(item);
        }

        Process process = new Process
        {
            StartInfo = startInfo
        };
        process.OutputDataReceived += Proc_OutputDataReceived;
        process.Start();
        process.BeginOutputReadLine();
        process.WaitForExit();
        Console.WriteLine("Wating data parser done...");
        if (process.ExitCode == 1)
        {
            Console.WriteLine("Data parser report some parse error...");
        }
    }

    private static void Proc_OutputDataReceived(object sender, DataReceivedEventArgs e)
    {
        Console.WriteLine(e.Data);
    }
}
