using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace SIOT.API;

public sealed class SIOTWriteRequest : IMessage<SIOTWriteRequest>, IMessage, IEquatable<SIOTWriteRequest>, IDeepCloneable<SIOTWriteRequest>, IBufferMessage
{
	private static readonly MessageParser<SIOTWriteRequest> _parser = new MessageParser<SIOTWriteRequest>(() => new SIOTWriteRequest());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "traceId" field.</summary>
	public const int TraceIdFieldNumber = 1;

	private string traceId_ = "";

	/// <summary>Field number for the "tagDatas" field.</summary>
	public const int TagDatasFieldNumber = 2;

	private static readonly MapField<string, string>.Codec _map_tagDatas_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 18u);

	private readonly MapField<string, string> tagDatas_ = new MapField<string, string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTWriteRequest> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotInterfaceReflection.Descriptor.MessageTypes[0];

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
	public MapField<string, string> TagDatas => tagDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTWriteRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTWriteRequest(SIOTWriteRequest other)
		: this()
	{
		traceId_ = other.traceId_;
		tagDatas_ = other.tagDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTWriteRequest Clone()
	{
		return new SIOTWriteRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTWriteRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTWriteRequest other)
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
		if (!TagDatas.Equals(other.TagDatas))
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
		num ^= TagDatas.GetHashCode();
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
		tagDatas_.WriteTo(ref output, _map_tagDatas_codec);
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
		num += tagDatas_.CalculateSize(_map_tagDatas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTWriteRequest other)
	{
		if (other != null)
		{
			if (other.TraceId.Length != 0)
			{
				TraceId = other.TraceId;
			}
			tagDatas_.MergeFrom(other.tagDatas_);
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
				tagDatas_.AddEntriesFrom(ref input, _map_tagDatas_codec);
				break;
			}
		}
	}
}
