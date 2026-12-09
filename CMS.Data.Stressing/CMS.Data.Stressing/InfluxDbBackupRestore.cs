using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json.Linq;

namespace CMS.Data.Stressing;

public class InfluxDbBackupRestore : IDisposable
{
	public class ShardResult : IDisposable
	{
		public int Id { get; }

		public HttpResponseMessage Content { get; }

		public ShardResult(int id, HttpResponseMessage content)
		{
			Id = id;
			Content = content;
		}

		public void Dispose()
		{
			Content.Dispose();
		}
	}

	public class BackupResult : IDisposable
	{
		private string? bucketsContent;

		private List<BucketInfo>? bucketInfos;

		public HttpClient Client { get; }

		public HttpResponseMessage Message { get; }

		public Dictionary<string, Stream> MultipartContents { get; }

		public BackupResult(HttpResponseMessage message, Dictionary<string, Stream> multipartContents, HttpClient client)
		{
			Message = message;
			MultipartContents = multipartContents;
			Client = client;
		}

		public async Task<List<BucketInfo>?> GetBucketInfoAsync()
		{
			string text = await GetBucketsContentAsync();
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (bucketInfos == null)
			{
				bucketInfos = JsonSerializer.Deserialize<List<BucketInfo>>(text);
			}
			if (bucketInfos != null)
			{
				return bucketInfos;
			}
			return null;
		}

		public async Task<string> GetBucketsContentAsync()
		{
			if (bucketsContent != null)
			{
				return bucketsContent;
			}
			if (MultipartContents.ContainsKey("buckets"))
			{
				using StreamReader reader = new StreamReader(MultipartContents["buckets"]);
				bucketsContent = await reader.ReadToEndAsync();
			}
			else
			{
				bucketsContent = string.Empty;
			}
			return bucketsContent;
		}

		public async Task<IList<ShardResult>> GetShardsAsync(string bucketName)
		{
			List<BucketInfo> list = await GetBucketInfoAsync();
			if (list == null)
			{
				return Array.Empty<ShardResult>();
			}
			BucketInfo bucketInfo = list.First((BucketInfo x) => x.BucketName == bucketName);
			List<ShardResult> results = new List<ShardResult>();
			foreach (Shard item in bucketInfo.RetentionPolicies.SelectMany((RetentionPolicy x) => x.ShardGroups.SelectMany((ShardGroup y) => y.Shards)))
			{
				HttpResponseMessage content = await Client.GetAsync($"/api/v2/backup/shards/{item.Id}");
				results.Add(new ShardResult(item.Id.Value, content));
			}
			return results;
		}

		public async Task SaveToFolderAsync(string path, string bucketName, Func<string, string>? nameConfig = null)
		{
			List<BucketInfo> info = await GetBucketInfoAsync();
			if (!info.Any((BucketInfo x) => x.BucketName == bucketName))
			{
				return;
			}
			foreach (KeyValuePair<string, Stream> multipartContent in MultipartContents)
			{
				string extensions = GetExtensions(multipartContent.Key);
				string path2 = Path.Combine(path, nameConfig?.Invoke(extensions) ?? extensions);
				if (multipartContent.Key == "buckets")
				{
					string contents = JsonSerializer.Serialize(info.First((BucketInfo x) => x.BucketName == bucketName));
					await System.IO.File.WriteAllTextAsync(path2, contents);
				}
				else
				{
					using FileStream fs = System.IO.File.Open(path2, FileMode.Create);
					await multipartContent.Value.CopyToAsync(fs);
				}
			}
			BucketInfo bucketInfo = info.First((BucketInfo x) => x.BucketName == bucketName);
			foreach (Shard item in bucketInfo.RetentionPolicies.SelectMany((RetentionPolicy x) => x.ShardGroups.SelectMany((ShardGroup y) => y.Shards)))
			{
				string text = $".{item.Id}";
				string fp = Path.Combine(path, nameConfig?.Invoke(text) ?? text);
				using HttpResponseMessage response = await Client.GetAsync($"/api/v2/backup/shards/{item.Id}", HttpCompletionOption.ResponseHeadersRead);
				using FileStream fs = System.IO.File.Open(fp, FileMode.Create);
				await response.Content.CopyToAsync(fs);
			}
		}

		private string GetExtensions(string name)
		{
			return name.Trim('"') switch
			{
				"kv" => ".bolt", 
				"sql" => ".sqlite", 
				"buckets" => ".manifest", 
				_ => ".", 
			};
		}

		public void Dispose()
		{
			Message.Dispose();
			foreach (Stream value in MultipartContents.Values)
			{
				value.Dispose();
			}
		}
	}

	public record RetentionPolicy([property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("replicaN")] int? ReplicaN, [property: JsonPropertyName("duration")] object Duration, [property: JsonPropertyName("shardGroupDuration")] object ShardGroupDuration, [property: JsonPropertyName("shardGroups")] IReadOnlyList<ShardGroup> ShardGroups, [property: JsonPropertyName("subscriptions")] IReadOnlyList<object> Subscriptions);

	public record BucketInfo([property: JsonPropertyName("organizationID")] string OrganizationID, [property: JsonPropertyName("organizationName")] string OrganizationName, [property: JsonPropertyName("bucketID")] string BucketID, [property: JsonPropertyName("bucketName")] string BucketName, [property: JsonPropertyName("description")] string Description, [property: JsonPropertyName("defaultRetentionPolicy")] string DefaultRetentionPolicy, [property: JsonPropertyName("retentionPolicies")] IReadOnlyList<RetentionPolicy> RetentionPolicies);

	public record Shard([property: JsonPropertyName("id")] int? Id, [property: JsonPropertyName("shardOwners")] IReadOnlyList<object> ShardOwners);

	public record ShardGroup([property: JsonPropertyName("id")] int? Id, [property: JsonPropertyName("startTime")] DateTime? StartTime, [property: JsonPropertyName("endTime")] DateTime? EndTime, [property: JsonPropertyName("shards")] IReadOnlyList<Shard> Shards);

	public record RestoreResult([property: JsonPropertyName("id")] string Id, [property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("shardMappings")] IReadOnlyList<ShardMapping> ShardMappings);

	public record ShardMapping([property: JsonPropertyName("oldId")] int? OldId, [property: JsonPropertyName("newId")] int? NewId);

	public record Bucket([property: JsonPropertyName("id")] string Id, [property: JsonPropertyName("orgID")] string OrgID, [property: JsonPropertyName("type")] string Type, [property: JsonPropertyName("description")] string Description, [property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("retentionRules")] IReadOnlyList<RetentionRule> RetentionRules, [property: JsonPropertyName("createdAt")] string CreatedAt, [property: JsonPropertyName("updatedAt")] string UpdatedAt, [property: JsonPropertyName("links")] Links Links, [property: JsonPropertyName("labels")] IReadOnlyList<object> Labels);

	public record Links([property: JsonPropertyName("self")] string Self, [property: JsonPropertyName("labels")] string Labels, [property: JsonPropertyName("members")] string Members, [property: JsonPropertyName("org")] string Org, [property: JsonPropertyName("owners")] string Owners, [property: JsonPropertyName("write")] string Write);

	public record RetentionRule([property: JsonPropertyName("type")] string Type, [property: JsonPropertyName("everySeconds")] int? EverySeconds, [property: JsonPropertyName("shardGroupDurationSeconds")] int? ShardGroupDurationSeconds);

	public record BucketItem([property: JsonPropertyName("links")] Links Links, [property: JsonPropertyName("buckets")] IReadOnlyList<Bucket> Buckets);

	public HttpClient Client { get; }

	public InfluxDBClient InfluxDBClient { get; }

	public string Org { get; }

	public InfluxDbBackupRestore(HttpClient client, string org, InfluxDBClient influxDBClient)
	{
		Client = client;
		Org = org;
		InfluxDBClient = influxDBClient;
	}

	public async Task<BackupResult> BackupAsync()
	{
		HttpResponseMessage msg = await Client.GetAsync("/api/v2/backup/metadata");
		string value = HeaderUtilities.RemoveQuotes(MediaTypeHeaderValue.Parse(msg.Content.Headers.ContentType?.ToString()).Boundary).Value;
		string boundary = value;
		MultipartReader reader = new MultipartReader(boundary, await msg.Content.ReadAsStreamAsync());
		Dictionary<string, Stream> contents = new Dictionary<string, Stream>();
		MultipartSection multipartSection = await reader.ReadNextSectionAsync();
		while (multipartSection != null)
		{
			if (ContentDispositionHeaderValue.TryParse(multipartSection.ContentDisposition, out ContentDispositionHeaderValue contentDisposition))
			{
				MemoryStream memoryStream = new MemoryStream();
				await multipartSection.Body.CopyToAsync(memoryStream);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				contents.Add(contentDisposition.Name.Value.Trim('"'), memoryStream);
			}
			multipartSection = await reader.ReadNextSectionAsync();
			contentDisposition = null;
		}
		return new BackupResult(msg, contents, Client);
	}

	public async Task<bool> RenameAsync(string oldBucket, string newBucket)
	{
		Bucket bucket = await GetBucketAsync(oldBucket);
		if (bucket == null)
		{
			return false;
		}
		bucket = bucket with
		{
			Name = newBucket
		};
		string content = JsonSerializer.Serialize(bucket);
		using StringContent content2 = new StringContent(content);
		using HttpResponseMessage httpResponseMessage = await Client.PatchAsync("/api/v2/buckets/" + bucket.Id, content2);
		httpResponseMessage.EnsureSuccessStatusCode();
		return httpResponseMessage.IsSuccessStatusCode;
	}

	public async Task<Bucket?> GetBucketAsync(string bucketName)
	{
		using (HttpResponseMessage msg = await Client.GetAsync("/api/v2/buckets"))
		{
			Bucket bucket = (await msg.Content.ReadFromJsonAsync<BucketItem>()).Buckets.FirstOrDefault((Bucket x) => x.Name == bucketName);
			if (bucket != null)
			{
				return bucket;
			}
		}
		foreach (string item in await GetOrgsAsync(Client))
		{
			using HttpResponseMessage msg = await Client.GetAsync("/api/v2/buckets?orgID=" + item + "&limit=100");
			Bucket bucket2 = (await msg.Content.ReadFromJsonAsync<BucketItem>()).Buckets.FirstOrDefault((Bucket x) => x.Name == bucketName);
			if (bucket2 != null)
			{
				return bucket2;
			}
		}
		return null;
	}

	private async Task<List<string>> GetOrgsAsync(HttpClient client)
	{
		using HttpResponseMessage res = await client.GetAsync("/api/v2/orgs");
		using JsonDocument jsonDocument = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
		List<string> list = new List<string>();
		JsonElement.ArrayEnumerator arrayEnumerator = jsonDocument.RootElement.GetProperty("orgs").EnumerateArray();
		while (arrayEnumerator.MoveNext())
		{
			string item = arrayEnumerator.Current.GetProperty("id").GetString();
			list.Add(item);
		}
		return list;
	}

	public async Task<bool> DeleteAsync(string bucketName)
	{
		Bucket bucket = await GetBucketAsync(bucketName);
		if (bucket == null)
		{
			return false;
		}
		using HttpResponseMessage httpResponseMessage = await Client.DeleteAsync("/api/v2/buckets/" + bucket.Id);
		httpResponseMessage.EnsureSuccessStatusCode();
		return httpResponseMessage.IsSuccessStatusCode;
	}

	public Task RestoreAsync(string folder, string newBucketName, Func<int, Stream>? shardInputs = null)
	{
		string text = Directory.GetFiles(folder).FirstOrDefault((string x) => x.EndsWith(".manifest"));
		if (text == null)
		{
			return Task.CompletedTask;
		}
		string info = System.IO.File.ReadAllText(text);
		return RestoreAsync(Client, newBucketName, info, shardInputs ?? ((Func<int, Stream>)((int idx) => System.IO.File.OpenRead(Path.Combine(folder, "." + idx)))));
	}

	private async Task RestoreAsync(HttpClient client, string backetName, string info, Func<int, Stream> shardInputs)
	{
		RestoreResult restoreResult = null;
		OrganizationsApi organizationsApi = InfluxDBClient.GetOrganizationsApi();
		string org = Org;
		List<Organization> list = await organizationsApi.FindOrganizationsAsync(null, null, null, org);
		JObject jObject = JObject.Parse(info);
		jObject["organizationID"] = list[0].Id;
		jObject["bucketName"] = backetName;
		jObject["bucketID"] = Guid.NewGuid().ToString("N").Substring(0, 16);
		info = jObject.ToString();
		using (StringContent content = new StringContent(info, Encoding.UTF8, "application/json"))
		{
			using HttpResponseMessage rep = await client.PostAsync("/api/v2/restore/bucketMetadata", content);
			if (!rep.IsSuccessStatusCode)
			{
				string value = await rep.Content.ReadAsStringAsync();
				throw new HttpRequestException($"Fail to restore influxdb, code:{rep.StatusCode}, Err:{value}");
			}
			restoreResult = await rep.Content.ReadFromJsonAsync<RestoreResult>();
		}
		if (restoreResult == null)
		{
			throw new InvalidOperationException("Restore result is null.");
		}
		foreach (ShardMapping shardMapping in restoreResult.ShardMappings)
		{
			string requestUri = "/api/v2/restore/shards/" + shardMapping.NewId;
			using Stream fs = shardInputs(shardMapping.OldId.Value);
			using StreamContent content2 = new StreamContent(fs);
			using HttpResponseMessage httpResponseMessage = await client.PostAsync(requestUri, content2);
			httpResponseMessage.EnsureSuccessStatusCode();
		}
	}

	public void Dispose()
	{
		Client.Dispose();
	}
}
