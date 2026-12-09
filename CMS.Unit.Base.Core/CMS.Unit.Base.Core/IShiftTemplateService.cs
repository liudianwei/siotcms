using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Base.Core.Dto;

namespace CMS.Unit.Base.Core;

public interface IShiftTemplateService
{
	Task<ShiftTemplateConfig> CreateAsync(ShiftTemplateConfig input);

	Task<ShiftTemplateConfig> UpdateAsync(ShiftTemplateConfig input);

	Task DeleteAsync(Guid id);

	Task<ShiftConfig> ApplyAsync(Guid id);

	Task<IEnumerable<ShiftTemplateConfig>> GetListAsync();
}
