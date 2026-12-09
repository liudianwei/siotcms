using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Unit.MultipleLanguage.Repository.Abstractions;

public interface IMappingRepository : IRepository<Mapping>
{
	Task<List<Mapping>> GetMappingsAsync();

	Task<List<Mapping>> GetMappingsAsync(MappingType mappingType);

	Task<List<Mapping>> GetMappingsAsync(MappingType mappingType, string attachmentId);

	Task<List<Mapping>> GetMappingsByOriginalIdsAsync(long[] originalIds, MappingType? mappingType);
}
