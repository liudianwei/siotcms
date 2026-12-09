using System;
using System.IO.Pipelines;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace CMS.Unit.RuntimeValue;

public class SseGetValuesClient
{
	private PipeWriter? _writer;

	private Channel<SseMessage>? _messageChannel;

	private CancellationToken _writerCancellationToken = CancellationToken.None;

	private readonly object _stateLock = new object();

	private Task? _sendTask;

	private Task? _keepaliveTask;

	public string Id { get; }

	public string[] Tags { get; private set; } = Array.Empty<string>();

	public bool Connected { get; private set; }

	public DateTime LastUpdateTime { get; private set; }

	public SseGetValuesClient(string id)
	{
		Id = id;
	}

	public void Connect(string[] tags, PipeWriter writer, CancellationToken cancellationToken)
	{
		lock (_stateLock)
		{
			Tags = tags;
			_writer = writer;
			_messageChannel = Channel.CreateBounded<SseMessage>(1000);
			Connected = true;
			LastUpdateTime = DateTime.Now;
			_writerCancellationToken = cancellationToken;
			_sendTask = SendAsync();
			_keepaliveTask = KeepAliveAsync();
		}
	}

	public void Disconnect()
	{
		lock (_stateLock)
		{
			_writer?.Complete();
			_writer = null;
			_messageChannel?.Writer.Complete();
			_messageChannel = null;
			Connected = false;
			LastUpdateTime = DateTime.Now;
			_sendTask = null;
			_keepaliveTask = null;
		}
	}

	public async Task CommitAsync(SseMessage message)
	{
		if (Connected && _messageChannel != null)
		{
			await _messageChannel.Writer.WriteAsync(message, _writerCancellationToken);
		}
	}

	private async Task KeepAliveAsync()
	{
		int index = 0;
		CancellationToken cancellationToken = _writerCancellationToken;
		while (Connected && !cancellationToken.IsCancellationRequested)
		{
			index++;
			await CommitAsync(new SseMessage
			{
				Id = index.ToString(),
				Event = "KeepAlive",
				Data = null
			});
			await Task.Delay(TimeSpan.FromSeconds(1.0), _writerCancellationToken);
		}
	}

	private async Task SendAsync()
	{
		if (_messageChannel == null || _writer == null)
		{
			return;
		}
		CancellationToken cancellationToken = _writerCancellationToken;
		await foreach (SseMessage item in _messageChannel.Reader.ReadAllAsync(cancellationToken))
		{
			if (Connected && !cancellationToken.IsCancellationRequested)
			{
				try
				{
					byte[] bytes = Encoding.UTF8.GetBytes(item.ToString());
					await _writer.WriteAsync(bytes, cancellationToken);
					await _writer.FlushAsync(cancellationToken);
				}
				catch (Exception)
				{
					Disconnect();
				}
				continue;
			}
			break;
		}
	}
}
