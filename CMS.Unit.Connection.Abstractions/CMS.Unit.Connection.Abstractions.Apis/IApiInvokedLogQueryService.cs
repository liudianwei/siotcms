using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis.Executions;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IApiInvokedLogQueryService
{
	Task<List<ClientModeAPIHandleResult>> QueryAsync(string? method, bool? isSuccess, DateTime? beginTime, DateTime? endTime, string? keyword);
}
