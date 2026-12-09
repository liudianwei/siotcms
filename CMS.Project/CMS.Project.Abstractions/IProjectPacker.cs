using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectPacker : IProjectWorker
{
	Task<string> PackAsync(string outputPath, IList<string>? ids = null);
}
