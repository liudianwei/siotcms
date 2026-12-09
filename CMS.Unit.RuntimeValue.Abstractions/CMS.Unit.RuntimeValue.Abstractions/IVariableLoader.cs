using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableLoader
{
	Task LoadAsync(VariableTypeDeterminerLoadParams loadParams);

	Task UnloadAsync();
}
