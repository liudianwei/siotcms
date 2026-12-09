using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CMS.DataPersistence;

public interface IOperationAdapter
{
	void Insert(IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values);

	Task InsertAsync(IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values);

	void Insert(List<IDictionary<string, object?>> datas);

	Task InsertAsync(List<IDictionary<string, object?>> datas);

	void Clear();

	Task ClearAsync();

	List<UpdateResult> Update(IList<string> keys, IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values, UpdateOptions options);

	Task<List<UpdateResult>> UpdateAsync(IList<string> keys, IEnumerable<string> columns, IEnumerable<IEnumerable<object?>> values, UpdateOptions options);

	List<UpdateResult> Update(IList<string> keys, List<IDictionary<string, object?>> datas, UpdateOptions options);

	Task<List<UpdateResult>> UpdateAsync(IList<string> keys, List<IDictionary<string, object?>> datas, UpdateOptions options);

	IOperationTransaction CreateOperationTransaction(IsolationLevel level);
}
