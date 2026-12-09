using System.Collections.Generic;

namespace CMS.Unit.Scripts.Abstractions;

public class ScriptExecutorProviderManager : Dictionary<ScriptExecuteIdentity, IScriptExecutorFactory>
{
}
