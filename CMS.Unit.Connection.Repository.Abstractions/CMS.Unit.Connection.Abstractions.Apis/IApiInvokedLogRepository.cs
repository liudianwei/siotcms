using System.Collections.Generic;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IApiInvokedLogRepository
{
	void Insert(List<string> cols, List<object[]> data);
}
