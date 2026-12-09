using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.RuntimeDb.Models.Entities.Formulas;
using CMS.Unit.Formula.Models.Dtos.Runtimes;
using CMS.Unit.Formula.Models.Enums;

namespace CMS.Unit.Formula.Abstractions.IServices;

public interface IRuntimeFormulaService
{
	Task LoadTemplateFormula();

	Task Create(RuntimeFormulaCreateDto inDto);

	Task Update(RuntimeFormulaNameDto inDto);

	Task Save(RuntimeFormulaIngredientSaveDto inDto);

	Task<RuntimeFormula> Copy(long id, string name);

	Task Apply(long id);

	Task SwitchById(long id);

	Task SetInitCurrentFormulaVariable(RuntimeFormula runtimeFormula);

	Task SetInitCurrentApplyFormulaVariable();

	Task<bool> ActionExecutSwitchVarify();

	Task<string> ActionExecut(FormulaActionType actionType, string param);

	Task Delete(long id, bool isAction = false);

	Task<RuntimeFormulaIngredientDto> Get(long id);

	Task<List<RuntimeFormulaNameDto>> GetAllFormulaName(string formulaSetId, string filter);

	Task ImportToCurrentSetAsync(Stream stream);

	Task ImportAsync(Stream stream, string formulaSetId);

	Task<Stream> ExportCurrentSetAsync();

	Task<Stream> ExportAsync(string formulaSetId);
}
