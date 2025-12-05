using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GamingMonitor.Features.Joystick.Info;
using JoystickLibrary.JoystickControl.Helper;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class ButtonSetToDisablePicConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		DeviceHelper.ButtonType buttonType = DeviceHelper.ButtonType.None;
		try
		{
			string value = (string)values[0];
			ObservableCollection<ButtonInfo> observableCollection = (ObservableCollection<ButtonInfo>)values[1];
			int num = System.Convert.ToInt32(value);
			if (observableCollection.Count > num)
			{
				buttonType = DeviceHelper.GetButtonType(observableCollection[num].ButtonType);
			}
		}
		catch
		{
		}
		return buttonType switch
		{
			DeviceHelper.ButtonType.X => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_cross_x_disable.png"))), 
			DeviceHelper.ButtonType.A => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_a_disable.png"))), 
			DeviceHelper.ButtonType.B => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_b_disable.png"))), 
			DeviceHelper.ButtonType.Y => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_y__disable.png"))), 
			DeviceHelper.ButtonType.Up => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_up_disable.png"))), 
			DeviceHelper.ButtonType.Down => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_down_disable.png"))), 
			DeviceHelper.ButtonType.Left => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_left_disable.png"))), 
			DeviceHelper.ButtonType.Right => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_right_disable.png"))), 
			DeviceHelper.ButtonType.LB => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_lb_disable.png"))), 
			DeviceHelper.ButtonType.RB => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_rb_disable.png"))), 
			DeviceHelper.ButtonType.LT => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_lt_disable.png"))), 
			DeviceHelper.ButtonType.RT => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_name_rt_disable.png"))), 
			_ => (object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 
		};
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
