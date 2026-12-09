using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace CMS.SIOT;

/// <summary>
///             要cms给信息？
/// </summary>
public sealed class SIOTChannelResponse : IMessage<SIOTChannelResponse>, IMessage, IEquatable<SIOTChannelResponse>, IDeepCloneable<SIOTChannelResponse>, IBufferMessage
{
	private static readonly MessageParser<SIOTChannelResponse> _parser = new MessageParser<SIOTChannelResponse>(() => new SIOTChannelResponse());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "traceId" field.</summary>
	public const int TraceIdFieldNumber = 1;

	private string traceId_ = "";

	/// <summary>Field number for the "code" field.</summary>
	public const int CodeFieldNumber = 2;

	private SIOTChannelResponseCode code_;

	/// <summary>Field number for the "msg" field.</summary>
	public const int MsgFieldNumber = 3;

	private string msg_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTChannelResponse> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotChannelReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	/// <summary>
	///             cms接收完成后返回给siot的traceId
	/// </summary>
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TraceId
	{
		get
		{
			return traceId_;
		}
		set
		{
			traceId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChannelResponseCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Msg
	{
		get
		{
			return msg_;
		}
		set
		{
			msg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChannelResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChannelResponse(SIOTChannelResponse other)
		: this()
	{
		traceId_ = other.traceId_;
		code_ = other.code_;
		msg_ = other.msg_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChannelResponse Clone()
	{
		return new SIOTChannelResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTChannelResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTChannelResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TraceId != other.TraceId)
		{
			return false;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (Msg != other.Msg)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (TraceId.Length != 0)
		{
			num ^= TraceId.GetHashCode();
		}
		if (Code != SIOTChannelResponseCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (Msg.Length != 0)
		{
			num ^= Msg.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (TraceId.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(TraceId);
		}
		if (Code != SIOTChannelResponseCode.Success)
		{
			output.WriteRawTag(16);
			output.WriteEnum((int)Code);
		}
		if (Msg.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Msg);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (TraceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TraceId);
		}
		if (Code != SIOTChannelResponseCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (Msg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Msg);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTChannelResponse other)
	{
		if (other != null)
		{
			if (other.TraceId.Length != 0)
			{
				TraceId = other.TraceId;
			}
			if (other.Code != SIOTChannelResponseCode.Success)
			{
				Code = other.Code;
			}
			if (other.Msg.Length != 0)
			{
				Msg = other.Msg;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				TraceId = input.ReadString();
				break;
			case 16u:
				Code = (SIOTChannelResponseCode)input.ReadEnum();
				break;
			case 26u:
				Msg = input.ReadString();
				break;
			}
		}
	}
}
