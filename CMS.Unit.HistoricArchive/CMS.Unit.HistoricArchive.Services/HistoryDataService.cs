using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CMS.TimeSeries.InfluxDB;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using CMS.Unit.VariableTimingData;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.HistoricArchive.Services;

public class HistoryDataService
{
	public ILogger<HistoryDataService> Logger { get; }

	public VariableTimingDataServiceBox DataServiceBox { get; }

	public IVarTagRepository TagRespository { get; }

	public HistoryDataService(ILogger<HistoryDataService> logger, VariableTimingDataServiceBox dataServiceBox, IVarTagRepository tagRespository)
	{
		Logger = logger;
		DataServiceBox = dataServiceBox;
		TagRespository = tagRespository;
	}

	public async Task<int> BackupDataAsync(TextWriter textWriter, IEnumerable<string>? variables)
	{
		if (DataServiceBox.DengineIdentity == null)
		{
			throw new InvalidOperationException("变量服务或历史归档服务未开启");
		}
		if (variables == null)
		{
			return 0;
		}
		int ok = 0;
		bool first = true;
		Dictionary<string, string> allMap = (await TagRespository.GetAllAsync()).ToDictionary((VarTag x) => x.Id.ToString(), (VarTag x) => x.Name);
		foreach (string variable in variables)
		{
			string text = $"\r\nfrom(bucket: \"{DataServiceBox.DengineIdentity.Bucket}\")\r\n  |> range(start:0, stop: now())\r\n  |> filter(fn: (r) => r[\"_measurement\"] == \"{DataServiceBox.DengineIdentity.Measurement}\" and r[\"variable\"] == \"{variable}\")\r\n";
			Logger.LogInformation(text);
			ok += FastCsvHelper.Write(textWriter, new FluxTableDataReader(await DataServiceBox.Connection.GetQueryApi().QueryAsync(text))
			{
				ReplaceMap = allMap,
				ReplaceVariable = true
			}, first, "result", "table", "_start", "_stop");
			first = false;
		}
		return ok;
	}

	public async Task<int> DeleteDataRangeAsync(DateTime endTime)
	{
		await DataServiceBox.Connection.GetDeleteApi().Delete(new DateTime(1800, 1, 1), endTime, "_measurement=" + DataServiceBox.DengineIdentity.Measurement, DataServiceBox.DengineIdentity.Bucket, DataServiceBox.DengineIdentity.Org);
		return -1;
	}

	public async Task<int> DeleteDataAsync(IEnumerable<string> variables)
	{
		if (variables.Count() <= 0)
		{
			return 0;
		}
		foreach (string variable in variables)
		{
			await DataServiceBox.Connection.GetDeleteApi().Delete(new DateTime(1800, 1, 1), DateTime.Now.ToUniversalTime(), $"_measurement=\"{DataServiceBox.DengineIdentity.Measurement}\" AND {"variable"}=\"{variable}\"", DataServiceBox.DengineIdentity.Bucket, DataServiceBox.DengineIdentity.Org);
		}
		return -1;
	}

	public async Task<int> DeleteDataAsync(IEnumerable<string> variables, DateTime? startTime, DateTime? endTime)
	{
		if (variables.Count() <= 0)
		{
			return -1;
		}
		foreach (string variable in variables)
		{
			await DataServiceBox.Connection.GetDeleteApi().Delete(startTime?.ToUniversalTime() ?? new DateTime(1800, 1, 1), endTime?.ToUniversalTime() ?? DateTime.Now.ToUniversalTime(), $"_measurement=\"{DataServiceBox.DengineIdentity.Measurement}\" AND {"variable"}=\"{variable}\"", DataServiceBox.DengineIdentity.Bucket, DataServiceBox.DengineIdentity.Org);
		}
		return -1;
	}
}
