using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmPoint_AlarmTypeRepository<TDbContext> : TimeRepositoryBase<AlarmPoint_AlarmType>, IAlarmPoint_AlarmTypeRepository, IRepository<AlarmPoint_AlarmType> where TDbContext : DbContext
{
	public AlarmPoint_AlarmTypeRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
