namespace CMS.Unit.Connection.Models;

public record TableItemField(string TableName, string TableAlias, string ColumnName, string DisplayName, string DataTypeName, string DatabaseTypeName, bool isValueType, bool IsAsterisk);
