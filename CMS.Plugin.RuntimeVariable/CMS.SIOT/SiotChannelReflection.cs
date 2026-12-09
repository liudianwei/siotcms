using System;
using Google.Protobuf.Reflection;

namespace CMS.SIOT;

/// <summary>Holder for reflection information generated from Protos/siot_channel.proto</summary>
public static class SiotChannelReflection
{
	private static FileDescriptor descriptor;

	/// <summary>File descriptor for Protos/siot_channel.proto</summary>
	public static FileDescriptor Descriptor => descriptor;

	static SiotChannelReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChlQcm90b3Mvc2lvdF9jaGFubmVsLnByb3RvEghDTVMuU0lPVCJkChNTSU9U" + "Q2hhbm5lbFJlc3BvbnNlEg8KB3RyYWNlSWQYASABKAkSLwoEY29kZRgCIAEo" + "DjIhLkNNUy5TSU9ULlNJT1RDaGFubmVsUmVzcG9uc2VDb2RlEgsKA21zZxgD" + "IAEoCSKRAQoVU0lPVENoYW5nZVRhZ0RhdGFJdGVtEhEKBG5hbWUYASABKAlI" + "AIgBARIRCgRkYXRhGAIgASgJSAGIAQESNAoHcXVhbGl0eRgDIAEoDjIeLkNN" + "Uy5TSU9ULlNJT1RDaGFuZ2VUYWdRdWFsaXR5SAKIAQFCBwoFX25hbWVCBwoF" + "X2RhdGFCCgoIX3F1YWxpdHki2wEKHlNJT1RDaGFuZ2VIZWFkZXJUcmFjZVRp" + "bWVzcGVuZBIPCgdjb2xsZWN0GAEgASgFEhMKC2NvbGxlY3RfZW5kGAIgASgD" + "EhUKDWNvbGxlY3Rfc3RhcnQYAyABKAMSDgoGZGlydmVyGAQgASgFEgwKBHBy" + "b2MYBSABKAUSEAoIcHJvY19lbmQYBiABKAMSEgoKcHJvY19zdGFydBgHIAEo" + "AxIOCgZyZXBvcnQYCCABKAUSEgoKcmVwb3J0X2VuZBgJIAEoAxIUCgxyZXBv" + "cnRfc3RhcnQYCiABKAMinAEKFVNJT1RDaGFuZ2VIZWFkZXJUcmFjZRIMCgRj" + "b2RlGAEgASgFEg4KBm1vZHVsZRgCIAEoCRILCgNtc2cYAyABKAkSRQoTc3Vi" + "bW9kdWxlX3RpbWVzcGVuZBgEIAEoCzIoLkNNUy5TSU9ULlNJT1RDaGFuZ2VI" + "ZWFkZXJUcmFjZVRpbWVzcGVuZBIRCgl0aW1lc3BlbmQYBSABKAUiiAEKEFNJ" + "T1RDaGFuZ2VIZWFkZXISDAoEY29kZRgBIAEoBRISCgpjdXJfbW9kdWxlGAIg" + "ASgJEgsKA21zZxgDIAEoCRIRCgl0aW1lc3BlbmQYBCABKAUSMgoJdHJhY2Vs" + "aXN0GAUgASgLMh8uQ01TLlNJT1QuU0lPVENoYW5nZUhlYWRlclRyYWNlIpUB" + "ChFTSU9UQ2hhbmdlUmVxdWVzdBIwCgd0YWdEYXRhGAEgAygLMh8uQ01TLlNJ" + "T1QuU0lPVENoYW5nZVRhZ0RhdGFJdGVtEhEKCXRpbWVzdGFtcBgCIAEoCRIq" + "CgZoZWFkZXIYAyABKAsyGi5DTVMuU0lPVC5TSU9UQ2hhbmdlSGVhZGVyEg8K" + "B3RyYWNlSWQYBCABKAkqXAoXU0lPVENoYW5uZWxSZXNwb25zZUNvZGUSCwoH" + "U3VjY2VzcxAAEhQKEER1cGxpY2F0ZVRyYWNlSWQQARIRCg1SZXF1ZXN0Q2Fu" + "Y2VsEAISCwoGVW5rbm93EI9OKm4KFFNJT1RDaGFuZ2VUYWdRdWFsaXR5EggK" + "BEdvb2QQABIMCghOb3RFeGlzdBABEg0KCU5vdEZvcm1hdBACEhQKEERldmlj" + "ZURpc2Nvbm5lY3QQAxIJCgVPdGhlchAEEg4KCU5vdEluaXRlZBCPTjJYCgtT" + "SU9UQ2hhbm5lbBJJCgdDaGFuZ2VkEhsuQ01TLlNJT1QuU0lPVENoYW5nZVJl" + "cXVlc3QaHS5DTVMuU0lPVC5TSU9UQ2hhbm5lbFJlc3BvbnNlKAEwAWIGcHJv" + "dG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(new Type[2]
		{
			typeof(SIOTChannelResponseCode),
			typeof(SIOTChangeTagQuality)
		}, null, new GeneratedClrTypeInfo[6]
		{
			new GeneratedClrTypeInfo(typeof(SIOTChannelResponse), SIOTChannelResponse.Parser, new string[3] { "TraceId", "Code", "Msg" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTChangeTagDataItem), SIOTChangeTagDataItem.Parser, new string[3] { "Name", "Data", "Quality" }, new string[3] { "Name", "Data", "Quality" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTChangeHeaderTraceTimespend), SIOTChangeHeaderTraceTimespend.Parser, new string[10] { "Collect", "CollectEnd", "CollectStart", "Dirver", "Proc", "ProcEnd", "ProcStart", "Report", "ReportEnd", "ReportStart" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTChangeHeaderTrace), SIOTChangeHeaderTrace.Parser, new string[5] { "Code", "Module", "Msg", "SubmoduleTimespend", "Timespend" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTChangeHeader), SIOTChangeHeader.Parser, new string[5] { "Code", "CurModule", "Msg", "Timespend", "Tracelist" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTChangeRequest), SIOTChangeRequest.Parser, new string[4] { "TagData", "Timestamp", "Header", "TraceId" }, null, null, null, null)
		}));
	}
}
