using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Project.Abstractions;

namespace CMS.Plugin.Project.Services;

internal class EnvirommentService : IEnvirommentService
{
	private static readonly string DataFilePath = Path.Combine(AppContext.BaseDirectory, "data", "enviromment.json");

	private readonly IHttpClientFactory httpClientFactory;

	private readonly IProjectManagerService projectManagerService;

	private static readonly JsonSerializerOptions options = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public EnvirommentService(IHttpClientFactory httpClientFactory, IProjectManagerService projectManagerService)
	{
		this.httpClientFactory = httpClientFactory;
		this.projectManagerService = projectManagerService;
	}

	public void SaveEnvirommentInfos(List<EnvirommentInfo> infos)
	{
		string contents = JsonSerializer.Serialize(infos);
		File.WriteAllText(DataFilePath, contents);
	}

	public List<EnvirommentInfo> GetEnvirommentInfos()
	{
		if (!File.Exists(DataFilePath))
		{
			return new List<EnvirommentInfo>(0);
		}
		return JsonSerializer.Deserialize<List<EnvirommentInfo>>(File.ReadAllText(DataFilePath)) ?? new List<EnvirommentInfo>(0);
	}

	public async Task TestAsync(int envirommentId)
	{
		EnvirommentInfo envirommentInfo = GetEnvirommentInfos().FirstOrDefault((EnvirommentInfo x) => x.Id == envirommentId);
		if (envirommentInfo == null)
		{
			throw new Exception("环境信息无法找到");
		}
		HttpClient httpClient = httpClientFactory.CreateClient();
		string requestUri = $"http://{envirommentInfo.IpAddress}:{envirommentInfo.Port}/health";
		await httpClient.GetStringAsync(requestUri);
	}

	private static string GetMd5Hash(string input)
	{
		if (input == null)
		{
			return string.Empty;
		}
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public async Task<string> DistributeAsync(DistributeInfo distribute)
	{
		EnvirommentInfo info = GetEnvirommentInfos().FirstOrDefault((EnvirommentInfo x) => x.Id == distribute.EnvirommentId);
		if (info == null)
		{
			throw new Exception($"环境信息{distribute.EnvirommentId}无法找到");
		}
		ProjectNode project = await projectManagerService.GetProjectNode(distribute.ProjectId);
		if (project == null)
		{
			throw new Exception("工程未找到");
		}
		if (distribute.CommunicationMethods == CommunicationMethods.Ethernet)
		{
			HttpClient http = httpClientFactory.CreateClient();
			string uri = $"http://{info.IpAddress}:{info.Port}/api/v1/project/upload";
			string requestUri = $"http://{info.IpAddress}:{info.Port}/api/v1/token/exist";
			string text = await http.GetStringAsync(requestUri);
			List<IDisposable> list = new List<IDisposable>();
			using MultipartFormDataContent f = new MultipartFormDataContent();
			using HttpRequestMessage msg = new HttpRequestMessage();
			msg.RequestUri = new Uri(uri);
			msg.Method = HttpMethod.Post;
			msg.Content = f;
			if (text.Equals(bool.TrueString, StringComparison.InvariantCultureIgnoreCase))
			{
				msg.Headers.Add("Authorization", "Bearer " + GetMd5Hash(distribute.AccessPassword));
			}
			if (DownloadType.ProjectFile.HasFlag(distribute.DownloadType))
			{
				FileStream fileStream = File.OpenRead(project.Path);
				list.Add(fileStream);
				f.Add(new StreamContent(fileStream), "file", Path.GetFileName(project.Path));
			}
			DownloadType.DatabaseBackup.HasFlag(distribute.DownloadType);
			using HttpResponseMessage rep = await http.SendAsync(msg);
			string text2 = await rep.Content.ReadAsStringAsync();
			if (rep.StatusCode == HttpStatusCode.Unauthorized)
			{
				throw new Exception("密码错误");
			}
			try
			{
				rep.EnsureSuccessStatusCode();
				return text2;
			}
			catch (Exception)
			{
				Exception ex2 = null;
				try
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(text2);
					ex2 = new Exception(jsonDocument.RootElement.GetProperty("msg").GetString());
				}
				catch (Exception)
				{
					throw new Exception(text2);
				}
				throw ex2;
			}
		}
		throw new NotSupportedException(distribute.CommunicationMethods.ToString());
	}

	public async Task<string> ResolveConflictAsync(int envirommentId, Dictionary<string, int> msg, string? password)
	{
		EnvirommentInfo info = GetEnvirommentInfos().FirstOrDefault((EnvirommentInfo x) => x.Id == envirommentId);
		if (info == null)
		{
			throw new Exception($"环境信息{envirommentId}无法找到");
		}
		HttpClient http = httpClientFactory.CreateClient();
		string requestUri = $"http://{info.IpAddress}:{info.Port}/api/v1/token/exist";
		string text = await http.GetStringAsync(requestUri);
		string uriString = $"http://{info.IpAddress}:{info.Port}/api/v1/project/upload/conflict";
		using HttpRequestMessage req = new HttpRequestMessage();
		req.RequestUri = new Uri(uriString);
		req.Method = HttpMethod.Post;
		req.Content = new StringContent(JsonSerializer.Serialize(msg, options), Encoding.UTF8, "application/json");
		if (text.Equals(bool.TrueString, StringComparison.InvariantCultureIgnoreCase))
		{
			req.Headers.Add("Authorization", "Bearer " + GetMd5Hash(password));
		}
		using HttpResponseMessage rep = await http.SendAsync(req);
		string text2 = await rep.Content.ReadAsStringAsync();
		try
		{
			rep.EnsureSuccessStatusCode();
			return text2;
		}
		catch (Exception ex)
		{
			throw new AggregateException(ex, new Exception(text2));
		}
	}
}
