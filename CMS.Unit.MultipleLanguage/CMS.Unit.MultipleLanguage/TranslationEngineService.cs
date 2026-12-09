using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CMS.Environment;
using CMS.Framework.Exceptions;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Engine;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.MultipleLanguage;

public class TranslationEngineService : ITranslationEngineService
{
	private const int MaxRequestLength = 6000;

	private readonly ITranslationEngineRepository _repository;

	private readonly IConfiguration _configuration;

	private readonly AppEnvironment _appEnvironment;

	private readonly ILogger<TranslationEngineService> _logger;

	public TranslationEngineService(ITranslationEngineRepository repository, IConfiguration configuration, AppEnvironment appEnvironment, ILogger<TranslationEngineService> logger)
	{
		_repository = repository;
		_configuration = configuration;
		_appEnvironment = appEnvironment;
		_logger = logger;
	}

	public async Task<TranslationEngine> GetEngineAsync(TranslationEngineType type)
	{
		TranslationEngine translationEngine = await _repository.GetByTypeAsync(type);
		if (translationEngine == null)
		{
			translationEngine = new TranslationEngine
			{
				Type = type
			};
		}
		return translationEngine;
	}

	public async Task<TranslationEngine> UpdateEngineAsync(TranslationEngine engine)
	{
		TranslationEngine entity = await _repository.GetByTypeAsync(engine.Type);
		if (entity == null)
		{
			entity = new TranslationEngine
			{
				Id = Guid.NewGuid(),
				Type = engine.Type,
				AppId = engine.AppId,
				AppSecret = engine.AppSecret,
				CreationTime = DateTime.Now,
				UpdateTime = DateTime.Now
			};
			await _repository.AddAsync(entity);
		}
		else
		{
			entity.AppId = engine.AppId;
			entity.AppSecret = engine.AppSecret;
			entity.UpdateTime = DateTime.Now;
			await _repository.UpdateAsync(entity);
		}
		return entity;
	}

	public async Task<string> TranslateAsync(TranslationEngineType type, string originalText, string toLanguage)
	{
		List<string> list = new List<string>();
		List<int> emptyLineNumbers = new List<int>();
		string[] array = originalText.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (string.IsNullOrWhiteSpace(text))
			{
				emptyLineNumbers.Add(i);
			}
			else
			{
				list.Add(text);
			}
		}
		if (emptyLineNumbers.Count == 0)
		{
			return await Translate(type, originalText, toLanguage);
		}
		List<string> list2 = (await Translate(type, string.Join('\n', list), toLanguage)).Split('\n').ToList();
		foreach (int item in emptyLineNumbers)
		{
			list2.Insert(item, string.Empty);
		}
		return string.Join('\n', list2);
	}

	public async Task TestEngineAsync(TranslationEngine engine)
	{
		ITranslateService translateService = GetTranslateService(engine);
		try
		{
			await translateService.TranslateAsync("test", "en");
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "翻译引擎测试失败");
			throw new CMSArgumentException("连接失败");
		}
	}

	private async Task<ITranslateService> GetTranslateService(TranslationEngineType type)
	{
		if (type == TranslationEngineType.Default)
		{
			return new DefaultTranslateService(_configuration, _appEnvironment);
		}
		return new BaiduTranslateService((await GetEngineAsync(type)) ?? throw new CMSArgumentException("翻译引擎未设置"));
	}

	private ITranslateService GetTranslateService(TranslationEngine engine)
	{
		if (engine.Type == TranslationEngineType.Default)
		{
			return new DefaultTranslateService(_configuration, _appEnvironment);
		}
		return new BaiduTranslateService(engine);
	}

	private async Task TranslateAsync(string originalText, string toLanguage, ITranslateService translateService, StringBuilder resultText)
	{
		string value = await translateService.TranslateAsync(originalText, toLanguage);
		if (resultText.Length > 0 && !resultText.ToString().EndsWith('\n'))
		{
			resultText.Append('\n');
		}
		resultText.Append(value);
	}

	private async Task<string> Translate(TranslationEngineType type, string originalText, string toLanguage)
	{
		ITranslateService translateService = await GetTranslateService(type);
		if (originalText.Length <= 6000)
		{
			return await translateService.TranslateAsync(originalText, toLanguage);
		}
		string[] array = originalText.Split('\n');
		StringBuilder requestText = new StringBuilder();
		StringBuilder resultText = new StringBuilder();
		string[] array2 = array;
		foreach (string line in array2)
		{
			if (requestText.Length + line.Length + 1 > 6000)
			{
				await TranslateAsync(requestText.ToString(), toLanguage, translateService, resultText);
				requestText.Clear();
				Thread.Sleep(3000);
			}
			if (requestText.Length > 0)
			{
				requestText.Append('\n');
			}
			requestText.Append(line);
		}
		if (requestText.Length > 0)
		{
			await TranslateAsync(requestText.ToString(), toLanguage, translateService, resultText);
		}
		return resultText.ToString();
	}
}
