using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Hmg.Device;

public class DeviceSelectorDialog : Form
{
	private Label label1;

	private ListBox _deviceListBox;

	private Button _okBtn;

	private Button _cancelBtn;

	private Container components;

	public int SelectedPortIndex
	{
		get
		{
			return _deviceListBox.SelectedIndex;
		}
		set
		{
			_deviceListBox.SelectedIndex = value;
		}
	}

	public object SelectedPort
	{
		get
		{
			return _deviceListBox.SelectedItem;
		}
		set
		{
			_deviceListBox.SelectedItem = value;
		}
	}

	public DeviceSelectorDialog(object[] ports)
	{
		InitializeComponent();
		_deviceListBox.Items.AddRange(ports);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.label1 = new System.Windows.Forms.Label();
		this._deviceListBox = new System.Windows.Forms.ListBox();
		this._okBtn = new System.Windows.Forms.Button();
		this._cancelBtn = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.label1.Location = new System.Drawing.Point(12, 12);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(252, 32);
		this.label1.TabIndex = 0;
		this.label1.Text = "Multiple compatible devices are connected.  Select the port for the device you want to control.";
		this._deviceListBox.Location = new System.Drawing.Point(12, 48);
		this._deviceListBox.Name = "_deviceListBox";
		this._deviceListBox.Size = new System.Drawing.Size(252, 69);
		this._deviceListBox.TabIndex = 1;
		this._deviceListBox.DoubleClick += new System.EventHandler(_deviceListBox_DoubleClick);
		this._deviceListBox.SelectedIndexChanged += new System.EventHandler(_deviceListBox_SelectedIndexChanged);
		this._okBtn.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._okBtn.Location = new System.Drawing.Point(60, 132);
		this._okBtn.Name = "_okBtn";
		this._okBtn.TabIndex = 2;
		this._okBtn.Text = "&OK";
		this._cancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._cancelBtn.Location = new System.Drawing.Point(136, 132);
		this._cancelBtn.Name = "_cancelBtn";
		this._cancelBtn.TabIndex = 2;
		this._cancelBtn.Text = "&Cancel";
		base.AcceptButton = this._okBtn;
		this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
		base.CancelButton = this._cancelBtn;
		base.ClientSize = new System.Drawing.Size(274, 168);
		base.Controls.Add(this._okBtn);
		base.Controls.Add(this._deviceListBox);
		base.Controls.Add(this.label1);
		base.Controls.Add(this._cancelBtn);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "DeviceSelectorDialog";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Device Selection";
		base.ResumeLayout(false);
	}

	private void _deviceListBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		_okBtn.Enabled = _deviceListBox.SelectedItem != null;
	}

	private void _deviceListBox_DoubleClick(object sender, EventArgs e)
	{
		if (_deviceListBox.SelectedItem != null)
		{
			base.DialogResult = DialogResult.OK;
			Close();
		}
	}
}
