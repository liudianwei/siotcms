using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Framework.Repository;

/// <summary>
/// 仓储
/// </summary>
/// <typeparam name="TEntity"></typeparam>
public interface IRepository<TEntity> where TEntity : class
{
	/// <summary>
	/// 从主键寻找实体
	/// </summary>
	/// <param name="primaryKey">主键</param>
	/// <returns></returns>
	TEntity? Find(object primaryKey);

	/// <summary>
	/// 从主键异步寻找实体
	/// </summary>
	/// <param name="primaryKey">主键</param>
	/// <returns></returns>
	Task<TEntity?> FindAsync(object primaryKey);

	/// <summary>
	/// 加入实体
	/// </summary>
	/// <param name="entity">实体</param>
	/// <returns></returns>
	TEntity Add(TEntity entity);

	/// <summary>
	/// 异步加入实体
	/// </summary>
	/// <param name="entity">实体</param>
	/// <returns></returns>
	Task<TEntity> AddAsync(TEntity entity);

	/// <summary>
	/// 加入多个实体
	/// </summary>
	/// <param name="entities">实体枚举</param>
	/// <returns></returns>
	IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities);

	/// <summary>
	/// 异步加入多个实体
	/// </summary>
	/// <param name="entities">实体枚举</param>
	/// <returns></returns>
	Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);

	/// <summary>
	/// 更新实体
	/// </summary>
	/// <param name="entity">实体</param>
	/// <returns></returns>
	TEntity Update(TEntity entity);

	/// <summary>
	/// 异步更新实体
	/// </summary>
	/// <param name="entity">实体</param>
	/// <returns></returns>
	Task<TEntity> UpdateAsync(TEntity entity);

	/// <summary>
	/// 更新多个实体
	/// </summary>
	/// <param name="entities">实体枚举</param>
	/// <returns></returns>
	IEnumerable<TEntity> UpdateRange(IEnumerable<TEntity> entities);

	/// <summary>
	/// 异步更新实体
	/// </summary>
	/// <param name="entities">实体枚举</param>
	/// <returns></returns>
	Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities);

	/// <summary>
	/// 删除实体
	/// </summary>
	/// <param name="entity">实体</param>
	void Delete(TEntity entity);

	/// <summary>
	/// 异步删除实体
	/// </summary>
	/// <param name="entity">实体</param>
	/// <returns></returns>
	Task DeleteAsync(TEntity entity);

	/// <summary>
	/// 删除多个实体
	/// </summary>
	/// <param name="entities">实体枚举</param>
	void DeleteRange(IEnumerable<TEntity> entities);

	/// <summary>
	/// 异步删除多个实体
	/// </summary>
	/// <param name="entities">实体枚举</param>
	/// <returns></returns>
	Task DeleteRangeAsync(IEnumerable<TEntity> entities);

	/// <summary>
	/// 获取全部实体
	/// </summary>
	/// <returns></returns>
	IEnumerable<TEntity> GetAll();

	/// <summary>
	/// 异步获取全部实体
	/// </summary>
	/// <returns></returns>
	Task<IEnumerable<TEntity>> GetAllAsync();

	/// <summary>
	/// 制作可查询者
	/// </summary>
	/// <returns></returns>
	IQueryable<TEntity> AsQueryable();

	/// <summary>
	/// 变成异步实体枚举
	/// </summary>
	/// <returns></returns>
	IAsyncEnumerable<TEntity> AsAsyncEnumerable();
}
