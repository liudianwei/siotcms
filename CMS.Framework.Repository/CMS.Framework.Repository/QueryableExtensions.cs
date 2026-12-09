using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Framework.Repository;

public static class QueryableExtensions
{
	public static IAsyncEnumerable<TSource> AsAsyncEnumerable<TSource>(this IQueryable<TSource> source)
	{
		if (source is IAsyncEnumerable<TSource> result)
		{
			return result;
		}
		throw new InvalidOperationException();
	}

	public static async Task<List<TSource>> ToListAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default(CancellationToken))
	{
		List<TSource> list = new List<TSource>();
		await foreach (TSource item in source.AsAsyncEnumerable().WithCancellation(cancellationToken))
		{
			list.Add(item);
		}
		return list;
	}

	public static async Task<TSource[]> ToArrayAsync<TSource>(this IQueryable<TSource> source, CancellationToken cancellationToken = default(CancellationToken))
	{
		return (await source.ToListAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).ToArray();
	}
}
