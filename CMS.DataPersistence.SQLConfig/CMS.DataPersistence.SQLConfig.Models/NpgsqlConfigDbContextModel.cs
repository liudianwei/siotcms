using System;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace CMS.DataPersistence.SQLConfig.Models;

public class NpgsqlConfigDbContextModel : ConfigDbContextModel
{
	public Action<NpgsqlDbContextOptionsBuilder>? OptionBuilder { get; set; }
}
