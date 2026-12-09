using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Whisper.net;

namespace CMS.Plugin.Interaction;

public class WhisperStreamSpeechRecognizer : IStreamSpeechRecognizer, IDisposable
{
	private const string ModelFileName = "ggml.bin";

	private readonly WhisperProcessor _processor;

	private readonly ConcurrentQueue<byte[]> _audioQueue = new ConcurrentQueue<byte[]>();

	private readonly List<byte> _audioBuffer = new List<byte>();

	private const int ProcessChunkSize = 160000;

	public event Action<RecognitionResult>? SpeechRecognized;

	public WhisperStreamSpeechRecognizer()
	{
		if (!File.Exists("ggml.bin"))
		{
			throw new FileNotFoundException("Whisper model not found at: " + Path.GetFullPath("ggml.bin"));
		}
		WhisperFactory whisperFactory = WhisperFactory.FromPath("ggml.bin");
		_processor = whisperFactory.CreateBuilder().WithLanguage("zh").WithPrompt("Reply in Simplified Chinese. Topic: Industrial equipment and production lines.")
			.Build();
	}

	public void Start()
	{
	}

	public async Task ProcessAudioChunk(byte[] audioChunk)
	{
		_audioBuffer.AddRange(audioChunk);
		if (_audioBuffer.Count < 160000)
		{
			return;
		}
		byte[] rawData = _audioBuffer.ToArray();
		_audioBuffer.Clear();
		using MemoryStream stream = CreateWavStream(rawData, 16000, 16, 1);
		StringBuilder resultText = new StringBuilder();
		await foreach (SegmentData item in _processor.ProcessAsync(stream))
		{
			resultText.Append(item.Text);
		}
		if (resultText.Length > 0)
		{
			SpeechRecognized?.Invoke(new RecognitionResult(resultText.ToString().Trim(), IsFinal: true));
		}
	}

	public async Task Stop()
	{
		if (_audioBuffer.Count <= 0)
		{
			return;
		}
		using MemoryStream stream = CreateWavStream(_audioBuffer.ToArray(), 16000, 16, 1);
		StringBuilder resultText = new StringBuilder();
		await foreach (SegmentData item in _processor.ProcessAsync(stream))
		{
			resultText.Append(item.Text);
		}
		if (resultText.Length > 0)
		{
			SpeechRecognized?.Invoke(new RecognitionResult(resultText.ToString().Trim(), IsFinal: true));
		}
		_audioBuffer.Clear();
	}

	private static MemoryStream CreateWavStream(byte[] rawData, int sampleRate, ushort bitsPerSample, ushort channels)
	{
		MemoryStream memoryStream = new MemoryStream();
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8, leaveOpen: true))
		{
			int value = sampleRate * channels * bitsPerSample / 8;
			ushort value2 = (ushort)(channels * bitsPerSample / 8);
			binaryWriter.Write(Encoding.UTF8.GetBytes("RIFF"));
			binaryWriter.Write(36 + rawData.Length);
			binaryWriter.Write(Encoding.UTF8.GetBytes("WAVE"));
			binaryWriter.Write(Encoding.UTF8.GetBytes("fmt "));
			binaryWriter.Write(16);
			binaryWriter.Write((ushort)1);
			binaryWriter.Write(channels);
			binaryWriter.Write(sampleRate);
			binaryWriter.Write(value);
			binaryWriter.Write(value2);
			binaryWriter.Write(bitsPerSample);
			binaryWriter.Write(Encoding.UTF8.GetBytes("data"));
			binaryWriter.Write(rawData.Length);
			binaryWriter.Write(rawData);
		}
		memoryStream.Position = 0L;
		return memoryStream;
	}

	public void Dispose()
	{
		_processor.Dispose();
	}
}
