using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace SIOT.API;

public sealed class SIOTReadTagDataItem : IMessage<SIOTReadTagDataItem>, IMessage, IEquatable<SIOTReadTagDataItem>, IDeepCloneable<SIOTReadTagDataItem>, IBufferMessage
{
	private static readonly MessageParser<SIOTReadTagDataItem> _parser = new MessageParser<SIOTReadTagDataItem>(() => new SIOTReadTagDataItem());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	/// <summary>Field number for the "name" field.</summary>
	public const int NameFieldNumber = 1;

	private static readonly string NameDefaultValue = "";

	private string name_;

	/// <summary>Field number for the "data" field.</summary>
	public const int DataFieldNumber = 2;

	private static readonly string DataDefaultValue = "";

	private string data_;

	/// <summary>Field number for the "quality" field.</summary>
	public const int QualityFieldNumber = 3;

	private static readonly int QualityDefaultValue = 0;

	private int quality_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTReadTagDataItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotInterfaceReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_ ?? NameDefaultValue;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	/// <summary>Gets whether the "name" field is set</summary>
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName => name_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Data
	{
		get
		{
			return data_ ?? DataDefaultValue;
		}
		set
		{
			data_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	/// <summary>Gets whether the "data" field is set</summary>
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasData => data_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Quality
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return quality_;
			}
			return QualityDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			quality_ = value;
		}
	}

	/// <summary>Gets whether the "quality" field is set</summary>
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuality => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadTagDataItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadTagDataItem(SIOTReadTagDataItem other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		name_ = other.name_;
		data_ = other.data_;
		quality_ = other.quality_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTReadTagDataItem Clone()
	{
		return new SIOTReadTagDataItem(this);
	}

	/// <summary>Clears the value of the "name" field</summary>
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName()
	{
		name_ = null;
	}

	/// <summary>Clears the value of the "data" field</summary>
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		data_ = null;
	}

	/// <summary>Clears the value of the "quality" field</summary>
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuality()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTReadTagDataItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTReadTagDataItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (Data != other.Data)
		{
			return false;
		}
		if (Quality != other.Quality)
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
		if (HasName)
		{
			num ^= Name.GetHashCode();
		}
		if (HasData)
		{
			num ^= Data.GetHashCode();
		}
		if (HasQuality)
		{
			num ^= Quality.GetHashCode();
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
		if (HasName)
		{
			output.WriteRawTag(10);
			output.WriteString(Name);
		}
		if (HasData)
		{
			output.WriteRawTag(18);
			output.WriteString(Data);
		}
		if (HasQuality)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Quality);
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
		if (HasName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HasData)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Data);
		}
		if (HasQuality)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Quality);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTReadTagDataItem other)
	{
		if (other != null)
		{
			if (other.HasName)
			{
				Name = other.Name;
			}
			if (other.HasData)
			{
				Data = other.Data;
			}
			if (other.HasQuality)
			{
				Quality = other.Quality;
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
				Name = input.ReadString();
				break;
			case 18u:
				Data = input.ReadString();
				break;
			case 24u:
				Quality = input.ReadInt32();
				break;
			}
		}
	}
}
