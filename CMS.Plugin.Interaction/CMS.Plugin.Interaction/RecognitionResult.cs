namespace CMS.Plugin.Interaction;

/// <summary>
/// 识别结果的封装
/// </summary>
/// <param name="Text">识别出的文本</param>
/// <param name="IsFinal">是否为最终结果</param>
public record RecognitionResult(string Text, bool IsFinal);
