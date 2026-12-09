using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmTypeGroupRepository<TDbContext> : TimeRepositoryBase<AlarmTypeGroup>, IAlarmTypeGroupRepository, IRepository<AlarmTypeGroup> where TDbContext : DbContext
{
	public AlarmTypeGroupRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
