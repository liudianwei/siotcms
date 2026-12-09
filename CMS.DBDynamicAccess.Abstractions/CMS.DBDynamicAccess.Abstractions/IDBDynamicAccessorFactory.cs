using System.Threading.Tasks;
using CMS.DBDynamicAccess.Abstractions.Models;

namespace CMS.DBDynamicAccess.Abstractions;

public interface IDBDynamicAccessorFactory
{
	Task<IDBDynamicAccessor> CreateDbDynamicAccessor(DBDynamicAccessorOptions options);
}
