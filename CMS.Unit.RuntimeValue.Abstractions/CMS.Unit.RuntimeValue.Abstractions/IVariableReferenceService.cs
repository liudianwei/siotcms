using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableReferenceService
{
	List<string> GetModuleNameList();

	List<VariableReferenceTypeItem> GetReferenceTypeList();

	Task<List<VariableReferenceRecord>> FindVariableReference(string variablenName);

	Task<List<VariableReferenceRecord>> FindVariableReferenceBatch(List<string> variablenNames);

	Task RedirectVariableReference(string oldVariableName, string newVariableName);

	Task RedirectVariableReferenceBatch(Dictionary<string, string> variablenNamePairs);
}
