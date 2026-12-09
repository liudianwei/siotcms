using System.Collections.Generic;
using CMS.Framework.DataPipline.Const;

namespace CMS.Framework.DataPipline.Abstractions;

public interface IDataPipelineParts<out T> : IDataPipelineParts where T : IDataPipelinePartsConfig
{
	T Config { get; }
}
public interface IDataPipelineParts
{
	string ID { get; }

	NodeType NodeType { get; }

	void Configure(List<IDataPipelineParts> parentPipeline);
}
