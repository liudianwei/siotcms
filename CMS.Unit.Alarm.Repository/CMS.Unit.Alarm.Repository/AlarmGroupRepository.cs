using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmGroupRepository<TDbContext> : TimeRepositoryBase<AlarmGroup>, IAlarmGroupRepository, IRepository<AlarmGroup> where TDbContext : DbContext
{
	public AlarmGroupRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
