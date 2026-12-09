using System.IO;

namespace CMS.Data.Stressing;

public readonly struct PathInfo(string rootPath, string dataPath, string structPath)
{
	public string RootPath { get; } = rootPath;

	public string DataPath { get; } = dataPath;

	public string StructPath { get; } = structPath;

	public static PathInfo CreateByRoot(string root)
	{
		string dataPath = Path.Combine(root, ".data");
		string structPath = Path.Combine(root, ".struct");
		return new PathInfo(root, dataPath, structPath);
	}
}
