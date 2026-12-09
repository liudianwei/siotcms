using System;
using Google.Protobuf.Reflection;

namespace SIOT.API;

/// <summary>Holder for reflection information generated from Protos/siot_interface.proto</summary>
public static class SiotInterfaceReflection
{
	private static FileDescriptor descriptor;

	/// <summary>File descriptor for Protos/siot_interface.proto</summary>
	public static FileDescriptor Descriptor => descriptor;

	static SiotInterfaceReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChtQcm90b3Mvc2lvdF9pbnRlcmZhY2UucHJvdG8SCFNJT1QuQVBJIpABChBT" + "SU9UV3JpdGVSZXF1ZXN0Eg8KB3RyYWNlSWQYASABKAkSOgoIdGFnRGF0YXMY" + "AiADKAsyKC5TSU9ULkFQSS5TSU9UV3JpdGVSZXF1ZXN0LlRhZ0RhdGFzRW50" + "cnkaLwoNVGFnRGF0YXNFbnRyeRILCgNrZXkYASABKAkSDQoFdmFsdWUYAiAB" + "KAk6AjgBIkoKGlNJT1RSV0hlYWRlclRyYWNlVGltZXNwZW5kEgsKA2FwaRgB" + "IAEoBRIPCgdjb250cm9sGAIgASgFEg4KBmRyaXZlchgDIAEoBSKUAQoRU0lP" + "VFJXSGVhZGVyVHJhY2USDAoEY29kZRgBIAEoBRIOCgZtb2R1bGUYAiABKAkS" + "CwoDbXNnGAMgASgJEkEKE3N1Ym1vZHVsZV90aW1lc3BlbmQYBCABKAsyJC5T" + "SU9ULkFQSS5TSU9UUldIZWFkZXJUcmFjZVRpbWVzcGVuZBIRCgl0aW1lc3Bl" + "bmQYBSABKAUigAEKDFNJT1RSV0hlYWRlchIMCgRjb2RlGAEgASgFEhIKCmN1" + "cl9tb2R1bGUYAiABKAkSCwoDbXNnGAMgASgJEhEKCXRpbWVzcGVuZBgEIAEo" + "BRIuCgl0cmFjZWxpc3QYBSABKAsyGy5TSU9ULkFQSS5TSU9UUldIZWFkZXJU" + "cmFjZSLuAQoRU0lPVFdyaXRlUmVzcG9uc2USDwoHdHJhY2VJZBgBIAEoCRIm" + "CgZoZWFkZXIYAiABKAsyFi5TSU9ULkFQSS5TSU9UUldIZWFkZXISPwoKdGFn" + "UmVzdWx0cxgDIAMoCzIrLlNJT1QuQVBJLlNJT1RXcml0ZVJlc3BvbnNlLlRh" + "Z1Jlc3VsdHNFbnRyeRIMCgRjb2RlGAQgASgFEgsKA21zZxgFIAEoCRIRCgl0" + "aW1lc3RhbXAYBiABKAkaMQoPVGFnUmVzdWx0c0VudHJ5EgsKA2tleRgBIAEo" + "CRINCgV2YWx1ZRgCIAEoBToCOAEiNAoPU0lPVFJlYWRSZXF1ZXN0Eg8KB3Ry" + "YWNlSWQYASABKAkSEAoIdGFnTmFtZXMYAiADKAkibwoTU0lPVFJlYWRUYWdE" + "YXRhSXRlbRIRCgRuYW1lGAEgASgJSACIAQESEQoEZGF0YRgCIAEoCUgBiAEB" + "EhQKB3F1YWxpdHkYAyABKAVIAogBAUIHCgVfbmFtZUIHCgVfZGF0YUIKCghf" + "cXVhbGl0eSKWAQoQU0lPVFJlYWRSZXNwb25zZRIPCgd0cmFjZUlkGAEgASgJ" + "EiYKBmhlYWRlchgCIAEoCzIWLlNJT1QuQVBJLlNJT1RSV0hlYWRlchIuCgd0" + "YWdEYXRhGAMgAygLMh0uU0lPVC5BUEkuU0lPVFJlYWRUYWdEYXRhSXRlbRIM" + "CgRjb2RlGAQgASgFEgsKA21zZxgFIAEoCSJKChJTSU9UUmVhZGV4dFJlcXVl" + "c3QSDwoHdHJhY2VJZBgBIAEoCRIRCglzZXNzaW9uaWQYAiABKAkSEAoIdGFn" + "TmFtZXMYAyADKAkivwEKE1NJT1RSZWFkZXh0UmVzcG9uc2USDwoHdHJhY2VJ" + "ZBgBIAEoCRIRCglzZXNzaW9uaWQYAiABKAkSJgoGaGVhZGVyGAMgASgLMhYu" + "U0lPVC5BUEkuU0lPVFJXSGVhZGVyEi4KB3RhZ0RhdGEYBCADKAsyHS5TSU9U" + "LkFQSS5TSU9UUmVhZFRhZ0RhdGFJdGVtEgwKBGNvZGUYBSABKAUSCwoDbXNn" + "GAYgASgJEhEKCXRpbWVzdGFtcBgHIAEoCTLkAQoNU0lPVEludGVyZmFjZRJB" + "CgRSZWFkEhkuU0lPVC5BUEkuU0lPVFJlYWRSZXF1ZXN0GhouU0lPVC5BUEku" + "U0lPVFJlYWRSZXNwb25zZSgBMAESSgoHUmVhZGV4dBIcLlNJT1QuQVBJLlNJ" + "T1RSZWFkZXh0UmVxdWVzdBodLlNJT1QuQVBJLlNJT1RSZWFkZXh0UmVzcG9u" + "c2UoATABEkQKBVdyaXRlEhouU0lPVC5BUEkuU0lPVFdyaXRlUmVxdWVzdBob" + "LlNJT1QuQVBJLlNJT1RXcml0ZVJlc3BvbnNlKAEwAWIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[10]
		{
			new GeneratedClrTypeInfo(typeof(SIOTWriteRequest), SIOTWriteRequest.Parser, new string[2] { "TraceId", "TagDatas" }, null, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SIOTRWHeaderTraceTimespend), SIOTRWHeaderTraceTimespend.Parser, new string[3] { "Api", "Control", "Driver" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTRWHeaderTrace), SIOTRWHeaderTrace.Parser, new string[5] { "Code", "Module", "Msg", "SubmoduleTimespend", "Timespend" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTRWHeader), SIOTRWHeader.Parser, new string[5] { "Code", "CurModule", "Msg", "Timespend", "Tracelist" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTWriteResponse), SIOTWriteResponse.Parser, new string[6] { "TraceId", "Header", "TagResults", "Code", "Msg", "Timestamp" }, null, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(SIOTReadRequest), SIOTReadRequest.Parser, new string[2] { "TraceId", "TagNames" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTReadTagDataItem), SIOTReadTagDataItem.Parser, new string[3] { "Name", "Data", "Quality" }, new string[3] { "Name", "Data", "Quality" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTReadResponse), SIOTReadResponse.Parser, new string[5] { "TraceId", "Header", "TagData", "Code", "Msg" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTReadextRequest), SIOTReadextRequest.Parser, new string[3] { "TraceId", "Sessionid", "TagNames" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(SIOTReadextResponse), SIOTReadextResponse.Parser, new string[7] { "TraceId", "Sessionid", "Header", "TagData", "Code", "Msg", "Timestamp" }, null, null, null, null)
		}));
	}
}
