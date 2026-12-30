using System;

namespace GameLibrary;

[Flags]
public enum ConstructionProperty
{
	None = 0,
	BlocksMovement = 1,
	BlocksLOS = 2,
	BlocksVerticalLOS = 4
}
