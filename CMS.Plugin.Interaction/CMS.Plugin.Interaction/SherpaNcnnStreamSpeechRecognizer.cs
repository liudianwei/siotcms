using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SherpaNcnn;

namespace CMS.Plugin.Interaction;

public class SherpaNcnnStreamSpeechRecognizer : IStreamSpeechRecognizer, IDisposable
{
	private const float AudioNormalizationFactor = 32768f;

	private OnlineRecognizer? _recognizer;

	private OnlineStream? _stream;

	private readonly object _lock = new object();

	private bool _isDisposed;

	private string _lastText = "";

	private readonly Timer _processTimer;

	private readonly SherpaNcnnConfig _config;

	public event Action<RecognitionResult>? SpeechRecognized;

	public SherpaNcnnStreamSpeechRecognizer(SherpaNcnnConfig? config = null)
	{
		_config = config ?? SherpaNcnnConfig.Default;
		_processTimer = new Timer(ProcessAudioBuffer, null, -1, -1);
	}

	public void Start()
	{
		if (!_isDisposed)
		{
			InitializeRecognizer();
			_processTimer.Change(_config.ProcessIntervalMs, _config.ProcessIntervalMs);
		}
	}

	private void InitializeRecognizer()
	{
		OnlineRecognizerConfig config = new OnlineRecognizerConfig
		{
			FeatConfig = 
			{
				SampleRate = _config.SampleRate,
				FeatureDim = _config.FeatureDim
			},
			ModelConfig = 
			{
				Tokens = _config.TokensFile,
				EncoderParam = _config.EncoderParamFile,
				EncoderBin = _config.EncoderBinFile,
				DecoderParam = _config.DecoderParamFile,
				DecoderBin = _config.DecoderBinFile,
				JoinerParam = _config.JoinerParamFile,
				JoinerBin = _config.JoinerBinFile,
				UseVulkanCompute = 0,
				NumThreads = _config.NumThreads
			},
			DecoderConfig = 
			{
				DecodingMethod = _config.DecodingMethod,
				NumActivePaths = _config.NumActivePaths
			},
			EnableEndpoint = (_config.EnableEndpoint ? 1 : 0),
			Rule1MinTrailingSilence = _config.Rule1MinTrailingSilence,
			Rule2MinTrailingSilence = _config.Rule2MinTrailingSilence,
			Rule3MinUtteranceLength = _config.Rule3MinUtteranceLength
		};
		_config.ValidateModelFiles();
		_recognizer = new OnlineRecognizer(config);
		_stream = _recognizer.CreateStream();
	}

	public Task ProcessAudioChunk(byte[] audioChunk)
	{
		if (_isDisposed || _stream == null)
		{
			return Task.CompletedTask;
		}
		float[] samples = ConvertBytesToFloat(audioChunk);
		lock (_lock)
		{
			_stream?.AcceptWaveform(_config.SampleRate, samples);
		}
		return Task.CompletedTask;
	}

	private float[] ConvertBytesToFloat(byte[] audioData)
	{
		if (audioData.Length % 2 != 0)
		{
			throw new ArgumentException("Audio data length must be even for 16-bit samples");
		}
		float[] array = new float[audioData.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			short num = BitConverter.ToInt16(audioData, i * 2);
			array[i] = (float)num / 32768f;
		}
		return array;
	}

	private static string GetNewText(string oldText, string newText)
	{
		if (string.IsNullOrEmpty(oldText))
		{
			return newText;
		}
		if (string.IsNullOrEmpty(newText))
		{
			return "";
		}
		if (newText.StartsWith(oldText))
		{
			int length = oldText.Length;
			return newText.Substring(length, newText.Length - length).TrimStart();
		}
		return newText;
	}

	private static string GetPunctuationForText(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return "";
		}
		if (!text.Any((char c) => c >= '一' && c <= '鿿'))
		{
			return ".";
		}
		return "。";
	}

	private void SendFinalResult(string currentText)
	{
		string newText = GetNewText(_lastText, currentText);
		string punctuationForText = GetPunctuationForText((_lastText.Length > 0) ? _lastText : currentText);
		string text = newText + punctuationForText;
		SpeechRecognized?.Invoke(new RecognitionResult(text, IsFinal: true));
	}

	private void ProcessAudioBuffer(object? state)
	{
		if (_isDisposed || _recognizer == null || _stream == null)
		{
			return;
		}
		try
		{
			lock (_lock)
			{
				while (_recognizer.IsReady(_stream))
				{
					_recognizer.Decode(_stream);
				}
				string text = _recognizer.GetResult(_stream).Text;
				bool flag = _recognizer.IsEndpoint(_stream);
				if (!string.IsNullOrWhiteSpace(text) && _lastText != text)
				{
					string newText = GetNewText(_lastText, text);
					if (!string.IsNullOrWhiteSpace(newText))
					{
						SpeechRecognized?.Invoke(new RecognitionResult(newText, IsFinal: false));
					}
					_lastText = text;
				}
				if (flag)
				{
					SendFinalResult(text);
					_recognizer.Reset(_stream);
					_lastText = "";
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public async Task Stop()
	{
		if (_isDisposed)
		{
			return;
		}
		_processTimer.Change(-1, -1);
		await Task.Run(() =>
		{
			lock (_lock)
			{
				if (_recognizer != null && _stream != null)
				{
					while (_recognizer.IsReady(_stream))
					{
						_recognizer.Decode(_stream);
					}
					OnlineRecognizerResult result = _recognizer.GetResult(_stream);
					SendFinalResult(result.Text);
				}
			}
		});
	}

	public void Dispose()
	{
		if (!_isDisposed)
		{
			_isDisposed = true;
			_processTimer?.Dispose();
			lock (_lock)
			{
				_stream?.Dispose();
				_recognizer?.Dispose();
			}
			GC.SuppressFinalize(this);
		}
	}
}
