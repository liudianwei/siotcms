using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectPackerFileUnit
{
	string Key { get; }

	Task PackFilesAsync(string targetPath, IList<string>? ids = null);
}
