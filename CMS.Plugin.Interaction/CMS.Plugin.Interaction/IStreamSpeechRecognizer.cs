using System;
using System.Threading.Tasks;

namespace CMS.Plugin.Interaction;

public interface IStreamSpeechRecognizer : IDisposable
{
	/// <summary>
	/// 当识别到文本时触发
	/// </summary>
	event Action<RecognitionResult> SpeechRecognized;

	/// <summary>
	/// 初始化识别器
	/// </summary>
	void Start();

	/// <summary>
	/// 处理传入的音频数据块
	/// </summary>
	/// <param name="audioChunk">PCM 16-bit, 16kHz, Mono 音频数据</param>
	Task ProcessAudioChunk(byte[] audioChunk);

	/// <summary>
	/// 停止识别并获取最终结果
	/// </summary>
	Task Stop();
}
