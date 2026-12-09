using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CMS.DBDynamicAccess;

public class DynamicModelCacheKeyFactory : IModelCacheKeyFactory
{
	private class DynamicModelCacheKey
	{
		private readonly List<Type> _dynamicTypes;

		public DynamicModelCacheKey(List<Type> dynamicTypes)
		{
			_dynamicTypes = new List<Type>(dynamicTypes);
		}

		public override bool Equals(object obj)
		{
			if (obj is DynamicModelCacheKey dynamicModelCacheKey)
			{
				if (_dynamicTypes.Count != dynamicModelCacheKey._dynamicTypes.Count)
				{
					return false;
				}
				for (int i = 0; i < _dynamicTypes.Count; i++)
				{
					if (_dynamicTypes[i] != dynamicModelCacheKey._dynamicTypes[i])
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		public override int GetHashCode()
		{
			int num = 17;
			foreach (Type dynamicType in _dynamicTypes)
			{
				num = num * 23 + dynamicType.GetHashCode();
			}
			return num;
		}
	}

	public object Create(DbContext context)
	{
		if (context is DynamicDbContext dynamicDbContext)
		{
			return new DynamicModelCacheKey(dynamicDbContext.DynamicTypes);
		}
		return new ModelCacheKey(context);
	}
}
