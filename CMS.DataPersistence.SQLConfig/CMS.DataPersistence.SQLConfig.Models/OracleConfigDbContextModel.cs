using System;
using Oracle.EntityFrameworkCore.Infrastructure;

namespace CMS.DataPersistence.SQLConfig.Models;

public class OracleConfigDbContextModel : ConfigDbContextModel
{
	public Action<OracleDbContextOptionsBuilder>? OptionBuilder { get; set; }
}
