using System;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectUnpacker : IProjectWorker
{
	Task UnpackAsync(string sourceFilePath, Predicate<string>? filter = null);

	Task UnpackAsync(string sourceFilePath, bool overwriteInfo, Predicate<string>? filter = null);

	Task<bool> CheckFileMatch(string sourceFilePath);
}
