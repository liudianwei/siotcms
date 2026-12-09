using System;
using System.IO;

namespace CMS.Plugin.Interaction;

public class SherpaNcnnConfig
{
	public string ModelBasePath { get; set; } = "";

	public int SampleRate { get; set; } = 16000;

	public int FeatureDim { get; set; } = 80;

	public int NumThreads { get; set; } = Environment.ProcessorCount;

	public string DecodingMethod { get; set; } = "greedy_search";

	public int NumActivePaths { get; set; } = 4;

	public bool EnableEndpoint { get; set; } = true;

	public float Rule1MinTrailingSilence { get; set; } = 2.4f;

	public float Rule2MinTrailingSilence { get; set; } = 1.2f;

	public float Rule3MinUtteranceLength { get; set; } = 20f;

	public int ProcessIntervalMs { get; set; } = 100;

	public string TokensFile => Path.Combine(ModelBasePath, "tokens.txt");

	public string EncoderParamFile => Path.Combine(ModelBasePath, "encoder_jit_trace-pnnx.ncnn.param");

	public string EncoderBinFile => Path.Combine(ModelBasePath, "encoder_jit_trace-pnnx.ncnn.bin");

	public string DecoderParamFile => Path.Combine(ModelBasePath, "decoder_jit_trace-pnnx.ncnn.param");

	public string DecoderBinFile => Path.Combine(ModelBasePath, "decoder_jit_trace-pnnx.ncnn.bin");

	public string JoinerParamFile => Path.Combine(ModelBasePath, "joiner_jit_trace-pnnx.ncnn.param");

	public string JoinerBinFile => Path.Combine(ModelBasePath, "joiner_jit_trace-pnnx.ncnn.bin");

	public static SherpaNcnnConfig Default => new SherpaNcnnConfig
	{
		ModelBasePath = Path.Combine(AppContext.BaseDirectory, "models", "sherpa-ncnn-streaming-zipformer-bilingual-zh-en-2023-02-13")
	};

	public void ValidateModelFiles()
	{
		string[] array = new string[7] { TokensFile, EncoderParamFile, EncoderBinFile, DecoderParamFile, DecoderBinFile, JoinerParamFile, JoinerBinFile };
		foreach (string text in array)
		{
			if (!File.Exists(text))
			{
				throw new FileNotFoundException("Sherpa NCNN model file not found: " + text);
			}
		}
	}
}
