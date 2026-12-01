using System.Drawing;
using System.Windows.Forms;
using KeePass.UI;

namespace KeePassPasskeyKeyProvider
{
    internal sealed partial class Fido2PinDialogForm
    {
        private Label _messageLabel = null;
        private SecureTextBoxEx _pinTextBox = null;
        private Button _okButton = null;
        private Button _cancelButton = null;

        private void InitializeComponent()
        {
            this._messageLabel = new System.Windows.Forms.Label();
            this._pinTextBox = new KeePass.UI.SecureTextBoxEx();
            this._okButton = new System.Windows.Forms.Button();
            this._cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // _messageLabel
            // 
            this._messageLabel.AutoSize = true;
            this._messageLabel.Location = new System.Drawing.Point(12, 12);
            this._messageLabel.Name = "_messageLabel";
            this._messageLabel.Size = new System.Drawing.Size(150, 13);
            this._messageLabel.TabIndex = 0;
            this._messageLabel.Text = "Enter the YubiKey FIDO2 PIN:";
            // 
            // _pinTextBox
            // 
            this._pinTextBox.Location = new System.Drawing.Point(12, 35);
            this._pinTextBox.Name = "_pinTextBox";
            this._pinTextBox.PasswordChar = '•';
            this._pinTextBox.Size = new System.Drawing.Size(360, 20);
            this._pinTextBox.TabIndex = 0;
            // 
            // _okButton
            // 
            this._okButton.Location = new System.Drawing.Point(216, 72);
            this._okButton.Name = "_okButton";
            this._okButton.Size = new System.Drawing.Size(75, 23);
            this._okButton.TabIndex = 1;
            this._okButton.Text = "OK";
            this._okButton.UseVisualStyleBackColor = true;
            this._okButton.Click += new System.EventHandler(this.OnOkButtonClick);
            // 
            // _cancelButton
            // 
            this._cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._cancelButton.Location = new System.Drawing.Point(297, 72);
            this._cancelButton.Name = "_cancelButton";
            this._cancelButton.Size = new System.Drawing.Size(75, 23);
            this._cancelButton.TabIndex = 2;
            this._cancelButton.Text = "Cancel";
            this._cancelButton.UseVisualStyleBackColor = true;
            // 
            // Fido2PinDialogForm
            // 
            this.AcceptButton = this._okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._cancelButton;
            this.ClientSize = new System.Drawing.Size(384, 107);
            this.Controls.Add(this._messageLabel);
            this.Controls.Add(this._pinTextBox);
            this.Controls.Add(this._okButton);
            this.Controls.Add(this._cancelButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Fido2PinDialogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "YubiKey FIDO2 PIN";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
