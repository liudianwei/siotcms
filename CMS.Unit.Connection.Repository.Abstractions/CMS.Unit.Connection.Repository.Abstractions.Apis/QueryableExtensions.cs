using System;
using System.Linq;
using System.Linq.Expressions;

namespace CMS.Unit.Connection.Repository.Abstractions.Apis;

public static class QueryableExtensions
{
	public static IQueryable<T> WhereIf<T>(this IQueryable<T> source, bool condition, Expression<Func<T, bool>> predicate)
	{
		if (condition)
		{
			return source.Where(predicate);
		}
		return source;
	}
}
