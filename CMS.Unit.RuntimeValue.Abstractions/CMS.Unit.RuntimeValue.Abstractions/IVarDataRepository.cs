using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.RuntimeValue.Models.Entities;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVarDataRepository : IRepository<VarData>
{
	ValueTask<VarData?> GetByIdAsync(int id);

	ValueTask<Dictionary<int, VarData?>> GetByIdsAsync(int[] ids);
}
