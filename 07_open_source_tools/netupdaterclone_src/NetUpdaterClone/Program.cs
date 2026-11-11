using System;
using System.Threading;
using System.Windows.Forms;

namespace NetUpdaterClone;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		bool createdNew;
		using (new Mutex(initiallyOwned: true, "Local\\DigiTechRpUpdater_SingleInstance", out createdNew))
		{
			if (!createdNew)
			{
				MessageBox.Show("DigiTech RP Series Firmware Updater is already running.", "DigiTech RP Series Firmware Updater", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			ApplicationConfiguration.Initialize();
			Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
			Application.SetColorMode(SystemColorMode.Dark);
			Application.Run(new MainForm());
		}
	}
}
