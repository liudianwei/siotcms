using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmPointRepository<TDbContext> : TimeRepositoryBase<AlarmPoint>, IAlarmPointRepository, IRepository<AlarmPoint> where TDbContext : DbContext
{
	public AlarmPointRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
