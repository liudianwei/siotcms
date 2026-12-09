using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using CMS.HotPlug.Core;
using CMS.HotPlug.Core.Utils;
using Microsoft.Extensions.Configuration;

namespace CMS.Supervisor.Services;

public class WebDavService : IDisposable
{
	private static readonly HttpMethod PropFindMethod = new HttpMethod("PROPFIND");

	private readonly string _baseUrl;

	private readonly string _davPath;

	private readonly string _downloadPath;

	private readonly string _userName;

	private readonly string _password;

	private readonly HttpClient _httpClient;

	private readonly TimeSpan _requestTimeout = TimeSpan.FromSeconds(5.0);

	public WebDavService(IConfiguration configuration)
	{
		_baseUrl = configuration["UpgradeServiceUrl:BaseUrl"] ?? throw new ArgumentNullException("UpgradeServiceUrl:BaseUrl");
		_davPath = configuration["UpgradeServiceUrl:DavPath"] ?? throw new ArgumentNullException("UpgradeServiceUrl:DavPath");
		_downloadPath = configuration["UpgradeServiceUrl:DownloadPath"] ?? throw new ArgumentNullException("UpgradeServiceUrl:DownloadPath");
		_userName = configuration["UpgradeServiceUrl:UserName"] ?? throw new ArgumentNullException("UpgradeServiceUrl:UserName");
		_password = configuration["UpgradeServiceUrl:PassWord"] ?? throw new ArgumentNullException("UpgradeServiceUrl:PassWord");
		SocketsHttpHandler handler = new SocketsHttpHandler
		{
			Credentials = new NetworkCredential(_userName, _password),
			PreAuthenticate = true,
			ConnectTimeout = TimeSpan.FromSeconds(3.0),
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		};
		_httpClient = new HttpClient(handler)
		{
			Timeout = Timeout.InfiniteTimeSpan
		};
	}

	public List<ServerFileAttributes> GetFiles(string directory)
	{
		return GetFilesAsync(directory, CancellationToken.None).GetAwaiter().GetResult();
	}

	public async Task<List<ServerFileAttributes>> GetFilesAsync(string directory, CancellationToken cancellationToken = default(CancellationToken))
	{
		Uri requestUri = BuildDavUri(directory);
		using HttpRequestMessage request = new HttpRequestMessage(PropFindMethod, requestUri);
		request.Headers.TryAddWithoutValidation("Translate", "f");
		request.Headers.TryAddWithoutValidation("Depth", "1");
		request.Content = new StringContent("<?xml version=\"1.0\" encoding=\"utf-8\"?><a:propfind xmlns:a=\"DAV:\"><a:prop><a:displayname/><a:getlastmodified/></a:prop></a:propfind>", Encoding.UTF8, "text/xml");
		using CancellationTokenSource timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		timeoutCts.CancelAfter(_requestTimeout);
		using HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false);
		response.EnsureSuccessStatusCode();
		return ParsePropFindResponse(await response.Content.ReadAsStringAsync(timeoutCts.Token).ConfigureAwait(continueOnCapturedContext: false));
	}

	private Uri BuildDavUri(string directory)
	{
		string uriString = (_baseUrl.EndsWith("/", StringComparison.Ordinal) ? _baseUrl : (_baseUrl + "/"));
		string text = _davPath.Trim('/');
		return new Uri(relativeUri: text + "/" + directory.TrimStart('/'), baseUri: new Uri(uriString, UriKind.Absolute));
	}

	private List<ServerFileAttributes> ParsePropFindResponse(string body)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		List<ServerFileAttributes> list = new List<ServerFileAttributes>();
		if (string.IsNullOrWhiteSpace(body))
		{
			return list;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(body);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("a", "DAV:");
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//a:prop/a:displayname", xmlNamespaceManager);
		XmlNodeList xmlNodeList2 = xmlDocument.SelectNodes("//a:href", xmlNamespaceManager);
		XmlNodeList xmlNodeList3 = xmlDocument.SelectNodes("//a:prop/a:getlastmodified", xmlNamespaceManager);
		if (xmlNodeList == null || xmlNodeList2 == null || xmlNodeList3 == null)
		{
			return list;
		}
		int num = Math.Min(xmlNodeList.Count, Math.Min(xmlNodeList2.Count, xmlNodeList3.Count));
		for (int i = 1; i < num; i++)
		{
			ServerFileAttributes item = default;
			item.Name = xmlNodeList[i]?.InnerText ?? string.Empty;
			string text = xmlNodeList2[i]?.InnerText ?? string.Empty;
			string text2 = (text.StartsWith(_davPath, StringComparison.OrdinalIgnoreCase) ? text.Substring(_davPath.Length) : text);
			item.Url = _baseUrl + _downloadPath + text2;
			if (!DateTime.TryParse(xmlNodeList3[i]?.InnerText, out var result))
			{
				result = DateTime.MinValue;
			}
			item.LastModified = result;
			item.Version = UpgradeHelper.AnalyseVersionFromFile(Path.GetFileNameWithoutExtension(item.Name), true);
			list.Add(item);
		}
		return list.OrderBy((ServerFileAttributes e) => e.LastModified).ToList();
	}

	public void Dispose()
	{
		_httpClient.Dispose();
	}
}
