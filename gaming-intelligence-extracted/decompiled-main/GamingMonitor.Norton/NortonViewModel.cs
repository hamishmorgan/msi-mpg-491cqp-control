using System.ComponentModel;

namespace GamingMonitor.Norton;

internal class NortonViewModel : INotifyPropertyChanged
{
	public delegate void dlg_onInstallStarted();

	private InstallUnit installUnit;

	public event dlg_onInstallStarted OnInstallStarted;

	public event PropertyChangedEventHandler PropertyChanged;

	public void Init()
	{
		installUnit = InstallUnit.GetInstance();
		installUnit.OnInstallStart += InstallUnit_OnInstallStart;
	}

	private void InstallUnit_OnInstallStart()
	{
		if (this.OnInstallStarted != null)
		{
			this.OnInstallStarted();
		}
	}

	public void StartNortonIsInstall()
	{
		if (!RegistryUnit.IsNortonInstal() && installUnit.GetInstallStatus() == InstallUnit.InstallStatus.NonRunning)
		{
			installUnit.InstallNorton();
		}
	}

	public void NeverShowPopup()
	{
		RegistryUnit.SetPopupIgnore();
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
