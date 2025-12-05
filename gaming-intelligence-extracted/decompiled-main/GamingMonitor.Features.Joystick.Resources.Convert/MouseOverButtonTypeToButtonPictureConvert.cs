using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using JoystickLibrary.JoystickControl.Helper;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class MouseOverButtonTypeToButtonPictureConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		int index = (int)value;
		return DeviceHelper.GetButtonType(index) switch
		{
			DeviceHelper.ButtonType.X => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_cross_x_over.png"))), 
			DeviceHelper.ButtonType.A => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_a_over.png"))), 
			DeviceHelper.ButtonType.B => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_b_over.png"))), 
			DeviceHelper.ButtonType.Y => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_y_over.png"))), 
			DeviceHelper.ButtonType.Up => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_up_over.png"))), 
			DeviceHelper.ButtonType.Down => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_down_over.png"))), 
			DeviceHelper.ButtonType.Left => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_left_over.png"))), 
			DeviceHelper.ButtonType.Right => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_right_over.png"))), 
			DeviceHelper.ButtonType.LB => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_lb_over.png"))), 
			DeviceHelper.ButtonType.RB => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_rb_over.png"))), 
			DeviceHelper.ButtonType.LT => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_lt_over.png"))), 
			DeviceHelper.ButtonType.RT => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/joystick_macro_key_btn_rt_over.png"))), 
			_ => (object)new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Images/Joystick_macro_key_btn_over.png"))), 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
