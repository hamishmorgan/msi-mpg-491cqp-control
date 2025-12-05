using System;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Threading;
using GamingMonitor.Helper;

namespace GamingMonitor;

public class HttpUnit
{
	public enum HttpStatus
	{
		Send,
		Check,
		None
	}

	private static HttpUnit instance;

	private Thread HttpTrd;

	private AutoResetEvent autoResetEvent = new AutoResetEvent(initialState: false);

	private bool IsTrdRunning = true;

	private HttpStatus CurStatus = HttpStatus.None;

	private object lockObj = new object();

	public event EventHandler OnCheckDone;

	public static HttpUnit GetInstance()
	{
		if (instance == null)
		{
			instance = new HttpUnit();
		}
		return instance;
	}

	private void checkBarCode()
	{
		string barCode = AppSetting.GetBarCode();
		if (!RegistryUnit.GetEDIDReg(barCode))
		{
			if (!string.IsNullOrWhiteSpace(barCode))
			{
				using (WebClient webClient = new WebClient())
				{
					IWebProxy systemWebProxy = WebRequest.GetSystemWebProxy();
					systemWebProxy.Credentials = CredentialCache.DefaultNetworkCredentials;
					webClient.Proxy = systemWebProxy;
					webClient.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
					webClient.Encoding = Encoding.UTF8;
					webClient.UploadValuesCompleted += HttpPost_UploadValuesCompleted;
					NameValueCollection nameValueCollection = new NameValueCollection();
					nameValueCollection.Add("b", Base64Encode(barCode));
					try
					{
						webClient.UploadValuesAsync(new Uri("https://register.msi.com/ap_register/mnt_check/"), nameValueCollection);
						return;
					}
					catch (WebException)
					{
						return;
					}
					catch (Exception)
					{
						return;
					}
				}
			}
			if (this.OnCheckDone != null)
			{
				this.OnCheckDone(false, null);
			}
		}
		else if (this.OnCheckDone != null)
		{
			this.OnCheckDone(true, null);
		}
	}

	private void HttpPost_UploadValuesCompleted(object sender, UploadValuesCompletedEventArgs e)
	{
		if (e.Cancelled)
		{
			if (this.OnCheckDone != null)
			{
				this.OnCheckDone(false, null);
			}
		}
		else if (e.Error != null)
		{
			if (this.OnCheckDone != null)
			{
				this.OnCheckDone(false, null);
			}
		}
		else
		{
			if (e.Result == null)
			{
				return;
			}
			if (Encoding.UTF8.GetString(e.Result).ToLower().Contains("y"))
			{
				RegistryUnit.SetEDIDReg(AppSetting.GetBarCode());
				if (this.OnCheckDone != null)
				{
					this.OnCheckDone(true, null);
				}
			}
			else if (this.OnCheckDone != null)
			{
				this.OnCheckDone(false, null);
			}
		}
	}

	private void sendBarCode()
	{
		string barCode = AppSetting.GetBarCode();
		if (RegistryUnit.GetEDIDReg(barCode) || string.IsNullOrWhiteSpace(barCode))
		{
			return;
		}
		using WebClient webClient = new WebClient();
		IWebProxy systemWebProxy = WebRequest.GetSystemWebProxy();
		systemWebProxy.Credentials = CredentialCache.DefaultNetworkCredentials;
		webClient.Proxy = systemWebProxy;
		webClient.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
		webClient.Encoding = Encoding.UTF8;
		webClient.DownloadStringCompleted += HttpGet_DownloadStringCompleted;
		try
		{
			webClient.DownloadStringAsync(new Uri("https://register.msi.com/ap_register/mnt/" + barCode + "?b=" + AppSetting.GetFirstBootTime()));
		}
		catch (WebException)
		{
		}
		catch (Exception)
		{
		}
	}

	private void HttpGet_DownloadStringCompleted(object sender, DownloadStringCompletedEventArgs e)
	{
		if (!e.Cancelled && e.Error == null && e.Result != null)
		{
			RegistryUnit.SetEDIDReg(AppSetting.GetBarCode());
		}
	}

	private string Base64Encode(string plainText)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));
	}

	public void Start()
	{
		StartThread();
	}

	public void Dispose()
	{
		autoResetEvent.Dispose();
		CloseThread();
	}

	public void CheckBarCode()
	{
		OnSettingChange(HttpStatus.Check);
	}

	public void SendBarCode()
	{
		OnSettingChange(HttpStatus.Send);
	}

	private void OnSettingChange(HttpStatus status)
	{
		lock (lockObj)
		{
			try
			{
				CurStatus = status;
				NotifyThread();
			}
			catch
			{
			}
		}
	}

	private void ClearCurrentSetting()
	{
		lock (lockObj)
		{
			CurStatus = HttpStatus.None;
		}
	}

	private void NotifyThread()
	{
		try
		{
			autoResetEvent.Set();
		}
		catch (ObjectDisposedException)
		{
		}
		catch
		{
		}
	}

	private void StartThread()
	{
		IsTrdRunning = true;
		HttpTrd = new Thread(Run);
		HttpTrd.IsBackground = true;
		HttpTrd.Start();
	}

	private void CloseThread()
	{
		IsTrdRunning = false;
		if (HttpTrd == null || !HttpTrd.IsAlive)
		{
			return;
		}
		try
		{
			HttpTrd.Abort();
		}
		catch
		{
		}
		finally
		{
			HttpTrd = null;
		}
	}

	private void Run()
	{
		try
		{
			while (IsTrdRunning)
			{
				autoResetEvent.WaitOne();
				HttpStatus curStatus = CurStatus;
				ClearCurrentSetting();
				switch (curStatus)
				{
				case HttpStatus.Check:
					checkBarCode();
					break;
				case HttpStatus.Send:
					sendBarCode();
					break;
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
