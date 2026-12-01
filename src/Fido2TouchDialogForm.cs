using System;
using System.Windows.Forms;

namespace KeePassPasskeyKeyProvider
{
    internal sealed partial class Fido2TouchDialogForm : Form
    {
        public Fido2TouchDialogForm()
        {
            InitializeComponent();
        }

        public Fido2TouchDialogForm(string message)
            : this()
        {
            _messageLabel.Text = message;
        }

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
		}

		protected override void OnClick(EventArgs e)
		{
			base.OnClick(e);
		}
    }
}
