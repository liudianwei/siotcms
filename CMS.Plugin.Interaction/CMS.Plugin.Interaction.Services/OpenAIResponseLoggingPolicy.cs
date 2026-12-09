using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Interaction.Services;

internal class OpenAIResponseLoggingPolicy : PipelinePolicy
{
	private readonly ILogger _logger;

	public OpenAIResponseLoggingPolicy(ILogger logger)
	{
		_logger = logger;
	}

	public override void Process(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
	{
		PipelinePolicy.ProcessNext(message, pipeline, currentIndex);
		LogResponse(message);
	}

	public override async ValueTask ProcessAsync(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
	{
		await PipelinePolicy.ProcessNextAsync(message, pipeline, currentIndex);
		LogResponse(message);
	}

	private void LogResponse(PipelineMessage message)
	{
		try
		{
			if (message.Response != null && message.Response.Content != null)
			{
				string text = message.Response.Content.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					_logger.LogInformation("OpenAI API Response: {ResponseContent}", text);
				}
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "Failed to log OpenAI API response");
		}
	}
}
