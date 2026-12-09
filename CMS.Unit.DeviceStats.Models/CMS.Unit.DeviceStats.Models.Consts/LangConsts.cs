namespace CMS.Unit.DeviceStats.Models.Consts;

/// <summary>
/// 多语言常量
/// </summary>
public static class LangConsts
{
	private const string Root = "DeviceStats";

	private const string DeviceState = "DeviceStats:DeviceState";

	public const string DeviceStateValueMustBeInt = "DeviceStats:DeviceState:ValueMustBeInt";

	public const string DeviceStateValueMustBeUnique = "DeviceStats:DeviceState:ValueMustBeUnique";

	public const string DeviceStateNameMustBeUnique = "DeviceStats:DeviceState:StateMustBeUnique";

	public const string DeviceStateDeleteSystematic = "DeviceStats:DeviceState:CannotDeleteSystematic";

	public const string DeviceStateDeleteInUse = "DeviceStats:DeviceState:CannotDeleteInUse";

	private const string DeviceType = "DeviceStats:DeviceType";

	public const string DeviceTypeNameMustNotBeEmpty = "DeviceStats:DeviceType:NameMustNotBeEmpty";

	public const string DeviceTypeNameMustBeUnique = "DeviceStats:DeviceType:NameMustBeUnique";

	public const string DeviceTypeNotExists = "DeviceStats:DeviceType:NotExists";

	private const string DeviceTypeItem = "DeviceStats:DeviceTypeItem";

	public const string DeviceTypeItemNameMustNotBeEmpty = "DeviceStats:DeviceTypeItem:NameMustNotBeEmpty";

	public const string DeviceTypeItemNameMustBeUnique = "DeviceStats:DeviceTypeItem:NameMustBeUnique";

	public const string DeviceTypeItemTypeMustNotBeEmpty = "DeviceStats:DeviceTypeItem:TypeMustNotBeEmpty";

	private const string DeviceStatsInfo = "DeviceStats:DeviceStatsInfo";

	public const string DeviceStatsInfoLineNumber = "DeviceStats:DeviceStatsInfo:LineNumber";

	public const string DeviceStatsInfoNameMustNotBeEmpty = "DeviceStats:DeviceStatsInfo:NameMustNotBeEmpty";

	public const string DeviceStatsInfoNameMustBeUnique = "DeviceStats:DeviceStatsInfo:NameMustBeUnique";

	public const string DeviceStatsInfoStateMustNotBeEmpty = "DeviceStats:DeviceStatsInfo:StateMustNotBeEmpty";

	public const string DeviceStatsInfoOutputMustNotBeEmpty = "DeviceStats:DeviceStatsInfo:OutputMustNotBeEmpty";

	public const string DeviceStatsInfoDefectMustNotBeEmpty = "DeviceStats:DeviceStatsInfo:DefectMustNotBeEmpty";

	public const string DeviceStatsInfoCycleTimeMustNotBeEmpty = "DeviceStats:DeviceStatsInfo:CycleTimeMustNotBeEmpty";

	public const string DeviceStatsInfoPlanRunningTimeMustNotBeEmpty = "DeviceStats:DeviceStatsInfo:PlanRunningTimeMustNotBeEmpty";

	public const string DeviceStatsInfoPlanOutputMustNotBeEmpty = "DeviceStats:DeviceStatsInfo:PlanOutputMustNotBeEmpty";

	public const string DeviceStatsInfoColumnNotFound = "DeviceStats:DeviceStatsInfo:ColumnNotFound";

	private const string StateType = "DeviceStats:StateType";

	public const string StateTypeNameMustNotBeEmpty = "DeviceStats:StateType:NameMustNotBeEmpty";

	public const string StateTypeValueMustNotBeEmpty = "DeviceStats:StateType:ValueMustNotBeEmpty";

	public const string StateTypeNameMustBeUnique = "DeviceStats:StateType:NameMustBeUnique";

	public const string StateTypeValueMustBeUnique = "DeviceStats:StateType:ValueMustBeUnique";

	public const string StateTypeNotExists = "DeviceStats:StateType:NotExists";

	public const string StateTypeStateNotExists = "DeviceStats:StateType:StateNotExists";

	private const string StateReason = "DeviceStats:StateReason";

	private const string StateReasonField = "DeviceStats:StateReason:Fields";

	public const string StateReasonNameMustNotBeEmpty = "DeviceStats:StateReason:NameMustNotBeEmpty";

	public const string StateReasonNameMustBeUnique = "DeviceStats:StateReason:NameMustBeUnique";

	public const string StateReasonNotExists = "DeviceStats:StateReason:NotExists";

	public const string StateReasonFieldName = "DeviceStats:StateReason:Fields:Name";

	public const string StateReasonFieldType = "DeviceStats:StateReason:Fields:Type";

	public const string StateReasonStateConflict = "DeviceStats:StateReason:StateConflict";
}
