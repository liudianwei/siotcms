using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableSessionService
{
	void Reload(IServiceProvider serviceProvider);

	void Stop();

	Task<VariableSessionStatus> HeartbeatAsync(SessionIdentity sessionIdentity);

	Task<VariableSessionStatus> HeartbeatAsync(SessionIdentity sessionIdentity, IList<string> variables);
}
