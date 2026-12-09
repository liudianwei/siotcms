using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableReferenceWorker
{
	string GetModuleName();

	List<string> GetReferenceTypeList();

	Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames);

	Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs);
}
