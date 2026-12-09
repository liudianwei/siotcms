using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmTypeRepository<TDbContext> : TimeRepositoryBase<AlarmType>, IAlarmTypeRepository, IRepository<AlarmType> where TDbContext : DbContext
{
	public AlarmTypeRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
