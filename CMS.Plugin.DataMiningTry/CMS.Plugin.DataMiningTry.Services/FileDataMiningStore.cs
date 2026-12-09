using System.IO;
using System.Linq;
using System.Text.Json;

namespace CMS.Plugin.DataMiningTry.Services;

public class FileDataMiningStore : IDataMiningStore
{
	public DirectoryInfo Folder { get; }

	public FileDataMiningStore(DirectoryInfo folder)
	{
		Folder = folder;
	}

	public string[] All()
	{
		return (from x in Folder.EnumerateDirectories()
			select x.Name).ToArray();
	}

	public void Clear()
	{
		foreach (DirectoryInfo item in Folder.EnumerateDirectories())
		{
			item.Delete(recursive: true);
		}
	}

	public bool Has(string session)
	{
		return Directory.Exists(Path.Combine(Folder.FullName, session));
	}

	public MiningRecordModel? Read(string sessionId)
	{
		string fileName = GetFileName(sessionId);
		if (File.Exists(fileName))
		{
			return JsonSerializer.Deserialize<MiningRecordModel>(File.ReadAllText(fileName));
		}
		return null;
	}

	public void Store(MiningRecordModel records)
	{
		string path = Path.Combine(Folder.FullName, records.Id);
		if (Directory.Exists(path))
		{
			foreach (string item in Directory.EnumerateFiles(path))
			{
				File.Delete(item);
			}
		}
		else
		{
			Directory.CreateDirectory(path);
		}
		string contents = JsonSerializer.Serialize(records);
		File.WriteAllText(GetFileName(records.Id), contents);
	}

	private string GetFileName(string sessionId)
	{
		return Path.Combine(Folder.FullName, sessionId, sessionId + ".txt");
	}
}
