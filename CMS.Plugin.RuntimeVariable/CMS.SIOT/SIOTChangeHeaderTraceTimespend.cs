using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace CMS.SIOT;

public sealed class SIOTChangeHeaderTraceTimespend : IMessage<SIOTChangeHeaderTraceTimespend>, IMessage, IEquatable<SIOTChangeHeaderTraceTimespend>, IDeepCloneable<SIOTChangeHeaderTraceTimespend>, IBufferMessage
{
	private static readonly MessageParser<SIOTChangeHeaderTraceTimespend> _parser = new MessageParser<SIOTChangeHeaderTraceTimespend>(() => new SIOTChangeHeaderTraceTimespend());

	private UnknownFieldSet _unknownFields;

	/// <summary>Field number for the "collect" field.</summary>
	public const int CollectFieldNumber = 1;

	private int collect_;

	/// <summary>Field number for the "collect_end" field.</summary>
	public const int CollectEndFieldNumber = 2;

	private long collectEnd_;

	/// <summary>Field number for the "collect_start" field.</summary>
	public const int CollectStartFieldNumber = 3;

	private long collectStart_;

	/// <summary>Field number for the "dirver" field.</summary>
	public const int DirverFieldNumber = 4;

	private int dirver_;

	/// <summary>Field number for the "proc" field.</summary>
	public const int ProcFieldNumber = 5;

	private int proc_;

	/// <summary>Field number for the "proc_end" field.</summary>
	public const int ProcEndFieldNumber = 6;

	private long procEnd_;

	/// <summary>Field number for the "proc_start" field.</summary>
	public const int ProcStartFieldNumber = 7;

	private long procStart_;

	/// <summary>Field number for the "report" field.</summary>
	public const int ReportFieldNumber = 8;

	private int report_;

	/// <summary>Field number for the "report_end" field.</summary>
	public const int ReportEndFieldNumber = 9;

	private long reportEnd_;

	/// <summary>Field number for the "report_start" field.</summary>
	public const int ReportStartFieldNumber = 10;

	private long reportStart_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SIOTChangeHeaderTraceTimespend> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SiotChannelReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Collect
	{
		get
		{
			return collect_;
		}
		set
		{
			collect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CollectEnd
	{
		get
		{
			return collectEnd_;
		}
		set
		{
			collectEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CollectStart
	{
		get
		{
			return collectStart_;
		}
		set
		{
			collectStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Dirver
	{
		get
		{
			return dirver_;
		}
		set
		{
			dirver_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Proc
	{
		get
		{
			return proc_;
		}
		set
		{
			proc_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ProcEnd
	{
		get
		{
			return procEnd_;
		}
		set
		{
			procEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ProcStart
	{
		get
		{
			return procStart_;
		}
		set
		{
			procStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Report
	{
		get
		{
			return report_;
		}
		set
		{
			report_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ReportEnd
	{
		get
		{
			return reportEnd_;
		}
		set
		{
			reportEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ReportStart
	{
		get
		{
			return reportStart_;
		}
		set
		{
			reportStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChangeHeaderTraceTimespend()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChangeHeaderTraceTimespend(SIOTChangeHeaderTraceTimespend other)
		: this()
	{
		collect_ = other.collect_;
		collectEnd_ = other.collectEnd_;
		collectStart_ = other.collectStart_;
		dirver_ = other.dirver_;
		proc_ = other.proc_;
		procEnd_ = other.procEnd_;
		procStart_ = other.procStart_;
		report_ = other.report_;
		reportEnd_ = other.reportEnd_;
		reportStart_ = other.reportStart_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SIOTChangeHeaderTraceTimespend Clone()
	{
		return new SIOTChangeHeaderTraceTimespend(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SIOTChangeHeaderTraceTimespend);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SIOTChangeHeaderTraceTimespend other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Collect != other.Collect)
		{
			return false;
		}
		if (CollectEnd != other.CollectEnd)
		{
			return false;
		}
		if (CollectStart != other.CollectStart)
		{
			return false;
		}
		if (Dirver != other.Dirver)
		{
			return false;
		}
		if (Proc != other.Proc)
		{
			return false;
		}
		if (ProcEnd != other.ProcEnd)
		{
			return false;
		}
		if (ProcStart != other.ProcStart)
		{
			return false;
		}
		if (Report != other.Report)
		{
			return false;
		}
		if (ReportEnd != other.ReportEnd)
		{
			return false;
		}
		if (ReportStart != other.ReportStart)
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
		if (Collect != 0)
		{
			num ^= Collect.GetHashCode();
		}
		if (CollectEnd != 0L)
		{
			num ^= CollectEnd.GetHashCode();
		}
		if (CollectStart != 0L)
		{
			num ^= CollectStart.GetHashCode();
		}
		if (Dirver != 0)
		{
			num ^= Dirver.GetHashCode();
		}
		if (Proc != 0)
		{
			num ^= Proc.GetHashCode();
		}
		if (ProcEnd != 0L)
		{
			num ^= ProcEnd.GetHashCode();
		}
		if (ProcStart != 0L)
		{
			num ^= ProcStart.GetHashCode();
		}
		if (Report != 0)
		{
			num ^= Report.GetHashCode();
		}
		if (ReportEnd != 0L)
		{
			num ^= ReportEnd.GetHashCode();
		}
		if (ReportStart != 0L)
		{
			num ^= ReportStart.GetHashCode();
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
		if (Collect != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Collect);
		}
		if (CollectEnd != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(CollectEnd);
		}
		if (CollectStart != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(CollectStart);
		}
		if (Dirver != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Dirver);
		}
		if (Proc != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(Proc);
		}
		if (ProcEnd != 0L)
		{
			output.WriteRawTag(48);
			output.WriteInt64(ProcEnd);
		}
		if (ProcStart != 0L)
		{
			output.WriteRawTag(56);
			output.WriteInt64(ProcStart);
		}
		if (Report != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(Report);
		}
		if (ReportEnd != 0L)
		{
			output.WriteRawTag(72);
			output.WriteInt64(ReportEnd);
		}
		if (ReportStart != 0L)
		{
			output.WriteRawTag(80);
			output.WriteInt64(ReportStart);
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
		if (Collect != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Collect);
		}
		if (CollectEnd != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CollectEnd);
		}
		if (CollectStart != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CollectStart);
		}
		if (Dirver != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dirver);
		}
		if (Proc != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Proc);
		}
		if (ProcEnd != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ProcEnd);
		}
		if (ProcStart != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ProcStart);
		}
		if (Report != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Report);
		}
		if (ReportEnd != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReportEnd);
		}
		if (ReportStart != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReportStart);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SIOTChangeHeaderTraceTimespend other)
	{
		if (other != null)
		{
			if (other.Collect != 0)
			{
				Collect = other.Collect;
			}
			if (other.CollectEnd != 0L)
			{
				CollectEnd = other.CollectEnd;
			}
			if (other.CollectStart != 0L)
			{
				CollectStart = other.CollectStart;
			}
			if (other.Dirver != 0)
			{
				Dirver = other.Dirver;
			}
			if (other.Proc != 0)
			{
				Proc = other.Proc;
			}
			if (other.ProcEnd != 0L)
			{
				ProcEnd = other.ProcEnd;
			}
			if (other.ProcStart != 0L)
			{
				ProcStart = other.ProcStart;
			}
			if (other.Report != 0)
			{
				Report = other.Report;
			}
			if (other.ReportEnd != 0L)
			{
				ReportEnd = other.ReportEnd;
			}
			if (other.ReportStart != 0L)
			{
				ReportStart = other.ReportStart;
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
				Collect = input.ReadInt32();
				break;
			case 16u:
				CollectEnd = input.ReadInt64();
				break;
			case 24u:
				CollectStart = input.ReadInt64();
				break;
			case 32u:
				Dirver = input.ReadInt32();
				break;
			case 40u:
				Proc = input.ReadInt32();
				break;
			case 48u:
				ProcEnd = input.ReadInt64();
				break;
			case 56u:
				ProcStart = input.ReadInt64();
				break;
			case 64u:
				Report = input.ReadInt32();
				break;
			case 72u:
				ReportEnd = input.ReadInt64();
				break;
			case 80u:
				ReportStart = input.ReadInt64();
				break;
			}
		}
	}
}
