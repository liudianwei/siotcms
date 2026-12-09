using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Interfaces;

public interface IAgent
{
	Task ValidateClientAsync(string? apiKey = null, string? conversationId = null, CancellationToken cancellationToken = default(CancellationToken));

	IAsyncEnumerable<AgentResponse> ResponsesAsync(AgentRequest request, string? apiKey = null, string? conversationId = null, CancellationToken cancellationToken = default(CancellationToken));
}
