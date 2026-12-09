using System.Text.Json;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Framework.Variable;

public static class VariableConsts
{
	public const string VariableServiceKey = "var";

	public const string SubTunnelTypeTag = "SUB";

	public const string ServerDateSystemVariableName = "System_Date";

	public const string ServerTimeSystemVariableName = "System_Time";

	public const string ServerDateTimeSystemVariableName = "System_DateTime";

	public const string ServerShiftSystemVariableName = "System_Shift";

	public const string ServerShiftDateSystemVariableName = "System_ShiftDate";

	public const string ServerTunnelStateSystemVariableNamePrefix = "State";

	public const string ClientLoginUserSystemVariableName = "Client_LoginUser";

	public const string ClientLoginUserNameSystemVariableName = "Client_LoginUserName";

	public const string ClientLoginUserRoleSystemVariableName = "Client_LoginUserRole";

	public const string ClientLoginUserPhoneNumberSystemVariableName = "Client_LoginUserPhoneNumber";

	public const string ClientLoginUserEmailSystemVariableName = "Client_LoginUserEmail";

	public const string ClientLoginUserCardNumberSystemVariableName = "Client_LoginUserCardNumber";

	public const string ClientTypeSystemVariableName = "Client_Type";

	public const string ClientIpSystemVariableName = "Client_IP";

	public static readonly JsonSerializerOptions VariableConfigSerializerOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public static VariableInfo[] SystemTags => new VariableInfo[13]
	{
		GetServerSystemTag(1, "System_Date", VariableDataType.Date),
		GetServerSystemTag(2, "System_Time", VariableDataType.Time),
		GetServerSystemTag(3, "System_DateTime", VariableDataType.DateTime),
		GetServerSystemTag(4, "System_Shift", VariableDataType.String),
		GetServerSystemTag(5, "System_ShiftDate", VariableDataType.Date),
		GetClientSystemTag(-1, "Client_LoginUser", VariableDataType.String),
		GetClientSystemTag(-2, "Client_LoginUserRole", VariableDataType.String),
		GetClientSystemTag(-3, "Client_Type", VariableDataType.String),
		GetClientSystemTag(-4, "Client_IP", VariableDataType.String),
		GetClientSystemTag(-5, "Client_LoginUserName", VariableDataType.String),
		GetClientSystemTag(-6, "Client_LoginUserPhoneNumber", VariableDataType.String),
		GetClientSystemTag(-7, "Client_LoginUserEmail", VariableDataType.String),
		GetClientSystemTag(-8, "Client_LoginUserCardNumber", VariableDataType.String)
	};

	public static VariableInfo GetTunnelStateSystemTag(string tunnelName)
	{
		return GetSystemTag(0, "State_" + tunnelName, VariableDataType.Bool, GetTunnelStateSystemVariableDescriptionLanguageKey(), VariableScopeType.Server, ReadWriteMode.Read);
	}

	public static string[] GetTunnelStateSystemTagNames(string tunnelName)
	{
		return new string[2]
		{
			"State_" + tunnelName,
			tunnelName + "_State"
		};
	}

	public static string GetSystemVariableDescriptionLanguageKey(string descKey)
	{
		return "Variable:SysVarDesc:" + descKey;
	}

	public static string GetTunnelStateSystemVariableDescriptionLanguageKey()
	{
		return GetSystemVariableDescriptionLanguageKey("State");
	}

	private static VariableInfo GetServerSystemTag(int id, string name, VariableDataType dataType)
	{
		return GetSystemTag(id, name, dataType, GetSystemVariableDescriptionLanguageKey(name), VariableScopeType.Server, ReadWriteMode.Read);
	}

	private static VariableInfo GetClientSystemTag(int id, string name, VariableDataType dataType)
	{
		return GetSystemTag(id, name, dataType, GetSystemVariableDescriptionLanguageKey(name), VariableScopeType.Client, ReadWriteMode.Read);
	}

	public static VariableInfo GetSystemTag(int id, string name, VariableDataType dataType, string desc, VariableScopeType scopeType, ReadWriteMode readWriteMode)
	{
		return new VariableInfo
		{
			Id = id,
			Name = name,
			Type = VariableType.System,
			DataType = dataType,
			Config = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(new InnerVariableConfig
			{
				ScopeType = scopeType,
				InitType = InitValueType.None,
				ReadWriteMode = readWriteMode
			}, VariableConfigSerializerOptions)),
			ScopeType = scopeType,
			Description = desc
		};
	}
}
