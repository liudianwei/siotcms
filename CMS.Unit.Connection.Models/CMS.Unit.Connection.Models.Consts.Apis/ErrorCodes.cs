namespace CMS.Unit.Connection.Models.Consts.Apis;

/// <summary>
/// 错误提示信息的常量定义
/// </summary>
public static class ErrorCodes
{
	public const string EntityNotFound = "InterconnectionConfig:EntityNotFound";

	public const string MoveSameSourceReference = "InterconnectionConfig:MoveSameSourceReference";

	public const string MoveCircularReference = "InterconnectionConfig:MoveCircularReference";

	public const string ServiceConfigNameExists = "InterconnectionConfig:ApiServiceConfig:NameExists";

	public const string ServiceConnectingFailed = "InterconnectionConfig:ApiServiceConfig:ConnectingFailed";

	public const string GlobalDataTypeNotSupport = "InterconnectionConfig:GlobalParameter:DataTypeNotSupport";

	public const string GlobalPositionNotSupport = "InterconnectionConfig:GlobalParameter:PositionNotSupport";

	public const string ApiNameExists = "InterconnectionConfig:ApiConfig:NameExists";

	public const string ApiNameRequired = "InterconnectionConfig:ApiConfig:NameRequired";

	public const string ApiEmptyRow = "InterconnectionConfig:ApiConfig:EmptyRow";

	public const string ParameterDataTypeNotSupport = "InterconnectionConfig:ApiParameter:DataTypeNotSupport";

	public const string ParameterParentNotMatch = "InterconnectionConfig:ApiParameter:ParentNotMatch";

	public const string ParameterChildrenExists = "InterconnectionConfig:ApiParameter:ChildrenExists";

	public const string ParameterWrongJson = "InterconnectionConfig:ApiParameter:WrongJson";

	public const string ParameterWrongXml = "InterconnectionConfig:ApiParameter:WrongXml";

	public const string ParameterWrongRoot = "InterconnectionConfig:ApiParameter:WrongRoot";

	public const string ParameterRawCount = "InterconnectionConfig:ApiParameter:RawCount";

	public const string ParameterJsonEmpty = "InterconnectionConfig:ApiParameter:JsonEmpty";
}
