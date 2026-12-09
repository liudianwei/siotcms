using System.Threading.Tasks;

namespace CMS.DataPersistence;

public interface IUndefinedQueryExecuter<TQuery>
{
	Task<long> CountAsync(TQuery query, QueryExecuteContext context);

	Task<IQueryResult> ExecuteAsync(TQuery query, QueryExecuteContext context);
}
