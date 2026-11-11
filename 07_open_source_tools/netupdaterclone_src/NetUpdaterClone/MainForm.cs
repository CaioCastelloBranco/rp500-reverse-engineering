using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NetUpdaterClone.Core;

namespace NetUpdaterClone;

public class MainForm : Form
{
	private List<ProductInfo> _products = new List<ProductInfo>();

	private readonly List<MidiTargetDevice> _devices = new List<MidiTargetDevice>();

	private MidiTargetDevice _selectedDevice;

	private List<UpdateConfig> _revisions = new List<UpdateConfig>();

	private UpdateConfig _selectedRevision;

	private byte[] _imageData;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly Stopwatch _updateStopwatch = new Stopwatch();

	private List<Panel> _pages;

	private int _currentPage;

	private bool _busy;

	private bool _busyChrome;

	private bool _resultSuccess;

	private bool _suppressFilterEvents;

	private Rectangle _nextButtonNormalBounds;

	private Rectangle _backButtonNormalBounds;

	private const int GwlStyle = -16;

	private const int WsMinimizeBox = 131072;

	private const uint ScClose = 61536u;

	private const uint ScMinimize = 61472u;

	private const uint MfByCommand = 0u;

	private const uint MfGrayed = 1u;

	private const uint MfEnabled = 0u;

	private const uint SwpNoSize = 1u;

	private const uint SwpNoMove = 2u;

	private const uint SwpNoZOrder = 4u;

	private const uint SwpFrameChanged = 32u;

	private Panel welcomePage;

	private Label welcomePageTitle;

	private Label welcomePageBody;

	private Panel scanPage;

	private Label scanPageTitle;

	private Label scanPageBody;

	private Label scanStatus;

	private Panel devicePage;

	private Label devicePageTitle;

	private Label devicePageBody;

	private ListBox deviceList;

	private Panel filterPage;

	private Label filterPageTitle;

	private Label filterPageBody;

	private CheckBox filterNewest;

	private CheckBox filterAll;

	private Panel revisionPage;

	private Label revisionPageTitle;

	private Label revisionPageBody;

	private ListBox revisionList;

	private Panel confirmPage;

	private Label confirmPageTitle;

	private Label confirmPageBody;

	private TextBox confirmText;

	private CheckBox confirmCheck;

	private CheckBox dryRunCheck;

	private Panel preparePage;

	private Label preparePageTitle;

	private Label prepareLabel;

	private Panel downloadPage;

	private Label downloadPageTitle;

	private Label downloadPageBody;

	private Label downloadStatus;

	private ProgressBar downloadProgress;

	private Panel updatePage;

	private Label updatePageTitle;

	private Label updatePageBody;

	private Label updateStatus;

	private ProgressBar updateProgress;

	private Panel updateProgressBorder;

	private Label updatePercentLabel;

	private Label updateSpeedLabel;

	private Label updateEtaLabel;

	private Panel resultPage;

	private Label resultTitle;

	private Label resultBody;

	private Label resultDetail;

	private Panel navPanel;

	private Button quitButton;

	private Button backButton;

	private Button cancelButton;

	private Button nextButton;

	public MainForm()
	{
		InitializeComponent();
		base.FormClosing += delegate(object? _, FormClosingEventArgs e)
		{
			if (_busy)
			{
				e.Cancel = true;
				MessageBox.Show(this, "An update is in progress. Use the Cancel button to abort it first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			try
			{
				_cts.Cancel();
			}
			catch
			{
			}
			foreach (MidiTargetDevice device in _devices)
			{
				device.Dispose();
			}
		};
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		_pages = new List<Panel> { welcomePage, scanPage, devicePage, filterPage, revisionPage, confirmPage, preparePage, downloadPage, updatePage, resultPage };
		_nextButtonNormalBounds = nextButton.Bounds;
		_backButtonNormalBounds = backButton.Bounds;
		ShowPage(0);
		UpdateNavButtons();
	}

	private void ShowPage(int index)
	{
		_currentPage = index;
		for (int i = 0; i < _pages.Count; i++)
		{
			_pages[i].Visible = i == index;
		}
		UpdateLog.Write($"UI: ShowPage({index})");
		UpdateNavButtons();
	}

	private void UpdateNavButtons()
	{
		cancelButton.Visible = _busy;
		quitButton.Enabled = !_busy;
		if (_busyChrome != _busy)
		{
			_busyChrome = _busy;
			SetBusyChrome(_busy);
		}
		if (_busy)
		{
			nextButton.Enabled = false;
			backButton.Enabled = false;
			return;
		}
		Button button = backButton;
		button.Enabled = _currentPage switch
		{
			0 => false, 
			9 => false, 
			_ => true, 
		};
		button = nextButton;
		button.Enabled = _currentPage switch
		{
			0 => true, 
			1 => false, 
			2 => deviceList.SelectedIndex >= 0, 
			3 => filterNewest.Checked || filterAll.Checked, 
			4 => revisionList.SelectedIndex >= 0, 
			5 => confirmCheck.Checked, 
			6 => true, 
			7 => false, 
			8 => false, 
			9 => _resultSuccess, 
			_ => true, 
		};
		bool flag = _currentPage == 9 && _resultSuccess;
		nextButton.Text = (flag ? "Update another device" : "Next >");
		if (flag)
		{
			int val = TextRenderer.MeasureText(nextButton.Text, nextButton.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine).Width + 28;
			int num = Math.Max(_nextButtonNormalBounds.Width, val);
			nextButton.SetBounds(_nextButtonNormalBounds.Right - num, _nextButtonNormalBounds.Top, num, _nextButtonNormalBounds.Height);
			int num2 = _nextButtonNormalBounds.Left - _backButtonNormalBounds.Right;
			backButton.SetBounds(nextButton.Left - num2 - _backButtonNormalBounds.Width, _backButtonNormalBounds.Top, _backButtonNormalBounds.Width, _backButtonNormalBounds.Height);
		}
		else
		{
			nextButton.Bounds = _nextButtonNormalBounds;
			backButton.Bounds = _backButtonNormalBounds;
		}
	}

	private void SetBusyChrome(bool busy)
	{
		if (base.IsHandleCreated)
		{
			nint handle = base.Handle;
			nint systemMenu = GetSystemMenu(handle, bRevert: false);
			if (systemMenu != IntPtr.Zero)
			{
				EnableMenuItem(systemMenu, 61536u, 0u | (busy ? 1u : 0u));
				EnableMenuItem(systemMenu, 61472u, 0u | (busy ? 1u : 0u));
			}
			int windowLong = GetWindowLong(handle, -16);
			int num = (busy ? (windowLong & -131073) : (windowLong | 0x20000));
			if (num != windowLong)
			{
				SetWindowLong(handle, -16, num);
				SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0, 39u);
			}
			DrawMenuBar(handle);
		}
	}

	[DllImport("user32.dll")]
	private static extern nint GetSystemMenu(nint hWnd, bool bRevert);

	[DllImport("user32.dll")]
	private static extern bool EnableMenuItem(nint hMenu, uint uIDEnableItem, uint uEnable);

	[DllImport("user32.dll")]
	private static extern int GetWindowLong(nint hWnd, int nIndex);

	[DllImport("user32.dll")]
	private static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	[DllImport("user32.dll")]
	private static extern bool DrawMenuBar(nint hWnd);

	private void OnBack()
	{
		switch (_currentPage)
		{
		case 2:
			ShowPage(0);
			break;
		case 3:
			ShowPage(2);
			break;
		case 4:
			ShowPage(3);
			break;
		case 5:
			ShowPage(4);
			break;
		case 6:
			ShowPage(5);
			break;
		case 8:
			ShowPage(6);
			break;
		default:
			ShowPage(Math.Max(0, _currentPage - 1));
			break;
		}
	}

	private async Task OnNextAsync()
	{
		switch (_currentPage)
		{
		case 0:
			await RunScanAsync();
			break;
		case 2:
			_selectedDevice = _devices[deviceList.SelectedIndex];
			ShowPage(3);
			break;
		case 3:
			BuildRevisionList();
			break;
		case 4:
			_selectedRevision = _revisions[revisionList.SelectedIndex];
			ShowConfirm();
			break;
		case 5:
			if (!string.IsNullOrEmpty(_selectedDevice.Product.SpecialPreInstructions))
			{
				prepareLabel.Text = _selectedDevice.Product.SpecialPreInstructions;
				ShowPage(6);
			}
			else
			{
				await RunDownloadAsync();
			}
			break;
		case 6:
			await RunDownloadAsync();
			break;
		case 9:
			RestartWizard();
			break;
		case 1:
		case 7:
		case 8:
			break;
		}
	}

	private void RestartWizard()
	{
		foreach (MidiTargetDevice device in _devices)
		{
			device.Dispose();
		}
		_devices.Clear();
		deviceList.Items.Clear();
		revisionList.Items.Clear();
		_products.Clear();
		_selectedDevice = null;
		_selectedRevision = null;
		_imageData = null;
		_resultSuccess = false;
		filterNewest.Checked = true;
		filterAll.Checked = false;
		dryRunCheck.Checked = false;
		ShowPage(0);
	}

	private async Task RunScanAsync()
	{
		_busy = true;
		UpdateNavButtons();
		ShowPage(1);
		scanStatus.Text = "Locating targets file...";
		try
		{
			_cts = new CancellationTokenSource();
			string xmlText = await Task.Run(() => TargetsDownloader.DownloadAsync(AppContext.BaseDirectory, delegate(string s)
			{
				SafeInvoke(delegate
				{
					scanStatus.Text = s;
				});
			}, _cts.Token)).ConfigureAwait(continueOnCapturedContext: true);
			scanStatus.Text = "Downloading Update Information...";
			_products = UpdateTargetsParser.Parse(xmlText);
			UpdateLog.Write($"XML parsed: {_products.Count} products");
			scanStatus.Text = "Please wait while we look for connected devices...";
			_devices.Clear();
			List<MidiTargetDevice> collection = await Task.Run(() => DeviceScanner.Scan(_products, delegate(string s)
			{
				SafeInvoke(delegate
				{
					scanStatus.Text = s;
				});
			}, _cts.Token)).ConfigureAwait(continueOnCapturedContext: true);
			_devices.AddRange(collection);
			deviceList.BeginUpdate();
			deviceList.Items.Clear();
			foreach (MidiTargetDevice device in _devices)
			{
				deviceList.Items.Add(device.FormatDisplayString());
			}
			deviceList.EndUpdate();
			if (deviceList.Items.Count > 0)
			{
				deviceList.SelectedIndex = 0;
			}
			UpdateLog.Write($"UI device page: _devices={_devices.Count}, listboxItems={deviceList.Items.Count}, first=\"{((deviceList.Items.Count > 0) ? deviceList.Items[0] : "<none>")}\"");
			ShowPage(2);
			if (_devices.Count != 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("MIDI input devices:");
			StringBuilder stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler;
			foreach (string item in MidiPorts.InputNames())
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
				handler.AppendLiteral("  \"");
				handler.AppendFormatted(item);
				handler.AppendLiteral("\"");
				stringBuilder3.AppendLine(ref handler);
			}
			stringBuilder.AppendLine("MIDI output devices:");
			foreach (string item2 in MidiPorts.OutputNames())
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
				handler.AppendLiteral("  \"");
				handler.AppendFormatted(item2);
				handler.AppendLiteral("\"");
				stringBuilder4.AppendLine(ref handler);
			}
			stringBuilder.AppendLine();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
			handler.AppendLiteral("Session log: ");
			handler.AppendFormatted(UpdateLog.LogPath);
			stringBuilder5.AppendLine(ref handler);
			ShowResult("No Devices Were Found", "No supported devices were detected", "Please verify that a compatible device is:\r\n\t-Connected to your computer\r\n\t-Powered on\r\n\t-Not being used by another application\r\n\r\n" + stringBuilder.ToString());
		}
		catch (OperationCanceledException)
		{
			UpdateLog.Write("Scan cancelled");
			ShowResult("Update Cancelled", "The update process was aborted", "");
		}
		catch (InvalidOperationException ex2)
		{
			UpdateLog.Write("Scan error: " + ex2.GetType().Name + ": " + ex2.Message);
			ShowResult("Invalid Targets File", "The downloaded targets file is corrupt or invalid", ex2.Message);
		}
		catch (Exception ex3)
		{
			UpdateLog.Write($"Scan error: {ex3.GetType().Name}: {ex3.Message}\r\n{ex3.StackTrace}");
			ShowResult("Unable to Connect", "A server connection could not be established", "A connection to the remote server could not be established. The server may be temporarily unavailable or you may need to manually connect to the internet first.\r\n\r\n" + ex3.Message);
		}
		finally
		{
			_busy = false;
			UpdateNavButtons();
		}
	}

	private void BuildRevisionList()
	{
		string current = _selectedDevice.CurrentVersion;
		if (filterNewest.Checked)
		{
			UpdateConfig updateConfig = _selectedDevice.Product.Revisions.Where((UpdateConfig r) => VersionComparer.IsNewer(r.Version, current)).OrderByDescending((UpdateConfig r) => r, Comparer<UpdateConfig>.Create((UpdateConfig x, UpdateConfig y) => VersionComparer.Compare(x.Version, y.Version))).FirstOrDefault();
			if (updateConfig == null)
			{
				ShowResult("No Updates Were Found", "There are no updates available for your device at this time. Please check back periodically.", "Your device's firmware is already up to date");
				return;
			}
			_revisions = new List<UpdateConfig> { updateConfig };
		}
		else
		{
			_revisions = new List<UpdateConfig>(_selectedDevice.Product.Revisions);
		}
		revisionList.Items.Clear();
		foreach (UpdateConfig revision in _revisions)
		{
			revisionList.Items.Add(revision.ToString());
		}
		if (revisionList.Items.Count > 0)
		{
			revisionList.SelectedIndex = 0;
		}
		ShowPage(4);
	}

	private void ShowConfirm()
	{
		confirmText.Text = $"Are you sure you want to update the device: {_selectedDevice.FormatDisplayString()} to firmware version {_selectedRevision.Version}?";
		confirmCheck.Checked = false;
		ShowPage(5);
	}

	private async Task RunDownloadAsync()
	{
		_busy = true;
		UpdateNavButtons();
		ShowPage(7);
		downloadStatus.Text = "Connecting...";
		try
		{
			_cts = new CancellationTokenSource();
			_imageData = await Task.Run(() => FirmwareDownloader.DownloadAsync(_selectedRevision.ImageUrl, delegate(string s)
			{
				SafeInvoke(delegate
				{
					downloadStatus.Text = s;
				});
			}, _cts.Token)).ConfigureAwait(continueOnCapturedContext: true);
			await RunUpdateAsync();
		}
		catch (OperationCanceledException)
		{
			ShowResult("Update Cancelled", "The update process was aborted", "");
		}
		catch (Exception ex2)
		{
			ShowResult("Unable to Connect", "A server connection could not be established", ex2.Message);
		}
		finally
		{
			_busy = false;
			UpdateNavButtons();
		}
	}

	private async Task RunUpdateAsync()
	{
		ShowPage(8);
		updateStatus.Text = "Initializing the device...";
		updateProgress.Value = 0;
		updatePercentLabel.Text = "0%";
		updateSpeedLabel.Text = "";
		updateEtaLabel.Text = "";
		try
		{
			DigBinImage digBinImage;
			try
			{
				digBinImage = DigBinImage.Parse(_imageData);
			}
			catch (Exception ex)
			{
				ShowResult("Update Failed", "The downloaded image is corrupt or invalid", ex.Message);
				return;
			}
			bool dryRun = dryRunCheck.Checked;
			long totalBytes = digBinImage.Records.Sum((DigBinImage.Record r) => r.Size);
			updateStatus.Text = $"{(dryRun ? "SAFE TEST MODE - no data will be written. " : "")}Image: {digBinImage.Records.Count} records, {totalBytes:N0} data bytes. " + "Initializing the device...";
			_updateStopwatch.Restart();
			_cts = new CancellationTokenSource();
			await Task.Run(() => _selectedDevice.PerformUpdate(_imageData, delegate(string s)
			{
				MainForm mainForm = this;
				SafeInvoke(delegate
				{
					mainForm.updateStatus.Text = s;
				});
			}, delegate(double f)
			{
				SafeInvoke(delegate
				{
					UpdateProgressUi(f, totalBytes);
				});
			}, _cts.Token, dryRun)).ConfigureAwait(continueOnCapturedContext: true);
			_updateStopwatch.Stop();
			if (dryRun)
			{
				ShowResult("Test Complete", "Handshake verified, no data was written to the device.", "The device was put into update mode and responded correctly to the handshake. Power-cycle the device to return it to normal operation.\r\n\r\nSession log: " + UpdateLog.LogPath);
			}
			else
			{
				ShowResult("Update Succeeded", "The update completed successfully", (_selectedRevision.SpecialPostInstructions.Length > 0) ? _selectedRevision.SpecialPostInstructions : "Your device is now ready to use", success: true);
			}
		}
		catch (OperationCanceledException)
		{
			ShowResult("Update Cancelled", "The update process was aborted", "");
		}
		catch (CommException ex3)
		{
			ShowResult("Update Failed", "A failure occurred while updating the device's firmware", ex3.Message + "\r\n\r\nSession log: " + UpdateLog.LogPath);
		}
		catch (Exception ex4)
		{
			ShowResult("Update Failed", "A failure occurred while updating the device's firmware", ex4.Message + "\r\n\r\nSession log: " + UpdateLog.LogPath);
		}
	}

	private void ShowResult(string title, string body, string detail, bool success = false)
	{
		_resultSuccess = success;
		resultTitle.Text = title;
		resultBody.Text = body;
		resultDetail.Text = detail;
		ShowPage(9);
	}

	private void SafeInvoke(Action a)
	{
		try
		{
			if (!base.IsDisposed && base.IsHandleCreated)
			{
				BeginInvoke(a);
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (InvalidOperationException)
		{
		}
	}

	private void UpdateProgressUi(double fraction, long totalBytes)
	{
		if (fraction < 0.0)
		{
			fraction = 0.0;
		}
		if (fraction > 1.0)
		{
			fraction = 1.0;
		}
		int value = (int)(fraction * 100.0);
		updateProgress.Value = value;
		updatePercentLabel.Text = $"{value}%";
		double totalSeconds = _updateStopwatch.Elapsed.TotalSeconds;
		if (!(totalSeconds < 0.5) && !(fraction <= 0.0))
		{
			long num = (long)(fraction * (double)totalBytes);
			double num2 = (double)num / totalSeconds;
			updateSpeedLabel.Text = FormatSpeed(num2);
			if (num2 > 1.0)
			{
				double seconds = Math.Max(0.0, (double)(totalBytes - num) / num2);
				updateEtaLabel.Text = "ETA " + FormatDuration(seconds);
			}
		}
	}

	private static string FormatSpeed(double bytesPerSecond)
	{
		if (!(bytesPerSecond < 1024.0))
		{
			if (!(bytesPerSecond < 1048576.0))
			{
				return $"{bytesPerSecond / 1048576.0:0.0} MB/s";
			}
			return $"{bytesPerSecond / 1024.0:0.0} KB/s";
		}
		return $"{bytesPerSecond:0} B/s";
	}

	private static string FormatDuration(double seconds)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Ceiling(seconds));
		if (!(timeSpan.TotalHours >= 1.0))
		{
			return timeSpan.ToString("m\\:ss");
		}
		return timeSpan.ToString("h\\:mm\\:ss");
	}

	private void UpdateProgressBorder_Paint(object sender, PaintEventArgs e)
	{
		ControlPaint.DrawBorder(e.Graphics, updateProgressBorder.ClientRectangle, Color.Silver, ButtonBorderStyle.Solid);
	}

	private void QuitButton_Click(object sender, EventArgs e)
	{
		Close();
	}

	private async void NextButton_Click(object sender, EventArgs e)
	{
		await OnNextAsync();
	}

	private void BackButton_Click(object sender, EventArgs e)
	{
		OnBack();
	}

	private void CancelButton_Click(object sender, EventArgs e)
	{
		_cts.Cancel();
	}

	private void DeviceList_SelectedIndexChanged(object sender, EventArgs e)
	{
		UpdateNavButtons();
	}

	private void RevisionList_SelectedIndexChanged(object sender, EventArgs e)
	{
		UpdateNavButtons();
	}

	private void ConfirmCheck_CheckedChanged(object sender, EventArgs e)
	{
		UpdateNavButtons();
	}

	private void FilterNewest_CheckedChanged(object sender, EventArgs e)
	{
		if (!_suppressFilterEvents)
		{
			_suppressFilterEvents = true;
			if (filterNewest.Checked)
			{
				filterAll.Checked = false;
			}
			else if (!filterAll.Checked)
			{
				filterNewest.Checked = true;
			}
			_suppressFilterEvents = false;
			UpdateNavButtons();
		}
	}

	private void FilterAll_CheckedChanged(object sender, EventArgs e)
	{
		if (!_suppressFilterEvents)
		{
			_suppressFilterEvents = true;
			if (filterAll.Checked)
			{
				filterNewest.Checked = false;
			}
			else if (!filterNewest.Checked)
			{
				filterAll.Checked = true;
			}
			_suppressFilterEvents = false;
			UpdateNavButtons();
		}
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NetUpdaterClone.MainForm));
		this.welcomePage = new System.Windows.Forms.Panel();
		this.welcomePageTitle = new System.Windows.Forms.Label();
		this.welcomePageBody = new System.Windows.Forms.Label();
		this.scanPage = new System.Windows.Forms.Panel();
		this.scanPageTitle = new System.Windows.Forms.Label();
		this.scanPageBody = new System.Windows.Forms.Label();
		this.scanStatus = new System.Windows.Forms.Label();
		this.devicePage = new System.Windows.Forms.Panel();
		this.deviceList = new System.Windows.Forms.ListBox();
		this.devicePageTitle = new System.Windows.Forms.Label();
		this.devicePageBody = new System.Windows.Forms.Label();
		this.filterPage = new System.Windows.Forms.Panel();
		this.filterPageTitle = new System.Windows.Forms.Label();
		this.filterPageBody = new System.Windows.Forms.Label();
		this.filterNewest = new System.Windows.Forms.CheckBox();
		this.filterAll = new System.Windows.Forms.CheckBox();
		this.revisionPage = new System.Windows.Forms.Panel();
		this.revisionList = new System.Windows.Forms.ListBox();
		this.revisionPageTitle = new System.Windows.Forms.Label();
		this.revisionPageBody = new System.Windows.Forms.Label();
		this.confirmPage = new System.Windows.Forms.Panel();
		this.confirmPageTitle = new System.Windows.Forms.Label();
		this.confirmPageBody = new System.Windows.Forms.Label();
		this.confirmText = new System.Windows.Forms.TextBox();
		this.confirmCheck = new System.Windows.Forms.CheckBox();
		this.dryRunCheck = new System.Windows.Forms.CheckBox();
		this.preparePage = new System.Windows.Forms.Panel();
		this.prepareLabel = new System.Windows.Forms.Label();
		this.preparePageTitle = new System.Windows.Forms.Label();
		this.downloadPage = new System.Windows.Forms.Panel();
		this.downloadPageTitle = new System.Windows.Forms.Label();
		this.downloadPageBody = new System.Windows.Forms.Label();
		this.downloadStatus = new System.Windows.Forms.Label();
		this.downloadProgress = new System.Windows.Forms.ProgressBar();
		this.updatePage = new System.Windows.Forms.Panel();
		this.updatePageTitle = new System.Windows.Forms.Label();
		this.updatePageBody = new System.Windows.Forms.Label();
		this.updateStatus = new System.Windows.Forms.Label();
		this.updateProgressBorder = new System.Windows.Forms.Panel();
		this.updateProgress = new System.Windows.Forms.ProgressBar();
		this.updatePercentLabel = new System.Windows.Forms.Label();
		this.updateSpeedLabel = new System.Windows.Forms.Label();
		this.updateEtaLabel = new System.Windows.Forms.Label();
		this.resultPage = new System.Windows.Forms.Panel();
		this.resultTitle = new System.Windows.Forms.Label();
		this.resultBody = new System.Windows.Forms.Label();
		this.resultDetail = new System.Windows.Forms.Label();
		this.navPanel = new System.Windows.Forms.Panel();
		this.quitButton = new System.Windows.Forms.Button();
		this.backButton = new System.Windows.Forms.Button();
		this.cancelButton = new System.Windows.Forms.Button();
		this.nextButton = new System.Windows.Forms.Button();
		this.welcomePage.SuspendLayout();
		this.scanPage.SuspendLayout();
		this.devicePage.SuspendLayout();
		this.filterPage.SuspendLayout();
		this.revisionPage.SuspendLayout();
		this.confirmPage.SuspendLayout();
		this.preparePage.SuspendLayout();
		this.downloadPage.SuspendLayout();
		this.updatePage.SuspendLayout();
		this.updateProgressBorder.SuspendLayout();
		this.resultPage.SuspendLayout();
		this.navPanel.SuspendLayout();
		base.SuspendLayout();
		this.welcomePage.Controls.Add(this.welcomePageTitle);
		this.welcomePage.Controls.Add(this.welcomePageBody);
		this.welcomePage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.welcomePage.Location = new System.Drawing.Point(0, 0);
		this.welcomePage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.welcomePage.Name = "welcomePage";
		this.welcomePage.Size = new System.Drawing.Size(714, 833);
		this.welcomePage.TabIndex = 0;
		this.welcomePageTitle.AutoSize = true;
		this.welcomePageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.welcomePageTitle.Location = new System.Drawing.Point(23, 27);
		this.welcomePageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.welcomePageTitle.Name = "welcomePageTitle";
		this.welcomePageTitle.Size = new System.Drawing.Size(464, 36);
		this.welcomePageTitle.TabIndex = 0;
		this.welcomePageTitle.Text = "DigiTech RP Series Firmware Updater";
		this.welcomePageBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.welcomePageBody.Location = new System.Drawing.Point(26, 80);
		this.welcomePageBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.welcomePageBody.Name = "welcomePageBody";
		this.welcomePageBody.Size = new System.Drawing.Size(657, 317);
		this.welcomePageBody.TabIndex = 1;
		this.welcomePageBody.Text = resources.GetString("welcomePageBody.Text");
		this.scanPage.Controls.Add(this.scanPageTitle);
		this.scanPage.Controls.Add(this.scanPageBody);
		this.scanPage.Controls.Add(this.scanStatus);
		this.scanPage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.scanPage.Location = new System.Drawing.Point(0, 0);
		this.scanPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.scanPage.Name = "scanPage";
		this.scanPage.Size = new System.Drawing.Size(714, 833);
		this.scanPage.TabIndex = 1;
		this.scanPageTitle.AutoSize = true;
		this.scanPageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.scanPageTitle.Location = new System.Drawing.Point(23, 27);
		this.scanPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.scanPageTitle.Name = "scanPageTitle";
		this.scanPageTitle.Size = new System.Drawing.Size(505, 36);
		this.scanPageTitle.TabIndex = 0;
		this.scanPageTitle.Text = "Checking for available firmware updates";
		this.scanPageBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.scanPageBody.Location = new System.Drawing.Point(26, 80);
		this.scanPageBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.scanPageBody.Name = "scanPageBody";
		this.scanPageBody.Size = new System.Drawing.Size(657, 67);
		this.scanPageBody.TabIndex = 1;
		this.scanPageBody.Text = "Downloading Update Information...";
		this.scanStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.scanStatus.Location = new System.Drawing.Point(26, 250);
		this.scanStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.scanStatus.Name = "scanStatus";
		this.scanStatus.Size = new System.Drawing.Size(657, 200);
		this.scanStatus.TabIndex = 2;
		this.scanStatus.Text = "Locating targets file...";
		this.devicePage.Controls.Add(this.deviceList);
		this.devicePage.Controls.Add(this.devicePageTitle);
		this.devicePage.Controls.Add(this.devicePageBody);
		this.devicePage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.devicePage.Location = new System.Drawing.Point(0, 0);
		this.devicePage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.devicePage.Name = "devicePage";
		this.devicePage.Size = new System.Drawing.Size(714, 833);
		this.devicePage.TabIndex = 2;
		this.deviceList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.deviceList.IntegralHeight = false;
		this.deviceList.Location = new System.Drawing.Point(26, 160);
		this.deviceList.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.deviceList.Name = "deviceList";
		this.deviceList.Size = new System.Drawing.Size(655, 364);
		this.deviceList.TabIndex = 2;
		this.deviceList.SelectedIndexChanged += new System.EventHandler(DeviceList_SelectedIndexChanged);
		this.devicePageTitle.AutoSize = true;
		this.devicePageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.devicePageTitle.Location = new System.Drawing.Point(23, 27);
		this.devicePageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.devicePageTitle.Name = "devicePageTitle";
		this.devicePageTitle.Size = new System.Drawing.Size(371, 36);
		this.devicePageTitle.TabIndex = 0;
		this.devicePageTitle.Text = "Select a device to be updated";
		this.devicePageBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.devicePageBody.Location = new System.Drawing.Point(26, 80);
		this.devicePageBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.devicePageBody.Name = "devicePageBody";
		this.devicePageBody.Size = new System.Drawing.Size(657, 67);
		this.devicePageBody.TabIndex = 1;
		this.devicePageBody.Text = "Select a device";
		this.filterPage.Controls.Add(this.filterPageTitle);
		this.filterPage.Controls.Add(this.filterPageBody);
		this.filterPage.Controls.Add(this.filterNewest);
		this.filterPage.Controls.Add(this.filterAll);
		this.filterPage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.filterPage.Location = new System.Drawing.Point(0, 0);
		this.filterPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.filterPage.Name = "filterPage";
		this.filterPage.Size = new System.Drawing.Size(714, 833);
		this.filterPage.TabIndex = 3;
		this.filterPageTitle.AutoSize = true;
		this.filterPageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.filterPageTitle.Location = new System.Drawing.Point(23, 27);
		this.filterPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.filterPageTitle.Name = "filterPageTitle";
		this.filterPageTitle.Size = new System.Drawing.Size(410, 36);
		this.filterPageTitle.TabIndex = 0;
		this.filterPageTitle.Text = "Select a version filtering method";
		this.filterPageBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.filterPageBody.Location = new System.Drawing.Point(26, 80);
		this.filterPageBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.filterPageBody.Name = "filterPageBody";
		this.filterPageBody.Size = new System.Drawing.Size(657, 67);
		this.filterPageBody.TabIndex = 1;
		this.filterPageBody.Text = "Version Filtering";
		this.filterNewest.AutoEllipsis = true;
		this.filterNewest.Checked = true;
		this.filterNewest.CheckState = System.Windows.Forms.CheckState.Checked;
		this.filterNewest.Location = new System.Drawing.Point(26, 183);
		this.filterNewest.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.filterNewest.Name = "filterNewest";
		this.filterNewest.Size = new System.Drawing.Size(657, 73);
		this.filterNewest.TabIndex = 2;
		this.filterNewest.Text = "Only show the latest version newer than mine (recommended)";
		this.filterNewest.CheckedChanged += new System.EventHandler(FilterNewest_CheckedChanged);
		this.filterAll.AutoEllipsis = true;
		this.filterAll.Location = new System.Drawing.Point(26, 267);
		this.filterAll.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.filterAll.Name = "filterAll";
		this.filterAll.Size = new System.Drawing.Size(657, 50);
		this.filterAll.TabIndex = 3;
		this.filterAll.Text = "Show all available versions";
		this.filterAll.CheckedChanged += new System.EventHandler(FilterAll_CheckedChanged);
		this.revisionPage.Controls.Add(this.revisionList);
		this.revisionPage.Controls.Add(this.revisionPageTitle);
		this.revisionPage.Controls.Add(this.revisionPageBody);
		this.revisionPage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.revisionPage.Location = new System.Drawing.Point(0, 0);
		this.revisionPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.revisionPage.Name = "revisionPage";
		this.revisionPage.Size = new System.Drawing.Size(714, 833);
		this.revisionPage.TabIndex = 4;
		this.revisionList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.revisionList.IntegralHeight = false;
		this.revisionList.Location = new System.Drawing.Point(26, 160);
		this.revisionList.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.revisionList.Name = "revisionList";
		this.revisionList.Size = new System.Drawing.Size(655, 364);
		this.revisionList.TabIndex = 2;
		this.revisionList.SelectedIndexChanged += new System.EventHandler(RevisionList_SelectedIndexChanged);
		this.revisionPageTitle.AutoSize = true;
		this.revisionPageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.revisionPageTitle.Location = new System.Drawing.Point(23, 27);
		this.revisionPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.revisionPageTitle.Name = "revisionPageTitle";
		this.revisionPageTitle.Size = new System.Drawing.Size(277, 36);
		this.revisionPageTitle.TabIndex = 0;
		this.revisionPageTitle.Text = "Updates are Available";
		this.revisionPageBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.revisionPageBody.Location = new System.Drawing.Point(26, 80);
		this.revisionPageBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.revisionPageBody.Name = "revisionPageBody";
		this.revisionPageBody.Size = new System.Drawing.Size(657, 67);
		this.revisionPageBody.TabIndex = 1;
		this.revisionPageBody.Text = "Select the firmware version to install";
		this.confirmPage.Controls.Add(this.confirmPageTitle);
		this.confirmPage.Controls.Add(this.confirmPageBody);
		this.confirmPage.Controls.Add(this.confirmText);
		this.confirmPage.Controls.Add(this.confirmCheck);
		this.confirmPage.Controls.Add(this.dryRunCheck);
		this.confirmPage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.confirmPage.Location = new System.Drawing.Point(0, 0);
		this.confirmPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.confirmPage.Name = "confirmPage";
		this.confirmPage.Size = new System.Drawing.Size(714, 833);
		this.confirmPage.TabIndex = 5;
		this.confirmPageTitle.AutoSize = true;
		this.confirmPageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.confirmPageTitle.Location = new System.Drawing.Point(23, 27);
		this.confirmPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.confirmPageTitle.Name = "confirmPageTitle";
		this.confirmPageTitle.Size = new System.Drawing.Size(272, 36);
		this.confirmPageTitle.TabIndex = 0;
		this.confirmPageTitle.Text = "Confirm your choices";
		this.confirmPageBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.confirmPageBody.Location = new System.Drawing.Point(26, 80);
		this.confirmPageBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.confirmPageBody.Name = "confirmPageBody";
		this.confirmPageBody.Size = new System.Drawing.Size(657, 67);
		this.confirmPageBody.TabIndex = 1;
		this.confirmPageBody.Text = "Confirm";
		this.confirmText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.confirmText.Location = new System.Drawing.Point(26, 160);
		this.confirmText.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.confirmText.Multiline = true;
		this.confirmText.Name = "confirmText";
		this.confirmText.ReadOnly = true;
		this.confirmText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.confirmText.Size = new System.Drawing.Size(655, 231);
		this.confirmText.TabIndex = 2;
		this.confirmCheck.Location = new System.Drawing.Point(26, 408);
		this.confirmCheck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.confirmCheck.Name = "confirmCheck";
		this.confirmCheck.Size = new System.Drawing.Size(657, 50);
		this.confirmCheck.TabIndex = 3;
		this.confirmCheck.Text = "Yes, I realize my settings may be lost.";
		this.confirmCheck.CheckedChanged += new System.EventHandler(ConfirmCheck_CheckedChanged);
		this.dryRunCheck.ForeColor = System.Drawing.Color.Firebrick;
		this.dryRunCheck.Location = new System.Drawing.Point(26, 475);
		this.dryRunCheck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.dryRunCheck.Name = "dryRunCheck";
		this.dryRunCheck.Size = new System.Drawing.Size(657, 67);
		this.dryRunCheck.TabIndex = 4;
		this.dryRunCheck.Text = "SAFE TEST MODE: verify handshake only, write NOTHING to the device";
		this.preparePage.Controls.Add(this.prepareLabel);
		this.preparePage.Controls.Add(this.preparePageTitle);
		this.preparePage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.preparePage.Location = new System.Drawing.Point(0, 0);
		this.preparePage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.preparePage.Name = "preparePage";
		this.preparePage.Size = new System.Drawing.Size(714, 833);
		this.preparePage.TabIndex = 6;
		this.prepareLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.prepareLabel.Location = new System.Drawing.Point(26, 160);
		this.prepareLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.prepareLabel.Name = "prepareLabel";
		this.prepareLabel.Size = new System.Drawing.Size(657, 367);
		this.prepareLabel.TabIndex = 1;
		this.preparePageTitle.AutoSize = true;
		this.preparePageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.preparePageTitle.Location = new System.Drawing.Point(23, 27);
		this.preparePageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.preparePageTitle.Name = "preparePageTitle";
		this.preparePageTitle.Size = new System.Drawing.Size(238, 36);
		this.preparePageTitle.TabIndex = 0;
		this.preparePageTitle.Text = "Prepare to Update";
		this.downloadPage.Controls.Add(this.downloadPageTitle);
		this.downloadPage.Controls.Add(this.downloadPageBody);
		this.downloadPage.Controls.Add(this.downloadStatus);
		this.downloadPage.Controls.Add(this.downloadProgress);
		this.downloadPage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.downloadPage.Location = new System.Drawing.Point(0, 0);
		this.downloadPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.downloadPage.Name = "downloadPage";
		this.downloadPage.Size = new System.Drawing.Size(714, 833);
		this.downloadPage.TabIndex = 7;
		this.downloadPageTitle.AutoSize = true;
		this.downloadPageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.downloadPageTitle.Location = new System.Drawing.Point(23, 27);
		this.downloadPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.downloadPageTitle.Name = "downloadPageTitle";
		this.downloadPageTitle.Size = new System.Drawing.Size(296, 36);
		this.downloadPageTitle.TabIndex = 0;
		this.downloadPageTitle.Text = "Downloading Update...";
		this.downloadPageBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.downloadPageBody.Location = new System.Drawing.Point(26, 80);
		this.downloadPageBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.downloadPageBody.Name = "downloadPageBody";
		this.downloadPageBody.Size = new System.Drawing.Size(657, 67);
		this.downloadPageBody.TabIndex = 1;
		this.downloadPageBody.Text = "Downloading the firmware image";
		this.downloadStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.downloadStatus.Location = new System.Drawing.Point(26, 200);
		this.downloadStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.downloadStatus.Name = "downloadStatus";
		this.downloadStatus.Size = new System.Drawing.Size(657, 100);
		this.downloadStatus.TabIndex = 2;
		this.downloadStatus.Text = "Connecting...";
		this.downloadProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.downloadProgress.Location = new System.Drawing.Point(26, 317);
		this.downloadProgress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.downloadProgress.Name = "downloadProgress";
		this.downloadProgress.Size = new System.Drawing.Size(657, 33);
		this.downloadProgress.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
		this.downloadProgress.TabIndex = 3;
		this.updatePage.Controls.Add(this.updatePageTitle);
		this.updatePage.Controls.Add(this.updatePageBody);
		this.updatePage.Controls.Add(this.updateStatus);
		this.updatePage.Controls.Add(this.updateProgressBorder);
		this.updatePage.Controls.Add(this.updatePercentLabel);
		this.updatePage.Controls.Add(this.updateSpeedLabel);
		this.updatePage.Controls.Add(this.updateEtaLabel);
		this.updatePage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.updatePage.Location = new System.Drawing.Point(0, 0);
		this.updatePage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.updatePage.Name = "updatePage";
		this.updatePage.Size = new System.Drawing.Size(714, 833);
		this.updatePage.TabIndex = 8;
		this.updatePageTitle.AutoSize = true;
		this.updatePageTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.updatePageTitle.Location = new System.Drawing.Point(23, 27);
		this.updatePageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.updatePageTitle.Name = "updatePageTitle";
		this.updatePageTitle.Size = new System.Drawing.Size(358, 36);
		this.updatePageTitle.TabIndex = 0;
		this.updatePageTitle.Text = "Updating Device Firmware...";
		this.updatePageBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.updatePageBody.Location = new System.Drawing.Point(26, 80);
		this.updatePageBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.updatePageBody.Name = "updatePageBody";
		this.updatePageBody.Size = new System.Drawing.Size(657, 67);
		this.updatePageBody.TabIndex = 1;
		this.updatePageBody.Text = "Do not disconnect the device while updating";
		this.updateStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.updateStatus.Location = new System.Drawing.Point(26, 200);
		this.updateStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.updateStatus.Name = "updateStatus";
		this.updateStatus.Size = new System.Drawing.Size(657, 100);
		this.updateStatus.TabIndex = 2;
		this.updateStatus.Text = "Initializing the device...";
		this.updateProgressBorder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.updateProgressBorder.Controls.Add(this.updateProgress);
		this.updateProgressBorder.Location = new System.Drawing.Point(24, 315);
		this.updateProgressBorder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.updateProgressBorder.Name = "updateProgressBorder";
		this.updateProgressBorder.Size = new System.Drawing.Size(660, 37);
		this.updateProgressBorder.TabIndex = 3;
		this.updateProgressBorder.Paint += new System.Windows.Forms.PaintEventHandler(UpdateProgressBorder_Paint);
		this.updateProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.updateProgress.Location = new System.Drawing.Point(1, 2);
		this.updateProgress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.updateProgress.Name = "updateProgress";
		this.updateProgress.Size = new System.Drawing.Size(657, 33);
		this.updateProgress.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
		this.updateProgress.TabIndex = 0;
		this.updatePercentLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.updatePercentLabel.Location = new System.Drawing.Point(26, 360);
		this.updatePercentLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.updatePercentLabel.Name = "updatePercentLabel";
		this.updatePercentLabel.Size = new System.Drawing.Size(657, 30);
		this.updatePercentLabel.TabIndex = 4;
		this.updatePercentLabel.Text = "0%";
		this.updatePercentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.updateSpeedLabel.Location = new System.Drawing.Point(26, 400);
		this.updateSpeedLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.updateSpeedLabel.Name = "updateSpeedLabel";
		this.updateSpeedLabel.Size = new System.Drawing.Size(314, 30);
		this.updateSpeedLabel.TabIndex = 5;
		this.updateEtaLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.updateEtaLabel.Location = new System.Drawing.Point(369, 400);
		this.updateEtaLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.updateEtaLabel.Name = "updateEtaLabel";
		this.updateEtaLabel.Size = new System.Drawing.Size(314, 30);
		this.updateEtaLabel.TabIndex = 6;
		this.updateEtaLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.resultPage.Controls.Add(this.resultTitle);
		this.resultPage.Controls.Add(this.resultBody);
		this.resultPage.Controls.Add(this.resultDetail);
		this.resultPage.Dock = System.Windows.Forms.DockStyle.Fill;
		this.resultPage.Location = new System.Drawing.Point(0, 0);
		this.resultPage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.resultPage.Name = "resultPage";
		this.resultPage.Size = new System.Drawing.Size(714, 833);
		this.resultPage.TabIndex = 9;
		this.resultTitle.AutoSize = true;
		this.resultTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
		this.resultTitle.Location = new System.Drawing.Point(23, 27);
		this.resultTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.resultTitle.Name = "resultTitle";
		this.resultTitle.Size = new System.Drawing.Size(0, 36);
		this.resultTitle.TabIndex = 0;
		this.resultBody.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.resultBody.Location = new System.Drawing.Point(26, 87);
		this.resultBody.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.resultBody.Name = "resultBody";
		this.resultBody.Size = new System.Drawing.Size(657, 150);
		this.resultBody.TabIndex = 1;
		this.resultDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.resultDetail.Location = new System.Drawing.Point(26, 267);
		this.resultDetail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.resultDetail.Name = "resultDetail";
		this.resultDetail.Size = new System.Drawing.Size(657, 350);
		this.resultDetail.TabIndex = 2;
		this.navPanel.Controls.Add(this.quitButton);
		this.navPanel.Controls.Add(this.backButton);
		this.navPanel.Controls.Add(this.cancelButton);
		this.navPanel.Controls.Add(this.nextButton);
		this.navPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.navPanel.Location = new System.Drawing.Point(0, 833);
		this.navPanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.navPanel.Name = "navPanel";
		this.navPanel.Size = new System.Drawing.Size(714, 100);
		this.navPanel.TabIndex = 10;
		this.quitButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.quitButton.Location = new System.Drawing.Point(17, 30);
		this.quitButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.quitButton.Name = "quitButton";
		this.quitButton.Size = new System.Drawing.Size(129, 47);
		this.quitButton.TabIndex = 0;
		this.quitButton.Text = "Quit";
		this.quitButton.Click += new System.EventHandler(QuitButton_Click);
		this.backButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.backButton.Location = new System.Drawing.Point(423, 30);
		this.backButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.backButton.Name = "backButton";
		this.backButton.Size = new System.Drawing.Size(129, 47);
		this.backButton.TabIndex = 1;
		this.backButton.Text = "< Back";
		this.backButton.Click += new System.EventHandler(BackButton_Click);
		this.cancelButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cancelButton.Location = new System.Drawing.Point(423, 30);
		this.cancelButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.cancelButton.Name = "cancelButton";
		this.cancelButton.Size = new System.Drawing.Size(129, 47);
		this.cancelButton.TabIndex = 2;
		this.cancelButton.Text = "Cancel";
		this.cancelButton.Visible = false;
		this.cancelButton.Click += new System.EventHandler(CancelButton_Click);
		this.nextButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.nextButton.Location = new System.Drawing.Point(560, 30);
		this.nextButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.nextButton.Name = "nextButton";
		this.nextButton.Size = new System.Drawing.Size(129, 47);
		this.nextButton.TabIndex = 3;
		this.nextButton.Text = "Next >";
		this.nextButton.Click += new System.EventHandler(NextButton_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(10f, 25f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(714, 933);
		base.Controls.Add(this.welcomePage);
		base.Controls.Add(this.scanPage);
		base.Controls.Add(this.devicePage);
		base.Controls.Add(this.filterPage);
		base.Controls.Add(this.revisionPage);
		base.Controls.Add(this.confirmPage);
		base.Controls.Add(this.preparePage);
		base.Controls.Add(this.downloadPage);
		base.Controls.Add(this.updatePage);
		base.Controls.Add(this.resultPage);
		base.Controls.Add(this.navPanel);
		this.Font = new System.Drawing.Font("Segoe UI", 9f);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		base.MaximizeBox = false;
		this.MinimumSize = new System.Drawing.Size(705, 896);
		base.Name = "MainForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "DigiTech RP Series Firmware Updater";
		this.welcomePage.ResumeLayout(false);
		this.welcomePage.PerformLayout();
		this.scanPage.ResumeLayout(false);
		this.scanPage.PerformLayout();
		this.devicePage.ResumeLayout(false);
		this.devicePage.PerformLayout();
		this.filterPage.ResumeLayout(false);
		this.filterPage.PerformLayout();
		this.revisionPage.ResumeLayout(false);
		this.revisionPage.PerformLayout();
		this.confirmPage.ResumeLayout(false);
		this.confirmPage.PerformLayout();
		this.preparePage.ResumeLayout(false);
		this.preparePage.PerformLayout();
		this.downloadPage.ResumeLayout(false);
		this.downloadPage.PerformLayout();
		this.updatePage.ResumeLayout(false);
		this.updatePage.PerformLayout();
		this.updateProgressBorder.ResumeLayout(false);
		this.resultPage.ResumeLayout(false);
		this.resultPage.PerformLayout();
		this.navPanel.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
