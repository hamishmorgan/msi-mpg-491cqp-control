using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using FaceRecognitionLibrary;
using GamingMonitor.Helper;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor;

internal class FaceRecUnit
{
	public delegate void dlg_onVideoCaptured(Bitmap bmp);

	public delegate void dlg_onTaskFinished();

	public delegate void dlg_onInitFailed();

	public delegate void dlg_onDeleteFaceFile(int idx);

	public delegate void dlg_onDeleteFaceFileResult(bool result, int idx);

	public delegate void dlg_WebcamAlarm(bool enable);

	private static FaceRecUnit instance;

	private FaceRecTask faceRecTask;

	private string filePath = AppSetting.AppDataFolder + "\\GamingIntelligence\\faces\\";

	private Guid onShotFile;

	private int onShotIdx;

	private bool LoginDone;

	private MonitorDetector monitorDetector;

	private bool DeviceAvalible = true;

	private bool startWithMacroKey;

	private Dictionary<string, string> faceProfileDictionary = new Dictionary<string, string>();

	private ObservableCollection<UserFileInfo> userInfo;

	private bool OnUsing;

	private bool loginEnabled;

	private bool isInitFailed;

	private FaceRecFacade _faceRecFacade;

	private DeviceCoordinator deviceCoordinator;

	public event dlg_onVideoCaptured onVideoCaptured;

	public event dlg_onTaskFinished onTaskFinished;

	public event dlg_onInitFailed onInitFailed;

	public event dlg_onDeleteFaceFile OnDeleteFaceFile;

	public event dlg_onDeleteFaceFileResult OnDeleteFaceFileResult;

	public event dlg_WebcamAlarm OnWebcamAlarm;

	public bool IsStartWithMacroKey()
	{
		return startWithMacroKey;
	}

	public void SetMarcoKeyStartStatus(bool enable)
	{
		startWithMacroKey = enable;
	}

	public static FaceRecUnit GetInstance()
	{
		if (instance == null)
		{
			instance = new FaceRecUnit();
		}
		return instance;
	}

	public FaceRecUnit()
	{
		Init();
	}

	private void Init()
	{
		monitorDetector = MonitorDetector.GetInstance();
		monitorDetector.OnDetected += monitorDetector_OnDetected;
		deviceCoordinator = DeviceCoordinator.GetInstance();
	}

	public void InitFaceRec()
	{
		if (WebcamFactory.CheckSupprtModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()) && _faceRecFacade == null)
		{
			_faceRecFacade = new FaceRecFacade();
			if (!_faceRecFacade.Initialize())
			{
				_faceRecFacade = null;
			}
		}
	}

	private void monitorDetector_OnDetected(bool isDetected)
	{
		DeviceAvalible = isDetected;
		if (!isDetected)
		{
			Console.WriteLine("FaceRec Device lost");
			StopRecognization();
		}
	}

	public bool IsDeviceAvalible()
	{
		return DeviceAvalible;
	}

	public bool GetInitFailedStatus()
	{
		return isInitFailed;
	}

	public bool GetFaceRecUsingStatus()
	{
		return OnUsing;
	}

	public bool GetLoginEnabled()
	{
		string keyValue = string.Empty;
		try
		{
			RegistryUnit.TryGetKeyValue(RegistryUnit.FaceRecPath, RegistryUnit.FaceRecLoginKey, out keyValue);
			loginEnabled = bool.Parse(keyValue);
		}
		catch
		{
		}
		return loginEnabled;
	}

	public void SetLoginEnabled(bool enabled)
	{
		RegistryUnit.SetKeyValue(RegistryUnit.FaceRecPath, RegistryUnit.FaceRecLoginKey, enabled.ToString());
		loginEnabled = enabled;
	}

	public ObservableCollection<UserFileInfo> GetUserFileList()
	{
		new List<string>();
		try
		{
			if (!Directory.Exists(filePath))
			{
				Directory.CreateDirectory(filePath);
			}
			string[] files = Directory.GetFiles(filePath, "*.dat");
			List<UserFileInfo> temps = RegistryUnit.GetFaceUserFiles(files.ToList());
			userInfo = new ObservableCollection<UserFileInfo>
			{
				new UserFileInfo
				{
					ID = 0,
					AddBtnVisible = true
				}
			};
			int num = 1;
			int i;
			for (i = 0; i < temps.Count; i++)
			{
				try
				{
					IEnumerable<string> enumerable = files.Where((string f) => Path.GetFileNameWithoutExtension(f).Equals(temps[i].FileGuid.ToString()));
					Console.WriteLine(enumerable.First());
					if (enumerable != null && enumerable.Count() != 0)
					{
						IEnumerable<UserFileInfo> enumerable2 = userInfo.Where((UserFileInfo d) => d.UserName.Equals(temps[i].UserName));
						if (enumerable2 == null || enumerable2.Count() == 0)
						{
							userInfo.Add(new UserFileInfo
							{
								ID = num,
								UserName = temps[i].UserName,
								FileGuid = temps[i].FileGuid,
								ProfileName = temps[i].ProfileName,
								ImagePath = temps[i].ImagePath
							});
							num++;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return userInfo;
	}

	public void StartRecognization(string path)
	{
		Console.WriteLine("Start FaceRec");
		StopRecognization();
		List<string> userFaceFiles = ReadUserFilesFromConfig();
		faceRecTask = new FaceRecTask();
		faceRecTask.EnablePreview();
		faceRecTask.onInitFailed += FaceRecTask_onInitFailed;
		faceRecTask.onTaskFinished += FaceRecTask_onTaskFinished;
		faceRecTask.onVideoCaptured += FaceRecTask_onVideoCaptured;
		faceRecTask.SetVideoDevIndex(WebcamFactory.GetDeviceIdx(path));
		faceRecTask.SetUserFaceFiles(userFaceFiles);
		faceRecTask.InitEngine(_faceRecFacade);
		faceRecTask.Start();
		OnUsing = true;
	}

	private void FaceRecTask_onVideoCaptured(Bitmap bmp)
	{
		if (this.onVideoCaptured != null)
		{
			this.onVideoCaptured(bmp);
		}
	}

	private void FaceRecTask_onTaskFinished()
	{
		if (this.onTaskFinished != null)
		{
			this.onTaskFinished();
		}
		OnUsing = false;
	}

	private void FaceRecTask_onInitFailed()
	{
		isInitFailed = true;
		if (this.onInitFailed != null)
		{
			this.onInitFailed();
		}
		OnUsing = false;
	}

	public List<string> GetWebcamDev()
	{
		return WebcamFactory.RefreshWebcamDevices();
	}

	public void UserRecognization()
	{
		List<string> userFaceFiles = ReadUserFilesFromConfig();
		List<string> webcamDev = GetWebcamDev();
		if (webcamDev.Count != 0)
		{
			if (this.OnWebcamAlarm != null)
			{
				this.OnWebcamAlarm(enable: false);
			}
			faceRecTask = new FaceRecTask();
			faceRecTask.onInitFailed += FaceRecTask_onInitFailed;
			faceRecTask.onTaskFinished += FaceRecTask_onTaskFinished;
			faceRecTask.onVideoCaptured += FaceRecTask_onVideoCaptured;
			faceRecTask.SetVideoDevIndex(WebcamFactory.GetDeviceIdx(webcamDev.First()));
			faceRecTask.SetUserFaceFiles(userFaceFiles);
			faceRecTask.InitEngine(_faceRecFacade);
			faceRecTask.Start();
			OnUsing = true;
		}
		else if (this.OnWebcamAlarm != null)
		{
			this.OnWebcamAlarm(enable: true);
		}
	}

	public void StopRecognization()
	{
		if (faceRecTask != null)
		{
			faceRecTask.onVideoCaptured -= FaceRecTask_onVideoCaptured;
			faceRecTask.onInitFailed -= FaceRecTask_onInitFailed;
			if (faceRecTask.IsActive())
			{
				Console.WriteLine("Stop FaceRec");
				faceRecTask.Close();
			}
		}
	}

	public void CloseRecognization()
	{
		if (faceRecTask != null)
		{
			faceRecTask.onTaskFinished -= FaceRecTask_onTaskFinished;
		}
		StopRecognization();
	}

	public void CreateUserFile(int idx)
	{
		Guid guid = Guid.NewGuid();
		onShotIdx = idx;
		onShotFile = guid;
		faceRecTask.SaveUserFeature(guid.ToString());
	}

	public void AddUserFile(int idx)
	{
		userInfo.Add(new UserFileInfo
		{
			ID = idx
		});
	}

	public void UnSaveUserFile(int idx)
	{
	}

	public void ClearTempFile()
	{
		if (onShotFile != Guid.Empty)
		{
			DeleteShotFile(onShotFile.ToString());
			onShotFile = Guid.Empty;
			onShotIdx = 0;
		}
	}

	private void SaveUserFile(string fileName, int idx, string userName, string profileName)
	{
		userInfo.Add(new UserFileInfo
		{
			FileGuid = Guid.Parse(fileName),
			ID = idx,
			ImagePath = fileName + ".bmp",
			UserName = userName,
			ProfileName = profileName
		});
		RegistryUnit.SetKeyValue(RegistryUnit.FaceRecPath + "\\" + fileName, userInfo[idx].UserName, userInfo[idx].ProfileName);
	}

	public bool TaskResult()
	{
		return faceRecTask.Result;
	}

	public string MatchUserName()
	{
		return faceRecTask.MatchedUserName;
	}

	public string SavedUserName()
	{
		return faceRecTask.SavedUserName;
	}

	public bool WebcamNotAvailable()
	{
		return faceRecTask.IsWebcamNotAvailable;
	}

	public void ChangeFaceProfile(string userName, string profileName, int idx)
	{
		if (userInfo.Count > idx)
		{
			userInfo[idx].UserName = userName;
			userInfo[idx].ProfileName = profileName;
			if (onShotFile != Guid.Empty)
			{
				userInfo[idx].ImagePath = string.Empty;
				DeleteShotFile(userInfo[idx].FileGuid.ToString());
				userInfo[idx].FileGuid = Guid.Parse(onShotFile.ToString());
				userInfo[idx].ImagePath = onShotFile.ToString() + ".bmp";
			}
			RegistryUnit.SetKeyValue(RegistryUnit.FaceRecPath + "\\" + userInfo[idx].FileGuid, userInfo[idx].UserName, userInfo[idx].ProfileName);
		}
		else if (faceRecTask.Result && !string.IsNullOrEmpty(faceRecTask.SavedUserName) && onShotFile.ToString().Equals(faceRecTask.SavedUserName) && idx == onShotIdx)
		{
			SaveUserFile(faceRecTask.SavedUserName, onShotIdx, userName, profileName);
		}
		onShotFile = Guid.Empty;
		onShotIdx = 0;
	}

	private void DeleteShotFile(string path)
	{
		try
		{
			File.Delete(filePath + path + ".dat");
			File.Delete(filePath + path + ".bmp");
		}
		catch
		{
		}
	}

	public string GetUserProfileName(string id)
	{
		foreach (UserFileInfo item in userInfo)
		{
			if (item.FileGuid.ToString().Equals(id))
			{
				return item.ProfileName;
			}
		}
		return null;
	}

	public void DeleteUserFile(int idx)
	{
		UserFileInfo userFileInfo = userInfo[idx];
		userFileInfo.ImagePath = string.Empty;
		DeleteShotFile(userFileInfo.FileGuid.ToString());
		try
		{
			userInfo.Remove(userFileInfo);
			for (int i = 1; i < userInfo.Count; i++)
			{
				userInfo[i].ID = i;
			}
		}
		catch
		{
		}
	}

	public string GetMatchUserName()
	{
		string result = string.Empty;
		foreach (UserFileInfo item in userInfo)
		{
			if (item.FileGuid.ToString().Equals(MatchUserName()))
			{
				result = item.UserName;
				break;
			}
		}
		return result;
	}

	public string GetOnShotFilePath()
	{
		if (onShotFile != Guid.Empty)
		{
			return onShotFile.ToString();
		}
		return string.Empty;
	}

	public bool CheckExistFaceFile()
	{
		try
		{
			if (userInfo.Count < 2)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool CheckLoginDone()
	{
		return LoginDone;
	}

	public void SetLoginDone()
	{
		LoginDone = true;
	}

	public void OnDeleteFace(int idx)
	{
		if (this.OnDeleteFaceFile != null)
		{
			this.OnDeleteFaceFile(idx);
		}
	}

	public void OnDeleteFaceResult(bool result, int idx)
	{
		if (this.OnDeleteFaceFileResult != null)
		{
			this.OnDeleteFaceFileResult(result, idx);
		}
	}

	private List<string> ReadUserFilesFromConfig()
	{
		List<string> list = new List<string>();
		list.AddRange(Directory.GetFiles(filePath, "*.dat"));
		List<string> list2 = new List<string>();
		foreach (UserFileInfo item in userInfo)
		{
			Console.WriteLine(item.FileGuid.ToString());
			foreach (string item2 in list)
			{
				if (item2.IndexOf(item.FileGuid.ToString()) > 0)
				{
					list2.Add(item2);
					break;
				}
			}
		}
		return list2;
	}
}
