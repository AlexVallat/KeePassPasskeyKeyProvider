using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using KeePass;

namespace KeePassPasskeyKeyProvider
{
	internal static class Strings
	{
		private static readonly EmbeddedResourceManager manager =
			new EmbeddedResourceManager(typeof(Strings).FullName, typeof(Strings).Assembly);

		private static readonly CultureInfo culture = GetKeePassCulture();

		// Line breaks in .resx depend on the checkout (LF or CRLF); a multiline TextBox shows a lone LF as nothing
		private static string Get([CallerMemberName] string name = null) =>
			(manager.GetString(name, culture) ?? name).Replace("\r\n", "\n").Replace("\n", Environment.NewLine);

		private static CultureInfo GetKeePassCulture()
		{
			try
			{
				string code = Program.Translation?.Properties?.Iso6391Code;
				return string.IsNullOrEmpty(code) ? CultureInfo.InvariantCulture : CultureInfo.GetCultureInfo(code);
			}
			catch (CultureNotFoundException)
			{
				return CultureInfo.InvariantCulture;
			}
		}

		/// <summary>"This action cannot be undone."</summary>
		public static string ActionIrreversible => Get();
		/// <summary>"Add device"</summary>
		public static string AddDevice => Get();
		/// <summary>"Failed to add the device:
		/// {0}"</summary>
		public static string AddDeviceFailed => Get();
		/// <summary>"Devices that open the database:"</summary>
		public static string AdditionalDevicesLabel => Get();
		/// <summary>"FIDO2 authentication error:
		/// {0}"</summary>
		public static string AuthenticationError => Get();
		/// <summary>"When unlocking a database, prompt immediately for passkey"</summary>
		public static string AutoLogOnLabel => Get();
		/// <summary>"The authenticator does not support hmac-secret/PRF. Use a FIDO2 security key with hmac-secret support (YubiKey 5, SoloKey, etc.) or a phone with a password manager that supports PRF."</summary>
		public static string AuthenticatorNoPrf => Get();
		/// <summary>"Back"</summary>
		public static string Back => Get();
		/// <summary>"bytes"</summary>
		public static string Bytes => Get();
		/// <summary>"Cancel"</summary>
		public static string Cancel => Get();
		/// <summary>"This plugin cannot open the database."</summary>
		public static string CannotOpenDatabase => Get();
		/// <summary>"The change is not saved to the file yet. Until the database is saved, the file on disk (and any older copies) still accepts the removed device or recovery phrase. Save the database."</summary>
		public static string ChangeNotSaved => Get();
		/// <summary>"Check capabilities"</summary>
		public static string CheckApi => Get();
		/// <summary>"Close"</summary>
		public static string Close => Get();
		/// <summary>"Continue"</summary>
		public static string Continue => Get();
		/// <summary>"Corrupted device record in the database header"</summary>
		public static string CorruptedDeviceRecord => Get();
		/// <summary>"Corrupted KDBX header"</summary>
		public static string CorruptedKdbxHeader => Get();
		/// <summary>"A new passkey (FIDO2 credential) will now be created for this database.
		/// Enter below the name of the device used to create the key — it distinguishes it from others in the database device list. If left empty, the label will be made from the device type, computer name and date.
		/// 
		/// In the "Windows Security" window, choose:
		/// • a FIDO2 security key with hmac-secret/PRF support (YubiKey 5, etc.) — enter its PIN and touch it;
		/// • Windows Hello — PIN, face or fingerprint;
		/// • a phone or tablet — scan the QR code and confirm on the phone.
		/// 
		/// Other devices: File → Database Settings → "FIDO2" tab."</summary>
		public static string CreateCredentialDescription => Get();
		/// <summary>"Failed to create credential: {0} (HRESULT: 0x{1:X8})"</summary>
		public static string CreateCredentialFailed => Get();
		/// <summary>"Create FIDO2 Credential"</summary>
		public static string CreateCredentialTitle => Get();
		/// <summary>"Create recovery phrase"</summary>
		public static string CreateRecoveryPhrase => Get();
		/// <summary>"Delete checked"</summary>
		public static string DeleteChecked => Get();
		/// <summary>"Delete {0} passkey credential(s)?"</summary>
		public static string DeleteCredentialsConfirm => Get();
		/// <summary>"The plugin checks only the saved path, open databases and recently used files. A database that was moved, renamed or saved elsewhere is not detected.
		/// If a deleted credential is the only device of such a database and it has no recovery phrase, the database can no longer be opened."</summary>
		public static string DeleteCredentialsRisk => Get();
		/// <summary>"Delete credentials"</summary>
		public static string DeleteCredentialsTitle => Get();
		/// <summary>"Deleted {0} of {1}."</summary>
		public static string DeletedCount => Get();
		/// <summary>"Deleting credential {0} of {1}…"</summary>
		public static string DeletingCredential => Get();
		/// <summary>"Device name:"</summary>
		public static string DeviceNameLabel => Get();
		/// <summary>"Records are stored in the database header and saved automatically (a new database — when you click "OK"). Removing a device or the phrase replaces the database master key: the removed one will not open its new versions. The last device cannot be removed."</summary>
		public static string DevicesTabInfo => Get();
		/// <summary>"Devices {0} and the recovery phrase (if any) will keep opening the database without re-registration."</summary>
		public static string DevicesWillBeKept => Get();
		/// <summary>"Devices {0} and the recovery phrase (if any) will be removed from the database. Only the new device will be able to open it."</summary>
		public static string DevicesWillBeRemoved => Get();
		/// <summary>"✓ WebAuthn API is available"</summary>
		public static string DiagApiAvailable => Get();
		/// <summary>"   WebAuthn API v4 or later is required (Windows 11 22H2 or later)"</summary>
		public static string DiagApiRequirement => Get();
		/// <summary>"❌ ERROR: WebAuthn API is unavailable!"</summary>
		public static string DiagApiUnavailable => Get();
		/// <summary>"✓ API version: {0}"</summary>
		public static string DiagApiVersion => Get();
		/// <summary>"✓ Passkey provider is available: {0}"</summary>
		public static string DiagProviderAvailable => Get();
		/// <summary>"✓ Provider: {0}"</summary>
		public static string DiagProviderName => Get();
		/// <summary>"❌ ERROR: {0} is unavailable!"</summary>
		public static string DiagProviderUnavailable => Get();
		/// <summary>"  1. The authenticator does not support the PRF / hmac-secret extension"</summary>
		public static string DiagCause1 => Get();
		/// <summary>"  2. The authenticator or Windows did not enable PRF when creating the credential"</summary>
		public static string DiagCause2 => Get();
		/// <summary>"  3. Problems with the passkey provider"</summary>
		public static string DiagCause3 => Get();
		/// <summary>"Checking Passkey authenticator capabilities"</summary>
		public static string DiagCheckingApi => Get();
		/// <summary>"❌ ERROR creating credential: {0}"</summary>
		public static string DiagCreateFailed => Get();
		/// <summary>"  PRF secret at creation: received ({0} bytes)"</summary>
		public static string DiagCreationSecret => Get();
		/// <summary>"✓ Credential created successfully!"</summary>
		public static string DiagCredentialCreated => Get();
		/// <summary>"❌ ERROR: {0}"</summary>
		public static string DiagError => Get();
		/// <summary>"   Type: {0}"</summary>
		public static string DiagErrorType => Get();
		/// <summary>"❌ ERROR getting PRF secret: {0}"</summary>
		public static string DiagGetSecretFailed => Get();
		/// <summary>"=== Passkey Diagnostics - PRF Extension ==="</summary>
		public static string DiagHeader => Get();
		/// <summary>"This utility checks whether your passkey authenticator (security key, Windows Hello, phone) supports"</summary>
		public static string DiagIntro1 => Get();
		/// <summary>"the PRF (Pseudo-Random Function) passkey capability."</summary>
		public static string DiagIntro2 => Get();
		/// <summary>"PRF is the passkey capability built on the CTAP hmac-secret extension of passkey authenticators."</summary>
		public static string DiagIntro3 => Get();
		/// <summary>"  The authenticator may not support PRF."</summary>
		public static string DiagKeyMayNotSupport => Get();
		/// <summary>"║  ❌ THE AUTHENTICATOR DOES NOT SUPPORT PRF                ║"</summary>
		public static string DiagKeyNoPrf => Get();
		/// <summary>"║     or the passkey provider did not pass the extension    ║"</summary>
		public static string DiagKeyNoPrfReason => Get();
		/// <summary>"║  ✓ THE AUTHENTICATOR SUPPORTS PRF!                        ║"</summary>
		public static string DiagKeySupportsPrf => Get();
		/// <summary>"║  ✓ It can be used for the KeePass master key             ║"</summary>
		public static string DiagKeyUsable => Get();
		/// <summary>"  (confirmation on the authenticator will be required again)"</summary>
		public static string DiagPinAgain => Get();
		/// <summary>"✓ Passkey platform authenticator: {0}"</summary>
		public static string DiagPlatformAuthenticator => Get();
		/// <summary>"Available"</summary>
		public static string DiagPlatformAvailable => Get();
		/// <summary>"⚠ Failed to check Passkey platform authenticator (HRESULT: 0x{0:X8})"</summary>
		public static string DiagPlatformCheckFailed => Get();
		/// <summary>"Unavailable"</summary>
		public static string DiagPlatformUnavailable => Get();
		/// <summary>"Possible causes:"</summary>
		public static string DiagPossibleCauses => Get();
		/// <summary>"❌ PRF secret received but empty!"</summary>
		public static string DiagPrfEmpty => Get();
		/// <summary>"✓✓✓ SUCCESS! PRF secret received!"</summary>
		public static string DiagPrfSuccess => Get();
		/// <summary>"A TEST credential will now be created. It may be stored on a security key or platform authenticator.
		/// 
		/// You will need to confirm the creation and use of the credential (PIN, touch or biometrics).
		/// 
		/// The test does NOT affect your databases, but the test credential remains on the authenticator and occupies a discoverable credential slot. Remove it through the authenticator or passkey provider's management tools.
		/// 
		/// Continue the test?"</summary>
		public static string DiagPrfTestConfirm => Get();
		/// <summary>"Ready for testing."</summary>
		public static string DiagReady => Get();
		/// <summary>"  - Use a FIDO2 security key with hmac-secret support (YubiKey 5, Google Titan, etc.)"</summary>
		public static string DiagRecommendation1 => Get();
		/// <summary>"  - For a phone, use a passkey provider with PRF support (e.g. Google Password Manager)"</summary>
		public static string DiagRecommendation2 => Get();
		/// <summary>"  - For Windows Hello, install Windows updates (KB5077181 or later)"</summary>
		public static string DiagRecommendation3 => Get();
		/// <summary>"  - Update the security key firmware, if the manufacturer supports it"</summary>
		public static string DiagRecommendation4 => Get();
		/// <summary>"Recommendations:"</summary>
		public static string DiagRecommendations => Get();
		/// <summary>"  Length: {0} bytes"</summary>
		public static string DiagSecretLength => Get();
		/// <summary>"  ✓ Secret matches the one received at creation (PRF is deterministic)"</summary>
		public static string DiagSecretMatches => Get();
		/// <summary>"  ❌ Secret does NOT match the one received at creation: this authenticator cannot be used reliably!"</summary>
		public static string DiagSecretMismatch => Get();
		/// <summary>"&gt;&gt;&gt; Starting Passkey PRF test..."</summary>
		public static string DiagStartingPrfTest => Get();
		/// <summary>"1. Click 'Check capabilities' to check passkey authenticator capabilities"</summary>
		public static string DiagStep1 => Get();
		/// <summary>"Step 1: Creating a test credential with the PRF extension..."</summary>
		public static string DiagStep1Creating => Get();
		/// <summary>"2. Click 'PRF test' to create a test credential and check PRF"</summary>
		public static string DiagStep2 => Get();
		/// <summary>"Step 2: Getting the PRF secret from the authenticator..."</summary>
		public static string DiagStep2Getting => Get();
		/// <summary>"Steps:"</summary>
		public static string DiagSteps => Get();
		/// <summary>"The system is ready to work with passkey authenticators."</summary>
		public static string DiagSystemReady => Get();
		/// <summary>"Test cancelled by the user."</summary>
		public static string DiagTestCancelled => Get();
		/// <summary>"Test finished."</summary>
		public static string DiagTestFinished => Get();
		/// <summary>"❌ UNEXPECTED ERROR: {0}"</summary>
		public static string DiagUnexpectedError => Get();
		/// <summary>"  Waiting {0} s: the Passkey platform authenticator may not publish a passkey immediately..."</summary>
		public static string DiagWaitingForHello => Get();
		/// <summary>"Passkey Diagnostics - PRF Support Check"</summary>
		public static string DiagnosticsTitle => Get();
		/// <summary>"Done"</summary>
		public static string Done => Get();
		/// <summary>"Enter a device name."</summary>
		public static string EnterDeviceName => Get();
		/// <summary>"Failed to get assertion: {0} (HRESULT: 0x{1:X8})"</summary>
		public static string GetAssertionFailed => Get();
		/// <summary>"Failed to get the list: {0}"</summary>
		public static string GetListFailed => Get();
		/// <summary>"Passkey cleanup…"</summary>
		public static string HelloCleanupButton => Get();
		/// <summary>"Passkey credentials for {0}"</summary>
		public static string HelloCredentialsGroup => Get();
		/// <summary>"hmac-secret not returned by authenticator. Make sure the credential was created with hmac-secret/PRF and the authenticator supports it."</summary>
		public static string HmacSecretNotReturned => Get();
		/// <summary>"I wrote it down"</summary>
		public static string IWroteItDown => Get();
		/// <summary>"Keep access for devices already registered in the database"</summary>
		public static string KeepDevicesCheckBox => Get();
		/// <summary>"The database master key does not use FIDO2"</summary>
		public static string MasterKeyNotFido2 => Get();
		/// <summary>"The master key of this database does not use FIDO2.
		/// File → Change Master Key → "{0}"."</summary>
		public static string MasterKeyNotFido2Hint => Get();
		/// <summary>"New device name:"</summary>
		public static string NewDeviceNameLabel => Get();
		/// <summary>"The database header has no FIDO2 device records (the database was not saved after creating the key or was created by an incompatible plugin version)."</summary>
		public static string NoDeviceRecords => Get();
		/// <summary>"No recovery phrase has been created."</summary>
		public static string NoRecoveryPhrase => Get();
		/// <summary>"No unused credentials."</summary>
		public static string NoUnusedCredentials => Get();
		/// <summary>"Open"</summary>
		public static string Open => Get();
		/// <summary>"Open the database with the recovery phrase?"</summary>
		public static string OpenWithRecoveryPhrase => Get();
		/// <summary>"The phrase contains an error: checksum mismatch. Check the words and their order."</summary>
		public static string PhraseChecksumMismatch => Get();
		/// <summary>"Word #{0} "{1}" is not in the recovery phrase wordlist."</summary>
		public static string PhraseUnknownWord => Get();
		/// <summary>"The phrase must consist of {0} words (entered: {1})."</summary>
		public static string PhraseWordCount => Get();
		/// <summary>"🔍 PRF diagnostics"</summary>
		public static string PrfDiagnosticsButton => Get();
		/// <summary>"PRF test"</summary>
		public static string PrfTest => Get();
		/// <summary>"Failed to read device records:
		/// {0}"</summary>
		public static string ReadDeviceRecordsFailed => Get();
		/// <summary>"Failed to read device records from the database header:
		/// {0}"</summary>
		public static string ReadHeaderRecordsFailed => Get();
		/// <summary>"The device records of this database are not authentic: they were not created with your device or recovery phrase, or they were modified. The database was not opened."</summary>
		public static string RecordsNotAuthentic => Get();
		/// <summary>"Enter the {0} recovery phrase words separated by spaces in the original order. Case does not matter; words can be shortened to their first 4 letters.
		/// 
		/// After opening the database, add a new device: File → Database Settings → "FIDO2" tab."</summary>
		public static string RecoveryInputDescription => Get();
		/// <summary>"Open Database with Recovery Phrase"</summary>
		public static string RecoveryInputTitle => Get();
		/// <summary>"A recovery phrase has been created: it opens the database without a device."</summary>
		public static string RecoveryPhraseCreated => Get();
		/// <summary>"Write the recovery phrase down on paper and keep it in a safe place.
		/// 
		/// The phrase opens the database without a FIDO2 device (together with the password or key file, if the master key has them). Do not store it in files, the cloud or photos. Remove a lost or compromised phrase on the "FIDO2" tab — the database master key will be replaced.
		/// 
		/// The phrase is shown only now: you will not be able to view it later."</summary>
		public static string RecoveryPhraseInstructions => Get();
		/// <summary>"This recovery phrase does not belong to the database."</summary>
		public static string RecoveryPhraseMismatch => Get();
		/// <summary>"Recovery Phrase"</summary>
		public static string RecoveryPhraseTitle => Get();
		/// <summary>"Refresh"</summary>
		public static string Refresh => Get();
		/// <summary>"Remove device "{0}"?
		/// 
		/// The database master key will be replaced with a new one and the database saved. The removed device will not be able to open this database or any of its later versions; the other devices will keep opening it without re-registration.
		/// 
		/// Copies of the database made before the removal (backups, version history in the cloud) can still be opened by this device: if the database contains secrets it should not have access to, change them."</summary>
		public static string RemoveDeviceConfirm => Get();
		/// <summary>"Failed to remove the device"</summary>
		public static string RemoveDeviceFailed => Get();
		/// <summary>"Remove device"</summary>
		public static string RemoveDeviceTitle => Get();
		/// <summary>"Remove phrase"</summary>
		public static string RemovePhrase => Get();
		/// <summary>"Remove the recovery phrase?
		/// 
		/// The database master key will be replaced and the database saved. The phrase will not open this database or its later versions; copies made earlier — it will."</summary>
		public static string RemovePhraseConfirm => Get();
		/// <summary>"Failed to remove the recovery phrase"</summary>
		public static string RemovePhraseFailed => Get();
		/// <summary>"Remove recovery phrase"</summary>
		public static string RemovePhraseTitle => Get();
		/// <summary>"Remove selected device"</summary>
		public static string RemoveSelectedDevice => Get();
		/// <summary>"Removing the device and replacing the database master key…"</summary>
		public static string RemovingDevice => Get();
		/// <summary>"Removing the phrase and replacing the database master key…"</summary>
		public static string RemovingPhrase => Get();
		/// <summary>"Replace phrase"</summary>
		public static string ReplacePhrase => Get();
		/// <summary>"Replace the recovery phrase?
		/// 
		/// The database master key will be replaced and the database saved. The old phrase will not open this database or its later versions (copies made earlier — it will)."</summary>
		public static string ReplacePhraseConfirm => Get();
		/// <summary>"Replace recovery phrase"</summary>
		public static string ReplacePhraseTitle => Get();
		/// <summary>"Failed to save the recovery phrase"</summary>
		public static string SavePhraseFailed => Get();
		/// <summary>"Saving the recovery phrase…"</summary>
		public static string SavingPhrase => Get();
		/// <summary>"The database signing key is missing or does not match the device records. Change the master key to create new records."</summary>
		public static string SigningKeyInvalid => Get();
		/// <summary>"Only one device and no recovery phrase: if the device is lost or broken, the database will become inaccessible. Add a second device or create a recovery phrase."</summary>
		public static string SingleDeviceWarning => Get();
		/// <summary>"not found at the saved path"</summary>
		public static string StatusDatabaseMissing => Get();
		/// <summary>"in use"</summary>
		public static string StatusInUse => Get();
		/// <summary>"not found; the drive or network location may be disconnected"</summary>
		public static string StatusLocationUnavailable => Get();
		/// <summary>"not in the database at the saved path"</summary>
		public static string StatusNotInDatabase => Get();
		/// <summary>"path unknown"</summary>
		public static string StatusPathUnknown => Get();
		/// <summary>"Bluetooth security key"</summary>
		public static string TransportBluetooth => Get();
		/// <summary>"FIDO2 device"</summary>
		public static string TransportDefault => Get();
		/// <summary>"NFC security key"</summary>
		public static string TransportNfc => Get();
		/// <summary>"Phone"</summary>
		public static string TransportPhone => Get();
		/// <summary>"USB security key"</summary>
		public static string TransportUsb => Get();
		/// <summary>"Unexpected error:
		/// {0}
		/// 
		/// Type: {1}"</summary>
		public static string UnexpectedError => Get();
		/// <summary>"The authenticator presented a credential not registered in this database"</summary>
		public static string UnknownCredential => Get();
		/// <summary>"(unnamed)"</summary>
		public static string Unnamed => Get();
		/// <summary>"Unsupported device records version: {0}"</summary>
		public static string UnsupportedDeviceRecordsVersion => Get();
		/// <summary>"Not found in open or recently used databases or at the saved path. A moved or renamed database is not detected: delete only credentials you are sure are unused."</summary>
		public static string UnusedCredentialsHint => Get();
		/// <summary>"To verify, enter the phrase words with the given numbers."</summary>
		public static string VerifyPhraseDescription => Get();
		/// <summary>"Windows WebAuthn API could not be found."</summary>
		public static string WebAuthnApiUnavailableReason => Get();
		/// <summary>"Windows WebAuthn API v{0} is below the required v{1}."</summary>
		public static string WebAuthnApiVersionTooOldReason => Get();
		/// <summary>"Windows WebAuthn API is available (version {0}).
		/// Database devices: File → Database Settings → "FIDO2" tab."</summary>
		public static string WebAuthnAvailableInfo => Get();
		/// <summary>"Windows WebAuthn API is not available.
		/// 
		/// This plugin requires WebAuthn API v4 or later (Windows 11 22H2 or later)."</summary>
		public static string WebAuthnUnavailable => Get();
		/// <summary>"Windows WebAuthn API is not available.
		/// 
		/// Requires WebAuthn API v4 or later (Windows 11 22H2 or later)."</summary>
		public static string WebAuthnUnavailableRequires => Get();
		/// <summary>"Windows WebAuthn API is not available (requires API v4+, Windows 11 22H2 or later)."</summary>
		public static string WebAuthnUnavailableShort => Get();
		/// <summary>"Passkey authentication"</summary>
		public static string PasskeyAuthenticationName => Get();
		/// <summary>"Passkey authentication is unavailable"</summary>
		public static string PasskeyAuthenticationUnavailable => Get();
		/// <summary>"Passkey credential cleanup…"</summary>
		public static string PasskeyCredentialCleanup => Get();
		/// <summary>"Passkey credentials for {0}"</summary>
		public static string PasskeyCredentialsGroup => Get();
		/// <summary>"{0} is available.
		/// Database devices: File → Database Settings → "FIDO2" tab."</summary>
		public static string PasskeyProviderAvailable => Get();
		/// <summary>"{0} is not available."</summary>
		public static string PasskeyProviderUnavailable => Get();
		/// <summary>"Word #{0} does not match. Click "Back" to view the phrase again."</summary>
		public static string WordMismatch => Get();
		/// <summary>"Word #{0}:"</summary>
		public static string WordNumber => Get();
	}
}
