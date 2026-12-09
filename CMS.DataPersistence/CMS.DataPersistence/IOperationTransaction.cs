using System;
using System.Threading.Tasks;

namespace CMS.DataPersistence;

public interface IOperationTransaction : IDisposable
{
	Task CommitAsync();
}
