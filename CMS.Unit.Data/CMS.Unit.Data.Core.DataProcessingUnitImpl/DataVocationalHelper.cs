using CMS.DataPersistence;
using CMS.Unit.DataConfig.Models.Enums;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

public static class DataVocationalHelper
{
	public static ToRawMethod Convert(HandleType type)
	{
		switch (type)
		{
		case HandleType.按年:
			return ToRawMethod.Year;
		case HandleType.按季:
			return ToRawMethod.Quarter;
		case HandleType.按月:
			return ToRawMethod.Month;
		case HandleType.按周:
			return ToRawMethod.Week;
		case HandleType.按日:
			return ToRawMethod.Day;
		case HandleType.按时:
			return ToRawMethod.Hour;
		case HandleType.按分:
			return ToRawMethod.Minute;
		case HandleType.按秒:
			return ToRawMethod.Second;
		case HandleType.相同值为一组:
			return ToRawMethod.None;
		case HandleType.去重计数:
			return ToRawMethod.DistinctCount;
		case HandleType.记录个数:
			return ToRawMethod.Count;
		case HandleType.最早时间:
		case HandleType.第一个值:
			return ToRawMethod.Min;
		case HandleType.最晚时间:
		case HandleType.最后一个值:
			return ToRawMethod.Max;
		case HandleType.求和:
			return ToRawMethod.Sum;
		case HandleType.求平均:
			return ToRawMethod.Avg;
		case HandleType.最大值:
			return ToRawMethod.Max;
		case HandleType.最小值:
			return ToRawMethod.Min;
		default:
			return ToRawMethod.None;
		}
	}

	public static MergeHelper GetMergeHelper(string dbCode)
	{
		SqlType sqlType = SqlType.MySql;
		if (KnowsDbCode.IsMysql(dbCode) || KnowsDbCode.IsMariaDB(dbCode))
		{
			sqlType = SqlType.MySql;
		}
		else if (KnowsDbCode.IsSqlServer(dbCode))
		{
			sqlType = SqlType.SqlServer;
		}
		else if (KnowsDbCode.IsSqlite(dbCode))
		{
			sqlType = SqlType.SQLite;
		}
		else if (KnowsDbCode.IsPostgreSql(dbCode))
		{
			sqlType = SqlType.PostgreSql;
		}
		return new MergeHelper(sqlType);
	}
}
