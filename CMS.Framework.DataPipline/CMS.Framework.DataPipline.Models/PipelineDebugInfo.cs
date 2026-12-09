using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.Models;

public class PipelineDebugInfo
{
	public string PartsID { get; set; }

	public bool IsQueuecaCheable { get; set; }

	public int QueueLength { get; set; }

	public IDataPipelinePartsConfig Conifg { get; set; }
}
