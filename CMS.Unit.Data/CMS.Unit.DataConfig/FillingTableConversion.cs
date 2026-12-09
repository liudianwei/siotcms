using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.DataConfig;

public class FillingTableConversion : IFillingTableConversion
{
	private readonly IServiceProvider _serviceProvider;

	public FillingTableConversion(IServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
	}

	public async Task<MigratorTypeInfo> GetMigratorTypeAsync(string name)
	{
		Guid id = Guid.Parse(name);
		List<MigratorFieldInfo> list = await _serviceProvider.GetRequiredService<IAggregateTableService>().GetFieldsById(id);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		return new MigratorTypeInfo(list);
	}
}
