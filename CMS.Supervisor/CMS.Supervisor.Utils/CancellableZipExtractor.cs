using System;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Supervisor.Utils;

public class CancellableZipExtractor
{
	public static void ExtractZip(string zipFilePath, string extractPath, CancellationToken cancellationToken, IProgress<double> progressCallback = null)
	{
		if (string.IsNullOrEmpty(zipFilePath))
		{
			throw new ArgumentException("ZIP文件路径不能为空");
		}
		if (string.IsNullOrEmpty(extractPath))
		{
			throw new ArgumentException("解压路径不能为空");
		}
		if (!File.Exists(zipFilePath))
		{
			throw new FileNotFoundException("ZIP文件不存在: " + zipFilePath);
		}
		Directory.CreateDirectory(extractPath);
		using ZipArchive zipArchive = ZipFile.OpenRead(zipFilePath);
		int count = zipArchive.Entries.Count;
		int num = 0;
		foreach (ZipArchiveEntry entry in zipArchive.Entries)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = Path.Combine(extractPath, entry.FullName);
			if (entry.FullName.EndsWith("/") || entry.FullName.EndsWith("\\"))
			{
				Directory.CreateDirectory(text);
			}
			else
			{
				string directoryName = Path.GetDirectoryName(text);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				entry.ExtractToFile(text, overwrite: true);
			}
			num++;
			progressCallback?.Report((double)num / (double)count * 100.0);
		}
	}

	public static async Task ExtractZipAsync(string zipFilePath, string extractPath, CancellationToken cancellationToken, IProgress<double> progressCallback = null)
	{
		await Task.Run(() =>
		{
			ExtractZip(zipFilePath, extractPath, cancellationToken, progressCallback);
		});
	}
}
