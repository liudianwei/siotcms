using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Unit.DataConfig.Abstractions;

public class MigrationBlacklists : List<IMigrationBlacklistProvider>, IMigrationBlacklistProvider
{
	public async Task<string[]> GetBlacklistIdsAsync()
	{
		List<string> result = new List<string>();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IMigrationBlacklistProvider current = enumerator.Current;
				List<string> list = result;
				list.AddRange(await current.GetBlacklistIdsAsync());
			}
		}
		return result.Distinct().ToArray();
	}
}
