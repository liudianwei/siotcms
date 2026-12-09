using System;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectUnpackerFileUnit
{
	string Key { get; }

	Task UnpackFilesAsync(string sourcePath, Predicate<string>? filter = null);
}
