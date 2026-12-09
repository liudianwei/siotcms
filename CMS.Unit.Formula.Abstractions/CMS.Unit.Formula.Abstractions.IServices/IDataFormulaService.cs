using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.RuntimeDb.Models.Entities.Formulas;
using CMS.Unit.Formula.Models.Entities.Projects;
using CMS.Unit.RuntimeValue.Abstractions;

namespace CMS.Unit.Formula.Abstractions.IServices;

public interface IDataFormulaService
{
	Task CreateAsync(RuntimeFormula formula);

	Task CreateManyAsync(IEnumerable<RuntimeFormula> formulas, bool hasMainData = false);

	Task UpdateAsync(RuntimeFormula formula);

	Task UpdateManyAsync(FormulaSet formulaSet, string oldSetName);

	Task UpdateUseStatusAsync(TagValueChanged change);

	Task UpdateUseStatusAsync(string applyFormulaValue);

	Task DeleteAsync(RuntimeFormula formula);

	Task DeleteManyAsync(FormulaSet formulaSet, bool isDeleteMainData = true);

	Task CreateStructureAsync(FormulaSet formulaSet);

	Task UpdateStructureAsync(string formulaSetId);
}
