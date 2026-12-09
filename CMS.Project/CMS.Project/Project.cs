using System;
using System.IO;
using System.Security.Cryptography;

namespace CMS.Project;

public class Project
{
	public string Name => Path.GetFileNameWithoutExtension(FilePath);

	public ProjectInfo Info { get; init; }

	public string FilePath { get; init; }

	public Project(string filePath, ProjectInfo info)
	{
		FilePath = filePath;
		Info = info;
	}

	public string GetFileHash()
	{
		if (!File.Exists(FilePath))
		{
			throw new ArgumentNullException("FilePath");
		}
		return ComputeFileHash(FilePath);
	}

	public static bool EqualsFileHash(Project a, Project b)
	{
		if (!File.Exists(a.FilePath) || !File.Exists(b.FilePath))
		{
			return false;
		}
		string text = ComputeFileHash(a.FilePath);
		string text2 = ComputeFileHash(b.FilePath);
		return text == text2;
	}

	private static string ComputeFileHash(string filePath)
	{
		using SHA256 sHA = SHA256.Create();
		using FileStream inputStream = File.OpenRead(filePath);
		return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
	}
}
