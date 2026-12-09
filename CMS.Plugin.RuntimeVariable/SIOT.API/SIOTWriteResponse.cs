using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace SIOT.API;

public sealed class SIOTWriteResponse : IMessage<SIOTWriteResponse>, IMessage, IEquatable<SIOTWriteResponse>, IDeepCloneable<SIOTWriteResponse>, IBufferMessage
{
	private static readonly MessageParser<SIOTWriteResponse> _parser = new MessageParser<SIOTWriteResponse>(() => new SIOTWriteResponse());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "traceId" field.</summary>
	public const int TraceIdFieldNumber = 1;

	private string traceId_ = "";

	/// <summary>Field number for the "header" field.</summary>
	public const int HeaderFieldNumber = 2;

	private SIOTRWHeader header_;

	/// <summary>Field number for the "tagResults" field.</summary>
	public const int TagResultsFieldNumber = 3;

	private static readonly MapField<string, int>.Codec _map_tagResults_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<string, int> tagResults_ = new MapField<string, int>();

	/// <summary>Field number for the "code" field.</summary>
	public const int CodeFieldNumber = 4;

	private int code_;

	/// <summary>Field number for the "msg" field.</summary>
	public const int MsgFieldNumber = 5;

	private string msg_ = "";

	/// <summary>Field number for the "timestamp" field.</summary>
	public const int TimestampFieldNumber = 6;

	private string timestamp_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTWriteResponse> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotInterfaceReflection.Descriptor.MessageTypes[4];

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
	public MapField<string, int> TagResults => tagResults_;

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
	public SIOTWriteResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTWriteResponse(SIOTWriteResponse other)
		: this()
	{
		traceId_ = other.traceId_;
		header_ = ((other.header_ != null) ? other.header_.Clone() : null);
		tagResults_ = other.tagResults_.Clone();
		code_ = other.code_;
		msg_ = other.msg_;
		timestamp_ = other.timestamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTWriteResponse Clone()
	{
		return new SIOTWriteResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTWriteResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTWriteResponse other)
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
		if (!TagResults.Equals(other.TagResults))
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
		if (header_ != null)
		{
			num ^= Header.GetHashCode();
		}
		num ^= TagResults.GetHashCode();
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
		if (header_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Header);
		}
		tagResults_.WriteTo(ref output, _map_tagResults_codec);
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
		if (Timestamp.Length != 0)
		{
			output.WriteRawTag(50);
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
		if (header_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Header);
		}
		num += tagResults_.CalculateSize(_map_tagResults_codec);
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
	public void MergeFrom(SIOTWriteResponse other)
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
		tagResults_.MergeFrom(other.tagResults_);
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
				if (header_ == null)
				{
					Header = new SIOTRWHeader();
				}
				input.ReadMessage(Header);
				break;
			case 26u:
				tagResults_.AddEntriesFrom(ref input, _map_tagResults_codec);
				break;
			case 32u:
				Code = input.ReadInt32();
				break;
			case 42u:
				Msg = input.ReadString();
				break;
			case 50u:
				Timestamp = input.ReadString();
				break;
			}
		}
	}
}
