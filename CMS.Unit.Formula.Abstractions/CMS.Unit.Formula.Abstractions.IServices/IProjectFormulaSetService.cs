using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Formula.Models.Dtos.Projects;
using CMS.Unit.Formula.Models.Entities.Projects;

namespace CMS.Unit.Formula.Abstractions.IServices;

public interface IProjectFormulaSetService
{
	Task Create(FormulaSetCreateDto inDto);

	Task Copy(string id);

	Task Update(FormulaSetUpdateDto inDto);

	Task Delete(string id);

	Task FormulaIngredientSave(string id, List<FormulaIngredientDto> inDto);

	Task FormulaSave(FormulaSaveDto inDto);

	Task CreateParameterTableSet(string id, bool isToDataModule);

	Task<FormulaSetDto> Get(string id);

	Task<FormulaSetDto> GetByName(string name);

	Task<List<FormulaSetDto>> GetAll(string? filter);

	Task<List<FormulaIngredientDto>> GetAllFormulaIngredient(string id);

	Task<FormulaDto> GetAllFormula(string id);

	Task<List<CMS.Unit.Formula.Models.Entities.Projects.Formula>> GetAllFormula();
}
