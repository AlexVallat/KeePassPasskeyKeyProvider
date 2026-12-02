using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using KeePass.Forms;
using KeePass.Plugins;
using KeePass.UI;
using KeePassLib;
using KeePassLib.Serialization;

namespace KeePassPasskeyKeyProvider
{
	public class KeePassPasskeyKeyProviderExt : Plugin
	{
		public IPluginHost PluginHost;
		private FIDO2KeyProvider keyProvider;

		/// <summary>Databases that exist as a file: opened or saved at least once (a new database is not until FileCreated)</summary>
		private static readonly ConditionalWeakTable<PwDatabase, object> persisted = new ConditionalWeakTable<PwDatabase, object>();

		public override bool Initialize(IPluginHost host)
		{
			if (host == null)
			{
				return false;
			}

			PluginHost = host;
			PasskeyHelper.Initialize();
			keyProvider = new FIDO2KeyProvider(host);
			PluginHost.KeyProviderPool.Add(keyProvider);
			PluginHost.MainWindow.FileCreated += OnFileCreated;
			PluginHost.MainWindow.FileOpened += OnFileOpened;
			PluginHost.MainWindow.FileSaving += OnFileSaving;
			PluginHost.MainWindow.FileSaved += OnFileSaved;
			PluginHost.MainWindow.MasterKeyChanged += OnMasterKeyChanged;
			GlobalWindowManager.WindowAdded += OnWindowAdded;
			return true;
		}

		/// <summary>
		/// Whether the database has its own file. A new database created over an existing path must not be saved
		/// by the plugin before KeePass finishes creating it: the file at that path is still another database.
		/// </summary>
		public static bool IsPersisted(PwDatabase db)
		{
			object marker;
			return db != null && persisted.TryGetValue(db, out marker);
		}

		private static void MarkPersisted(PwDatabase db)
		{
			if (db != null) persisted.GetValue(db, d => new object());
		}

		private static void OnFileOpened(object sender, FileOpenedEventArgs e)
		{
			DeviceKeyStore.Remember(e?.Database);
			MarkPersisted(e?.Database);
		}

		private static void OnFileSaved(object sender, FileSavedEventArgs e)
		{
			if (e != null && e.Success) MarkPersisted(e.Database);
		}

		/// <summary>Merging another database (import, synchronization) must not replace the device records</summary>
		private static void OnFileSaving(object sender, FileSavingEventArgs e)
		{
			DeviceKeyStore.RestoreIfChanged(e?.Database);
		}

		/// <summary>
		/// New database with our key: the device was already written when database settings were shown (otherwise now).
		/// KeePass does not save a new database itself, and without a file with records it cannot be opened, so we save it.
		/// </summary>
		private void OnFileCreated(object sender, FileCreatedEventArgs e)
		{
			PwDatabase db = e?.Database;
			if (db == null || !FIDO2KeyProvider.UsesFido2Key(db)) return;

			FIDO2KeyProvider.RegisterPendingDevice(db);
			PluginHost.MainWindow.SaveDatabase(db, null);
		}

		/// <summary>
		/// Master key change. If the user chose to keep devices, their wrapped keys are re-wrapped
		/// for the new key. Otherwise (or if the new master key has no FIDO2) the records wrap an invalid key, so we remove them.
		/// </summary>
		private void OnMasterKeyChanged(object sender, MasterKeyChangedEventArgs e)
		{
			PwDatabase db = e?.Database;
			if (db == null) return;

			// Windows Hello credentials are not deleted: they may be needed for old copies of the database
			if (!FIDO2KeyProvider.PendingKeepsDevices(db))
				DeviceKeyStore.Clear(db);

			if (FIDO2KeyProvider.RegisterPendingDevice(db))
				PluginHost.MainWindow.SaveDatabase(db, null);
		}

		/// <summary>
		/// Adds the "FIDO2" tab to the database settings dialog (new and existing).
		/// The master key is already set by now (KeyCreationForm comes first), so for a new database
		/// the device it was created with is written here, before "OK", so it appears in the list right away.
		/// </summary>
		private void OnWindowAdded(object sender, GwmWindowEventArgs e)
		{
			switch (e?.Form)
			{
				case DatabaseSettingsForm settingsForm:
					AddFido2SettingsTab(settingsForm);
					break;
				case KeyPromptForm keyPromptForm:
					HookKeyPromptAutoSubmit(keyPromptForm);
					break;
			}
		}

		private void AddFido2SettingsTab(DatabaseSettingsForm settingsForm)
		{
			TabControl tabs = FindTabControl(settingsForm);
			if (tabs == null) return;

			var control = new FIDO2DevicesControl { Dock = DockStyle.Fill };
			var page = new TabPage("FIDO2");
			page.Controls.Add(control);
			tabs.TabPages.Add(page);

			// The database is available after InitEx; by Shown it is already assigned
			settingsForm.Shown += (s, args) =>
			{
				PwDatabase db = settingsForm.DatabaseEx;
				// The device of a just-created master key was written, so this is a new FIDO2 database:
				// show the tab right away so the other devices can be added
				if (FIDO2KeyProvider.RegisterPendingDevice(db))
					tabs.SelectedTab = page;
				control.Initialize(PluginHost, db);
			};

			settingsForm.FormClosing += (s, args) =>
			{
				if (settingsForm.DialogResult == DialogResult.OK)
					control.ApplyAutoLogOnSetting();
			};
		}

		private static void HookKeyPromptAutoSubmit(KeyPromptForm keyPromptForm)
		{
			bool autoSubmitAttempted = false;
			keyPromptForm.Shown += (s, args) =>
			{
				if (autoSubmitAttempted) return;
				autoSubmitAttempted = true;

				IOConnectionInfo ioc = GetKeyPromptIOConnectionInfo(keyPromptForm);
				bool autoLogOn = false;
				if (ioc != null)
				{
					try
					{
						autoLogOn = DeviceKeyStore.LoadAutoLogOnFromFile(ioc);
					}
					catch (Exception ex)
					{
						Debug.WriteLine("KeePassPasskeyKeyProvider: failed to read AutoLogOn setting: " + ex);
					}
				}
				if (!autoLogOn) return;

				var passwordCheck = keyPromptForm.Controls.Find("m_cbPassword", true);
				var keyFileCheck = keyPromptForm.Controls.Find("m_cbKeyFile", true);
				var keyFileCombo = keyPromptForm.Controls.Find("m_cmbKeyFile", true);
				var okButton = keyPromptForm.Controls.Find("m_btnOK", true);
				if (passwordCheck.Length != 1 || keyFileCheck.Length != 1 ||
					keyFileCombo.Length != 1 || okButton.Length != 1)
					return;

				var password = passwordCheck[0] as CheckBox;
				var keyFile = keyFileCheck[0] as CheckBox;
				var keyProvider = keyFileCombo[0] as ComboBox;
				var ok = okButton[0] as Button;
				if (password == null || keyFile == null || keyProvider == null || ok == null)
					return;

				if (!password.Checked && keyFile.Checked &&
					string.Equals(keyProvider.Text, FIDO2KeyProvider.ProviderName, StringComparison.Ordinal) &&
					ok.Enabled)
					ok.PerformClick();
			};
		}

		private static IOConnectionInfo GetKeyPromptIOConnectionInfo(KeyPromptForm keyPromptForm)
		{
			FieldInfo field = typeof(KeyPromptForm).GetField("m_ioInfo", BindingFlags.Instance | BindingFlags.NonPublic);
			return field?.GetValue(keyPromptForm) as IOConnectionInfo;
		}

		private static TabControl FindTabControl(Control parent)
		{
			foreach (Control c in parent.Controls)
			{
				if (c is TabControl tabs) return tabs;
				TabControl nested = FindTabControl(c);
				if (nested != null) return nested;
			}
			return null;
		}

		private void OnMenuItemClick(object sender, EventArgs e)
		{
			var form = new FIDO2OptionsForm(PluginHost);
			UIUtil.ShowDialogAndDestroy(form);
		}

		public override void Terminate()
		{
			GlobalWindowManager.WindowAdded -= OnWindowAdded;
			PluginHost.MainWindow.MasterKeyChanged -= OnMasterKeyChanged;
			PluginHost.MainWindow.FileSaved -= OnFileSaved;
			PluginHost.MainWindow.FileSaving -= OnFileSaving;
			PluginHost.MainWindow.FileOpened -= OnFileOpened;
			PluginHost.MainWindow.FileCreated -= OnFileCreated;
			PluginHost.KeyProviderPool.Remove(keyProvider);
			PasskeyHelper.Clear();
		}

		public override ToolStripMenuItem GetMenuItem(PluginMenuType t)
		{
			if (t != PluginMenuType.Main)
			{
				return null;
			}

			var menuItem = new ToolStripMenuItem("KeePassPasskeyKeyProvider", SmallIcon);
			menuItem.Click += OnMenuItemClick;

			return menuItem;
		}

		public override Image SmallIcon => PasskeyIcons.SmallImage;
		public override string UpdateUrl => "https://raw.githubusercontent.com/brlumen/KeePassPasskeyKeyProvider/master/keepass.version";
	}
}
