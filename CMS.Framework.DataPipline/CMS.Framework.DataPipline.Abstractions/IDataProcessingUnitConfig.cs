namespace CMS.Framework.DataPipline.Abstractions;

public interface IDataProcessingUnitConfig : IDataPipelinePartsConfig
{
	string GroupName { get; set; }
}
