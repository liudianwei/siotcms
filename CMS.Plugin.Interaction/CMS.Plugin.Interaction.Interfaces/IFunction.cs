using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Interfaces;

public interface IFunction
{
	string Name { get; }

	string Description { get; }

	FunctionDefinition GetDefinition();

	Task<object> ExecuteAsync(Dictionary<string, object>? arguments, CancellationToken cancellationToken = default(CancellationToken));
}
