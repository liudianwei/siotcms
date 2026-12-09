using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CMS.Supervisor.Utils;

public class FileUtilHelper
{
	public static bool IsExistDirectory(string directoryPath)
	{
		return Directory.Exists(directoryPath);
	}

	public static bool IsExistFile(string filePath)
	{
		return File.Exists(filePath);
	}

	public static bool IsEmptyDirectory(string directoryPath)
	{
		try
		{
			if (GetFileNames(directoryPath).Length != 0)
			{
				return false;
			}
			if (GetDirectories(directoryPath).Length != 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static bool IsContainsFile(string directoryPath, string searchPattern)
	{
		try
		{
			if (GetFileNames(directoryPath, searchPattern, isSearchChild: false).Length == 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static bool IsContainsFile(string directoryPath, string searchPattern, bool isSearchChild)
	{
		try
		{
			if (GetFileNames(directoryPath, searchPattern, isSearchChild: true).Length == 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static void CreateDirectory(string directoryPath)
	{
		if (!IsExistDirectory(directoryPath))
		{
			Directory.CreateDirectory(directoryPath);
		}
	}

	public static void CreateFile(string filePath)
	{
		try
		{
			if (!IsExistFile(filePath))
			{
				new FileInfo(filePath).Create().Close();
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static void CreateFile(string filePath, byte[] buffer)
	{
		try
		{
			if (!IsExistFile(filePath))
			{
				FileStream fileStream = new FileInfo(filePath).Create();
				fileStream.Write(buffer, 0, buffer.Length);
				fileStream.Close();
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static int GetLineCount(string filePath)
	{
		return File.ReadAllLines(filePath).Length;
	}

	public static int GetFileSize(string filePath)
	{
		return (int)new FileInfo(filePath).Length;
	}

	public static string[] GetFileNames(string directoryPath)
	{
		if (!IsExistDirectory(directoryPath))
		{
			throw new FileNotFoundException();
		}
		return Directory.GetFiles(directoryPath);
	}

	public static string[] GetFileNames(string directoryPath, string searchPattern, bool isSearchChild)
	{
		if (!IsExistDirectory(directoryPath))
		{
			throw new FileNotFoundException();
		}
		try
		{
			if (isSearchChild)
			{
				return Directory.GetFiles(directoryPath, searchPattern, SearchOption.AllDirectories);
			}
			return Directory.GetFiles(directoryPath, searchPattern, SearchOption.TopDirectoryOnly);
		}
		catch (IOException ex)
		{
			throw ex;
		}
	}

	public static string[] GetDirectories(string directoryPath)
	{
		try
		{
			return Directory.GetDirectories(directoryPath);
		}
		catch (IOException ex)
		{
			throw ex;
		}
	}

	public static string[] GetDirectories(string directoryPath, string searchPattern, bool isSearchChild)
	{
		try
		{
			if (isSearchChild)
			{
				return Directory.GetDirectories(directoryPath, searchPattern, SearchOption.AllDirectories);
			}
			return Directory.GetDirectories(directoryPath, searchPattern, SearchOption.TopDirectoryOnly);
		}
		catch (IOException ex)
		{
			throw ex;
		}
	}

	public static void WriteText(string filePath, string content)
	{
		File.WriteAllText(filePath, content);
	}

	public static void AppendText(string filePath, string content)
	{
		File.AppendAllText(filePath, content);
	}

	public static void Copy(string sourceFilePath, string destFilePath)
	{
		File.Copy(sourceFilePath, destFilePath, overwrite: true);
	}

	public static void Move(string sourceFilePath, string descDirectoryPath)
	{
		string fileName = GetFileName(sourceFilePath);
		if (IsExistDirectory(descDirectoryPath))
		{
			if (IsExistFile(descDirectoryPath + "\\" + fileName))
			{
				DeleteFile(descDirectoryPath + "\\" + fileName);
			}
			File.Move(sourceFilePath, descDirectoryPath + "\\" + fileName);
		}
	}

	public static string GetFileName(string filePath)
	{
		return new FileInfo(filePath).Name;
	}

	public static string GetFileNameNoExtension(string filePath)
	{
		return Path.GetFileNameWithoutExtension(Path.GetFileName(new Uri(filePath).LocalPath));
	}

	public static string GetExtension(string filePath)
	{
		return new FileInfo(filePath).Extension;
	}

	public static byte[] FileToBytes(string filePath)
	{
		int fileSize = GetFileSize(filePath);
		byte[] array = new byte[fileSize];
		FileStream fileStream = new FileInfo(filePath).Open(FileMode.Open);
		try
		{
			fileStream.Read(array, 0, fileSize);
			return array;
		}
		catch (IOException ex)
		{
			throw ex;
		}
		finally
		{
			fileStream.Close();
		}
	}

	public static string FileToString(string filePath, Encoding encoding)
	{
		StreamReader streamReader = new StreamReader(filePath, encoding);
		try
		{
			return streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			streamReader.Close();
		}
	}

	public static void ClearDirectory(string directoryPath)
	{
		if (IsExistDirectory(directoryPath))
		{
			string[] fileNames = GetFileNames(directoryPath);
			for (int i = 0; i < fileNames.Length; i++)
			{
				DeleteFile(fileNames[i]);
			}
			string[] directories = GetDirectories(directoryPath);
			for (int j = 0; j < directories.Length; j++)
			{
				DeleteDirectory(directories[j]);
			}
		}
	}

	public static void ClearFile(string filePath)
	{
		File.Delete(filePath);
		CreateFile(filePath);
	}

	public static void DeleteFile(string filePath)
	{
		if (IsExistFile(filePath))
		{
			File.Delete(filePath);
		}
	}

	public static void DeleteDirectory(string directoryPath)
	{
		if (IsExistDirectory(directoryPath))
		{
			Directory.Delete(directoryPath, recursive: true);
		}
	}

	public static string ConvertByteToMB(int byteLength)
	{
		return Math.Round((double)byteLength / 1048576.0, 2) + "M";
	}

	public static string ReplaceBadCharOfFileName(string fileName)
	{
		fileName = fileName.Replace("\\", string.Empty);
		fileName = fileName.Replace("/", string.Empty);
		fileName = fileName.Replace(":", string.Empty);
		fileName = fileName.Replace("*", string.Empty);
		fileName = fileName.Replace("?", string.Empty);
		fileName = fileName.Replace("\"", string.Empty);
		fileName = fileName.Replace("<", string.Empty);
		fileName = fileName.Replace(">", string.Empty);
		fileName = fileName.Replace("|", string.Empty);
		fileName = fileName.Replace(" ", string.Empty);
		return fileName.ToString();
	}

	public static long GetDirectorySize(string path)
	{
		long num = 0L;
		if (!Directory.Exists(path))
		{
			return 0L;
		}
		string[] files = Directory.GetFiles(path);
		for (int i = 0; i < files.Length; i++)
		{
			FileInfo fileInfo = new FileInfo(files[i]);
			num += fileInfo.Length;
		}
		files = Directory.GetDirectories(path);
		foreach (string path2 in files)
		{
			num += GetDirectorySize(path2);
		}
		return num;
	}

	public static long GetDirectoryFreeSize(string path)
	{
		try
		{
			return new DriveInfo(Path.GetPathRoot(path)).AvailableFreeSpace;
		}
		catch (Exception)
		{
			return 0L;
		}
	}

	public static string FormatBytes(long bytes)
	{
		string[] array = new string[7] { "B", "KB", "MB", "GB", "TB", "PB", "EB" };
		int num = 0;
		double num2 = bytes;
		while (num2 >= 1024.0 && num < array.Length - 1)
		{
			num2 /= 1024.0;
			num++;
		}
		return $"{num2:N1} {array[num]}";
	}

	public static void CopyDirectory(string source, string target, List<string> blacklist)
	{
		DirectoryInfo source2 = new DirectoryInfo(source);
		DirectoryInfo target2 = new DirectoryInfo(target);
		CopyAll(source2, target2, blacklist);
	}

	private static void CopyAll(DirectoryInfo source, DirectoryInfo target, List<string> blacklist)
	{
		Directory.CreateDirectory(target.FullName);
		FileInfo[] files = source.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			fileInfo.CopyTo(Path.Combine(target.FullName, fileInfo.Name), overwrite: true);
		}
		DirectoryInfo[] directories = source.GetDirectories();
		foreach (DirectoryInfo directoryInfo in directories)
		{
			if (!blacklist.Contains(directoryInfo.FullName))
			{
				DirectoryInfo target2 = target.CreateSubdirectory(directoryInfo.Name);
				CopyAll(directoryInfo, target2, blacklist);
			}
		}
	}

	public static void ReplaceFiles(string sourceFolder, string destinationFolder, List<string>? ignoreFolders)
	{
		Directory.CreateDirectory(destinationFolder);
		string[] files = Directory.GetFiles(sourceFolder);
		foreach (string obj in files)
		{
			string fileName = Path.GetFileName(obj);
			string destFileName = Path.Combine(destinationFolder, fileName);
			File.Copy(obj, destFileName, overwrite: true);
		}
		files = Directory.GetDirectories(sourceFolder);
		foreach (string text in files)
		{
			string name = new DirectoryInfo(text).Name;
			if (ignoreFolders == null || !ignoreFolders.Contains(name))
			{
				string fileName2 = Path.GetFileName(text);
				string destinationFolder2 = Path.Combine(destinationFolder, fileName2);
				ReplaceFiles(text, destinationFolder2, ignoreFolders);
			}
		}
	}

	public static string? ResolveLnkTarget(string lnkPath)
	{
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
			if (typeFromProgID == null)
			{
				return null;
			}
			dynamic val = Activator.CreateInstance(typeFromProgID);
			dynamic val2 = val.CreateShortcut(lnkPath);
			return val2.TargetPath as string;
		}
		catch
		{
			return null;
		}
	}

	public static long AvailableFreeSpace(string directoryPath)
	{
		return new DriveInfo(Path.GetPathRoot(directoryPath) ?? "").AvailableFreeSpace;
	}
}
