using KeePass.UI;
using System;
using System.Text;
using System.Windows.Forms;

namespace KeePassPasskeyKeyProvider
{
    internal sealed partial class Fido2PinDialogForm : Form
    {
        private byte[] _pinBytes;

        public Fido2PinDialogForm()
        {
            InitializeComponent();
            SecureTextBoxEx.InitEx(ref _pinTextBox);
        }

        public Fido2PinDialogForm(bool isRetry, int retriesRemaining)
            : this()
        {
            if (isRetry)
            {
                _messageLabel.Text = retriesRemaining > 0
                    ? $"The FIDO2 PIN is incorrect. {retriesRemaining} attempt(s) remain."
                    : "The FIDO2 PIN is incorrect.";
            }
        }

        public byte[] TakePinBytes()
        {
            byte[] pinBytes = _pinBytes;
            _pinBytes = null;
            return pinBytes;
        }

        private void OnOkButtonClick(object sender, EventArgs e)
        {
            if (_pinTextBox.TextEx.IsEmpty)
            {
                MessageBox.Show(this, "Enter the YubiKey FIDO2 PIN.", "FIDO2 PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _pinTextBox.Focus();
                return;
            }

            byte[] pinUtf8 = _pinTextBox.TextEx.ReadUtf8();
            try
            {
                if (IsAscii(pinUtf8))
                {
                    if (pinUtf8.Length < 4)
                    {
                        MessageBox.Show(this, "The FIDO2 PIN must contain at least 4 characters.", "FIDO2 PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        _pinTextBox.ResetTextEx();
                        _pinTextBox.Focus();
                        return;
                    }

                    if (pinUtf8.Length > 63)
                    {
                        MessageBox.Show(this, "The FIDO2 PIN must not exceed 63 UTF-8 bytes.", "FIDO2 PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        _pinTextBox.ResetTextEx();
                        _pinTextBox.Focus();
                        return;
                    }

                    _pinBytes = pinUtf8;
                    pinUtf8 = null;
                }
                else
                {
                    char[] pinChars = Encoding.UTF8.GetChars(pinUtf8);
                    try
                    {
                        string normalizedPin = new string(pinChars).Normalize(NormalizationForm.FormC);
                        int codePointCount = CountCodePoints(normalizedPin);
                        if (codePointCount < 4)
                        {
                            MessageBox.Show(this, "The FIDO2 PIN must contain at least 4 characters.", "FIDO2 PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            _pinTextBox.ResetTextEx();
                            _pinTextBox.Focus();
                            return;
                        }

                        byte[] normalizedUtf8 = Encoding.UTF8.GetBytes(normalizedPin);
                        if (normalizedUtf8.Length > 63)
                        {
                            Array.Clear(normalizedUtf8, 0, normalizedUtf8.Length);
                            MessageBox.Show(this, "The FIDO2 PIN must not exceed 63 UTF-8 bytes.", "FIDO2 PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            _pinTextBox.ResetTextEx();
                            _pinTextBox.Focus();
                            return;
                        }

                        _pinBytes = normalizedUtf8;
                    }
                    finally
                    {
                        Array.Clear(pinChars, 0, pinChars.Length);
                    }
                }
            }
            finally
            {
                if (pinUtf8 != null)
                {
                    Array.Clear(pinUtf8, 0, pinUtf8.Length);
                }
            }

            _pinTextBox.ResetTextEx();
            DialogResult = DialogResult.OK;
            Close();
        }

        private static bool IsAscii(byte[] value)
        {
            foreach (byte current in value)
            {
                if (current >= 0x80)
                {
                    return false;
                }
            }

            return true;
        }

        private static int CountCodePoints(string value)
        {
            int count = 0;
            for (int i = 0; i < value.Length; ++i)
            {
                ++count;
                if (char.IsHighSurrogate(value[i]) &&
                    (i + 1 < value.Length) &&
                    char.IsLowSurrogate(value[i + 1]))
                {
                    ++i;
                }
            }

            return count;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK && _pinBytes != null)
            {
                Array.Clear(_pinBytes, 0, _pinBytes.Length);
                _pinBytes = null;
            }

            _pinTextBox.ResetTextEx();
            base.OnFormClosing(e);
        }
    }
}
