using CMS.Unit.Connection.Models.Dtos.Apis.Executions;

namespace CMS.Unit.Connection.Repository.Abstractions.Apis;

public interface IApiInvokedLogWriter
{
	void Insert(ClientModeAPIHandleResult item);
}
