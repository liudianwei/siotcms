using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Exceptions;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Unit.MultipleLanguage.Engine;

public class BaiduTranslateService : ITranslateService
{
	private const string ApiUrl = "https://fanyi-api.baidu.com/api/trans/vip/translate";

	private const string Salt = "SYC123456";

	private static readonly IReadOnlyDictionary<string, string> LanguageMapping = new Dictionary<string, string>
	{
		{ "zh-Hans", "zh" },
		{ "zh-Hant", "cht" },
		{ "en-US", "en" },
		{ "sl", "slo" },
		{ "ja", "jp" },
		{ "ms", "may" },
		{ "fi", "fin" },
		{ "fr", "fra" },
		{ "et", "est" },
		{ "ko", "kor" },
		{ "ro", "rom" },
		{ "bg", "bul" },
		{ "da", "dan" },
		{ "vi", "vie" },
		{ "ar", "ara" },
		{ "es", "spa" },
		{ "sv", "swe" }
	};

	private readonly TranslationEngine _engine;

	public BaiduTranslateService(TranslationEngine engine)
	{
		_engine = engine;
	}

	public async Task<string> TranslateAsync(string originalText, string toLanguage)
	{
		FormUrlEncodedContent content = new FormUrlEncodedContent(new KeyValuePair<string, string>[6]
		{
			new KeyValuePair<string, string>("q", originalText),
			new KeyValuePair<string, string>("from", "auto"),
			new KeyValuePair<string, string>("to", GetToLanguage(toLanguage)),
			new KeyValuePair<string, string>("appid", _engine.AppId),
			new KeyValuePair<string, string>("salt", "SYC123456"),
			new KeyValuePair<string, string>("sign", ComputeSign(originalText))
		});
		string text;
		using (HttpClient client = new HttpClient())
		{
			text = await (await client.PostAsync("https://fanyi-api.baidu.com/api/trans/vip/translate", content)).Content.ReadAsStringAsync();
		}
		if (string.IsNullOrEmpty(text) || text.Contains("error_code"))
		{
			throw new CMSArgumentException("翻译失败");
		}
		List<string> values = JsonSerializer.Deserialize<BaiduResponse>(text).TransResult.Select((TranslatePair t) => t.Dst).ToList();
		return string.Join("\n", values);
	}

	private string ComputeSign(string originalText)
	{
		string s = _engine.AppId + originalText + "SYC123456" + _engine.AppSecret;
		byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(s));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private string GetToLanguage(string language)
	{
		return LanguageMapping.GetValueOrDefault(language, language);
	}
}
