using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace CMS.SIOT;

public sealed class SIOTChangeRequest : IMessage<SIOTChangeRequest>, IMessage, IEquatable<SIOTChangeRequest>, IDeepCloneable<SIOTChangeRequest>, IBufferMessage
{
	private static readonly MessageParser<SIOTChangeRequest> _parser = new MessageParser<SIOTChangeRequest>(() => new SIOTChangeRequest());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "tagData" field.</summary>
	public const int TagDataFieldNumber = 1;

	private static readonly FieldCodec<SIOTChangeTagDataItem> _repeated_tagData_codec = FieldCodec.ForMessage(10u, SIOTChangeTagDataItem.Parser);

	private readonly RepeatedField<SIOTChangeTagDataItem> tagData_ = new RepeatedField<SIOTChangeTagDataItem>();

	/// <summary>Field number for the "timestamp" field.</summary>
	public const int TimestampFieldNumber = 2;

	private string timestamp_ = "";

	/// <summary>Field number for the "header" field.</summary>
	public const int HeaderFieldNumber = 3;

	private SIOTChangeHeader header_;

	/// <summary>Field number for the "traceId" field.</summary>
	public const int TraceIdFieldNumber = 4;

	private string traceId_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTChangeRequest> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotChannelReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SIOTChangeTagDataItem> TagData => tagData_;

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
	public SIOTChangeHeader Header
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

	/// <summary>
	///             traceId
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
	public SIOTChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChangeRequest(SIOTChangeRequest other)
		: this()
	{
		tagData_ = other.tagData_.Clone();
		timestamp_ = other.timestamp_;
		header_ = ((other.header_ != null) ? other.header_.Clone() : null);
		traceId_ = other.traceId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChangeRequest Clone()
	{
		return new SIOTChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTChangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!tagData_.Equals(other.tagData_))
		{
			return false;
		}
		if (Timestamp != other.Timestamp)
		{
			return false;
		}
		if (!object.Equals(Header, other.Header))
		{
			return false;
		}
		if (TraceId != other.TraceId)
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
		num ^= tagData_.GetHashCode();
		if (Timestamp.Length != 0)
		{
			num ^= Timestamp.GetHashCode();
		}
		if (header_ != null)
		{
			num ^= Header.GetHashCode();
		}
		if (TraceId.Length != 0)
		{
			num ^= TraceId.GetHashCode();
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
		tagData_.WriteTo(ref output, _repeated_tagData_codec);
		if (Timestamp.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Timestamp);
		}
		if (header_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Header);
		}
		if (TraceId.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(TraceId);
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
		num += tagData_.CalculateSize(_repeated_tagData_codec);
		if (Timestamp.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Timestamp);
		}
		if (header_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Header);
		}
		if (TraceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TraceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTChangeRequest other)
	{
		if (other == null)
		{
			return;
		}
		tagData_.Add(other.tagData_);
		if (other.Timestamp.Length != 0)
		{
			Timestamp = other.Timestamp;
		}
		if (other.header_ != null)
		{
			if (header_ == null)
			{
				Header = new SIOTChangeHeader();
			}
			Header.MergeFrom(other.Header);
		}
		if (other.TraceId.Length != 0)
		{
			TraceId = other.TraceId;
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
				tagData_.AddEntriesFrom(ref input, _repeated_tagData_codec);
				break;
			case 18u:
				Timestamp = input.ReadString();
				break;
			case 26u:
				if (header_ == null)
				{
					Header = new SIOTChangeHeader();
				}
				input.ReadMessage(Header);
				break;
			case 34u:
				TraceId = input.ReadString();
				break;
			}
		}
	}
}
