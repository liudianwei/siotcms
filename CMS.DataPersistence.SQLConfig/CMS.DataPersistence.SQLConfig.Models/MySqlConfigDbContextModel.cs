using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CMS.DataPersistence.SQLConfig.Models;

public class MySqlConfigDbContextModel : ConfigDbContextModel
{
	public ServerVersion? ServerVersion { get; set; }

	public Action<MySqlDbContextOptionsBuilder>? OptionBuilder { get; set; }
}
