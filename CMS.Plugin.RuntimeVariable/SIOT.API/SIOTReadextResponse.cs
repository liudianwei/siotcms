using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace SIOT.API;

public sealed class SIOTReadextResponse : IMessage<SIOTReadextResponse>, IMessage, IEquatable<SIOTReadextResponse>, IDeepCloneable<SIOTReadextResponse>, IBufferMessage
{
	private static readonly MessageParser<SIOTReadextResponse> _parser = new MessageParser<SIOTReadextResponse>(() => new SIOTReadextResponse());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "traceId" field.</summary>
	public const int TraceIdFieldNumber = 1;

	private string traceId_ = "";

	/// <summary>Field number for the "sessionid" field.</summary>
	public const int SessionidFieldNumber = 2;

	private string sessionid_ = "";

	/// <summary>Field number for the "header" field.</summary>
	public const int HeaderFieldNumber = 3;

	private SIOTRWHeader header_;

	/// <summary>Field number for the "tagData" field.</summary>
	public const int TagDataFieldNumber = 4;

	private static readonly FieldCodec<SIOTReadTagDataItem> _repeated_tagData_codec = FieldCodec.ForMessage(34u, SIOTReadTagDataItem.Parser);

	private readonly RepeatedField<SIOTReadTagDataItem> tagData_ = new RepeatedField<SIOTReadTagDataItem>();

	/// <summary>Field number for the "code" field.</summary>
	public const int CodeFieldNumber = 5;

	private int code_;

	/// <summary>Field number for the "msg" field.</summary>
	public const int MsgFieldNumber = 6;

	private string msg_ = "";

	/// <summary>Field number for the "timestamp" field.</summary>
	public const int TimestampFieldNumber = 7;

	private string timestamp_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTReadextResponse> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotInterfaceReflection.Descriptor.MessageTypes[9];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public string Sessionid
	{
		get
		{
			return sessionid_;
		}
		set
		{
			sessionid_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTRWHeader Header
	{
		get
		{
			return header_;
		}
		set
		{
			header_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SIOTReadTagDataItem> TagData => tagData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Code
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
	public string Timestamp
	{
		get
		{
			return timestamp_;
		}
		set
		{
			timestamp_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadextResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadextResponse(SIOTReadextResponse other)
		: this()
	{
		traceId_ = other.traceId_;
		sessionid_ = other.sessionid_;
		header_ = ((other.header_ != null) ? other.header_.Clone() : null);
		tagData_ = other.tagData_.Clone();
		code_ = other.code_;
		msg_ = other.msg_;
		timestamp_ = other.timestamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadextResponse Clone()
	{
		return new SIOTReadextResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTReadextResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTReadextResponse other)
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
		if (Sessionid != other.Sessionid)
		{
			return false;
		}
		if (!object.Equals(Header, other.Header))
		{
			return false;
		}
		if (!tagData_.Equals(other.tagData_))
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
		if (Timestamp != other.Timestamp)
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
		if (Sessionid.Length != 0)
		{
			num ^= Sessionid.GetHashCode();
		}
		if (header_ != null)
		{
			num ^= Header.GetHashCode();
		}
		num ^= tagData_.GetHashCode();
		if (Code != 0)
		{
			num ^= Code.GetHashCode();
		}
		if (Msg.Length != 0)
		{
			num ^= Msg.GetHashCode();
		}
		if (Timestamp.Length != 0)
		{
			num ^= Timestamp.GetHashCode();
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
		if (Sessionid.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Sessionid);
		}
		if (header_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Header);
		}
		tagData_.WriteTo(ref output, _repeated_tagData_codec);
		if (Code != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Code);
		}
		if (Msg.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(Msg);
		}
		if (Timestamp.Length != 0)
		{
			output.WriteRawTag(58);
			output.WriteString(Timestamp);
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
		if (Sessionid.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Sessionid);
		}
		if (header_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Header);
		}
		num += tagData_.CalculateSize(_repeated_tagData_codec);
		if (Code != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Code);
		}
		if (Msg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Msg);
		}
		if (Timestamp.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Timestamp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTReadextResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TraceId.Length != 0)
		{
			TraceId = other.TraceId;
		}
		if (other.Sessionid.Length != 0)
		{
			Sessionid = other.Sessionid;
		}
		if (other.header_ != null)
		{
			if (header_ == null)
			{
				Header = new SIOTRWHeader();
			}
			Header.MergeFrom(other.Header);
		}
		tagData_.Add(other.tagData_);
		if (other.Code != 0)
		{
			Code = other.Code;
		}
		if (other.Msg.Length != 0)
		{
			Msg = other.Msg;
		}
		if (other.Timestamp.Length != 0)
		{
			Timestamp = other.Timestamp;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 18u:
				Sessionid = input.ReadString();
				break;
			case 26u:
				if (header_ == null)
				{
					Header = new SIOTRWHeader();
				}
				input.ReadMessage(Header);
				break;
			case 34u:
				tagData_.AddEntriesFrom(ref input, _repeated_tagData_codec);
				break;
			case 40u:
				Code = input.ReadInt32();
				break;
			case 50u:
				Msg = input.ReadString();
				break;
			case 58u:
				Timestamp = input.ReadString();
				break;
			}
		}
	}
}
