using System.ComponentModel;

namespace KeePassPasskeyKeyProvider
{
	partial class FIDO2DevicesControl
	{
		private IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}

			base.Dispose(disposing);
		}

		#region Component Designer generated code

		private void InitializeComponent()
		{
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.labelDevices = new System.Windows.Forms.Label();
            this.listBoxDevices = new System.Windows.Forms.ListBox();
            this.buttonRemoveDevice = new System.Windows.Forms.Button();
            this.buttonHelloCleanup = new System.Windows.Forms.Button();
            this.labelDeviceName = new System.Windows.Forms.Label();
            this.textBoxDeviceName = new System.Windows.Forms.TextBox();
            this.buttonAddDevice = new System.Windows.Forms.Button();
            this.labelRecovery = new System.Windows.Forms.Label();
            this.recoveryButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonRecovery = new System.Windows.Forms.Button();
            this.buttonRemoveRecovery = new System.Windows.Forms.Button();
            this.checkBoxAutoLogOn = new System.Windows.Forms.CheckBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.layout.SuspendLayout();
            this.recoveryButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.layout.Controls.Add(this.labelDevices, 0, 0);
            this.layout.Controls.Add(this.listBoxDevices, 0, 1);
            this.layout.Controls.Add(this.buttonRemoveDevice, 0, 2);
            this.layout.Controls.Add(this.buttonHelloCleanup, 1, 2);
            this.layout.Controls.Add(this.labelDeviceName, 0, 3);
            this.layout.Controls.Add(this.textBoxDeviceName, 0, 4);
            this.layout.Controls.Add(this.buttonAddDevice, 1, 4);
            this.layout.Controls.Add(this.labelRecovery, 0, 5);
            this.layout.Controls.Add(this.recoveryButtons, 0, 6);
            this.layout.Controls.Add(this.checkBoxAutoLogOn, 0, 7);
            this.layout.Controls.Add(this.labelStatus, 0, 8);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(6);
            this.layout.RowCount = 9;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.Size = new System.Drawing.Size(500, 300);
            this.layout.TabIndex = 0;
            // 
            // labelDevices
            // 
            this.labelDevices.AutoSize = true;
            this.layout.SetColumnSpan(this.labelDevices, 2);
            this.labelDevices.Location = new System.Drawing.Point(9, 9);
            this.labelDevices.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.labelDevices.Name = "labelDevices";
            this.labelDevices.Size = new System.Drawing.Size(162, 13);
            this.labelDevices.TabIndex = 0;
            this.labelDevices.Text = "Devices that open the database:";
            // 
            // listBoxDevices
            // 
            this.layout.SetColumnSpan(this.listBoxDevices, 2);
            this.listBoxDevices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxDevices.IntegralHeight = false;
            this.listBoxDevices.Location = new System.Drawing.Point(9, 31);
            this.listBoxDevices.MinimumSize = new System.Drawing.Size(4, 60);
            this.listBoxDevices.Name = "listBoxDevices";
            this.listBoxDevices.Size = new System.Drawing.Size(482, 60);
            this.listBoxDevices.TabIndex = 0;
            this.listBoxDevices.SelectedIndexChanged += new System.EventHandler(this.DevicesSelectedIndexChanged);
            // 
            // buttonRemoveDevice
            // 
            this.buttonRemoveDevice.AutoSize = true;
            this.buttonRemoveDevice.Location = new System.Drawing.Point(9, 79);
            this.buttonRemoveDevice.Margin = new System.Windows.Forms.Padding(3, 6, 3, 12);
            this.buttonRemoveDevice.Name = "buttonRemoveDevice";
            this.buttonRemoveDevice.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.buttonRemoveDevice.Size = new System.Drawing.Size(151, 23);
            this.buttonRemoveDevice.TabIndex = 1;
            this.buttonRemoveDevice.Text = "Remove selected device";
            this.buttonRemoveDevice.UseVisualStyleBackColor = true;
            this.buttonRemoveDevice.Click += new System.EventHandler(this.RemoveDeviceButtonClick);
            // 
            // buttonHelloCleanup
            // 
            this.buttonHelloCleanup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonHelloCleanup.AutoSize = true;
            this.buttonHelloCleanup.Location = new System.Drawing.Point(371, 79);
            this.buttonHelloCleanup.Margin = new System.Windows.Forms.Padding(3, 6, 3, 12);
            this.buttonHelloCleanup.Name = "buttonHelloCleanup";
            this.buttonHelloCleanup.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.buttonHelloCleanup.Size = new System.Drawing.Size(120, 23);
            this.buttonHelloCleanup.TabIndex = 6;
            this.buttonHelloCleanup.Text = "Passkey cleanup…";
            this.buttonHelloCleanup.UseVisualStyleBackColor = true;
            this.buttonHelloCleanup.Click += new System.EventHandler(this.HelloCleanupButtonClick);
            // 
            // labelDeviceName
            // 
            this.labelDeviceName.AutoSize = true;
            this.layout.SetColumnSpan(this.labelDeviceName, 2);
            this.labelDeviceName.Location = new System.Drawing.Point(9, 117);
            this.labelDeviceName.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.labelDeviceName.Name = "labelDeviceName";
            this.labelDeviceName.Size = new System.Drawing.Size(96, 13);
            this.labelDeviceName.TabIndex = 7;
            this.labelDeviceName.Text = "New device name:";
            // 
            // textBoxDeviceName
            // 
            this.textBoxDeviceName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxDeviceName.Location = new System.Drawing.Point(9, 140);
            this.textBoxDeviceName.MaxLength = 100;
            this.textBoxDeviceName.Name = "textBoxDeviceName";
            this.textBoxDeviceName.Size = new System.Drawing.Size(356, 20);
            this.textBoxDeviceName.TabIndex = 2;
            // 
            // buttonAddDevice
            // 
            this.buttonAddDevice.AutoSize = true;
            this.buttonAddDevice.Location = new System.Drawing.Point(371, 139);
            this.buttonAddDevice.Name = "buttonAddDevice";
            this.buttonAddDevice.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.buttonAddDevice.Size = new System.Drawing.Size(87, 23);
            this.buttonAddDevice.TabIndex = 3;
            this.buttonAddDevice.Text = "Add device";
            this.buttonAddDevice.UseVisualStyleBackColor = true;
            this.buttonAddDevice.Click += new System.EventHandler(this.AddDeviceButtonClick);
            // 
            // labelRecovery
            // 
            this.labelRecovery.AutoSize = true;
            this.layout.SetColumnSpan(this.labelRecovery, 2);
            this.labelRecovery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelRecovery.Location = new System.Drawing.Point(9, 183);
            this.labelRecovery.Margin = new System.Windows.Forms.Padding(3, 18, 3, 6);
            this.labelRecovery.Name = "labelRecovery";
            this.labelRecovery.Size = new System.Drawing.Size(482, 13);
            this.labelRecovery.TabIndex = 8;
            // 
            // recoveryButtons
            // 
            this.recoveryButtons.AutoSize = true;
            this.recoveryButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.layout.SetColumnSpan(this.recoveryButtons, 2);
            this.recoveryButtons.Controls.Add(this.buttonRecovery);
            this.recoveryButtons.Controls.Add(this.buttonRemoveRecovery);
            this.recoveryButtons.Location = new System.Drawing.Point(6, 202);
            this.recoveryButtons.Margin = new System.Windows.Forms.Padding(0);
            this.recoveryButtons.Name = "recoveryButtons";
            this.recoveryButtons.Size = new System.Drawing.Size(195, 29);
            this.recoveryButtons.TabIndex = 9;
            // 
            // buttonRecovery
            // 
            this.buttonRecovery.AutoSize = true;
            this.buttonRecovery.Location = new System.Drawing.Point(3, 3);
            this.buttonRecovery.Name = "buttonRecovery";
            this.buttonRecovery.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.buttonRecovery.Size = new System.Drawing.Size(75, 23);
            this.buttonRecovery.TabIndex = 4;
            this.buttonRecovery.UseVisualStyleBackColor = true;
            this.buttonRecovery.Click += new System.EventHandler(this.RecoveryButtonClick);
            // 
            // buttonRemoveRecovery
            // 
            this.buttonRemoveRecovery.AutoSize = true;
            this.buttonRemoveRecovery.Location = new System.Drawing.Point(84, 3);
            this.buttonRemoveRecovery.Name = "buttonRemoveRecovery";
            this.buttonRemoveRecovery.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.buttonRemoveRecovery.Size = new System.Drawing.Size(108, 23);
            this.buttonRemoveRecovery.TabIndex = 5;
            this.buttonRemoveRecovery.Text = "Remove phrase";
            this.buttonRemoveRecovery.UseVisualStyleBackColor = true;
            this.buttonRemoveRecovery.Click += new System.EventHandler(this.RemoveRecoveryButtonClick);
            // 
            // checkBoxAutoLogOn
            // 
            this.checkBoxAutoLogOn.AutoSize = true;
            this.layout.SetColumnSpan(this.checkBoxAutoLogOn, 2);
            this.checkBoxAutoLogOn.Location = new System.Drawing.Point(9, 243);
            this.checkBoxAutoLogOn.Margin = new System.Windows.Forms.Padding(3, 12, 3, 6);
            this.checkBoxAutoLogOn.Name = "checkBoxAutoLogOn";
            this.checkBoxAutoLogOn.Size = new System.Drawing.Size(312, 17);
            this.checkBoxAutoLogOn.TabIndex = 7;
            this.checkBoxAutoLogOn.Text = "When unlocking a database, prompt immediately for passkey";
            this.checkBoxAutoLogOn.UseVisualStyleBackColor = true;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.layout.SetColumnSpan(this.labelStatus, 2);
            this.labelStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStatus.Location = new System.Drawing.Point(9, 278);
            this.labelStatus.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(482, 13);
            this.labelStatus.TabIndex = 10;
            // 
            // FIDO2DevicesControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layout);
            this.Name = "FIDO2DevicesControl";
            this.Size = new System.Drawing.Size(500, 300);
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.recoveryButtons.ResumeLayout(false);
            this.recoveryButtons.PerformLayout();
            this.ResumeLayout(false);

		}

		private System.Windows.Forms.TableLayoutPanel layout;
		private System.Windows.Forms.Label labelDevices;
		private System.Windows.Forms.ListBox listBoxDevices;
		private System.Windows.Forms.Button buttonRemoveDevice;
		private System.Windows.Forms.Label labelDeviceName;
		private System.Windows.Forms.TextBox textBoxDeviceName;
		private System.Windows.Forms.Button buttonAddDevice;
		private System.Windows.Forms.Label labelStatus;
		private System.Windows.Forms.Label labelRecovery;
		private System.Windows.Forms.FlowLayoutPanel recoveryButtons;
		private System.Windows.Forms.Button buttonRecovery;
		private System.Windows.Forms.Button buttonRemoveRecovery;
		private System.Windows.Forms.Button buttonHelloCleanup;
		private System.Windows.Forms.CheckBox checkBoxAutoLogOn;

		#endregion
	}
}
