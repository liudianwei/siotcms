using System;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Base.Core.Models;

namespace CMS.Unit.Base.Core;

public interface IShiftTemplateRepository : IRepository<ShiftTemplate>
{
	Task<int> GetMaxSortAsync();

	Task<bool> IsNameExistsAsync(string name, Guid? excludeId = null);
}
