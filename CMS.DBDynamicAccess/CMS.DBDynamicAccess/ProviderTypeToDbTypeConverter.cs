using System;
using System.Collections.Generic;
using System.Data;
using CMS.DBDynamicAccess.Abstractions.Models;
using MySqlConnector;
using NpgsqlTypes;

namespace CMS.DBDynamicAccess;

public class ProviderTypeToDbTypeConverter
{
	private static Dictionary<MySqlDbType, string> ToMySqlTypeMap = new Dictionary<MySqlDbType, string>
	{
		{
			MySqlDbType.Bool,
			"tinyint(1)"
		},
		{
			MySqlDbType.Decimal,
			"decimal"
		},
		{
			MySqlDbType.Byte,
			"tinyint"
		},
		{
			MySqlDbType.Int16,
			"smallint"
		},
		{
			MySqlDbType.Int32,
			"int"
		},
		{
			MySqlDbType.Float,
			"float"
		},
		{
			MySqlDbType.Double,
			"double"
		},
		{
			MySqlDbType.Null,
			"NULL"
		},
		{
			MySqlDbType.Timestamp,
			"timestamp"
		},
		{
			MySqlDbType.Int64,
			"bigint"
		},
		{
			MySqlDbType.Int24,
			"mediumint"
		},
		{
			MySqlDbType.Date,
			"date"
		},
		{
			MySqlDbType.Time,
			"time"
		},
		{
			MySqlDbType.DateTime,
			"datetime"
		},
		{
			MySqlDbType.Year,
			"year"
		},
		{
			MySqlDbType.VarString,
			"varchar"
		},
		{
			MySqlDbType.Bit,
			"bit"
		},
		{
			MySqlDbType.JSON,
			"json"
		},
		{
			MySqlDbType.NewDecimal,
			"decimal"
		},
		{
			MySqlDbType.Enum,
			"enum"
		},
		{
			MySqlDbType.Set,
			"set"
		},
		{
			MySqlDbType.TinyBlob,
			"tinyblob"
		},
		{
			MySqlDbType.MediumBlob,
			"mediumblob"
		},
		{
			MySqlDbType.LongBlob,
			"longblob"
		},
		{
			MySqlDbType.Blob,
			"blob"
		},
		{
			MySqlDbType.VarChar,
			"varchar"
		},
		{
			MySqlDbType.String,
			"char"
		},
		{
			MySqlDbType.Geometry,
			"geometry"
		},
		{
			MySqlDbType.UByte,
			"tinyint unsigned"
		},
		{
			MySqlDbType.UInt16,
			"smallint unsigned"
		},
		{
			MySqlDbType.UInt32,
			"int unsigned"
		},
		{
			MySqlDbType.UInt64,
			"bigint unsigned"
		},
		{
			MySqlDbType.UInt24,
			"mediumint unsigned"
		},
		{
			MySqlDbType.Binary,
			"binary"
		},
		{
			MySqlDbType.VarBinary,
			"varbinary"
		},
		{
			MySqlDbType.TinyText,
			"tinytext"
		},
		{
			MySqlDbType.MediumText,
			"mediumtext"
		},
		{
			MySqlDbType.LongText,
			"longtext"
		},
		{
			MySqlDbType.Text,
			"text"
		},
		{
			MySqlDbType.Guid,
			"char(36)"
		}
	};

	private static Dictionary<NpgsqlDbType, string> ToPostgreSqlTypeMap = new Dictionary<NpgsqlDbType, string>
	{
		{
			NpgsqlDbType.Bigint,
			"bigint"
		},
		{
			NpgsqlDbType.Boolean,
			"boolean"
		},
		{
			NpgsqlDbType.Box,
			"box"
		},
		{
			NpgsqlDbType.Bytea,
			"bytea"
		},
		{
			NpgsqlDbType.Char,
			"char"
		},
		{
			NpgsqlDbType.Cidr,
			"cidr"
		},
		{
			NpgsqlDbType.Circle,
			"circle"
		},
		{
			NpgsqlDbType.Date,
			"date"
		},
		{
			NpgsqlDbType.Double,
			"double precision"
		},
		{
			NpgsqlDbType.Integer,
			"integer"
		},
		{
			NpgsqlDbType.Inet,
			"inet"
		},
		{
			NpgsqlDbType.Json,
			"json"
		},
		{
			NpgsqlDbType.Jsonb,
			"jsonb"
		},
		{
			NpgsqlDbType.Line,
			"line"
		},
		{
			NpgsqlDbType.MacAddr,
			"macaddr"
		},
		{
			NpgsqlDbType.Money,
			"money"
		},
		{
			NpgsqlDbType.Numeric,
			"numeric"
		},
		{
			NpgsqlDbType.Path,
			"path"
		},
		{
			NpgsqlDbType.Point,
			"point"
		},
		{
			NpgsqlDbType.Polygon,
			"polygon"
		},
		{
			NpgsqlDbType.Real,
			"real"
		},
		{
			NpgsqlDbType.Smallint,
			"smallint"
		},
		{
			NpgsqlDbType.Text,
			"text"
		},
		{
			NpgsqlDbType.Time,
			"time without time zone"
		},
		{
			NpgsqlDbType.Timestamp,
			"timestamp without time zone"
		},
		{
			NpgsqlDbType.TimestampTZ,
			"timestamp with time zone"
		},
		{
			NpgsqlDbType.TimeTZ,
			"time with time zone"
		},
		{
			NpgsqlDbType.Uuid,
			"uuid"
		},
		{
			NpgsqlDbType.Varbit,
			"bit varying"
		},
		{
			NpgsqlDbType.Varchar,
			"character varying"
		},
		{
			NpgsqlDbType.Xml,
			"xml"
		}
	};

	private static readonly Dictionary<SqlDbType, string> ToSqlServerTypeMap = new Dictionary<SqlDbType, string>
	{
		{
			SqlDbType.BigInt,
			"bigint"
		},
		{
			SqlDbType.Binary,
			"binary"
		},
		{
			SqlDbType.Bit,
			"bit"
		},
		{
			SqlDbType.Char,
			"char"
		},
		{
			SqlDbType.Date,
			"date"
		},
		{
			SqlDbType.DateTime,
			"datetime"
		},
		{
			SqlDbType.DateTime2,
			"datetime2"
		},
		{
			SqlDbType.DateTimeOffset,
			"datetimeoffset"
		},
		{
			SqlDbType.Decimal,
			"decimal"
		},
		{
			SqlDbType.Float,
			"float"
		},
		{
			SqlDbType.Image,
			"image"
		},
		{
			SqlDbType.Int,
			"int"
		},
		{
			SqlDbType.Money,
			"money"
		},
		{
			SqlDbType.NChar,
			"nchar"
		},
		{
			SqlDbType.NText,
			"ntext"
		},
		{
			SqlDbType.NVarChar,
			"nvarchar"
		},
		{
			SqlDbType.Real,
			"real"
		},
		{
			SqlDbType.SmallDateTime,
			"smalldatetime"
		},
		{
			SqlDbType.SmallInt,
			"smallint"
		},
		{
			SqlDbType.SmallMoney,
			"smallmoney"
		},
		{
			SqlDbType.Structured,
			"structured"
		},
		{
			SqlDbType.Text,
			"text"
		},
		{
			SqlDbType.Time,
			"time"
		},
		{
			SqlDbType.Timestamp,
			"timestamp"
		},
		{
			SqlDbType.TinyInt,
			"tinyint"
		},
		{
			SqlDbType.Udt,
			"udt"
		},
		{
			SqlDbType.UniqueIdentifier,
			"uniqueidentifier"
		},
		{
			SqlDbType.VarBinary,
			"varbinary"
		},
		{
			SqlDbType.VarChar,
			"varchar"
		},
		{
			SqlDbType.Variant,
			"sql_variant"
		},
		{
			SqlDbType.Xml,
			"xml"
		}
	};

	public static string GetDbType(string dataType, DynamicAccessDatabaseType databaseType)
	{
		int.TryParse(dataType, out var result);
		switch (databaseType)
		{
		case DynamicAccessDatabaseType.MySQL:
		{
			if (!ToMySqlTypeMap.TryGetValue((MySqlDbType)result, out string value3))
			{
				return string.Empty;
			}
			return value3;
		}
		case DynamicAccessDatabaseType.PostgreSql:
		{
			if (!ToPostgreSqlTypeMap.TryGetValue((NpgsqlDbType)result, out string value2))
			{
				return string.Empty;
			}
			return value2;
		}
		case DynamicAccessDatabaseType.SqlServer:
		{
			if (!ToSqlServerTypeMap.TryGetValue((SqlDbType)result, out string value))
			{
				return string.Empty;
			}
			return value;
		}
		case DynamicAccessDatabaseType.Sqlite:
			return dataType;
		default:
			throw new Exception("该类型数据库尚未实现类型转换");
		}
	}
}
