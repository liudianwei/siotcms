using System;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CMS.DataPersistence.SQLConfig.Models;

public class SqlServerConfigDbContextModel : ConfigDbContextModel
{
	public Action<SqlServerDbContextOptionsBuilder>? OptionBuilder { get; set; }
}
