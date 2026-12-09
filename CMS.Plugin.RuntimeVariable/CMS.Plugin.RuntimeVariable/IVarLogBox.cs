using System;
using CMS.Unit.Log.Models;

namespace CMS.Plugin.RuntimeVariable;

public interface IVarLogBox
{
	DeviceLogAddDTO CreateLog(string userName, string? writeValue, string? preValue, in DateTime time, string? page = null, string? component = null, string? @event = null);
}
