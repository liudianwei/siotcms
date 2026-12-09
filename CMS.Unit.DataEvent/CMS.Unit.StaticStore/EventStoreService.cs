using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository.EF;
using CMS.Unit.View.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CMS.Unit.StaticStore;

public class EventStoreService<TDbContext> : RepositoryBase<EventStore> where TDbContext : DbContext
{
	public EventStoreService(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public async Task<string?> GetAsync(string key)
	{
		string text = await (from x in DbContext.Set<EventStore>()
			where x.Key == key
			select x.Value).FirstOrDefaultAsync();
		if (string.IsNullOrEmpty(text))
		{
			return await (from x in DbContext.Set<EventStore>()
				orderby x.Value descending
				select x.Value).FirstOrDefaultAsync();
		}
		return text;
	}

	public async Task<bool> DeleteAsync(string key)
	{
		DbContext.Set<EventStore>().RemoveRange(DbContext.Set<EventStore>());
		await DbContext.SaveChangesAsync();
		return true;
	}

	public Task<bool> HasAsync(string key)
	{
		return DbContext.Set<EventStore>().AnyAsync();
	}

	public Task<int> CountAsync()
	{
		return DbContext.Set<EventStore>().CountAsync();
	}

	public async Task AddOrUpdateAsync(string key, string value)
	{
		using IDbContextTransaction trans = await DbContext.Database.BeginTransactionAsync();
		DbContext.Set<EventStore>().RemoveRange(DbContext.Set<EventStore>());
		await DbContext.SaveChangesAsync();
		EventStore eventStore = DbContext.Set<EventStore>().FirstOrDefault((EventStore x) => x.Key == key);
		if (eventStore == null)
		{
			DbContext.Set<EventStore>().Add(new EventStore
			{
				Key = key,
				Value = value
			});
		}
		else
		{
			eventStore.Value = value;
		}
		await DbContext.SaveChangesAsync();
		await trans.CommitAsync();
	}
}
