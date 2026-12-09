using System.Collections.Generic;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Services.Apis;

public class EntityComparer<TEntity> : IEqualityComparer<TEntity> where TEntity : IEntity
{
	public bool Equals(TEntity? x, TEntity? y)
	{
		if (x == null || y == null)
		{
			return false;
		}
		return x.Id == y.Id;
	}

	public int GetHashCode(TEntity obj)
	{
		return obj.Id.GetHashCode();
	}
}
