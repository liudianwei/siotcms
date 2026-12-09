using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace SIOT.API;

public sealed class SIOTReadextRequest : IMessage<SIOTReadextRequest>, IMessage, IEquatable<SIOTReadextRequest>, IDeepCloneable<SIOTReadextRequest>, IBufferMessage
{
	private static readonly MessageParser<SIOTReadextRequest> _parser = new MessageParser<SIOTReadextRequest>(() => new SIOTReadextRequest());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "traceId" field.</summary>
	public const int TraceIdFieldNumber = 1;

	private string traceId_ = "";

	/// <summary>Field number for the "sessionid" field.</summary>
	public const int SessionidFieldNumber = 2;

	private string sessionid_ = "";

	/// <summary>Field number for the "tagNames" field.</summary>
	public const int TagNamesFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_tagNames_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> tagNames_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTReadextRequest> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotInterfaceReflection.Descriptor.MessageTypes[8];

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
	public RepeatedField<string> TagNames => tagNames_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadextRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadextRequest(SIOTReadextRequest other)
		: this()
	{
		traceId_ = other.traceId_;
		sessionid_ = other.sessionid_;
		tagNames_ = other.tagNames_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadextRequest Clone()
	{
		return new SIOTReadextRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTReadextRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTReadextRequest other)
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
		if (!tagNames_.Equals(other.tagNames_))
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
		num ^= tagNames_.GetHashCode();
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
		tagNames_.WriteTo(ref output, _repeated_tagNames_codec);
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
		num += tagNames_.CalculateSize(_repeated_tagNames_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTReadextRequest other)
	{
		if (other != null)
		{
			if (other.TraceId.Length != 0)
			{
				TraceId = other.TraceId;
			}
			if (other.Sessionid.Length != 0)
			{
				Sessionid = other.Sessionid;
			}
			tagNames_.Add(other.tagNames_);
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
			case 18u:
				Sessionid = input.ReadString();
				break;
			case 26u:
				tagNames_.AddEntriesFrom(ref input, _repeated_tagNames_codec);
				break;
			}
		}
	}
}
