using System.Threading.Tasks;
using CMS.Unit.Scripts.Models;
using CMS.Unit.Scripts.Models.Entities;

namespace CMS.Unit.Scripts.Abstractions;

public interface IScriptsInfoService
{
	Task<ScriptsFullInfo> FindViewAsync(long id);

	Task<long> UpdateViewAsync(ScriptsInfo viewInfo);
}
