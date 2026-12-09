using System;
using System.Collections.Generic;

namespace CMS.Unit.Scripts.Abstractions;

public interface IScriptExecutorFactory
{
	ScriptExecuteIdentity Identity { get; }

	IEnumerable<ScriptMethodIdentity> MethodIdentities { get; }

	IScriptExecutor CreateScriptExecutor(IServiceProvider provider);
}
