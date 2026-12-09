using System;
using System.Threading.Tasks;

namespace CMS.Unit.Scripts.Abstractions;

public interface IScriptExecutor
{
	Task<string[]> ExecuteAsync(IServiceProvider provider, string[] inputs);
}
