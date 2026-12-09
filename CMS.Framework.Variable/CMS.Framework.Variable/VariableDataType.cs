using System;

namespace CMS.Framework.Variable;

[Flags]
public enum VariableDataType : uint
{
	None = 0u,
	Bool = 1u,
	SByte = 2u,
	Byte = 4u,
	Int16 = 8u,
	UInt16 = 0x10u,
	Int32 = 0x20u,
	UInt32 = 0x40u,
	Int64 = 0x80u,
	UInt64 = 0x100u,
	Float = 0x200u,
	Double = 0x400u,
	Date = 0x800u,
	Time = 0x1000u,
	DateTime = 0x2000u,
	String = 0x4000u,
	WString = 0x8000u,
	Text8 = 0x10000u,
	Text16 = 0x20000u,
	Timer = 0x40000u,
	Ascii = 0x80000u,
	BCD16 = 0x100000u,
	BCD32 = 0x200000u,
	DateAndTime = 0x400000u,
	S5Timer = 0x800000u,
	Array = 0x20000000u,
	Struct = 0x40000000u,
	Object = 0x80000000u,
	BoolTypes = Bool,
	IntegerTypes = SByte | Byte | Int16 | UInt16 | Int32 | UInt32 | Int64 | UInt64 | Timer | BCD16 | BCD32 | S5Timer,
	FloatTypes = Float | Double,
	DecimalTypes = IntegerTypes | FloatTypes | Bool,
	DecimalWithoutBoolTypes = 0xB407FEu,
	StringTypes = String | WString | Text8 | Text16 | Ascii,
	DateTimeTypes = Date | Time | DateTime | DateAndTime,
	ReferenceTypes = Array | Struct | Object,
	SaveAsLongTypes = 0xB400FFu,
	SaveAsULongTypes = UInt64,
	GeneralTypes = FloatTypes | Bool | SByte | Byte | Int16 | UInt16 | Int32 | UInt32 | Int64 | UInt64 | Date | Time | DateTime | String
}
