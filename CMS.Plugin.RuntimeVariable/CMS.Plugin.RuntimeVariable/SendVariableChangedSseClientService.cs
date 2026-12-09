using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable;

public class SendVariableChangedSseClientService
{
	private readonly IVariableDataCache _cache;

	private readonly ILogger<SendVariableChangedSseClientService> _logger;

	private readonly Dictionary<string, SseGetValuesClient> _sseClients = new Dictionary<string, SseGetValuesClient>();

	private readonly Channel<TagChangedEventArgs> _messageChannel = Channel.CreateBounded<TagChangedEventArgs>(1000);

	private Task? _sendTask;

	private bool _isInitialized;

	private static readonly JsonSerializerOptions DataOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public SendVariableChangedSseClientService(IVariableDataCache cache, ILogger<SendVariableChangedSseClientService> logger)
	{
		_cache = cache;
		_logger = logger;
		_cache.TagChanged += OnCacheTagChanged;
	}

	private void Initialize()
	{
		_sendTask = SendChangedToClientsAsync();
		_isInitialized = true;
	}

	public bool TryGetClient(string id, [MaybeNullWhen(false)] out SseGetValuesClient client)
	{
		lock (_sseClients)
		{
			return _sseClients.TryGetValue(id, out client);
		}
	}

	public void AddClient(SseGetValuesClient client)
	{
		lock (_sseClients)
		{
			SendFullValuesToClientAsync(client).GetAwaiter().GetResult();
			_sseClients[client.Id] = client;
			if (!_isInitialized)
			{
				Initialize();
			}
		}
		_logger.LogInformation("Sse client added " + client.Id + ".");
	}

	public void RemoveClient(SseGetValuesClient client)
	{
		lock (_sseClients)
		{
			_sseClients.Remove(client.Id);
		}
		_logger.LogInformation("Sse client removed " + client.Id + ".");
	}

	private async Task SendFullValuesToClientAsync(SseGetValuesClient client)
	{
		Dictionary<string, SseTagValue> dictionary = new Dictionary<string, SseTagValue>();
		string[] tags = client.Tags;
		foreach (string key in tags)
		{
			if (_cache.Raws.TryGetValue(key, out IVariableValue value))
			{
				dictionary.Add(key, new SseTagValue
				{
					Value = value.Value?.ToString(),
					Quality = value.DataQuality
				});
			}
		}
		SseMessage message = new SseMessage
		{
			Id = new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds().ToString(),
			Event = "TagValues",
			Data = JsonSerializer.Serialize(dictionary, DataOptions)
		};
		await client.CommitAsync(message);
	}

	private async Task SendChangedToClientsAsync()
	{
		await foreach (TagChangedEventArgs message in _messageChannel.Reader.ReadAllAsync())
		{
			if (_sseClients.Count == 0)
			{
				continue;
			}
			try
			{
				List<SseGetValuesClient> list = _sseClients.Values.ToList();
				Dictionary<string, TagValueChanged> changedTags = message.Changeds.ToDictionary((TagValueChanged x) => x.Name, (TagValueChanged x) => x);
				foreach (SseGetValuesClient client in list)
				{
					try
					{
						List<string> source = client.Tags.Intersect(changedTags.Keys).ToList();
						if (source.Any())
						{
							SseMessage message2 = new SseMessage
							{
								Id = new DateTimeOffset(message.Time).ToUnixTimeMilliseconds().ToString(),
								Event = "TagChanged",
								Data = JsonSerializer.Serialize(source.ToDictionary((string x) => x, (string x) =>
								{
									IVariableValue variableValue = changedTags[x].New;
									return new SseTagValue
									{
										Value = variableValue?.Value?.ToString(),
										Quality = variableValue?.DataQuality
									};
								}), DataOptions)
							};
							await client.CommitAsync(message2);
						}
					}
					catch (Exception exception)
					{
						_logger.LogWarning(exception, "SendChangedToClientsAsync " + client.Id + " failed");
					}
				}
			}
			catch (Exception exception2)
			{
				_logger.LogWarning(exception2, "SendChangedToClientsAsync failed");
			}
		}
	}

	private void OnCacheTagChanged(object? sender, TagChangedEventArgs e)
	{
		if (_isInitialized)
		{
			_messageChannel.Writer.TryWrite(e);
		}
	}
}
