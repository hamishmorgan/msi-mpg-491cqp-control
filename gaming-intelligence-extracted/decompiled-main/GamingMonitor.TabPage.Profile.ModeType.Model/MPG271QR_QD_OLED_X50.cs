namespace GamingMonitor.TabPage.Profile.ModeType.Model;

public class MPG271QR_QD_OLED_X50
{
	public static PageFactory.ModeType ConvertUARTToMode(byte value)
	{
		return (int)value switch
		{
			49 => PageFactory.ModeType.User, 
			50 => PageFactory.ModeType.PremiumColor, 
			51 => PageFactory.ModeType.FPS, 
			52 => PageFactory.ModeType.Racing, 
			53 => PageFactory.ModeType.RTS, 
			54 => PageFactory.ModeType.RPG, 
			55 => PageFactory.ModeType.BlackWhite, 
			56 => PageFactory.ModeType.HDR, 
			57 => PageFactory.ModeType.AdobeRGB, 
			58 => PageFactory.ModeType.DisplayP3, 
			_ => PageFactory.ModeType.ECO, 
		};
	}

	public static int ConvertTypeToIndex(PageFactory.ModeType type)
	{
		return type switch
		{
			PageFactory.ModeType.User => 1, 
			PageFactory.ModeType.PremiumColor => 2, 
			PageFactory.ModeType.FPS => 3, 
			PageFactory.ModeType.Racing => 4, 
			PageFactory.ModeType.RTS => 5, 
			PageFactory.ModeType.RPG => 6, 
			PageFactory.ModeType.BlackWhite => 7, 
			PageFactory.ModeType.HDR => 8, 
			PageFactory.ModeType.AdobeRGB => 9, 
			PageFactory.ModeType.DisplayP3 => 10, 
			_ => 0, 
		};
	}
}
