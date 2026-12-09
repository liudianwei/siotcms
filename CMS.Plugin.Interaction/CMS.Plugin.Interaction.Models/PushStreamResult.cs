using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace CMS.Plugin.Interaction.Models;

public class PushStreamResult<T> : IActionResult
{
	private readonly IAsyncEnumerable<T> _stream;

	private readonly string _contentType;

	private readonly CancellationToken _cancellationToken;

	private readonly JsonSerializerOptions _jsonSerializerOptions;

	public PushStreamResult(IAsyncEnumerable<T> stream, string contentType, CancellationToken cancellationToken)
	{
		_stream = stream;
		_contentType = contentType;
		_cancellationToken = cancellationToken;
		_jsonSerializerOptions = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		};
	}

	public async Task ExecuteResultAsync(ActionContext context)
	{
		HttpResponse response = context.HttpContext.Response;
		response.ContentType = _contentType;
		response.Headers[HeaderNames.CacheControl] = "no-cache";
		response.Headers[HeaderNames.Pragma] = "no-cache";
		response.Headers["X-Accel-Buffering"] = "no";
		await response.Body.FlushAsync(_cancellationToken);
		await foreach (T item in _stream.WithCancellation(_cancellationToken))
		{
			if (!_cancellationToken.IsCancellationRequested)
			{
				string text = JsonSerializer.Serialize(item, _jsonSerializerOptions);
				await response.WriteAsync("data: " + text + "\n\n", _cancellationToken);
				await response.Body.FlushAsync(_cancellationToken);
				continue;
			}
			break;
		}
	}
}
