using System;

namespace CMS.Framework.Models;

public static class ExceptionReportExtension
{
	public static ExceptionReport CreateReport(this Exception ex)
	{
		return new ExceptionReport(ex);
	}
}
