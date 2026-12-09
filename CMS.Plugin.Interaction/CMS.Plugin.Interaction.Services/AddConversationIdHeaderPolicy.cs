using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Plugin.Interaction.Services;

internal class AddConversationIdHeaderPolicy : PipelinePolicy
{
	private readonly string _conversationId;

	public AddConversationIdHeaderPolicy(string conversationId)
	{
		_conversationId = conversationId;
	}

	public override void Process(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
	{
		message.Request.Headers.Add("conversation-id", _conversationId);
		PipelinePolicy.ProcessNext(message, pipeline, currentIndex);
	}

	public override async ValueTask ProcessAsync(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
	{
		message.Request.Headers.Add("conversation-id", _conversationId);
		await PipelinePolicy.ProcessNextAsync(message, pipeline, currentIndex);
	}
}
