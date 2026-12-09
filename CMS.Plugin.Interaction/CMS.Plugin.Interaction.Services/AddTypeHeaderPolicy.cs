using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Plugin.Interaction.Services;

internal class AddTypeHeaderPolicy : PipelinePolicy
{
	public override void Process(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
	{
		message.Request.Headers.Add("type", "page");
		PipelinePolicy.ProcessNext(message, pipeline, currentIndex);
	}

	public override async ValueTask ProcessAsync(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
	{
		message.Request.Headers.Add("type", "page");
		await PipelinePolicy.ProcessNextAsync(message, pipeline, currentIndex);
	}
}
