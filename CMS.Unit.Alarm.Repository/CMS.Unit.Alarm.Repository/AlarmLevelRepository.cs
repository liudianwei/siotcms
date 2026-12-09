using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmLevelRepository<TDbContext> : TimeRepositoryBase<AlarmLevel>, IAlarmLevelRepository, IRepository<AlarmLevel> where TDbContext : DbContext
{
	public AlarmLevelRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
