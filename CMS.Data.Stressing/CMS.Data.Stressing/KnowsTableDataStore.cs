namespace CMS.Data.Stressing;

public static class KnowsTableDataStore
{
	public static class Basic
	{
		public const string HistoryId = "history";

		public const string DataId = "data";

		public const string AlarmId = "alarm";

		public const string VarId = "var";
	}

	public static class Runtime
	{
		public static class Curve
		{
			public const string Root = "curve_root";

			public const string CurveConfig = "curve_config";

			public const string CurveRecord = "curve_record";
		}

		public static class Auth
		{
			public const string Root = "user_root";

			public const string UserConfig = "user_config";

			public const string RoleConfig = "role_config";

			public const string OrganizationConfig = "organization_config";
		}

		public static class Log
		{
			public const string Root = "device_root";

			public const string DeviceLog = "device_log";

			public const string LoginLog = "login_log";

			public const string ModuleLog = "module_log";
		}

		public static class Formula
		{
			public const string Root = "formula";
		}

		public const string Shift = "shift";
	}
}
