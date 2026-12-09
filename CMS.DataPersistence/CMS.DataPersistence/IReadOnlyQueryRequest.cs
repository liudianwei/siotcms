using System;

namespace CMS.DataPersistence;

public interface IReadOnlyQueryRequest
{
	Type? Type { get; }

	string? SetName { get; }

	int? FieldCount { get; }
}
