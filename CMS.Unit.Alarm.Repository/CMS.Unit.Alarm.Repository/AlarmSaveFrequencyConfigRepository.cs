using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmSaveFrequencyConfigRepository<TDbContext> : TimeRepositoryBase<AlarmSaveFrequencyConfig>, IAlarmSaveFrequencyConfigRepository, IRepository<AlarmSaveFrequencyConfig> where TDbContext : DbContext
{
	public AlarmSaveFrequencyConfigRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public async Task<AlarmSaveFrequencyConfig> GetConfigAsync()
	{
		return (await AsQueryable().FirstOrDefaultAsync()) ?? new AlarmSaveFrequencyConfig();
	}
}
