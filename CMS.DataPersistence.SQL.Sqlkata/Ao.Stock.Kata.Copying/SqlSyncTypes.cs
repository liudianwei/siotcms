using System;

namespace Ao.Stock.Kata.Copying;

[Flags]
public enum SqlSyncTypes
{
	Tables = 1,
	StoredProcedures = 2,
	Views = 4,
	Users = 8,
	Schemas = 0x10,
	All = Tables | StoredProcedures | Views | Users | Schemas
}
