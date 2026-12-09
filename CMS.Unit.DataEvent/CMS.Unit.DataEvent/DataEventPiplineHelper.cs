using System;
using CMS.Framework.DataPipline.Builder;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.DataEvent;

public static class DataEventPiplineHelper
{
	public static DataSourceBuilder AddExpressionListen(DataSourceBuilder builder, string expression, ConditionDetail conditionDetail)
	{
		return builder.WithConfig(new SIOTListeningDataSourceConfig(Guid.NewGuid().ToString(), new SIOTMetadataInfo
		{
			ID = Guid.NewGuid().ToString(),
			Type = "SIOT"
		}, expression, conditionDetail, null, TimeUnit.秒, isFillMetadataVariableValue: true, isListenToTableVariable: false));
	}
}
