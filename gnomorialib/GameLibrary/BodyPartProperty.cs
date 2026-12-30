using System;

namespace GameLibrary;

[Flags]
public enum BodyPartProperty
{
	None = 0,
	Splinters = 1,
	HasBlood = 2,
	HasArtery = 4,
	Nauseates = 8
}
