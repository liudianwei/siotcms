namespace CMS.Framework.Repository;

/// <summary>
/// 仓储服务
/// </summary>
/// <typeparam name="TRepository"></typeparam>
/// <typeparam name="TEntity"></typeparam>
public interface IRepositoryService<TRepository, TEntity> where TRepository : IRepository<TEntity> where TEntity : class
{
	/// <summary>
	/// 仓储实例
	/// </summary>
	TRepository Repository { get; init; }
}
