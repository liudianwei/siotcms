using System.Collections.Generic;
using CMS.Unit.Connection.Models.Entities;

namespace CMS.Unit.Connection.Services.DatabaseConverter;

public interface IDatabaseConverter
{
	void ConvertInsertValues(List<DBTableField> fields, IDictionary<string, object?> values);

	void ConvertEntityValues(List<DBTableField> fields, IDictionary<string, object?> values);
}
