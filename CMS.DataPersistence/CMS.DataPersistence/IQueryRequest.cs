using System;

namespace CMS.DataPersistence;

public interface IQueryRequest : IReadOnlyQueryRequest
{
	new Type? Type { get; set; }

	new string? SetName { get; set; }

	new int? FieldCount { get; set; }
}
