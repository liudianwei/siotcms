using System;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Interaction.Controllers.V1;

/// <summary>
/// STT控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/interaction/stt")]
[ApiVersion("1.0")]
public class SpeechToTextController : ControllerBase
{
	private readonly ILogger _logger;

	public SpeechToTextController(ILogger<SpeechToTextController> logger)
	{
		_logger = logger;
	}

	[HttpGet("realtime")]
	public async Task GetRealtimeStream([FromServices] IStreamSpeechRecognizer recognizer)
	{
		HttpContext httpContext = HttpContext;
		string connectionId = httpContext.Connection.Id;
		IPAddress remoteIpAddress = httpContext.Connection.RemoteIpAddress;
		_logger.LogInformation("[{ConnectionId}] Connection attempt from {ClientIp}", connectionId, remoteIpAddress);
		if (!httpContext.WebSockets.IsWebSocketRequest)
		{
			_logger.LogWarning("[{ConnectionId}] Request from {ClientIp} was not a WebSocket request. Responding with 400 Bad Request.", connectionId, remoteIpAddress);
			httpContext.Response.StatusCode = 400;
			await httpContext.Response.WriteAsync("This endpoint requires a WebSocket connection.");
			return;
		}
		_logger.LogInformation("[{ConnectionId}] Accepting WebSocket connection...", connectionId);
		WebSocket webSocket = await httpContext.WebSockets.AcceptWebSocketAsync();
		try
		{
			_logger.LogInformation("[{ConnectionId}] WebSocket connection established.", connectionId);
			recognizer.SpeechRecognized += async (RecognitionResult result) =>
			{
				_logger.LogInformation("[{ConnectionId}] Recognition result: IsFinal={IsFinal}, Text='{Text}'", connectionId, result.IsFinal, result.Text);
				if (webSocket.State == WebSocketState.Open)
				{
					string s = JsonSerializer.Serialize(result);
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					await webSocket.SendAsync(new ArraySegment<byte>(bytes, 0, bytes.Length), WebSocketMessageType.Text, endOfMessage: true, CancellationToken.None);
					_logger.LogDebug("[{ConnectionId}] Sent result to client.", connectionId);
				}
				else
				{
					_logger.LogWarning("[{ConnectionId}] Recognizer produced a result, but WebSocket state is '{State}'. Cannot send.", connectionId, webSocket.State);
				}
			};
			recognizer.Start();
			_logger.LogInformation("[{ConnectionId}] Recognizer started. Waiting for audio data...", connectionId);
			byte[] buffer = new byte[4096];
			try
			{
				try
				{
					while (webSocket.State == WebSocketState.Open)
					{
						WebSocketReceiveResult webSocketReceiveResult = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
						if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
						{
							_logger.LogInformation("[{ConnectionId}] Client initiated graceful close. Status: {Status}, Description: '{Description}'", connectionId, webSocketReceiveResult.CloseStatus, webSocketReceiveResult.CloseStatusDescription);
							await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Server acknowledging close", CancellationToken.None);
							break;
						}
						if (webSocketReceiveResult.MessageType == WebSocketMessageType.Binary)
						{
							_logger.LogDebug("[{ConnectionId}] Received {ByteCount} bytes of audio data.", connectionId, webSocketReceiveResult.Count);
							await recognizer.ProcessAudioChunk(buffer.AsSpan(0, webSocketReceiveResult.Count).ToArray());
						}
					}
				}
				catch (WebSocketException ex) when (ex.WebSocketErrorCode == WebSocketError.ConnectionClosedPrematurely)
				{
					_logger.LogWarning((Exception?)(object)ex, "[{ConnectionId}] WebSocket connection closed prematurely by the client.", connectionId);
				}
				catch (Exception exception)
				{
					_logger.LogError(exception, "[{ConnectionId}] An unexpected error occurred in the WebSocket receive loop.", connectionId);
				}
			}
			finally
			{
				_logger.LogInformation("[{ConnectionId}] Cleaning up resources for connection.", connectionId);
				await recognizer.Stop();
				recognizer.Dispose();
				_logger.LogInformation("[{ConnectionId}] Connection resources cleaned up.", connectionId);
			}
		}
		finally
		{
			if (webSocket != null)
			{
				((IDisposable)webSocket).Dispose();
			}
		}
	}
}
