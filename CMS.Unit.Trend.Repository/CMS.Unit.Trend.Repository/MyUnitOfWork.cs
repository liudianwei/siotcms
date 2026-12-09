using System.Threading.Tasks;
using CMS.Framework.UnitOfWork;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Trend.Repository;

public class MyUnitOfWork : UnitOfWorkBase
{
	private int _count;

	public MyUnitOfWork(RuntimeDbContext dbContext)
		: base((DbContext)(object)dbContext)
	{
	}

	public override void Begin()
	{
		_count++;
		base.Begin();
	}

	public override async Task BeginAsync()
	{
		_count++;
		await base.BeginAsync();
	}

	public override void Commit()
	{
		_count--;
		if (_count == 0)
		{
			base.Commit();
		}
	}

	public override async Task CommitAsync()
	{
		_count--;
		if (_count == 0)
		{
			await base.CommitAsync();
		}
	}
}
