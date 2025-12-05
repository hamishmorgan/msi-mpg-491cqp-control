using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GamingMonitor.Features.Joystick.Info;
using JoystickLibrary.JoystickControl.Helper;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class DeviceTypeToDevicePictureConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		JoystickDeviceInfo joystickDeviceInfo = (JoystickDeviceInfo)value;
		if (joystickDeviceInfo != null)
		{
			if (DeviceHelper.GetDeviceType(joystickDeviceInfo.HardwareID) != DeviceHelper.JoystickType.PS4)
			{
				return (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/Joystick_pic_show_osd_main_menu_for_xbox_msi.png")));
			}
			return (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/Joystick_pic_show_osd_main_menu_for_ps.png")));
		}
		return (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/Joystick_pic_show_osd_main_menu_for_xbox_msi.png")));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
