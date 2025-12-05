using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using GamingMonitor.AIPage.Info;
using GamingMonitor.Helper;
using GamingMonitor.Monitor;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.AIPage;

internal class ViewModel : INotifyPropertyChanged
{
	public delegate void dlg_OnInitFailed();

	private MicroKeyUnit microKeyUnit;

	private FaceRecUnit faceRecUnit;

	private SmartRGBUtil smartRGBUnit;

	private DeviceCoordinator devCoordinator = DeviceCoordinator.GetInstance();

	private bool BackStopRec;

	private bool smartRGBAlarmEnable;

	private const int MaxFileNumber = 11;

	private bool faceShotBtnEnabled = true;

	private bool isInitfail;

	private bool closeEnable = true;

	private bool profileNameAlarmEnable;

	private bool userNameAlarmEnable;

	private bool duplicateUserNameAlarmEnable;

	private bool webcamAlarmEnable;

	private bool rgbTemperatureEnable;

	private bool rgbWeatherEnable;

	private bool startFaceRecEnable = true;

	private bool faceSaveBtnEnable;

	private bool faceAlarmEnable = true;

	private string savedFaceImage;

	private bool editFaceImageBtnEnable;

	private string faceResultText = string.Empty;

	private bool faceEditAlarmEnable;

	private string selectedProfile = string.Empty;

	private string selectedUserName = string.Empty;

	private int selectedUserIDX;

	private bool smartRGBEnabled;

	private bool smartRGBBtnStatus = true;

	private bool loginFaceRecEnabled;

	private ObservableCollection<FaceProfileInfo> faceProfileInfo;

	private List<string> profileList;

	private Visibility faceImageVisible = (Visibility)2;

	private ImageSource faceRecImage;

	private ObservableCollection<UserFileInfo> userFaceProfileList;

	private int oneKeySubSelectedIdx;

	private string oneKeyFunAct = string.Empty;

	private List<string> oneKeyList;

	private List<string> oneKeySubList;

	private bool microKeyEnable;

	private Visibility microKeyVisibility = (Visibility)2;

	private Visibility oneKeySubVisibility = (Visibility)2;

	public bool FaceshotBtnEnabled
	{
		get
		{
			return faceShotBtnEnabled;
		}
		set
		{
			faceShotBtnEnabled = value;
			OnPropertyChanged("FaceshotBtnEnabled");
		}
	}

	public bool IsInitfail
	{
		get
		{
			return isInitfail;
		}
		set
		{
			isInitfail = value;
			OnPropertyChanged("IsInitfail");
		}
	}

	public bool CloseEnable
	{
		get
		{
			return closeEnable;
		}
		set
		{
			closeEnable = value;
			OnPropertyChanged("CloseEnable");
		}
	}

	public bool ProfileNameAlarmEnable
	{
		get
		{
			return profileNameAlarmEnable;
		}
		set
		{
			profileNameAlarmEnable = value;
			OnPropertyChanged("ProfileNameAlarmEnable");
		}
	}

	public bool UserNameAlarmEnable
	{
		get
		{
			return userNameAlarmEnable;
		}
		set
		{
			userNameAlarmEnable = value;
			OnPropertyChanged("UserNameAlarmEnable");
		}
	}

	public bool DuplicateUserNameAlarmEnable
	{
		get
		{
			return duplicateUserNameAlarmEnable;
		}
		set
		{
			duplicateUserNameAlarmEnable = value;
			OnPropertyChanged("DuplicateUserNameAlarmEnable");
		}
	}

	public bool WebcamAlarmEnable
	{
		get
		{
			return webcamAlarmEnable;
		}
		set
		{
			webcamAlarmEnable = value;
			OnPropertyChanged("WebcamAlarmEnable");
		}
	}

	public bool RGBTemperatureEnable
	{
		get
		{
			return rgbTemperatureEnable;
		}
		set
		{
			rgbTemperatureEnable = value;
			OnPropertyChanged("RGBTemperatureEnable");
		}
	}

	public bool RGBWeatherEnable
	{
		get
		{
			return rgbWeatherEnable;
		}
		set
		{
			rgbWeatherEnable = value;
			OnPropertyChanged("RGBWeatherEnable");
		}
	}

	public bool SmartRGBAlarmEnable
	{
		get
		{
			return smartRGBAlarmEnable;
		}
		set
		{
			smartRGBAlarmEnable = value;
			OnPropertyChanged("SmartRGBAlarmEnable");
		}
	}

	public bool StartFaceRecEnable
	{
		get
		{
			return startFaceRecEnable;
		}
		set
		{
			startFaceRecEnable = value;
			OnPropertyChanged("StartFaceRecEnable");
		}
	}

	public bool FaceSaveBtnEnable
	{
		get
		{
			return faceSaveBtnEnable;
		}
		set
		{
			faceSaveBtnEnable = value;
			OnPropertyChanged("FaceSaveBtnEnable");
		}
	}

	public bool FaceAlarmEnable
	{
		get
		{
			return faceAlarmEnable;
		}
		set
		{
			faceAlarmEnable = value;
			OnPropertyChanged("FaceAlarmEnable");
		}
	}

	public string SavedFaceImage
	{
		get
		{
			return savedFaceImage;
		}
		set
		{
			savedFaceImage = value;
			OnPropertyChanged("SavedFaceImage");
		}
	}

	public bool EditFaceImageBtnEnable
	{
		get
		{
			return editFaceImageBtnEnable;
		}
		set
		{
			editFaceImageBtnEnable = value;
			OnPropertyChanged("EditFaceImageBtnEnable");
		}
	}

	public string FaceResultText
	{
		get
		{
			return faceResultText;
		}
		set
		{
			faceResultText = value;
			OnPropertyChanged("FaceResultText");
		}
	}

	public bool FaceEditAlarmEnable
	{
		get
		{
			return faceEditAlarmEnable;
		}
		set
		{
			faceEditAlarmEnable = value;
			OnPropertyChanged("FaceEditAlarmEnable");
		}
	}

	public string SelectedProfile
	{
		get
		{
			return selectedProfile;
		}
		set
		{
			selectedProfile = value;
			OnPropertyChanged("SelectedProfile");
		}
	}

	public string SelectedUserName
	{
		get
		{
			return selectedUserName;
		}
		set
		{
			selectedUserName = value;
			OnPropertyChanged("SelectedUserName");
		}
	}

	public int SelectedUserIDX
	{
		get
		{
			return selectedUserIDX;
		}
		set
		{
			selectedUserIDX = value;
			OnPropertyChanged("SelectedUserIDX");
		}
	}

	public bool SmartRGBEnabled
	{
		get
		{
			return smartRGBEnabled;
		}
		set
		{
			smartRGBEnabled = value;
			OnPropertyChanged("SmartRGBEnabled");
		}
	}

	public bool SmartRGBBtnStatus
	{
		get
		{
			return smartRGBBtnStatus;
		}
		set
		{
			smartRGBBtnStatus = value;
			OnPropertyChanged("SmartRGBBtnStatus");
		}
	}

	public bool LoginFaceRecEnabled
	{
		get
		{
			return loginFaceRecEnabled;
		}
		set
		{
			loginFaceRecEnabled = value;
			OnPropertyChanged("loginFaceRecEnabled");
		}
	}

	public ObservableCollection<FaceProfileInfo> FaceProfileInfo
	{
		get
		{
			return faceProfileInfo;
		}
		set
		{
			faceProfileInfo = value;
			OnPropertyChanged("FaceProfileInfo");
		}
	}

	public List<string> ProfileList
	{
		get
		{
			return profileList;
		}
		set
		{
			profileList = value;
			OnPropertyChanged("ProfileList");
		}
	}

	public Visibility FaceImageVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return faceImageVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			faceImageVisible = value;
			OnPropertyChanged("FaceImageVisible");
		}
	}

	public ImageSource FaceRecImage
	{
		get
		{
			return faceRecImage;
		}
		set
		{
			faceRecImage = value;
			OnPropertyChanged("FaceRecImage");
		}
	}

	public ObservableCollection<UserFileInfo> UserFaceProfileList
	{
		get
		{
			return userFaceProfileList;
		}
		set
		{
			userFaceProfileList = value;
			OnPropertyChanged("UserFaceProfileList");
		}
	}

	public int OneKeySubSelectedIdx
	{
		get
		{
			return oneKeySubSelectedIdx;
		}
		set
		{
			oneKeySubSelectedIdx = value;
			OnPropertyChanged("OneKeySubSelectedIdx");
		}
	}

	public string OneKeyFunAct
	{
		get
		{
			return oneKeyFunAct;
		}
		set
		{
			oneKeyFunAct = value;
			OnPropertyChanged("OneKeyFunAct");
		}
	}

	public List<string> OneKeyList
	{
		get
		{
			return oneKeyList;
		}
		set
		{
			oneKeyList = value;
			OnPropertyChanged("OneKeyList");
		}
	}

	public List<string> OneKeySubList
	{
		get
		{
			return oneKeySubList;
		}
		set
		{
			oneKeySubList = value;
			OnPropertyChanged("OneKeySubList");
		}
	}

	public bool MicroKeyEnable
	{
		get
		{
			return microKeyEnable;
		}
		set
		{
			microKeyEnable = value;
			OnPropertyChanged("MicroKeyEnable");
		}
	}

	public Visibility MicroKeyVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return microKeyVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			microKeyVisibility = value;
			OnPropertyChanged("MicroKeyVisibility");
		}
	}

	public Visibility OneKeySubVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return oneKeySubVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			oneKeySubVisibility = value;
			OnPropertyChanged("OneKeySubVisibility");
		}
	}

	public event dlg_OnInitFailed OnInitFailed;

	public event PropertyChangedEventHandler PropertyChanged;

	public ViewModel()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Init();
	}

	public void Init()
	{
		faceRecUnit = FaceRecUnit.GetInstance();
		faceRecUnit.OnDeleteFaceFileResult += FaceRecUnit_OnDeleteFaceFileResult;
		faceRecUnit.OnWebcamAlarm += FaceRecUnit_OnWebcamAlarm;
		microKeyUnit = MicroKeyUnit.GetInstance();
		smartRGBUnit = new SmartRGBUtil();
		smartRGBUnit.OnGetLocationDone += SmartRGBUnit_OnGetLocationDone;
		InitStatus();
		LoadFaceFiles();
		LoginFaceRecEnabled = faceRecUnit.GetLoginEnabled();
	}

	private void FaceRecUnit_OnWebcamAlarm(bool enable)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			FaceshotBtnEnabled = !enable;
			WebcamAlarmEnable = enable;
		});
	}

	private void FaceRecUnit_OnDeleteFaceFileResult(bool result, int idx)
	{
		if (result)
		{
			DeleteFaceRecFile(idx);
		}
	}

	private void LoadFaceFiles()
	{
		UserFaceProfileList = faceRecUnit.GetUserFileList();
		if (UserFaceProfileList.Count == 11)
		{
			UserFaceProfileList[0].BtnVisible = false;
		}
	}

	private void InitStatus()
	{
		string keyValue = string.Empty;
		try
		{
			RegistryUnit.TryGetLMKeyValue(RegistryUnit.path, RegistryUnit.SmartRGBEnabled, out keyValue);
			if (!string.IsNullOrEmpty(keyValue))
			{
				SmartRGBEnabled = Convert.ToBoolean(keyValue);
			}
		}
		catch
		{
		}
		try
		{
			switch (smartRGBUnit.GetRGBType())
			{
			case 0:
				RGBTemperatureEnable = true;
				break;
			case 1:
				RGBWeatherEnable = true;
				break;
			}
		}
		catch
		{
		}
	}

	private void SmartRGBUnit_OnGetLocationDone(bool result)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			if (!result)
			{
				string keyValue = string.Empty;
				RegistryUnit.TryGetLMKeyValue(RegistryUnit.path, RegistryUnit.locationkeyName, out keyValue);
				if (!string.IsNullOrEmpty(keyValue))
				{
					SmartRGBEnabled = true;
					SmartRGBBtnStatus = true;
					return;
				}
			}
			SmartRGBEnabled = result;
			RegistryUnit.SetMLKeyValue(RegistryUnit.path, RegistryUnit.SmartRGBEnabled, result.ToString());
			SmartRGBBtnStatus = true;
		});
	}

	public void ShowFaceRecPanel(int idx)
	{
		SelectedUserIDX = idx;
		FaceRecImage = null;
		EditFaceImageBtnEnable = false;
		SavedFaceImage = string.Empty;
		FaceImageVisible = (Visibility)0;
	}

	public void HideFaceRecPanel()
	{
		FaceImageVisible = (Visibility)2;
	}

	public void SetBackStopRecEnable(bool enable)
	{
		BackStopRec = enable;
	}

	public void ShowEditFaceRecPanel(int idx)
	{
		EditFaceImageBtnEnable = true;
		SavedFaceImage = UserFaceProfileList[idx].ImagePath;
		SelectedProfile = UserFaceProfileList[idx].ProfileName;
		SelectedUserName = UserFaceProfileList[idx].UserName;
		SelectedUserIDX = idx;
		FaceImageVisible = (Visibility)0;
	}

	public void ChangeEditFileStatus(bool status, int idx)
	{
		if (idx < UserFaceProfileList.Count())
		{
			UserFaceProfileList[idx].MouseOver = status;
		}
	}

	private void FaceRecUnit_onTaskFinished()
	{
		if (!BackStopRec)
		{
			if (faceRecUnit.TaskResult())
			{
				if (!string.IsNullOrEmpty(faceRecUnit.MatchUserName()))
				{
					microKeyUnit.ReceiveKey(MicroKeyUnit.FuncActive.Profile, faceRecUnit.GetUserProfileName(faceRecUnit.MatchUserName()));
				}
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
				{
					EditFaceImageBtnEnable = true;
					SavedFaceImage = faceRecUnit.GetOnShotFilePath() + ".bmp";
					if (SelectedUserIDX < UserFaceProfileList.Count)
					{
						if (!string.IsNullOrEmpty(UserFaceProfileList[SelectedUserIDX].UserName) && !string.IsNullOrEmpty(UserFaceProfileList[SelectedUserIDX].ProfileName))
						{
							FaceSaveBtnEnable = true;
							FaceAlarmEnable = false;
							UserNameAlarmEnable = false;
							ProfileNameAlarmEnable = false;
						}
					}
					else if (!string.IsNullOrEmpty(SelectedUserName) && !string.IsNullOrEmpty(SelectedProfile))
					{
						FaceSaveBtnEnable = true;
						FaceAlarmEnable = false;
						UserNameAlarmEnable = false;
						ProfileNameAlarmEnable = false;
					}
					else
					{
						FaceSaveBtnEnable = false;
						FaceAlarmEnable = true;
						UserNameAlarmEnable = true;
						ProfileNameAlarmEnable = true;
					}
				});
			}
			else
			{
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
				{
					if (!faceRecUnit.WebcamNotAvailable())
					{
						FaceResultText = LanguageProvider.FindString(LanguageProvider.ResourceType.FaceShotAlarm);
					}
					else
					{
						FaceResultText = LanguageProvider.FindString(LanguageProvider.ResourceType.WebCamAlarm);
						FaceshotBtnEnabled = false;
					}
				});
				Console.WriteLine("Task Failed");
				if (faceRecUnit.IsDeviceAvalible() || !faceRecUnit.WebcamNotAvailable())
				{
					StartFaceRecognization();
				}
			}
		}
		faceRecUnit.onVideoCaptured -= FaceRecUnit_onVideoCaptured;
		faceRecUnit.onTaskFinished -= FaceRecUnit_onTaskFinished;
		faceRecUnit.onInitFailed -= FaceRecUnit_onInitFailed;
		StartFaceRecEnable = true;
	}

	private void FaceRecUnit_onInitFailed()
	{
		OnClearTempFile();
		HideFaceRecPanel();
		SetBackStopRecEnable(enable: true);
		StopFaceRecognization();
		CloseEnable = true;
		FaceResultText = string.Empty;
		IsInitfail = true;
		LoginFaceRecEnabled = false;
		faceRecUnit.SetLoginEnabled(enabled: false);
	}

	private void FaceRecUnit_onVideoCaptured(Bitmap bmp)
	{
		if (bmp != null)
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				FaceRecImage = (ImageSource)(object)BmpHelper.CreateBitmapSourceFromBitmap(bmp);
			});
		}
	}

	public void StartFaceRecognization()
	{
		List<string> webcamDev = faceRecUnit.GetWebcamDev();
		if (webcamDev != null && webcamDev.Count != 0)
		{
			StartFaceRecEnable = false;
			faceRecUnit.onTaskFinished += FaceRecUnit_onTaskFinished;
			faceRecUnit.onVideoCaptured += FaceRecUnit_onVideoCaptured;
			faceRecUnit.onInitFailed += FaceRecUnit_onInitFailed;
			faceRecUnit.StartRecognization(webcamDev.First());
		}
	}

	public void StopFaceRecognization()
	{
		faceRecUnit.onVideoCaptured -= FaceRecUnit_onVideoCaptured;
		faceRecUnit.StopRecognization();
		FaceImageVisible = (Visibility)2;
	}

	public void UserFaceRecognization()
	{
		faceRecUnit.onTaskFinished += FaceRecUnit_onTaskFinished;
		faceRecUnit.UserRecognization();
	}

	public void ShotFaceImage(int idx)
	{
		faceRecUnit.CreateUserFile(idx);
	}

	public void UpdateProfileList()
	{
		ProfileList = microKeyUnit.GetKeySubValueList(MicroKeyUnit.FuncActive.Profile);
	}

	public bool CheckUserNameExisted(string _username, int idx)
	{
		foreach (UserFileInfo userFaceProfile in UserFaceProfileList)
		{
			if (userFaceProfile.UserName.Equals(_username) && userFaceProfile.ID != idx)
			{
				return true;
			}
		}
		return false;
	}

	public void ChangeFaceRecInfo(string userName, string profileName, int index)
	{
		faceRecUnit.ChangeFaceProfile(userName, profileName, index);
		if (UserFaceProfileList.Count == 11)
		{
			UserFaceProfileList[0].BtnVisible = false;
		}
	}

	public void DeleteFaceRecFile(int idx)
	{
		faceRecUnit.DeleteUserFile(idx);
		if (UserFaceProfileList.Count < 11)
		{
			UserFaceProfileList[0].BtnVisible = true;
		}
	}

	public void OnDeleteFace(int idx)
	{
		faceRecUnit.OnDeleteFace(idx);
	}

	public void BackCreateFaceFile(int idx)
	{
		faceRecUnit.UnSaveUserFile(idx);
	}

	public void OnClearTempFile()
	{
		faceRecUnit.ClearTempFile();
	}

	public void SetFaceSaveBtnEnable(bool enable)
	{
		FaceSaveBtnEnable = enable;
	}

	public void SetFaceAlarmEnable(bool enable)
	{
		FaceAlarmEnable = enable;
	}

	public void SetDuplicateUserNameAlarmEnable(bool enable)
	{
		DuplicateUserNameAlarmEnable = enable;
	}

	public void SetUserNameAlarmEnable(bool enable)
	{
		UserNameAlarmEnable = enable;
	}

	public void SetProfileNameAlarmEnable(bool enable)
	{
		ProfileNameAlarmEnable = enable;
	}

	public void SetWebcamAlarmEnable(bool enable)
	{
		FaceshotBtnEnabled = !enable;
		WebcamAlarmEnable = enable;
	}

	public void OnSetLoginFaceRecEnable(bool enabled)
	{
		faceRecUnit.SetLoginEnabled(enabled);
	}

	public bool CheckExistProfile()
	{
		if (UserFaceProfileList.Count < 2)
		{
			return false;
		}
		return true;
	}

	private bool OnGetLoginFaceRecStatus()
	{
		return faceRecUnit.GetLoginEnabled();
	}

	private void InitOnekeyList()
	{
	}

	public void OnChangeOneKeyFunction(string function)
	{
	}

	public void OnChangeOneKeyFunValue(int value)
	{
	}

	public void OnCheckLocation()
	{
		SmartRGBBtnStatus = false;
		smartRGBUnit.UpdateLocation();
	}

	public void OnEnableSmartRGB(bool enabled)
	{
		smartRGBUnit.EnableSmartRGB(enabled);
		if (enabled)
		{
			OnCheckLocation();
		}
	}

	public void ChangeSmartRGBType(int type)
	{
		smartRGBUnit.ChangeSmartRGBType(type);
	}

	public void OnShowLocationPage()
	{
		SmartRGBUtil.ShowLocationPage();
	}

	public void SetCloseEnable(bool enable)
	{
		CloseEnable = enable;
	}

	public void CheckFaceInitStatus()
	{
		IsInitfail = faceRecUnit.GetInitFailedStatus();
	}

	public void OnUserDetect()
	{
		microKeyUnit.ReceiveKey(MicroKeyUnit.FuncActive.SmartProfile, 0);
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
