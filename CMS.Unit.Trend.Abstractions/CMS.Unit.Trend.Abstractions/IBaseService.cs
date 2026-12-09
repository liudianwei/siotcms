using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;

namespace CMS.Unit.Trend.Abstractions;

public interface IBaseService<TEntity, TDto, TAddDTO, TUpdateDTO> where TEntity : class
{
	IRepository<TEntity> Repository { get; }

	Task<IEnumerable<TDto>> AddAsync(IEnumerable<TAddDTO> dtos);

	Task<TDto> AddAsync(TAddDTO dto);

	Task<TDto?> GetByIdAsync(int id);

	Task<IEnumerable<TDto>> GetListAsync();

	Task<IEnumerable<TDto>> GetListAsync(IEnumerable<int> ids);

	Task<IEnumerable<TDto>> UpdateAsync(IEnumerable<TUpdateDTO> dtos);

	Task<TDto> UpdateAsync(TUpdateDTO dto);

	void ValidateAdding(IEnumerable<TAddDTO> dtos);

	void ValidateUpdating(IEnumerable<TUpdateDTO> dtos);

	Task DeleteAsync(IEnumerable<int> ids);

	Task DeleteAsync(IEnumerable<TEntity> entities);
}
