using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmRecordConfigRepository<TDbContext> : TimeRepositoryBase<AlarmRecordConfig>, IAlarmRecordConfigRepository, IRepository<AlarmRecordConfig> where TDbContext : DbContext
{
	public AlarmRecordConfigRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
