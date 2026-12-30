using System;

namespace Game;

[Flags]
public enum BodySectionStatus
{
	Good = 0,
	Destroyed = 1,
	Missing = 2,
	Bleeding = 4,
	StruckArtery = 8,
	InternalBleeding = 0x10,
	Artificial = 0x20
}
