using System;
using System.Collections.Generic;
using System.Linq;
using BrightnessDetectLibrary;
using GamingMonitor.Helper;

namespace GamingMonitor.Monitor;

internal class AmbientLightUnit
{
	public delegate void dlg_onTaskFinished();

	private static AmbientLightUnit instance;

	private BrightnessCalcTask brightnessCalcTask;

	private bool OnUsing;

	private MonitorDetector monitorDetector;

	private bool DeviceAvalible = true;

	public event dlg_onTaskFinished onTaskFinished;

	public static AmbientLightUnit GetInstance()
	{
		if (instance == null)
		{
			instance = new AmbientLightUnit();
		}
		return instance;
	}

	public AmbientLightUnit()
	{
		Init();
	}

	private void Init()
	{
		monitorDetector = MonitorDetector.GetInstance();
		monitorDetector.OnDetected += monitorDetector_OnDetected;
	}

	private void monitorDetector_OnDetected(bool isDetected)
	{
		DeviceAvalible = isDetected;
		if (!isDetected)
		{
			Console.WriteLine("FaceRec Device lost");
			StopBrightnessCalc();
		}
	}

	public bool IsDeviceAvalible()
	{
		return DeviceAvalible;
	}

	public bool GetAmbientLightUsingStatus()
	{
		return OnUsing;
	}

	public void StartBrightnessCalc(string path)
	{
		StopBrightnessCalc();
		brightnessCalcTask = new BrightnessCalcTask();
		brightnessCalcTask.onTaskFinished += BrightnessCalcTask_onTaskFinished;
		brightnessCalcTask.SetVideoDevIndex(WebcamFactory.GetDeviceIdx(path));
		brightnessCalcTask.Start();
		OnUsing = true;
	}

	private void BrightnessCalcTask_onTaskFinished()
	{
		if (this.onTaskFinished != null)
		{
			this.onTaskFinished();
		}
		OnUsing = false;
	}

	public void StopBrightnessCalc()
	{
		if (brightnessCalcTask != null && brightnessCalcTask.IsActive())
		{
			brightnessCalcTask.Close();
		}
	}

	public void CloseBrightnessCalc()
	{
		if (brightnessCalcTask != null)
		{
			brightnessCalcTask.onTaskFinished -= BrightnessCalcTask_onTaskFinished;
		}
		StopBrightnessCalc();
	}

	public void onAmbientDetection()
	{
		List<string> webcamDev = GetWebcamDev();
		StartBrightnessCalc(webcamDev.First());
	}

	public bool TaskResult()
	{
		return brightnessCalcTask.Result;
	}

	public int GetBrightness()
	{
		return brightnessCalcTask.Brightness;
	}

	public bool RecognizationResult()
	{
		return brightnessCalcTask.Result;
	}

	public bool GetWebcamNotAvailable()
	{
		return brightnessCalcTask.IsWebcamNotAvailable;
	}

	public List<string> GetWebcamDev()
	{
		return WebcamFactory.RefreshWebcamDevices();
	}
}
