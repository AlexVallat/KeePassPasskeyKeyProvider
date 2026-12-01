using System.Drawing;
using System.Windows.Forms;

namespace KeePassPasskeyKeyProvider
{
    internal sealed partial class Fido2TouchDialogForm
    {
        private Label _messageLabel = null;
        private Button _cancelButton = null;

        private void InitializeComponent()
        {
            this._messageLabel = new System.Windows.Forms.Label();
            this._cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // _messageLabel
            // 
            this._messageLabel.Location = new System.Drawing.Point(12, 12);
            this._messageLabel.Name = "_messageLabel";
            this._messageLabel.Size = new System.Drawing.Size(260, 46);
            this._messageLabel.TabIndex = 0;
            this._messageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _cancelButton
            // 
            this._cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._cancelButton.Location = new System.Drawing.Point(104, 63);
            this._cancelButton.Name = "_cancelButton";
            this._cancelButton.Size = new System.Drawing.Size(75, 23);
            this._cancelButton.TabIndex = 1;
            this._cancelButton.Text = "Cancel";
            this._cancelButton.UseVisualStyleBackColor = true;
            // 
            // Fido2TouchDialogForm
            // 
            this.AcceptButton = null;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._cancelButton;
            this.ClientSize = new System.Drawing.Size(284, 98);
            this.Controls.Add(this._messageLabel);
            this.Controls.Add(this._cancelButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Fido2TouchDialogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YubiKey Touch Required";
            this.TopMost = true;
            this.ResumeLayout(false);

        }
    }
}
