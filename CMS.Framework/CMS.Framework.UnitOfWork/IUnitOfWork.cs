using System.Threading.Tasks;

namespace CMS.Framework.UnitOfWork;

public interface IUnitOfWork
{
	void Begin();

	Task BeginAsync();

	void Commit();

	Task CommitAsync();

	void RollBack();

	Task RollBackAsync();
}
