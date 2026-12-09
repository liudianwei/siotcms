namespace CMS.Framework.DataPipline.Abstractions;

public interface IPipelinePartsDecorator
{
	IDataPipelineParts<IDataPipelinePartsConfig> Inner { get; }

	string Tag { get; set; }
}
