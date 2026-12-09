using System.Threading.Tasks;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IMigrationBlacklistProvider
{
	Task<string[]> GetBlacklistIdsAsync();
}
