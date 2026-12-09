using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral;

public class PeripheralDataSourceConfig : IDataSourceConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "Peripheral";

	public Type HandlerType => typeof(PeripheralDataSource);

	public SIOTMetadataInfo MetadataInfo { get; set; }

	public List<SIOTMetadataFieldInfo> MetadataFieldInfos { get; set; }

	public int? FrequencyValue { get; set; }

	public TimeUnit FrequencyUnit { get; set; }

	public List<PeripheralForceRequest>? Peripherals { get; set; }

	public PeripheralDataSourceConfig(string iD, int? frequencyValue, TimeUnit frequencyUnit)
	{
		ID = iD;
		FrequencyValue = frequencyValue;
		FrequencyUnit = frequencyUnit;
	}

	public void Check()
	{
	}
}
