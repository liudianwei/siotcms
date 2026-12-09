using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Repository.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;

namespace CMS.Unit.HistoricArchive;

public class HistoricArchiveVariableReferenceWorker : IVariableReferenceWorker
{
	private const string HistoricArchiveModuleName = "历史库模块";

	private const string HistoricArchiveGroupType = "历史组";

	private readonly IVarTagRepository _varTagRepository;

	private readonly IHistoricGroupRepository _historicGroupRepository;

	private readonly IVarArchiveMappingRepository _varArchiveMappingRepository;

	public HistoricArchiveVariableReferenceWorker(IVarTagRepository varTagRepository, IHistoricGroupRepository historicGroupRepository, IVarArchiveMappingRepository varArchiveMappingRepository)
	{
		_varTagRepository = varTagRepository;
		_historicGroupRepository = historicGroupRepository;
		_varArchiveMappingRepository = varArchiveMappingRepository;
	}

	public string GetModuleName()
	{
		return "历史库模块";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { "历史组" };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		List<VarTag> varTags = (await _varTagRepository.SearchAsync((VarTag x) => variablenNames.Contains(x.Name))).ToList();
		List<long> varTagIds = ((IEnumerable<VarTag>)varTags).Select((Func<VarTag, long>)((VarTag x) => x.Id)).ToList();
		List<VarArchiveMapping> mappings = (await _varArchiveMappingRepository.SearchAsync((VarArchiveMapping o) => varTagIds.Contains(o.VarId))).ToList();
		Guid[] groupIds = (from o in mappings
			where o.MapToHistoricGroup
			select o.HistoricGroupId).ToArray();
		List<HistoricGroup> source = (await _historicGroupRepository.SearchAsync((HistoricGroup o) => Enumerable.Contains(groupIds, o.Id))).ToList();
		List<VariableReferenceRecord> list = new List<VariableReferenceRecord>();
		foreach (VarArchiveMapping mapping in mappings)
		{
			VarTag varTag = varTags.First((VarTag x) => x.Id == mapping.VarId);
			string text = null;
			if (mapping.MapToHistoricGroup)
			{
				HistoricGroup historicGroup = source.FirstOrDefault((HistoricGroup o) => o.Id == mapping.HistoricGroupId);
				if (historicGroup != null)
				{
					text = historicGroup.Name;
				}
			}
			else if (mapping.ArchiveSetting?.EnableArchive ?? false)
			{
				text = "默认组";
			}
			if (text != null)
			{
				list.Add(new VariableReferenceRecord
				{
					Key = varTag.Name,
					ModuleName = GetModuleName(),
					GroupName = text,
					Type = "历史组",
					LocationDescription = text
				});
			}
		}
		return list;
	}

	public Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		return Task.CompletedTask;
	}
}
