using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Variable;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;

namespace CMS.Unit.Trend.Services;

public class VarService
{
	private readonly IVarTagRepository _tagRepository;

	public VarService(IVarTagRepository tagRepository)
	{
		_tagRepository = tagRepository;
	}

	public VariableInfo? GetTag(string? tagName)
	{
		return (from e in _tagRepository.AsQueryable()
			where e.Name == tagName
			select e).ToList().FirstOrDefault((VarTag e) => e.Name == tagName)?.ToInfo();
	}

	public IEnumerable<VariableInfo> GetTag(IEnumerable<string> tagNames)
	{
		return from e in (from e in _tagRepository.AsQueryable()
				where tagNames.Contains(e.Name)
				select e).ToList()
			where tagNames.Contains(e.Name)
			select e?.ToInfo();
	}
}
