using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Scripts.Abstractions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Completion;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Host.Mef;
using Microsoft.CodeAnalysis.Text;
using NuGet.Common;
using NuGet.Frameworks;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;

namespace CMS.Plugin.Scripts;

/// <summary>
/// 动态语法分析
/// </summary>
public class DynamicWorkspace : IDisposable
{
	private readonly record struct NugetImport
	{
		public string Name { get; }

		public string? Version { get; }

		public NugetImport(string name, string? version)
		{
			Name = name;
			Version = version;
		}
	}

	private static readonly string PackagesFolder = Path.Combine(AppContext.BaseDirectory, "packages");

	public const string DefaultName = "Scripts";

	public const string DefaultAssemblyName = "Scripts";

	private readonly ConcurrentDictionary<string, string> rawCodes = new ConcurrentDictionary<string, string>();

	private static readonly CompilationOptions DefaultCompilationOptions = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, reportSuppressedDiagnostics: false, null, null, null, new string[5] { "System", "System.Collections.Generic", "System.Linq", "System.Text", "System.Threading.Tasks" });

	private ProjectInfo? projectInfo;

	private AdhocWorkspace? workspace;

	private readonly IEnumerable<IScriptAddition> scriptAdditions;

	private static readonly NuGetFramework NetCurrent = NuGetFramework.ParseFrameworkName(AppDomain.CurrentDomain.SetupInformation.TargetFrameworkName, DefaultFrameworkNameProvider.Instance);

	private static readonly NuGetFramework Netstandard20 = NuGetFramework.ParseFrameworkName(".NETStandard,Version=v2.0", DefaultFrameworkNameProvider.Instance);

	private static readonly NuGetFramework Netstandard21 = NuGetFramework.ParseFrameworkName(".NETStandard,Version=v2.1", DefaultFrameworkNameProvider.Instance);

	private static readonly List<NuGetFramework> KnowsFramework = new List<NuGetFramework> { NetCurrent, Netstandard20, Netstandard21 };

	private readonly SemaphoreSlim locker;

	private readonly HashSet<string> impored = new HashSet<string>();

	public MefHostServices Services { get; }

	public AdhocWorkspace? Workspace => workspace;

	public Microsoft.CodeAnalysis.Project Project => workspace.CurrentSolution.GetProject(projectInfo.Id);

	public ProjectInfo? ProjectInfo => projectInfo;

	public IList<DocumentInfo> Documents { get; }

	public IList<ProjectReference> ProjectReferences { get; }

	public IList<MetadataReference> MetadataReferences { get; }

	public IList<AnalyzerReference> AnalyzerReferences { get; }

	public IList<DocumentInfo> AdditionalDocuments { get; }

	public string Name { get; }

	public string AssemblyName { get; }

	public string Language { get; }

	public CompilationOptions CompilationOptions { get; }

	public DynamicWorkspace(IEnumerable<IScriptAddition> scriptAdditions)
		: this(MefHostServices.Create((IEnumerable<Assembly>)MefHostServices.DefaultAssemblies), "Scripts", "Scripts", "C#", DefaultCompilationOptions, scriptAdditions)
	{
	}

	public DynamicWorkspace(MefHostServices services, string name, string assemblyName, string language, CompilationOptions compilationOptions, IEnumerable<IScriptAddition> scriptAdditions)
	{
		Services = services;
		Name = name;
		AssemblyName = assemblyName;
		Language = language;
		Documents = new List<DocumentInfo>();
		ProjectReferences = new List<ProjectReference>();
		Assembly assembly = Assembly.Load("netstandard, Version=2.1.0.0, Culture=neutral, PublicKeyToken=cc7b13ffcd2ddd51");
		List<Assembly> list = (from x in AppDomain.CurrentDomain.GetAssemblies()
			where x.GetName().Name?.StartsWith("System") ?? false
			select x).ToList();
		MetadataReferences = new List<MetadataReference> { MetadataReference.CreateFromFile(assembly.Location) };
		foreach (Assembly item in list)
		{
			MetadataReferences.Add(MetadataReference.CreateFromFile(item.Location));
		}
		AnalyzerReferences = new List<AnalyzerReference>();
		AdditionalDocuments = new List<DocumentInfo>();
		CompilationOptions = compilationOptions;
		locker = new SemaphoreSlim(1, 1);
		this.scriptAdditions = scriptAdditions;
		UpdateProjectInfo();
	}

	private static List<NugetImport> ExtractNuGetReferences(string code)
	{
		StringReader stringReader = new StringReader(code);
		List<NugetImport> list = new List<NugetImport>();
		string text;
		while ((text = stringReader.ReadLine()) != null)
		{
			ReadOnlySpan<char> span = MemoryExtensions.Trim(text);
			if (span.StartsWith("#r"))
			{
				int num = span.IndexOf('"');
				int num2 = span.LastIndexOf('"');
				ReadOnlySpan<char> readOnlySpan = span.Slice(num + 7, num2 - num - 7).Trim();
				int num3 = readOnlySpan.IndexOf(',');
				if (num3 == -1)
				{
					list.Add(new NugetImport(new string(readOnlySpan), null));
					continue;
				}
				ReadOnlySpan<char> value = readOnlySpan.Slice(0, num3).Trim();
				ReadOnlySpan<char> value2 = readOnlySpan.Slice(num3 + 1).Trim();
				list.Add(new NugetImport(new string(value), new string(value2)));
			}
		}
		return list;
	}

	private async Task<string[]> RestoreAndLoadNuGetPackages(List<NugetImport> nugetPackages)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(PackagesFolder);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		List<string> assemblies = new List<string>();
		HashSet<string> loadedPackages = new HashSet<string>();
		Queue<NugetImport> pendingPackages = new Queue<NugetImport>(nugetPackages);
		while (pendingPackages.Count > 0)
		{
			NugetImport nugetImport = pendingPackages.Dequeue();
			string name = nugetImport.Name;
			string version = nugetImport.Version;
			string packageVersion = version;
			string packageId = name;
			if (loadedPackages.Contains(packageId))
			{
				continue;
			}
			NuGetVersion version2 = ((packageVersion != null) ? new NuGetVersion(packageVersion) : null);
			PackageIdentity identity = new PackageIdentity(packageId, version2);
			SourceCacheContext cache = new SourceCacheContext();
			SourceRepository repository = Repository.Factory.GetCoreV3("https://api.nuget.org/v3/index.json");
			await repository.GetResourceAsync<FindPackageByIdResource>();
			string packagePath = Path.Combine(PackagesFolder, packageId, packageVersion ?? "latest");
			PackageReaderBase packageReader = (Directory.Exists(packagePath) ? new PackageFolderReader(packagePath) : (await (await repository.GetResourceAsync<DownloadResource>()).GetDownloadResourceResultAsync(identity, new PackageDownloadContext(cache), PackagesFolder, NullLogger.Instance, CancellationToken.None)).PackageReader);
			IEnumerable<PackageDependencyGroup> allDependencyGroups = await packageReader.GetPackageDependenciesAsync(CancellationToken.None);
			PackageDependencyGroup packageDependencyGroup = (from x in KnowsFramework
				where allDependencyGroups.Any((PackageDependencyGroup y) => y.TargetFramework == x)
				select allDependencyGroups.First((PackageDependencyGroup y) => y.TargetFramework == x)).FirstOrDefault();
			if (packageDependencyGroup != null)
			{
				foreach (PackageDependency package in packageDependencyGroup.Packages)
				{
					pendingPackages.Enqueue(new NugetImport(package.Id, package.VersionRange.MinVersion?.ToString() ?? "latest"));
				}
			}
			IEnumerable<FrameworkSpecificGroup> libItems = await packageReader.GetLibItemsAsync(CancellationToken.None);
			FrameworkSpecificGroup frameworkSpecificGroup = (from x in KnowsFramework
				where libItems.Any((FrameworkSpecificGroup y) => y.TargetFramework == x)
				select libItems.First((FrameworkSpecificGroup y) => y.TargetFramework == x)).FirstOrDefault();
			if (frameworkSpecificGroup != null)
			{
				foreach (string item2 in frameworkSpecificGroup.Items.Where((string lib) => lib.EndsWith(".dll")))
				{
					string item = Path.Combine(packagePath, item2);
					assemblies.Add(item);
				}
			}
			loadedPackages.Add(packageId);
		}
		return assemblies.ToArray();
	}

	public void UpdateProjectInfo()
	{
		workspace = new AdhocWorkspace(Services);
		projectInfo = Microsoft.CodeAnalysis.ProjectInfo.Create(ProjectId.CreateNewId(), VersionStamp.Create(), Name, AssemblyName, Language, null, null, documents: Documents, projectReferences: ProjectReferences, metadataReferences: MetadataReferences, analyzerReferences: AnalyzerReferences, additionalDocuments: AdditionalDocuments, compilationOptions: CompilationOptions, parseOptions: null, isSubmission: true);
		workspace.AddProject(projectInfo);
		if (rawCodes.Count == 0)
		{
			return;
		}
		Microsoft.CodeAnalysis.Project project = workspace.CurrentSolution.GetProject(projectInfo.Id);
		foreach (KeyValuePair<string, string> rawCode in rawCodes)
		{
			workspace.AddDocument(project.Id, rawCode.Key, SourceText.From(rawCode.Value));
		}
	}

	private void ThrowIfWorkspaceIsNull()
	{
		if (workspace == null)
		{
			throw new InvalidOperationException("The workspace is null, must call UpdateProjectInfo");
		}
	}

	public async Task<DocumentInfo> AddOrUpdateDocumentAsync(Predicate<DocumentInfo> predicate, Func<DocumentInfo, string, DocumentInfo> modify, string? fileName = null, string? script = null, Action<DynamicWorkspace, AdhocWorkspace>? dec = null)
	{
		ThrowIfWorkspaceIsNull();
		locker.Wait();
		try
		{
			if (script == null)
			{
				script = string.Empty;
			}
			foreach (IScriptAddition scriptAddition in scriptAdditions)
			{
				script = scriptAddition.Modify(script);
			}
			int idx = FindDocumentIndex(predicate);
			if (idx == -1)
			{
				if (string.IsNullOrEmpty(fileName))
				{
					throw new ArgumentException("The document not exists, fileName must not null or empty");
				}
				DocumentInfo documentInfo = DocumentInfo.Create(DocumentId.CreateNewId(projectInfo.Id), fileName, null, SourceCodeKind.Script, TextLoader.From(TextAndVersion.Create(SourceText.From(script), VersionStamp.Create())));
				Documents.Add(documentInfo);
				workspace.AddDocument(documentInfo);
				dec?.Invoke(this, workspace);
				return documentInfo;
			}
			Documents[idx] = modify(Documents[idx], script);
			DocumentInfo documentInfo2 = Documents[idx];
			if (documentInfo2.TextLoader == null)
			{
				throw new ArgumentException("The document TextLoader is null");
			}
			TextAndVersion textAndVersion = await documentInfo2.TextLoader.LoadTextAndVersionAsync(default, CancellationToken.None);
			Solution newSolution = workspace.CurrentSolution.WithDocumentText(Documents[idx].Id, textAndVersion);
			if (!workspace.TryApplyChanges(newSolution))
			{
				throw new InvalidOperationException("TryApplyChanges fail");
			}
			return Documents[idx];
		}
		finally
		{
			locker.Release();
		}
	}

	public Task<DocumentInfo> AddOrUpdateDocumentAsync(Predicate<DocumentInfo> predicate, string script, string? fileName = null, Action<DynamicWorkspace, AdhocWorkspace>? dec = null)
	{
		return AddOrUpdateDocumentAsync(predicate, (DocumentInfo info, string s) => info.WithTextLoader(TextLoader.From(TextAndVersion.Create(SourceText.From(RemoveNuGetReferences(s)), VersionStamp.Create()))), fileName, script, dec);
	}

	public int DeleteDocument(string fileName)
	{
		return DeleteDocument((DocumentInfo x) => x.Name == fileName);
	}

	public async Task<Compilation?> GetCompilationAsync(CancellationToken token = default(CancellationToken))
	{
		if (workspace == null || projectInfo == null)
		{
			return null;
		}
		Microsoft.CodeAnalysis.Project project = workspace.CurrentSolution.GetProject(projectInfo.Id);
		if (project == null)
		{
			return null;
		}
		return await project.GetCompilationAsync(token);
	}

	public async Task<ImmutableArray<Diagnostic>> GetDiagnosticAsync(CancellationToken token = default(CancellationToken))
	{
		return (await GetCompilationAsync(token))?.GetDiagnostics(token) ?? ImmutableArray<Diagnostic>.Empty;
	}

	public int DeleteDocument(Predicate<DocumentInfo> predicate)
	{
		ThrowIfWorkspaceIsNull();
		List<DocumentInfo> list = Documents.Where((DocumentInfo doc) => predicate(doc)).ToList();
		Solution newSolution = workspace.CurrentSolution.RemoveDocuments(list.Select((DocumentInfo x) => x.Id).ToImmutableArray());
		workspace.TryApplyChanges(newSolution);
		foreach (DocumentInfo item in list)
		{
			Documents.Remove(item);
			rawCodes.TryRemove(item.Name, out string _);
		}
		return list.Count;
	}

	public async Task<DocumentInfo> AddOrUpdateDocumentAsync(string fileName, string script, Action<DynamicWorkspace, AdhocWorkspace>? dec = null)
	{
		DocumentInfo result = await AddOrUpdateDocumentAsync((DocumentInfo info) => info.Name == fileName, script, fileName, dec);
		rawCodes.AddOrUpdate(fileName, script, (string _, string __) => script);
		return result;
	}

	public string? GetScript(string fileName)
	{
		if (rawCodes.TryGetValue(fileName, out string value))
		{
			return value;
		}
		return null;
	}

	public int FindDocumentIndex(Predicate<DocumentInfo> predicate)
	{
		for (int i = 0; i < Documents.Count; i++)
		{
			if (predicate(Documents[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public Task<SourceText?> GetSourceTextAsync(string fileName)
	{
		return GetSourceTextAsync((DocumentInfo x) => x.Name == fileName);
	}

	public async Task<SourceText?> GetSourceTextAsync(Predicate<DocumentInfo> predicate)
	{
		ThrowIfWorkspaceIsNull();
		int num = FindDocumentIndex(predicate);
		if (num == -1)
		{
			return null;
		}
		Document document = workspace.CurrentSolution.GetDocument(Documents[num].Id);
		if (document == null)
		{
			return null;
		}
		return await document.GetTextAsync();
	}

	public async Task RestoreNugetAsync(string fileName)
	{
		if (!rawCodes.TryGetValue(fileName, out string value))
		{
			return;
		}
		List<NugetImport> nugetPackages = ExtractNuGetReferences(value);
		string[] array = await RestoreAndLoadNuGetPackages(nugetPackages);
		foreach (string text in array)
		{
			if (impored.Add(text))
			{
				MetadataReferences.Add(MetadataReference.CreateFromFile(text));
			}
		}
		Microsoft.CodeAnalysis.Project project = workspace.CurrentSolution.Projects.First();
		Solution newSolution = workspace.CurrentSolution.WithProjectMetadataReferences(project.Id, MetadataReferences);
		workspace.TryApplyChanges(newSolution);
	}

	private string RemoveNuGetReferences(string code)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = code.Split(System.Environment.NewLine);
		foreach (string text in array)
		{
			if (text.TrimStart().StartsWith("#r \"nuget:"))
			{
				for (int j = 0; j < text.Length; j++)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.AppendLine();
			}
			else
			{
				stringBuilder.AppendLine(text);
			}
		}
		return stringBuilder.ToString();
	}

	public Task<CompletionResults?> GetCompletionResultsAsync(string fileName, int position)
	{
		return GetCompletionResultsAsync((DocumentInfo info) => info.Name == fileName, position);
	}

	public Task<CompletionResults?> GetCompletionResultsAsync(Predicate<DocumentInfo> predicate, int position)
	{
		int num = FindDocumentIndex(predicate);
		if (num == -1)
		{
			return Task.FromResult<CompletionResults>(null);
		}
		Document document = workspace.CurrentSolution.GetDocument(Documents[num].Id);
		if (document == null)
		{
			return Task.FromResult<CompletionResults>(null);
		}
		return GetCompletionResultsAsync(document, position);
	}

	public static async Task<CompletionResults?> GetCompletionResultsAsync(Document document, int position)
	{
		await document.GetSyntaxTreeAsync();
		CompletionService completionService = CompletionService.GetService(document) ?? throw new ArgumentException($"The document {document} can't get complation service");
		return new CompletionResults(completionService, await completionService.GetCompletionsAsync(document, position), document);
	}

	public void Dispose()
	{
		workspace?.Dispose();
	}
}
