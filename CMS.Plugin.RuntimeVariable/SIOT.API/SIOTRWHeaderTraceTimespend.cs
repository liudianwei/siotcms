using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace SIOT.API;

public sealed class SIOTRWHeaderTraceTimespend : IMessage<SIOTRWHeaderTraceTimespend>, IMessage, IEquatable<SIOTRWHeaderTraceTimespend>, IDeepCloneable<SIOTRWHeaderTraceTimespend>, IBufferMessage
{
	private static readonly MessageParser<SIOTRWHeaderTraceTimespend> _parser = new MessageParser<SIOTRWHeaderTraceTimespend>(() => new SIOTRWHeaderTraceTimespend());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "api" field.</summary>
	public const int ApiFieldNumber = 1;

	private int api_;

	/// <summary>Field number for the "control" field.</summary>
	public const int ControlFieldNumber = 2;

	private int control_;

	/// <summary>Field number for the "driver" field.</summary>
	public const int DriverFieldNumber = 3;

	private int driver_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTRWHeaderTraceTimespend> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotInterfaceReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Api
	{
		get
		{
			return api_;
		}
		set
		{
			api_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Control
	{
		get
		{
			return control_;
		}
		set
		{
			control_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Driver
	{
		get
		{
			return driver_;
		}
		set
		{
			driver_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTRWHeaderTraceTimespend()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTRWHeaderTraceTimespend(SIOTRWHeaderTraceTimespend other)
		: this()
	{
		api_ = other.api_;
		control_ = other.control_;
		driver_ = other.driver_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTRWHeaderTraceTimespend Clone()
	{
		return new SIOTRWHeaderTraceTimespend(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTRWHeaderTraceTimespend);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTRWHeaderTraceTimespend other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Api != other.Api)
		{
			return false;
		}
		if (Control != other.Control)
		{
			return false;
		}
		if (Driver != other.Driver)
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
		if (Api != 0)
		{
			num ^= Api.GetHashCode();
		}
		if (Control != 0)
		{
			num ^= Control.GetHashCode();
		}
		if (Driver != 0)
		{
			num ^= Driver.GetHashCode();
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
		if (Api != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Api);
		}
		if (Control != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Control);
		}
		if (Driver != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Driver);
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
		if (Api != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Api);
		}
		if (Control != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Control);
		}
		if (Driver != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Driver);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTRWHeaderTraceTimespend other)
	{
		if (other != null)
		{
			if (other.Api != 0)
			{
				Api = other.Api;
			}
			if (other.Control != 0)
			{
				Control = other.Control;
			}
			if (other.Driver != 0)
			{
				Driver = other.Driver;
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
			case 8u:
				Api = input.ReadInt32();
				break;
			case 16u:
				Control = input.ReadInt32();
				break;
			case 24u:
				Driver = input.ReadInt32();
				break;
			}
		}
	}
}
