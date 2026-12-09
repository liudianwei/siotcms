using System;
using System.Threading.Tasks;

namespace CMS.Framework.Repository;

/// <summary>
/// 事务代理
/// </summary>
public interface ITransactionProxy : IDisposable
{
	/// <summary>
	/// 事务原型
	/// </summary>
	object Transcation { get; }

	/// <summary>
	/// 提交
	/// </summary>
	/// <returns></returns>
	Task CommitAsync();

	/// <summary>
	/// 回滚
	/// </summary>
	/// <returns></returns>
	Task RollbackAsync();
}
