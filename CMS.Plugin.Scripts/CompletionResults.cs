using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Completion;

namespace CMS.Plugin.Scripts;

public class CompletionResults
{
	/// <summary>
	/// 代码文档
	/// </summary>
	public Document Document { get; }

	/// <summary>
	/// 完成服务
	/// </summary>
	public CompletionService CompletionService { get; }

	/// <summary>
	/// 自动完成的列表
	/// </summary>
	public CompletionList CompletionList { get; }

	public CompletionResults(CompletionService completionService, CompletionList completionList, Document document)
	{
		CompletionService = completionService;
		CompletionList = completionList;
		Document = document;
	}

	public Task<CompletionDescription> GetCompletionDescriptionAsync(CompletionItem item)
	{
		return CompletionService.GetDescriptionAsync(Document, item);
	}

	public Task<CompletionChange> GetCompletionChangeAsync(CompletionItem item)
	{
		return CompletionService.GetChangeAsync(Document, item);
	}
}
