using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class DeviceEventArgs : EventArgs
{
	public PreparingDeviceSettingsEventArgs DeviceSettings = null;

	public DeviceEventArgs()
	{
	}

	public DeviceEventArgs(PreparingDeviceSettingsEventArgs deviceSettings)
	{
		DeviceSettings = deviceSettings;
	}
}
