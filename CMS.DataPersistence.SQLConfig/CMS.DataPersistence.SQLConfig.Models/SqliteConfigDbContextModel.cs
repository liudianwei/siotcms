using System;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CMS.DataPersistence.SQLConfig.Models;

public class SqliteConfigDbContextModel : ConfigDbContextModel
{
	public Action<SqliteDbContextOptionsBuilder>? OptionBuilder { get; set; }
}
