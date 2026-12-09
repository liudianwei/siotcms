using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace SIOT.API;

public sealed class SIOTReadResponse : IMessage<SIOTReadResponse>, IMessage, IEquatable<SIOTReadResponse>, IDeepCloneable<SIOTReadResponse>, IBufferMessage
{
	private static readonly MessageParser<SIOTReadResponse> _parser = new MessageParser<SIOTReadResponse>(() => new SIOTReadResponse());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "traceId" field.</summary>
	public const int TraceIdFieldNumber = 1;

	private string traceId_ = "";

	/// <summary>Field number for the "header" field.</summary>
	public const int HeaderFieldNumber = 2;

	private SIOTRWHeader header_;

	/// <summary>Field number for the "tagData" field.</summary>
	public const int TagDataFieldNumber = 3;

	private static readonly FieldCodec<SIOTReadTagDataItem> _repeated_tagData_codec = FieldCodec.ForMessage(26u, SIOTReadTagDataItem.Parser);

	private readonly RepeatedField<SIOTReadTagDataItem> tagData_ = new RepeatedField<SIOTReadTagDataItem>();

	/// <summary>Field number for the "code" field.</summary>
	public const int CodeFieldNumber = 4;

	private int code_;

	/// <summary>Field number for the "msg" field.</summary>
	public const int MsgFieldNumber = 5;

	private string msg_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTReadResponse> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotInterfaceReflection.Descriptor.MessageTypes[7];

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
	public SIOTReadResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadResponse(SIOTReadResponse other)
		: this()
	{
		traceId_ = other.traceId_;
		header_ = ((other.header_ != null) ? other.header_.Clone() : null);
		tagData_ = other.tagData_.Clone();
		code_ = other.code_;
		msg_ = other.msg_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadResponse Clone()
	{
		return new SIOTReadResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTReadResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTReadResponse other)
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
		if (header_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Header);
		}
		tagData_.WriteTo(ref output, _repeated_tagData_codec);
		if (Code != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Code);
		}
		if (Msg.Length != 0)
		{
			output.WriteRawTag(42);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTReadResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TraceId.Length != 0)
		{
			TraceId = other.TraceId;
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
				if (header_ == null)
				{
					Header = new SIOTRWHeader();
				}
				input.ReadMessage(Header);
				break;
			case 26u:
				tagData_.AddEntriesFrom(ref input, _repeated_tagData_codec);
				break;
			case 32u:
				Code = input.ReadInt32();
				break;
			case 42u:
				Msg = input.ReadString();
				break;
			}
		}
	}
}
