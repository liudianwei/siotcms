using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CMS.DBDynamicAccess;

public class DynamicDbContext : DbContext
{
	private readonly List<Type> _dynamicTypes = new List<Type>();

	private Dictionary<string, string> _primaryKeyDic = new Dictionary<string, string>();

	public List<Type> DynamicTypes => _dynamicTypes;

	public DynamicDbContext(DbContextOptions<DynamicDbContext> options)
		: base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		foreach (Type dynamicType in _dynamicTypes)
		{
			if (_primaryKeyDic.ContainsKey(dynamicType.FullName))
			{
				modelBuilder.Entity(dynamicType).HasKey(_primaryKeyDic[dynamicType.FullName]);
			}
			else
			{
				modelBuilder.Entity(dynamicType).HasNoKey();
			}
		}
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		base.OnConfiguring(optionsBuilder);
		optionsBuilder.ReplaceService<IModelCacheKeyFactory, DynamicModelCacheKeyFactory>();
	}

	public void AddDynamicType(Type type, string primaryKey)
	{
		if (!_dynamicTypes.Contains(type))
		{
			_dynamicTypes.Add(type);
			if (!string.IsNullOrWhiteSpace(primaryKey))
			{
				_primaryKeyDic.TryAdd(type.FullName, primaryKey);
			}
		}
	}
}
