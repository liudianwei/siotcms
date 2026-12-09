using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Plugin.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MiniExcelLibs;

namespace CMS.Plugin.MultipleLanguage.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/multiplelanguage")]
[ApiVersion("1.0")]
public class MultipleLanguageController : ControllerBase
{
	private const string Index = "序号";

	private const string OriginalText = "原始文本";

	private readonly ILanguageListService _languageListService;

	private readonly IGroupService _groupService;

	private readonly IPageService _pageService;

	private readonly IMultipleLanguageService _multipleLanguageService;

	private readonly ILanguageRoot _languageRoot;

	private readonly ILanguageService _languageService;

	private readonly ITranslationEngineService _translationEngineService;

	public MultipleLanguageController(ILanguageListService languageListService, IGroupService groupService, IPageService pageService, IMultipleLanguageService multipleLanguageService, ILanguageRoot languageRoot, ILanguageService languageService, ITranslationEngineService translationEngineService)
	{
		_languageListService = languageListService;
		_groupService = groupService;
		_pageService = pageService;
		_multipleLanguageService = multipleLanguageService;
		_languageRoot = languageRoot;
		_languageService = languageService;
		_translationEngineService = translationEngineService;
	}

	/// <summary>
	/// 获取静态语言翻译
	/// </summary>
	/// <returns></returns>
	[HttpGet("static")]
	[ProducesResponseType(typeof(IEnumerable<ViewText>), 200)]
	public ActionResult<IEnumerable<ViewText>> GetStatic()
	{
		IEnumerable<IConfigurationSection> children = _languageRoot.GetChildren();
		Dictionary<string, object> dictionary = GeneStaticLanguage(children);
		if (dictionary.ContainsKey("UI") && dictionary["UI"] is Dictionary<string, object> dictionary2)
		{
			foreach (CultureInfo supportCulture in _languageService.SupportCultures)
			{
				dictionary2[supportCulture.DisplayName] = supportCulture.NativeName;
			}
		}
		return Ok(dictionary);
	}

	/// <summary>
	/// 获取所有语言列表类型
	/// </summary>
	/// <returns></returns>
	[HttpGet("languagelist/languagetype")]
	public IActionResult GetLanguageListLanguageTypes()
	{
		Dictionary<string, string> languageListLanguageTypes = _multipleLanguageService.GetLanguageListLanguageTypes();
		return Ok(languageListLanguageTypes.Select((KeyValuePair<string, string> o) => new
		{
			LanguageType = o.Key,
			Name = o.Value
		}));
	}

	/// <summary>
	/// 获取所有语言列表
	/// </summary>
	/// <returns></returns>
	[HttpGet("languagelist")]
	[ProducesResponseType(typeof(IEnumerable<LanguageListDTO>), 200)]
	public async Task<ActionResult<IEnumerable<LanguageListDTO>>> GetLanguageLists()
	{
		Dictionary<string, string> languageTypes = _multipleLanguageService.GetLanguageListLanguageTypes();
		IEnumerable<LanguageList> source = await _languageListService.GetLanguageListsAsync();
		IEnumerable<string> currentLanguageTypes = source.Select((LanguageList x) => x.LanguageType);
		IEnumerable<LanguageListDTO> first = source.Select((LanguageList x) => new LanguageListDTO
		{
			Id = x.Id,
			Name = x.Name,
			LanguageType = x.LanguageType,
			Enable = x.Enable,
			HasContent = _multipleLanguageService.EnsureMultipleLanguagesAsync(x.Id).GetAwaiter().GetResult(),
			CreateDateTime = x.CreateDateTime
		});
		first = first.Concat(from x in languageTypes
			where !currentLanguageTypes.Contains(x.Key)
			select new LanguageListDTO
			{
				Id = 0L,
				Name = x.Value,
				LanguageType = x.Key,
				Enable = false,
				HasContent = false,
				CreateDateTime = DateTime.Now
			});
		return Ok(from x in first
			orderby x.Enable descending, x.HasContent descending, x.LanguageType
			select x);
	}

	/// <summary>
	/// 新增语言列表
	/// </summary>
	/// <param name="addLanguageListDTO"></param>
	/// <returns></returns>
	[HttpPost("languagelist")]
	[ProducesResponseType(typeof(LanguageList), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> AddLanguageList([FromBody] AddLanguageListDTO addLanguageListDTO)
	{
		if (string.IsNullOrWhiteSpace(addLanguageListDTO.LanguageType))
		{
			return BadRequest("请选择语言");
		}
		Dictionary<string, string> dicLanguageType = _multipleLanguageService.GetLanguageListLanguageTypes();
		if (!dicLanguageType.ContainsKey(addLanguageListDTO.LanguageType))
		{
			return BadRequest(addLanguageListDTO.LanguageType + "不合法");
		}
		if (await _languageListService.GetLanguageListAsync(addLanguageListDTO.LanguageType) != null)
		{
			return BadRequest(dicLanguageType[addLanguageListDTO.LanguageType] + "已存在");
		}
		return Ok(await _languageListService.AddLanguageListAsync(addLanguageListDTO.LanguageType, dicLanguageType[addLanguageListDTO.LanguageType]));
	}

	/// <summary>
	/// 语言列表启用/禁用
	/// </summary>
	/// <param name="id">语言列表id</param>
	/// <returns></returns>
	[HttpPut("languagelist/{id}/switch")]
	[ProducesResponseType(typeof(bool), 200)]
	public async Task<ActionResult<bool>> SwitchLanguageList([FromRoute] long id)
	{
		return Ok(await _languageListService.SwitchLanguageListAsync(id));
	}

	/// <summary>
	/// 编辑语言列表
	/// </summary>
	/// <param name="id">语言列表id</param>
	/// <param name="editLanguageListDTO"></param>
	/// <returns></returns>
	[HttpPut("languagelist/{id}")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> EditLanguageList([FromRoute] long id, [FromBody] EditLanguageListDTO editLanguageListDTO)
	{
		if (string.IsNullOrWhiteSpace(editLanguageListDTO.LanguageType))
		{
			return BadRequest("请选择语言");
		}
		Dictionary<string, string> dicLanguageType = _multipleLanguageService.GetLanguageListLanguageTypes();
		if (!dicLanguageType.ContainsKey(editLanguageListDTO.LanguageType))
		{
			return BadRequest(editLanguageListDTO.LanguageType + "不合法");
		}
		LanguageList languageList = await _languageListService.GetLanguageListAsync(editLanguageListDTO.LanguageType);
		if (languageList != null && languageList.Id != id)
		{
			return BadRequest(dicLanguageType[editLanguageListDTO.LanguageType] + "已存在");
		}
		await _languageListService.EditLanguageListAsync(id, editLanguageListDTO.LanguageType, dicLanguageType[editLanguageListDTO.LanguageType]);
		return Ok();
	}

	/// <summary>
	/// 删除语言列表
	/// </summary>
	/// <param name="id">语言列表id</param>
	/// <returns></returns>
	[HttpDelete("languagelist/{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteLanguageList([FromRoute] long id)
	{
		await _languageListService.DeleteLanguageListAsync(id);
		return Ok();
	}

	/// <summary>
	/// 获取翻译文本列表
	/// </summary>
	/// <param name="languagelistid">语言列表id</param>
	/// <param name="status">查询状态:0.全部1.已翻译2.未翻译</param>
	/// <param name="source">来源:0.全部1.自动创建2.手动创建</param>
	/// <param name="keyword">关键字</param>
	/// <returns></returns>
	/// <exception cref="T:System.Exception"></exception>
	[HttpGet("{languagelistid}/{status}/{source}/{keyword?}")]
	[ProducesResponseType(typeof(GetMultipleLanguagesResponse), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> GetMultipleLanguages([FromRoute] long languagelistid, [FromRoute] int status, [FromRoute] int source, [FromRoute] string? keyword)
	{
		if (!Enum.TryParse<TranslationStatus>(status.ToString(), out var result))
		{
			return BadRequest("The status is not defined!");
		}
		if (!Enum.TryParse<CreationStatus>(source.ToString(), out var result2))
		{
			return BadRequest("The status is not defined!");
		}
		List<TextList> list = await _multipleLanguageService.GetMultipleLanguagesAsync(languagelistid, result, result2, keyword);
		GetMultipleLanguagesResponse value = new GetMultipleLanguagesResponse
		{
			Total = list.Count,
			Translated = list.LongCount((TextList o) => !string.IsNullOrWhiteSpace(o.TranslationText)),
			Payload = list.ToArray()
		};
		return Ok(value);
	}

	/// <summary>
	/// 获取翻译文本
	/// </summary>
	/// <param name="mappingtype">映射类型:0.无1.视图</param>
	/// <param name="languagetype">语言类型:中文（中国） = 'zh-CN', English (United States) = 'en-US'</param>
	/// <returns></returns>
	[HttpPut("{mappingtype}/{languagetype}")]
	[ProducesResponseType(typeof(List<ViewText>), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> GetMultipleLanguages([FromRoute] int mappingtype, [FromRoute] string languagetype)
	{
		if (!Enum.TryParse<MappingType>(mappingtype.ToString(), out var result))
		{
			return BadRequest("The mapping type is not defined!");
		}
		if (!_multipleLanguageService.GetLanguageListLanguageTypes().ContainsKey(languagetype))
		{
			return Ok(new List<ViewText>());
		}
		return Ok(await _multipleLanguageService.GetMultipleLanguagesAsync(result, languagetype, true));
	}

	/// <summary>
	/// 获取翻译文本
	/// </summary>
	/// <param name="languagetype">语言类型:中文（中国） = 'zh-CN', English (United States) = 'en-US'</param>
	/// <returns></returns>
	[HttpPut("all/{languagetype}")]
	[ProducesResponseType(typeof(List<ViewText>), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> GetTypeMultipleLanguages([FromRoute] string languagetype)
	{
		if (!_multipleLanguageService.GetLanguageListLanguageTypes().ContainsKey(languagetype))
		{
			return Ok(new List<ViewText>());
		}
		return Ok(await _multipleLanguageService.GetMultipleLanguagesAsync(languagetype, true));
	}

	/// <summary>
	/// 保存翻译文本列表
	/// </summary>
	/// <param name="languagelistid">语言列表id</param>
	/// <param name="saveMultipleLanguagesDTOs"></param>
	/// <returns></returns>
	[HttpPut("{languagelistid}")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> SaveMultipleLanguages([FromRoute] long languagelistid, [FromBody] IEnumerable<SaveMultipleLanguagesDTO> saveMultipleLanguagesDTOs)
	{
		if (await _languageListService.GetLanguageListAsync(languagelistid) == null)
		{
			return BadRequest("Language list is not found.");
		}
		(bool, string) tuple = SaveMultipleLanguagesDTO.Check(saveMultipleLanguagesDTOs);
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		List<TextList> source = await _multipleLanguageService.GetMultipleLanguagesAsync(languagelistid, TranslationStatus.全部, CreationStatus.全部, null);
		List<string> list = new List<string>();
		foreach (SaveMultipleLanguagesDTO dto in saveMultipleLanguagesDTOs)
		{
			if (string.IsNullOrWhiteSpace(dto.OriginalText))
			{
				continue;
			}
			if (dto.OriginalId.HasValue && dto.OriginalId.Value > 0)
			{
				if (source.Any((TextList o) => o.OriginalText.Equals(dto.OriginalText, StringComparison.Ordinal) && o.OriginalId != dto.OriginalId))
				{
					list.Add(dto.OriginalText);
				}
				continue;
			}
			TextList textList = source.FirstOrDefault((TextList o) => o.OriginalText.Equals(dto.OriginalText, StringComparison.CurrentCultureIgnoreCase));
			if (textList != null)
			{
				dto.OriginalId = textList.OriginalId;
			}
		}
		if (list.Any())
		{
			return BadRequest("原始文本不能重复：" + string.Join(',', list.Distinct()));
		}
		await _multipleLanguageService.InsertsOrUpdatesAsync(languagelistid, saveMultipleLanguagesDTOs.Select((SaveMultipleLanguagesDTO o) => new TextList
		{
			OriginalId = o.OriginalId.GetValueOrDefault(),
			OriginalText = (o.OriginalText ?? string.Empty),
			TranslationText = o.TranslationText
		}).ToList());
		return Ok();
	}

	/// <summary>
	/// 删除翻译文本列表
	/// </summary>
	/// <param name="deletes"></param>
	/// <returns></returns>
	[HttpDelete]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> DeleteMultipleLanguages([FromBody] long[] deletes)
	{
		if (deletes == null || !deletes.Any())
		{
			return BadRequest("请选择删除的内容");
		}
		await _multipleLanguageService.DeletesAsync(deletes);
		return Ok();
	}

	/// <summary>
	/// 翻译文本列表导入
	/// </summary>
	/// <param name="files"></param>
	/// <returns></returns>
	[HttpPut("import")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> MultipleLanguagesImport([FromForm] IFormFileCollection files)
	{
		if (files == null || files.Count == 0)
		{
			return BadRequest("File is not found.");
		}
		using MemoryStream stream = new MemoryStream();
		await files[0].CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		List<object> rows = (await stream.QueryAsync(useHeaderRow: true)).ToList();
		if (rows.Count < 1)
		{
			return Ok();
		}
		ICollection<string> columns = ((IDictionary<string, object>)(dynamic)rows.First()).Keys;
		if (!columns.Contains("原始文本"))
		{
			return BadRequest("缺少【原始文本】列");
		}
		IEnumerable<string> source = from o in columns
			group o by o into o
			where o.Count() > 1
			select o.Key;
		if (source.Any())
		{
			return BadRequest("列不能重复：" + string.Join(",", source.Distinct()));
		}
		IEnumerable<LanguageList> source2 = await _languageListService.GetLanguageListsAsync();
		Dictionary<long, List<TextList>> dictionary = new Dictionary<long, List<TextList>>();
		foreach (string column in columns)
		{
			LanguageList languageList = source2.FirstOrDefault((LanguageList o) => o.Name.Equals(column, StringComparison.CurrentCultureIgnoreCase));
			if (languageList == null)
			{
				continue;
			}
			List<TextList> list = new List<TextList>();
			foreach (dynamic item in rows)
			{
				IDictionary<string, object> dictionary2 = (IDictionary<string, object>)item;
				string text = dictionary2["原始文本"]?.ToString() ?? string.Empty;
				string translationText = dictionary2[column]?.ToString() ?? string.Empty;
				if (string.IsNullOrWhiteSpace(text))
				{
					return BadRequest("原始文本不能为空");
				}
				list.Add(new TextList
				{
					OriginalText = text,
					TranslationText = translationText
				});
			}
			dictionary[languageList.Id] = list;
		}
		await _multipleLanguageService.ImportAsync(dictionary);
		return Ok();
	}

	/// <summary>
	/// 翻译文本导出
	/// </summary>
	/// <param name="filename">文件名(不带后缀)</param>
	/// <param name="languagelistid">语言列表id</param>
	/// <param name="status">查询状态:0.全部1.已翻译2.未翻译</param>
	/// <param name="source">来源:0.全部1.自动创建2.手动创建</param>
	/// <param name="keyword">关键字</param>
	/// <returns></returns>
	[HttpGet("export/{filename}/{languagelistid}/{status}/{source}/{keyword?}")]
	[ProducesResponseType(typeof(FileStreamResult), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> MultipleLanguagesExport([FromRoute] string filename, [FromRoute] long languagelistid, [FromRoute] int status, [FromRoute] int source, [FromRoute] string? keyword)
	{
		if (string.IsNullOrWhiteSpace(filename))
		{
			return BadRequest("请输入文件名");
		}
		if (!Enum.TryParse<TranslationStatus>(status.ToString(), out var result))
		{
			return BadRequest("The status is not defined!");
		}
		if (!Enum.TryParse<CreationStatus>(source.ToString(), out var result2))
		{
			return BadRequest("The status is not defined!");
		}
		Dictionary<string, Dictionary<string, string>> dictionary = await _multipleLanguageService.GetAllMultipleLanguagesAsync(languagelistid, result, result2, keyword, true);
		int num = 0;
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (string key in dictionary.Keys)
		{
			num++;
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>
			{
				{ "序号", num },
				{ "原始文本", key }
			};
			foreach (string key2 in dictionary[key].Keys)
			{
				dictionary2[key2] = dictionary[key][key2];
			}
			list.Add(dictionary2);
		}
		MemoryStream stream = new MemoryStream();
		await stream.SaveAsAsync(list);
		stream.Seek(0L, SeekOrigin.Begin);
		return new FileStreamResult(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
		{
			FileDownloadName = filename + ".xlsx"
		};
	}

	/// <summary>
	/// 翻译文本导出(本地路径)
	/// </summary>
	/// <param name="path">文件夹路径</param>
	/// <param name="filename">文件名(不带后缀)</param>
	/// <param name="languagelistid">语言列表id</param>
	/// <param name="status">查询状态:0.全部1.已翻译2.未翻译</param>
	/// <param name="source">来源:0.全部1.自动创建2.手动创建</param>
	/// <param name="keyword">关键字</param>
	/// <returns></returns>
	[HttpGet("exporttolocal/{path}/{filename}/{languagelistid}/{status}/{source}/{keyword?}")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	[ProducesResponseType(500)]
	public async Task<IActionResult> MultipleLanguagesExportToLocal([FromRoute] string path, [FromRoute] string filename, [FromRoute] long languagelistid, [FromRoute] int status, [FromRoute] int source, [FromRoute] string? keyword)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return BadRequest("请输入保存路径");
		}
		if (string.IsNullOrWhiteSpace(filename))
		{
			return BadRequest("请输入文件名");
		}
		if (!Enum.TryParse<TranslationStatus>(status.ToString(), out var result))
		{
			return BadRequest("The status is not defined!");
		}
		if (!Enum.TryParse<CreationStatus>(source.ToString(), out var result2))
		{
			return BadRequest("The status is not defined!");
		}
		Dictionary<string, Dictionary<string, string>> dictionary = await _multipleLanguageService.GetAllMultipleLanguagesAsync(languagelistid, result, result2, keyword, true);
		int num = 0;
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (string key in dictionary.Keys)
		{
			num++;
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>
			{
				{ "序号", num },
				{ "原始文本", key }
			};
			foreach (string key2 in dictionary[key].Keys)
			{
				dictionary2[key2] = dictionary[key][key2];
			}
			list.Add(dictionary2);
		}
		using FileStream stream = new FileStream(Path.Combine(path, filename + ".xlsx"), FileMode.CreateNew, FileAccess.Write);
		await stream.SaveAsAsync(list);
		return Ok();
	}

	/// <summary>
	/// 同步
	/// </summary>
	/// <param name="multipleLanguagesSyncDTO"></param>
	/// <returns></returns>
	[HttpPut("sync")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> MultipleLanguageSync([FromBody] MultipleLanguagesSyncDTO multipleLanguagesSyncDTO)
	{
		(bool, string) tuple = multipleLanguagesSyncDTO.Check();
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		MappingType result = MappingType.None;
		Enum.TryParse<MappingType>(multipleLanguagesSyncDTO.MappingType.ToString(), out result);
		multipleLanguagesSyncDTO.Pretreatment();
		await _multipleLanguageService.SyncAsync(result, multipleLanguagesSyncDTO.PageId, multipleLanguagesSyncDTO.OriginalTexts);
		return Ok();
	}

	/// <summary>
	/// 获得翻译引擎设置
	/// </summary>
	/// <param name="type">翻译引擎类型</param>
	/// <returns></returns>
	[HttpGet("translation/engine/{type}")]
	[ProducesResponseType(typeof(TranslationEngine), 200)]
	public async Task<IActionResult> GetTranslationEngine(TranslationEngineType type)
	{
		return Ok(await _translationEngineService.GetEngineAsync(type));
	}

	/// <summary>
	/// 更新翻译引擎设置
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	[HttpPut("translation/engine")]
	[ProducesResponseType(typeof(TranslationEngine), 200)]
	public async Task<IActionResult> UpdateTranslationEngine(EditEngineDto dto)
	{
		TranslationEngine engine = new TranslationEngine
		{
			Type = dto.Type,
			AppId = dto.AppId,
			AppSecret = dto.AppSecret
		};
		return Ok(await _translationEngineService.UpdateEngineAsync(engine));
	}

	/// <summary>
	/// 测试翻译引擎配置
	/// </summary>
	/// <param name="dto">翻译引擎配置</param>
	/// <returns></returns>
	[HttpPost("translation/engine/test")]
	public async Task<IActionResult> TestTranslationEngine([FromBody] EditEngineDto dto)
	{
		TranslationEngine engine = new TranslationEngine
		{
			Type = dto.Type,
			AppId = dto.AppId,
			AppSecret = dto.AppSecret
		};
		await _translationEngineService.TestEngineAsync(engine);
		return Ok();
	}

	/// <summary>
	/// 翻译
	/// </summary>
	/// <param name="dto">翻译DTO</param>
	/// <returns>翻译后的文本</returns>
	[HttpPost("translation")]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> Translate([FromBody] TranslateDto dto)
	{
		return Ok(await _translationEngineService.TranslateAsync(dto.Type, dto.OriginalText, dto.ToLanguage));
	}

	private async Task GeneGroupTreeAsync(GroupNode node)
	{
		List<GroupNode> children = new List<GroupNode>();
		if (node.NodeType == NodeType.Group)
		{
			List<Group> groupChildren = await _groupService.GetGroupChildrenAsync(node.Id);
			List<Page> list = await _pageService.GetPagesByGroupIdAsync(node.Id);
			groupChildren.ForEach((Group item) =>
			{
				children.Add(new GroupNode
				{
					Id = item.Id,
					Name = (item.Name ?? string.Empty),
					ParentId = node.Id,
					NodeType = NodeType.Group,
					Sort = item.Sort
				});
			});
			list.ForEach((Page item) =>
			{
				children.Add(new GroupNode
				{
					Id = item.Id,
					Name = (item.Name ?? string.Empty),
					ParentId = node.Id,
					NodeType = NodeType.Page,
					Sort = item.Sort
				});
			});
		}
		foreach (GroupNode item in children)
		{
			await GeneGroupTreeAsync(item);
		}
		node.Children = children.OrderBy((GroupNode o) => o.Sort).ToArray();
	}

	private Dictionary<string, object> GeneStaticLanguage(IEnumerable<IConfigurationSection> configSection)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (IConfigurationSection item in configSection)
		{
			IEnumerable<IConfigurationSection> children = item.GetChildren();
			if (children.Any())
			{
				Dictionary<string, object> value = GeneStaticLanguage(children);
				dictionary[item.Key] = value;
			}
			else
			{
				dictionary[item.Key] = item.Value;
			}
		}
		return dictionary;
	}
}
