using System;

namespace CMS.Unit.DeviceStats.Models.Consts;

/// <summary>
/// 数据模块、字段相关常量
/// </summary>
public static class DataConsts
{
	public const string FieldId = "_id";

	public const string FieldDeviceName = "设备名称";

	public const string FieldOutput = "产量";

	public const string FieldDefect = "不良数";

	public const string FieldCycleTime = "理论节拍时间(s)";

	public const string FieldPlanRunningTime = "计划运行时间(min)";

	public const string FieldPlanOutput = "计划产量";

	public const string FieldRunningState = "运行状态";

	public const string FieldTimeUtilization = "时间利用率";

	public const string FieldPerformanceUtilization = "性能利用率";

	public const string FieldPassRate = "合格率";

	public const string FieldOee = "OEE";

	public const string FieldAchievingRate = "达成率";

	public const string FieldStartTime = "开始时间";

	public const string FieldEndTime = "结束时间";

	public const string FieldTotalPeriod = "累计时长(min)";

	public const string FieldDeviceState = "设备状态";

	public const string FieldShift = "班次";

	public const string FieldShiftDate = "班次日期";

	public const string FieldActualRunningTime = "实际运行时间(min)";

	public const string FieldGoodOutput = "良品数";

	public const string FieldRecordTime = "统计时间";

	public const string FieldTheoreticalOutput = "理论产量";

	public const string FieldStateType = "状态类别";

	public const string FieldStateReason = "状态原因";

	public const string FieldIsCurrentState = "是否当前状态";

	/// <summary>
	/// 状态时长变量后缀
	/// </summary>
	public const string StatePeriodSuffix = "时长";

	public static readonly Guid FolderId = Guid.Parse("cb275278-6eff-4831-840c-e28e20fd475f");

	public const string FolderName = "设备运行统计";

	public const string TablePeriodBaseName = "状态时长记录";

	public static readonly Guid TablePeriodBaseId = Guid.Parse("0a1dd788-5fe9-44a4-9cb6-6ed8f82c784a");

	public const string FIdPeriodBaseDevice = "a9243e3c-d015-4fb7-a8a6-fccd1e4cb1b1";

	public const string FIdPeriodBaseStartTime = "4d16aa1c-67c3-4a24-9c48-b42f221ac3e7";

	public const string FIdPeriodBaseEndTime = "6fa9b2ec-b40a-4cd9-8b6c-49ae79cecdb7";

	public const string FIdPeriodBaseTotalPeriod = "6aa556fb-fd14-469d-b0c6-029052ae64c2";

	public const string FIdPeriodBaseDeviceState = "0721b13a-cce9-4fe1-9c6e-2ea4be6a9402";

	public const string FIdStateType = "7e71b480-2bb6-4454-8126-cadee4cd4455";

	public const string FIdStateReason = "1c9b150f-201e-40a7-821d-239a6ba38686";

	public const string FIdPeriodBaseShift = "bb8d4bd1-efcc-44b7-a343-cdd9d710867e";

	public const string FIdPeriodBaseShiftDate = "a9c7941d-8138-4bc9-949d-2b4c185aabfb";

	public const string FIdPeriodIsCurrentState = "2d2c159b-7776-45cf-885b-31a4727087ca";

	public const string TableOeeBaseName = "OEE记录";

	public static readonly Guid TableOeeBaseId = Guid.Parse("6a9bc09b-acc4-48da-8fef-989df270b638");

	public const string FIdOeeBaseDevice = "4966d4f2-827a-41cd-b8cb-82001f1816d1";

	public const string FIdOeeBaseRecordTime = "0cdd20f5-b452-4f7c-aef7-c241ad27556e";

	public const string FIdOeeBaseOutput = "85463d49-3110-40f2-99cb-c95eadee74b9";

	public const string FIdOeeBaseGoodOutput = "c38b6378-3ae1-4a7c-8e51-27bb43c306c6";

	public const string FIdOeeBaseDefect = "e74f3767-3e31-4275-82dd-119bdc2d706d";

	public const string FIdOeeBaseActualRunningTime = "14771083-fb8a-4f49-990c-7b9b218da7c9";

	public const string FIdOeeBaseShift = "ec04279b-bea2-4684-9f9b-63045cc8127f";

	public const string FIdOeeBaseShiftDate = "86cae794-ee7c-4d1b-965c-0a36c1ab242a";

	public const string TablePeriodShiftName = "状态时长班次日统计";

	public static readonly Guid TablePeriodShiftId = Guid.Parse("d8db1a62-a7d5-4960-bd3a-b66bef0dcb6b");

	public const string FIdPeriodShiftDevice = "b7d99185-9532-436d-9fa9-47953017881e";

	public const string FIdPeriodShiftRecordTime = "23a1d821-c6c1-4c97-ae6c-538269be1414";

	public const string FIdPeriodShiftTotalPeriod = "13572294-d8f9-474d-9479-d2c7e8c0fa8a";

	public const string FIdPeriodShiftDeviceState = "d65d3f41-e8f4-4154-82e3-360c8834f493";

	public const string FIdPeriodShiftShift = "391646b6-1924-4504-ae86-776a4b4ee661";

	public const string FIdPeriodShiftShiftDate = "5f39d3e4-229c-4455-aeae-f0e1ef6c782f";

	public const string TableOeeShiftName = "OEE班次日统计";

	public static readonly Guid TableOeeShiftId = Guid.Parse("d3ab2d73-1473-4b91-9d5f-2388ee820cf7");

	public const string FIdOeeShiftDevice = "70228423-222c-42d1-9c0b-1da4e8aa6834";

	public const string FIdOeeShiftRecordTime = "e74c75df-e4d0-4dcf-9bb7-506a17ac4b4d";

	public const string FIdOeeShiftOutput = "86b03292-ce58-4c9a-8b40-6102f1b74714";

	public const string FIdOeeShiftGoodOutput = "4f73e6ac-93a5-4140-a5a9-8ac60d0c62e3";

	public const string FIdOeeShiftDefect = "6e8081fa-dba7-4058-b77a-05e2406dd468";

	public const string FIdOeeShiftActualRunningTime = "b4ec20e8-24d0-4176-8202-2b21050286f3";

	public const string FIdOeeShiftPlanRunningTime = "bb0c2906-c9d8-4589-9501-b6c2d7ab377b";

	public const string FIdOeeShiftPlanOutput = "67904b30-f2b3-4bc7-b154-f8e3972f82ad";

	public const string FIdOeeShiftTheoreticalOutput = "4987c15a-be3f-47a1-b935-32dfa52ca1e5";

	public const string FIdOeeShiftShift = "bf60820b-0856-48fa-9001-7424170016c6";

	public const string FIdOeeShiftShiftDate = "0a3716b4-3f10-45b3-ba59-d818636a4e8e";

	public const string FIdOeeShiftTimeUtilization = "584b0d6a-0e69-47e5-b6b2-1acddc85f72d";

	public const string FIdOeeShiftPerformanceUtilization = "3d8295dc-7b0f-4039-814d-b3c739d29720";

	public const string FIdOeeShiftPassRate = "b6fafb9e-a203-48e4-b211-350e064d2dfd";

	public const string FIdOeeShiftOee = "370c9064-b91f-4ee5-a851-64c4a97e1773";

	public const string FIdOeeShiftAchievingRate = "235213a8-1266-4c41-805b-02670e41c9e3";

	public const string TableOeeDateName = "OEE日统计";

	public static readonly Guid TableOeeDateId = Guid.Parse("377bd158-08af-456b-9c14-f8585cbd1048");

	public const string FIdOeeDateDevice = "30826287-de22-44ef-a497-dd000872130d";

	public const string FIdOeeDateRecordTime = "29ded2e2-6874-4860-8291-4c11739b5bf1";

	public const string FIdOeeDateOutput = "21663406-c939-4fa8-b9f3-749866768d85";

	public const string FIdOeeDateGoodOutput = "da46b409-8ea9-48c9-842f-0a3805a6f927";

	public const string FIdOeeDateDefect = "4ed3e3ab-8dd5-42ef-a186-c2ea4bfcc1f4";

	public const string FIdOeeDateActualRunningTime = "0d0551e1-c8eb-45f9-921b-631254e96c76";

	public const string FIdOeeDatePlanRunningTime = "7e06c543-2e79-417e-a921-a4fd5df4cfe6";

	public const string FIdOeeDatePlanOutput = "f9599fc8-a9a5-4db9-b7c3-0ede7a1e29f2";

	public const string FIdOeeDateTheoreticalOutput = "36cb9a8a-efd0-4c34-affc-a82e6038ff4c";

	public const string FIdOeeDateShiftDate = "60392bbd-01b8-4972-a886-9c16bcee13b4";

	public const string FIdOeeDateTimeUtilization = "636a17ba-21fc-41d5-82f0-2301cfa57e9a";

	public const string FIdOeeDatePerformanceUtilization = "b2009f4a-722b-42b3-8c16-6677136b5cf3";

	public const string FIdOeeDatePassRate = "673475aa-b717-4d99-a0df-f6c9a51acece";

	public const string FIdOeeDateOee = "8647708a-78a0-42f1-9b3d-331eeffcf7d8";

	public const string FIdOeeDateAchievingRate = "122ba91f-974d-4ce6-ae3e-c07ef8c66a16";
}
