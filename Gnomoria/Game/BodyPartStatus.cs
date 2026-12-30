using System;

namespace Game;

[Flags]
public enum BodyPartStatus
{
	Good = 0,
	Disabled = 1,
	Missing = 2,
	ExposesContainedParts = 4,
	Bleeding = 8,
	StruckArtery = 0x10,
	Poisoned = 0x20,
	Severed = 0x40
}
