using CMS.Framework.Repository.Entities;

namespace CMS.Framework.Repository;

/// <summary>
/// 模型是<see cref="T:CMS.Framework.Repository.Entities.TimeEntityBase" />的仓储接口
/// </summary>
/// <typeparam name="TEntity"></typeparam>
public interface ITimeRepository<TEntity> : IRepository<TEntity> where TEntity : TimeEntityBase
{
}
