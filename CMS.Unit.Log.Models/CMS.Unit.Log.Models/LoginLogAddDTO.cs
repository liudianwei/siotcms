using System;
using CMS.RuntimeDb.Models.Enums;

namespace CMS.Unit.Log.Models;

public class LoginLogAddDTO
{
	public string UserName { get; set; }

	public LogType Type { get; set; }

	public DateTime RecordTime { get; set; }
}
