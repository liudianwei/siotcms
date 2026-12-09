using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IParameterValueResolver
{
	Task<object?> ResolveRequestAsync(string expression);

	Task RecordResponseAsync(IReadOnlyDictionary<string, object?> responseValues);

	Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> RecordResponseAndReturnWriteResultAsync(IReadOnlyDictionary<string, object?> responseValues);
}
