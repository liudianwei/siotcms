using System;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace CMS.Framework.DataPipline.Abstractions;

public interface IDataPipelinePartsConfig
{
	string ID { get; set; }

	string Type { get; }

	[Newtonsoft.Json.JsonIgnore]
	[System.Text.Json.Serialization.JsonIgnore]
	Type HandlerType { get; }

	void Check();
}
