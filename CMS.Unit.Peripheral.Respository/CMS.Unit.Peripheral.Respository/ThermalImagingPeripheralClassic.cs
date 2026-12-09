namespace CMS.Unit.Peripheral.Respository;

public static class ThermalImagingPeripheralClassic
{
	public enum EventTypes
	{
		Basic = 0,
		AbnormalBehaviorRecognition = 1,
		IntelligentApplications = 2,
		ThermalImaging = 3,
		AI = 4,
		TransportationProducts = 5,
		AccessControlProducts = 6,
		AlarmProducts = 7,
		VideoIntercom = 8,
		Other = 999,
		Custom = 9999
	}

	public static string GetEventName(EventTypes types)
	{
		return types switch
		{
			EventTypes.Basic => "基础事件", 
			EventTypes.AbnormalBehaviorRecognition => "异常行为识别", 
			EventTypes.IntelligentApplications => "智能应用", 
			EventTypes.ThermalImaging => "热成像", 
			EventTypes.AI => "AI开放平台", 
			EventTypes.TransportationProducts => "交通产品", 
			EventTypes.AccessControlProducts => "门禁产品", 
			EventTypes.AlarmProducts => "报警产品", 
			EventTypes.VideoIntercom => "可视对讲", 
			EventTypes.Other => "其他", 
			EventTypes.Custom => "自定义", 
			_ => string.Empty, 
		};
	}
}
