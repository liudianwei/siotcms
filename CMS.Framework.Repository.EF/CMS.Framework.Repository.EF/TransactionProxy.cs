using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;

namespace CMS.Framework.Repository.EF;

public readonly struct TransactionProxy(IDbContextTransaction transcation) : ITransactionProxy, IDisposable
{
	public IDbContextTransaction Transcation { get; } = transcation ?? throw new ArgumentNullException("transcation");

	object ITransactionProxy.Transcation => Transcation;

	public Task CommitAsync()
	{
		return Transcation.CommitAsync();
	}

	public void Dispose()
	{
		Transcation?.Dispose();
	}

	public Task RollbackAsync()
	{
		return Transcation.RollbackAsync();
	}
}
