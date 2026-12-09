using CMS.Framework.Repository;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Unit.Variable.Repository.Abstractions;

public interface IVarIntervalRepository : ITimeRepository<VarInterval>, IRepository<VarInterval>
{
}
