using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Environment;
using CMS.Framework.Exceptions;
using CMS.Unit.MultipleLanguage.Abstractions;
using Microsoft.Extensions.Configuration;

namespace CMS.Unit.MultipleLanguage.Engine;

public class DefaultTranslateService : ITranslateService
{
	private readonly IConfiguration _configuration;

	private readonly AppEnvironment _appEnvironment;

	public DefaultTranslateService(IConfiguration configuration, AppEnvironment appEnvironment)
	{
		_configuration = configuration;
		_appEnvironment = appEnvironment;
	}

	public async Task<string> TranslateAsync(string originalText, string toLanguage)
	{
		string requestUri = _configuration["Translation:DefaultUrl"];
		string content = JsonSerializer.Serialize(new DefaultRequest
		{
			OriginalText = originalText,
			ToLanguage = toLanguage,
			Sn = _appEnvironment.SN
		});
		using HttpClient client = new HttpClient();
		StringContent content2 = new StringContent(content, Encoding.UTF8, "application/json");
		HttpResponseMessage response = await client.PostAsync(requestUri, content2);
		string text = await response.Content.ReadAsStringAsync();
		if (response.IsSuccessStatusCode)
		{
			return text;
		}
		throw new CMSArgumentException(text);
	}
}
