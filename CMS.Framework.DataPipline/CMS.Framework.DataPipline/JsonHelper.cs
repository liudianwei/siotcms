using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CMS.Framework.DataPipline;

public static class JsonHelper
{
	private static JsonSerializerSettings _jsonSerializerSettings;

	static JsonHelper()
	{
		_jsonSerializerSettings = new JsonSerializerSettings();
		_jsonSerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
		_jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
	}

	public static string ToJsonString<T>(this T obj, Encoding encoding = null)
	{
		string result = string.Empty;
		if (!object.Equals(obj, default(T)))
		{
			result = JsonConvert.SerializeObject(obj, _jsonSerializerSettings);
		}
		return result;
	}

	public static T FromJsonString<T>(this string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return default;
		}
		return JsonConvert.DeserializeObject<T>(json, _jsonSerializerSettings);
	}

	public static object FromJsonString(this string json, Type type)
	{
		if (string.IsNullOrEmpty(json))
		{
			return null;
		}
		return JsonConvert.DeserializeObject(json, type);
	}

	public static T FromJsonFile<T>(this string filePath) where T : new()
	{
		T result = new T();
		if (!File.Exists(filePath))
		{
			return result;
		}
		JsonSerializer jsonSerializer = new JsonSerializer();
		FileStream fileStream = null;
		try
		{
			fileStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read);
			fileStream.Position = 0L;
			using (StreamReader reader = new StreamReader(fileStream))
			{
				result = (T)jsonSerializer.Deserialize(reader, typeof(T));
			}
			fileStream.Close();
			return result;
		}
		finally
		{
			fileStream?.Dispose();
		}
	}

	public static void ToJsonFile(this object data, string filePath, Encoding encode = null)
	{
		if (encode == null)
		{
			encode = Encoding.UTF8;
		}
		string s = data.ToJsonString(encode);
		encode.GetBytes(s).BytesToFile(filePath);
	}

	public static void BytesToFile(this byte[] byts, string filename)
	{
		if (string.IsNullOrEmpty(filename))
		{
			return;
		}
		FileInfo fileInfo = new FileInfo(filename);
		if (!Directory.Exists(fileInfo.DirectoryName))
		{
			Directory.CreateDirectory(fileInfo.DirectoryName);
		}
		using FileStream output = new FileStream(filename, FileMode.Create);
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write(byts);
	}

	public static bool TryGetValueByPath(this string json, string path, out string value)
	{
		value = null;
		try
		{
			if (string.IsNullOrEmpty(json))
			{
				return false;
			}
			return JObject.Parse(json).AsJEnumerable().TryGetValueByPath(path, out value);
		}
		catch
		{
			return false;
		}
	}

	private static bool TryGetValueByPath(this IJEnumerable<JToken> je, string path, out string value)
	{
		value = string.Empty;
		foreach (JToken item in je)
		{
			if (!(item is JObject) && !(item is JProperty))
			{
				if (!(item is JArray))
				{
					if (item is JValue && item.Parent is JProperty jProperty && path == jProperty.Path)
					{
						value = jProperty.Value.ToString();
					}
					continue;
				}
				foreach (JToken item2 in (IEnumerable<JToken>)item)
				{
					if (item2.AsJEnumerable().TryGetValueByPath(path, out value))
					{
						return true;
					}
				}
			}
			else if (item.AsJEnumerable().TryGetValueByPath(path, out value))
			{
				return true;
			}
		}
		return !string.IsNullOrEmpty(value);
	}
}
