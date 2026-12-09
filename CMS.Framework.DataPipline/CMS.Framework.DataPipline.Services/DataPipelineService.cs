using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Builder;

namespace CMS.Framework.DataPipline.Services;

public class DataPipelineService
{
	private readonly DataPipelineFactory _dataPipelineFactory;

	private readonly Dictionary<string, DataPipeline> _dicDataPipeline = new Dictionary<string, DataPipeline>();

	private readonly object _locker = new object();

	public IReadOnlyDictionary<string, DataPipeline> DataPipeline => _dicDataPipeline;

	public DataPipelineService(DataPipelineFactory dataPipelineFactory)
	{
		_dataPipelineFactory = dataPipelineFactory ?? throw new ArgumentNullException("dataPipelineFactory");
	}

	public void InitPipeline(string dataPipelineType, string id, DataPipeline dataPipelines)
	{
		lock (_locker)
		{
			string dicKey = WarpDataPipelineKey(dataPipelineType, id);
			if (_dicDataPipeline.TryGetValue(dicKey, out DataPipeline value))
			{
				value.Stop();
			}
			_dicDataPipeline[dicKey] = dataPipelines;
			_dicDataPipeline[dicKey].Start();
			dataPipelines.DataPipelineParts.ToList().ForEach((IDataPipelineParts p) =>
			{
				if (p is IPipelinePartsDecorator pipelinePartsDecorator)
				{
					pipelinePartsDecorator.Tag = dicKey;
				}
			});
		}
	}

	public void ReleasePipeline(string dataPipelineType, string id)
	{
		ReleasePipelineInner(WarpDataPipelineKey(dataPipelineType, id));
	}

	public void ReleasePipeline(string dataPipelineType)
	{
		_dicDataPipeline.Keys.Where((string p) => p.StartsWith(WarpDataPipelineKey(dataPipelineType, string.Empty))).ToList().ForEach(ReleasePipelineInner);
	}

	public void ReleaseAllPipeline()
	{
		_dicDataPipeline.Keys.ToList().ForEach((string x) =>
		{
			ReleasePipeline(x);
		});
	}

	private void ReleasePipelineInner(string dicKey)
	{
		lock (_locker)
		{
			if (_dicDataPipeline.TryGetValue(dicKey, out DataPipeline value))
			{
				value.Stop();
				_dicDataPipeline.Remove(dicKey);
			}
		}
	}

	private static string WarpDataPipelineKey(string dataPipelineType, string id)
	{
		return dataPipelineType + "_" + id;
	}
}
