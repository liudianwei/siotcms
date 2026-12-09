using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace CMS.SIOT;

public sealed class SIOTChangeHeaderTrace : IMessage<SIOTChangeHeaderTrace>, IMessage, IEquatable<SIOTChangeHeaderTrace>, IDeepCloneable<SIOTChangeHeaderTrace>, IBufferMessage
{
	private static readonly MessageParser<SIOTChangeHeaderTrace> _parser = new MessageParser<SIOTChangeHeaderTrace>(() => new SIOTChangeHeaderTrace());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "code" field.</summary>
	public const int CodeFieldNumber = 1;

	private int code_;

	/// <summary>Field number for the "module" field.</summary>
	public const int ModuleFieldNumber = 2;

	private string module_ = "";

	/// <summary>Field number for the "msg" field.</summary>
	public const int MsgFieldNumber = 3;

	private string msg_ = "";

	/// <summary>Field number for the "submodule_timespend" field.</summary>
	public const int SubmoduleTimespendFieldNumber = 4;

	private SIOTChangeHeaderTraceTimespend submoduleTimespend_;

	/// <summary>Field number for the "timespend" field.</summary>
	public const int TimespendFieldNumber = 5;

	private int timespend_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTChangeHeaderTrace> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotChannelReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public string Module
	{
		get
		{
			return module_;
		}
		set
		{
			module_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public SIOTChangeHeaderTraceTimespend SubmoduleTimespend
	{
		get
		{
			return submoduleTimespend_;
		}
		set
		{
			submoduleTimespend_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Timespend
	{
		get
		{
			return timespend_;
		}
		set
		{
			timespend_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChangeHeaderTrace()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChangeHeaderTrace(SIOTChangeHeaderTrace other)
		: this()
	{
		code_ = other.code_;
		module_ = other.module_;
		msg_ = other.msg_;
		submoduleTimespend_ = ((other.submoduleTimespend_ != null) ? other.submoduleTimespend_.Clone() : null);
		timespend_ = other.timespend_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChangeHeaderTrace Clone()
	{
		return new SIOTChangeHeaderTrace(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTChangeHeaderTrace);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTChangeHeaderTrace other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (Module != other.Module)
		{
			return false;
		}
		if (Msg != other.Msg)
		{
			return false;
		}
		if (!object.Equals(SubmoduleTimespend, other.SubmoduleTimespend))
		{
			return false;
		}
		if (Timespend != other.Timespend)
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
		if (Code != 0)
		{
			num ^= Code.GetHashCode();
		}
		if (Module.Length != 0)
		{
			num ^= Module.GetHashCode();
		}
		if (Msg.Length != 0)
		{
			num ^= Msg.GetHashCode();
		}
		if (submoduleTimespend_ != null)
		{
			num ^= SubmoduleTimespend.GetHashCode();
		}
		if (Timespend != 0)
		{
			num ^= Timespend.GetHashCode();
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
		if (Code != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Code);
		}
		if (Module.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Module);
		}
		if (Msg.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Msg);
		}
		if (submoduleTimespend_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(SubmoduleTimespend);
		}
		if (Timespend != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Timespend);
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
		if (Code != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Code);
		}
		if (Module.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Module);
		}
		if (Msg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Msg);
		}
		if (submoduleTimespend_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SubmoduleTimespend);
		}
		if (Timespend != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Timespend);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTChangeHeaderTrace other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != 0)
		{
			Code = other.Code;
		}
		if (other.Module.Length != 0)
		{
			Module = other.Module;
		}
		if (other.Msg.Length != 0)
		{
			Msg = other.Msg;
		}
		if (other.submoduleTimespend_ != null)
		{
			if (submoduleTimespend_ == null)
			{
				SubmoduleTimespend = new SIOTChangeHeaderTraceTimespend();
			}
			SubmoduleTimespend.MergeFrom(other.SubmoduleTimespend);
		}
		if (other.Timespend != 0)
		{
			Timespend = other.Timespend;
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
			case 8u:
				Code = input.ReadInt32();
				break;
			case 18u:
				Module = input.ReadString();
				break;
			case 26u:
				Msg = input.ReadString();
				break;
			case 34u:
				if (submoduleTimespend_ == null)
				{
					SubmoduleTimespend = new SIOTChangeHeaderTraceTimespend();
				}
				input.ReadMessage(SubmoduleTimespend);
				break;
			case 40u:
				Timespend = input.ReadInt32();
				break;
			}
		}
	}
}
