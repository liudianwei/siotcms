using CMS.Framework.Repository;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Unit.Variable.Repository.Abstractions;

public interface IVarTagRepository : ITimeRepository<VarTag>, IRepository<VarTag>
{
}
