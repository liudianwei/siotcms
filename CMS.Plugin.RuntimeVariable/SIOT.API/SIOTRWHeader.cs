using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace SIOT.API;

public sealed class SIOTRWHeader : IMessage<SIOTRWHeader>, IMessage, IEquatable<SIOTRWHeader>, IDeepCloneable<SIOTRWHeader>, IBufferMessage
{
	private static readonly MessageParser<SIOTRWHeader> _parser = new MessageParser<SIOTRWHeader>(() => new SIOTRWHeader());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "code" field.</summary>
	public const int CodeFieldNumber = 1;

	private int code_;

	/// <summary>Field number for the "cur_module" field.</summary>
	public const int CurModuleFieldNumber = 2;

	private string curModule_ = "";

	/// <summary>Field number for the "msg" field.</summary>
	public const int MsgFieldNumber = 3;

	private string msg_ = "";

	/// <summary>Field number for the "timespend" field.</summary>
	public const int TimespendFieldNumber = 4;

	private int timespend_;

	/// <summary>Field number for the "tracelist" field.</summary>
	public const int TracelistFieldNumber = 5;

	private SIOTRWHeaderTrace tracelist_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTRWHeader> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotInterfaceReflection.Descriptor.MessageTypes[3];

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
	public string CurModule
	{
		get
		{
			return curModule_;
		}
		set
		{
			curModule_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public SIOTRWHeaderTrace Tracelist
	{
		get
		{
			return tracelist_;
		}
		set
		{
			tracelist_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTRWHeader()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTRWHeader(SIOTRWHeader other)
		: this()
	{
		code_ = other.code_;
		curModule_ = other.curModule_;
		msg_ = other.msg_;
		timespend_ = other.timespend_;
		tracelist_ = ((other.tracelist_ != null) ? other.tracelist_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTRWHeader Clone()
	{
		return new SIOTRWHeader(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTRWHeader);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTRWHeader other)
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
		if (CurModule != other.CurModule)
		{
			return false;
		}
		if (Msg != other.Msg)
		{
			return false;
		}
		if (Timespend != other.Timespend)
		{
			return false;
		}
		if (!object.Equals(Tracelist, other.Tracelist))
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
		if (CurModule.Length != 0)
		{
			num ^= CurModule.GetHashCode();
		}
		if (Msg.Length != 0)
		{
			num ^= Msg.GetHashCode();
		}
		if (Timespend != 0)
		{
			num ^= Timespend.GetHashCode();
		}
		if (tracelist_ != null)
		{
			num ^= Tracelist.GetHashCode();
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
		if (CurModule.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(CurModule);
		}
		if (Msg.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Msg);
		}
		if (Timespend != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Timespend);
		}
		if (tracelist_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(Tracelist);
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
		if (CurModule.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CurModule);
		}
		if (Msg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Msg);
		}
		if (Timespend != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Timespend);
		}
		if (tracelist_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Tracelist);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTRWHeader other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != 0)
		{
			Code = other.Code;
		}
		if (other.CurModule.Length != 0)
		{
			CurModule = other.CurModule;
		}
		if (other.Msg.Length != 0)
		{
			Msg = other.Msg;
		}
		if (other.Timespend != 0)
		{
			Timespend = other.Timespend;
		}
		if (other.tracelist_ != null)
		{
			if (tracelist_ == null)
			{
				Tracelist = new SIOTRWHeaderTrace();
			}
			Tracelist.MergeFrom(other.Tracelist);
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
				CurModule = input.ReadString();
				break;
			case 26u:
				Msg = input.ReadString();
				break;
			case 32u:
				Timespend = input.ReadInt32();
				break;
			case 42u:
				if (tracelist_ == null)
				{
					Tracelist = new SIOTRWHeaderTrace();
				}
				input.ReadMessage(Tracelist);
				break;
			}
		}
	}
}
