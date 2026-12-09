using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Base.Core.Models;

namespace CMS.Unit.Base.Core;

public interface IShiftTemplateItemRepository : IRepository<ShiftTemplateItem>
{
	Task<IEnumerable<ShiftTemplateItem>> GetByTemplateAsync(Guid templateId);

	Task DeleteByTemplateAsync(Guid templateId);
}
