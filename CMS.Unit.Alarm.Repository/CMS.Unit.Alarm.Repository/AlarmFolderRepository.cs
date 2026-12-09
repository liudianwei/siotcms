using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm.Repository;

public class AlarmFolderRepository<TDbContext> : TimeRepositoryBase<AlarmFolder>, IAlarmFolderRepository, IRepository<AlarmFolder> where TDbContext : DbContext
{
	public AlarmFolderRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}
}
