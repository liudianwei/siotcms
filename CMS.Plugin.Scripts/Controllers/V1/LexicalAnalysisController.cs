using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Plugin.Scripts.Models;
using CMS.Unit.Scripts.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Completion;
using Microsoft.CodeAnalysis.Text;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Scripts.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/scripts/[controller]")]
public class LexicalAnalysisController : Controller
{
	internal static readonly ConcurrentDictionary<string, DynamicWorkspace> workspace = new ConcurrentDictionary<string, DynamicWorkspace>();

	private readonly ILogger<LexicalAnalysisController> _logger;

	private readonly IEnumerable<IScriptAddition> scriptAdditions;

	public LexicalAnalysisController(ILogger<LexicalAnalysisController> logger, IEnumerable<IScriptAddition> scriptAdditions)
	{
		_logger = logger;
		this.scriptAdditions = scriptAdditions;
	}

	[HttpPost("[action]/{fn}")]
	public async Task<IActionResult> UpdateDocument([FromRoute] string fn)
	{
		string script = await new StreamReader(Request.Body).ReadToEndAsync();
		return Ok((await workspace.GetOrAdd(fn, (string k) => new DynamicWorkspace(scriptAdditions)).AddOrUpdateDocumentAsync(fn, script)).Id.ToString());
	}

	internal static bool RemoveDocument(string doc)
	{
		if (workspace.TryGetValue(doc, out DynamicWorkspace value))
		{
			value.DeleteDocument((DocumentInfo info) => doc == info.Name);
			if (value.Documents.Count == 0)
			{
				value.Dispose();
				workspace.Remove(doc, out var _);
			}
			return true;
		}
		return false;
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> DeleteDocument()
	{
		List<string>? list = JsonSerializer.Deserialize<List<string>>(await new StreamReader(Request.Body).ReadToEndAsync());
		int num = 0;
		foreach (string item in list)
		{
			num += (RemoveDocument(item) ? 1 : 0);
		}
		return Ok(num);
	}

	[HttpGet("[action]/{fn}")]
	public IActionResult GetDocument([FromRoute] string fn)
	{
		if (!workspace.TryGetValue(fn, out DynamicWorkspace value))
		{
			return Ok();
		}
		return Ok(value.GetScript(fn));
	}

	[HttpGet("[action]")]
	public IActionResult GetFiles()
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		foreach (KeyValuePair<string, DynamicWorkspace> item in workspace)
		{
			dictionary[item.Key] = item.Value.Documents.Select((DocumentInfo x) => x.Name).ToList();
		}
		return Ok(dictionary);
	}

	[HttpGet("[action]/{fn}")]
	public async Task<IActionResult> DownloadNuget([FromRoute] string fn)
	{
		if (!workspace.TryGetValue(fn, out DynamicWorkspace value))
		{
			return BadRequest();
		}
		await value.RestoreNugetAsync(fn);
		return Ok();
	}

	[HttpGet("[action]/{fn}/{position}")]
	public async Task<IActionResult> GetSuggests([FromRoute] string fn, [FromRoute] int position)
	{
		if (!workspace.TryGetValue(fn, out DynamicWorkspace value))
		{
			return Ok(Array.Empty<string>());
		}
		try
		{
			CompletionResults res = await value.GetCompletionResultsAsync(fn, position);
			List<SuggestItem> r = new List<SuggestItem>();
			if (res != null)
			{
				foreach (CompletionItem item in res.CompletionList.ItemsList)
				{
					CompletionDescription completionDescription = await res.GetCompletionDescriptionAsync(item);
					r.Add(new SuggestItem
					{
						DisplayText = item.DisplayText,
						Tags = item.Tags,
						Descripts = completionDescription.Text,
						TaggedTexts = completionDescription.TaggedParts
					});
				}
			}
			return Ok(r);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString());
			return Ok(Array.Empty<string>());
		}
	}

	[HttpGet("[action]")]
	public async Task<IActionResult> GetDiagnostics()
	{
		Response.Headers.ContentType = "application/json";
		using MemoryStream mem = new MemoryStream();
		using Utf8JsonWriter writer = new Utf8JsonWriter(mem);
		writer.WriteStartObject();
		foreach (KeyValuePair<string, DynamicWorkspace> item in workspace)
		{
			writer.WriteStartArray(item.Key);
			foreach (Diagnostic item2 in await item.Value.GetDiagnosticAsync(HttpContext.RequestAborted))
			{
				DiagnosticJsonConverter.WriteDiagnostic(writer, item2);
			}
			writer.WriteEndArray();
		}
		writer.WriteEndObject();
		writer.Flush();
		mem.Flush();
		mem.Seek(0L, SeekOrigin.Begin);
		return Content(Encoding.UTF8.GetString(mem.ToArray()));
	}

	[HttpPost("[action]")]
	public async Task<IActionResult> FormatCode()
	{
		string content = CSharpSyntaxTree.ParseText(SourceText.From(await new StreamReader(Request.Body).ReadToEndAsync())).GetRoot().NormalizeWhitespace()
			.ToFullString();
		return Content(content);
	}
}
