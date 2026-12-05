using KeePassPasskeyKeyProvider.WebAuthn;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yubico.YubiKey;
using Yubico.YubiKey.Fido2;

namespace KeePassPasskeyKeyProvider
{
	/// <summary>
	/// Direct YubiKey FIDO2 implementation using resident credentials and hmac-secret/PRF.
	/// </summary>
	public sealed class YubiKeyPasskeyHelper : IPasskeyHelper
	{
		private const int SCARD_E_NO_ACCESS = unchecked((int)0x80100027);

		private const int YUBIKEY_WAIT_TIMEOUT_MS = 120000;

		private static Exception s_initializationException;

		private readonly SynchronizationContext _uiContext;
		private readonly object _touchPromptLock = new object();
		private Fido2TouchDialogForm _touchPromptForm;
		private TouchPromptState _touchPromptState;

		private enum TouchPromptState
		{
			None,
			Shown,
			CloseRequested
		}

		static YubiKeyPasskeyHelper()
		{
			s_initializationException = InitializeNativeLibrary();
		}

		/// <summary>
		/// Initialise YubiKey Native Libraries with workaround for AppDomain.BaseDirectory not being releative to the plugin assembly.
		/// </summary>
		private static Exception InitializeNativeLibrary()
		{
			AppDomain domain = AppDomain.CurrentDomain;
			string originalBaseDirectory = domain.BaseDirectory;
			string pluginDirectory = Path.GetDirectoryName(typeof(YubiKeyPasskeyHelper).Assembly.Location)
				?? originalBaseDirectory;

			try
			{
				domain.SetData("APPBASE", pluginDirectory);
				_ = YubiKeyDevice.FindAll().ToArray();
				return null;
			}
			catch (Exception ex)
			{
				return ex;
			}
			finally
			{
				domain.SetData("APPBASE", originalBaseDirectory);
			}
		}

		private YubiKeyPasskeyHelper()
		{
			_uiContext = SynchronizationContext.Current;
		}

		/// <inheritdoc />
		public string Name => "YubiKey FIDO2 (direct SDK)";

		/// <inheritdoc />
		public Action<string> Logger { get; set; }

		public static IPasskeyHelper CreateIfAvailable(out string unavailableReason)
		{
			if (s_initializationException is Yubico.PlatformInterop.SCardException scardException
				&& scardException.HResult == SCARD_E_NO_ACCESS)
			{
				unavailableReason = "KeePass must be run as Administrator to access the YubiKey.";
				return null;
			}
			if (s_initializationException != null)
			{
				unavailableReason = "The YubiKey FIDO2 implementation could not be initialized: "
					+ s_initializationException.Message;
				return null;
			}

			if (!IsRunningElevated())
			{
				unavailableReason = "KeePass must be run as Administrator to access the YubiKey.";
				return null;
			}

			unavailableReason = null;
			return new YubiKeyPasskeyHelper();
		}

		private static bool IsRunningElevated()
		{
			using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
			{
				var principal = new WindowsPrincipal(identity);
				return principal.IsInRole(WindowsBuiltInRole.Administrator);
			}
		}

		private void Log(string message)
		{
			Logger?.Invoke("[YubiKey] " + message);
		}

		/// <inheritdoc />
		public PrfResult CreateCredential(IntPtr windowHandle, byte[] userId, string userName, string displayName = null)
		{
			if (userId == null || userId.Length == 0)
				throw new ArgumentException("User ID cannot be null or empty", nameof(userId));
			if (string.IsNullOrWhiteSpace(userName))
				throw new ArgumentException("User name cannot be empty", nameof(userName));

			IYubiKeyDevice key = FindYubiKeyOrPrompt();
			if (key == null)
				throw new PasskeyException("No YubiKey with FIDO2 and hmac-secret support was found.");

			byte[] clientDataHash = CreateRandomBytes(32);
			try
			{
				using (var session = new Fido2Session(key))
				{
					session.KeyCollector = KeyCollector;
					AuthenticatorInfo authenticatorInfo = session.AuthenticatorInfo;
					if (!authenticatorInfo.IsExtensionSupported(Extensions.HmacSecret))
						throw new PasskeyException("The YubiKey does not support hmac-secret.");

					var relyingParty = new RelyingParty(PasskeyHelper.RP_ID) { Name = PasskeyHelper.RP_NAME };
					var user = new UserEntity(userId)
					{
						Name = userName,
						DisplayName = string.IsNullOrEmpty(displayName) ? userName : displayName
					};
					var parameters = new MakeCredentialParameters(relyingParty, user)
					{
						ClientDataHash = clientDataHash
					};
					parameters.AddOption(AuthenticatorOptions.rk, true);
					parameters.AddHmacSecretExtension(authenticatorInfo);

					Log("Creating resident YubiKey credential for RP ID \"" + PasskeyHelper.RP_ID + "\"");
					MakeCredentialData credentialData = session.MakeCredential(parameters);
					CredentialId credentialId = credentialData.AuthenticatorData.CredentialId;
					if (credentialId == null)
						throw new PasskeyException("The YubiKey did not return a credential ID.");

					byte[] credentialIdBytes = credentialId.Id.ToArray();
					Log("Credential created: " + credentialIdBytes.Length + " bytes");
					return new PrfResult
					{
						CredentialId = credentialIdBytes,
						PrfSecret = null,
						Transport = WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_USB
					};
				}
			}
			catch (PasskeyException)
			{
				throw;
			}
			catch (Yubico.PlatformInterop.SCardException ex) when (ex.HResult == SCARD_E_NO_ACCESS)
			{
				throw new PasskeyException("KeePass not run as Administrator.", ex);
			}
			catch (Exception ex)
			{
				throw new PasskeyException("YubiKey credential creation failed: " + ex.Message, ex);
			}
			finally
			{
				Array.Clear(clientDataHash, 0, clientDataHash.Length);
			}
		}

		/// <inheritdoc />
		public PrfResult GetPrfSecret(IntPtr windowHandle, IList<byte[]> allowList = null)
		{
			IYubiKeyDevice key = FindYubiKeyOrPrompt();
			if (key == null)
				throw new PasskeyException("No YubiKey with FIDO2 and hmac-secret support was found.");

			byte[] clientDataHash = CreateRandomBytes(32);
			byte[] hmacSecretSalt = CreateHmacSecretSalt();
			try
			{
				using (var session = new Fido2Session(key))
				{
					session.KeyCollector = KeyCollector;
					var parameters = new GetAssertionParameters(new RelyingParty(PasskeyHelper.RP_ID), clientDataHash);

					if (allowList != null)
					{
						foreach (byte[] allowedCredentialId in allowList)
						{
							if (allowedCredentialId != null && allowedCredentialId.Length != 0)
							{
								parameters.AllowCredential(new CredentialId
								{
									Id = allowedCredentialId
								});
							}
						}
					}

					parameters.RequestHmacSecretExtension(hmacSecretSalt);
					IReadOnlyList<GetAssertionData> assertions = session.GetAssertions(parameters);
					try
					{
						CloseTouchPrompt(); // Close early so that the KeePass window doesn't get sent to background

						foreach (GetAssertionData assertion in assertions)
						{
							byte[] assertionCredentialId = assertion.CredentialId.Id.ToArray();
							if (allowList != null && allowList.Count != 0
								&& !ContainsCredentialId(allowList, assertionCredentialId))
								continue;

							byte[] secret = assertion.AuthenticatorData.GetHmacSecretExtension(session.AuthProtocol);
							try
							{
								if (secret == null || secret.Length != 32)
									throw new PasskeyException("The YubiKey did not return a 32-byte hmac-secret.");

								byte[] resultSecret = new byte[secret.Length];
								Buffer.BlockCopy(secret, 0, resultSecret, 0, secret.Length);
								Log("hmac-secret received: " + resultSecret.Length + " bytes");
								return new PrfResult
								{
									CredentialId = assertionCredentialId,
									PrfSecret = resultSecret,
									Transport = WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_USB
								};
							}
							finally
							{
								Array.Clear(secret, 0, secret.Length);
							}
						}
					}
					finally
					{
						foreach (GetAssertionData assertion in assertions)
							assertion.Dispose();
					}
				}

				throw new PasskeyException("No matching YubiKey credential was found.");
			}
			catch (PasskeyException)
			{
				throw;
			}
			catch (Yubico.PlatformInterop.SCardException ex) when (ex.HResult == SCARD_E_NO_ACCESS)
			{
				throw new PasskeyException("KeePass not run as Administrator.", ex);
			}
			catch (Exception ex)
			{
				throw new PasskeyException("YubiKey assertion failed: " + ex.Message, ex);
			}
			finally
			{
				Array.Clear(clientDataHash, 0, clientDataHash.Length);
				Array.Clear(hmacSecretSalt, 0, hmacSecretSalt.Length);
			}
		}

		/// <inheritdoc />
		public List<PlatformCredential> ListPlatformCredentials()
		{
			var result = new List<PlatformCredential>();
			try
			{
				IYubiKeyDevice key = FindYubiKeyOrPrompt();
				if (key == null) return result;

				using (var session = new Fido2Session(key))
				{
					session.KeyCollector = KeyCollector;
					var relyingParty = new RelyingParty(PasskeyHelper.RP_ID)
					{
						Name = PasskeyHelper.RP_NAME
					};
					foreach (CredentialUserInfo credential in session.EnumerateCredentialsForRelyingParty(relyingParty))
					{
						UserEntity user = credential.User;
						result.Add(new PlatformCredential
						{
							CredentialId = credential.CredentialId.Id.ToArray(),
							UserName = user == null ? string.Empty : user.Name ?? string.Empty,
							DisplayName = user == null ? string.Empty : user.DisplayName ?? string.Empty
						});
					}
				}
			}
			catch (Exception ex)
			{
				Log("Credential enumeration failed: " + ex.Message);
			}
			return result;
		}

		/// <inheritdoc />
		public bool DeletePlatformCredential(byte[] credentialId)
		{
			if (credentialId == null || credentialId.Length == 0) return false;

			try
			{
				IYubiKeyDevice key = FindYubiKeyOrPrompt();
				if (key == null) return false;

				using (var session = new Fido2Session(key))
				{
					session.KeyCollector = KeyCollector;
					session.DeleteCredential(new CredentialId { Id = credentialId });
					Log("YubiKey credential deleted");
					return true;
				}
			}
			catch (Exception ex)
			{
				Log("Credential deletion failed: " + ex.Message);
			}
			return false;
		}

		/// <inheritdoc />
		public bool TryGetPlatformAuthenticatorAvailability(out bool isAvailable, out int hresult)
		{
			if (s_initializationException == null)
			{
				isAvailable = true;
				hresult = 0;
				return true;
			}

			isAvailable = false;
			hresult = s_initializationException.HResult;
			return false;
		}

		/// <inheritdoc />
		public TimeSpan GetPlatformCredentialWaitTimeout(uint transport)
		{
			return TimeSpan.FromMilliseconds(500);
		}

		private bool KeyCollector(KeyEntryData keyEntryData)
		{
			if (keyEntryData == null) return false;

			switch (keyEntryData.Request)
			{
				case KeyEntryRequest.Release:
					keyEntryData.Clear();
					CloseTouchPrompt();
					return true;
				case KeyEntryRequest.TouchRequest:
					ShowTouchPrompt("Touch the YubiKey to continue.", "YubiKey Touch Required", keyEntryData.SignalUserCancel);
					return true;
				case KeyEntryRequest.VerifyFido2Uv:
					ShowTouchPrompt("Touch the YubiKey or verify your fingerprint.", "YubiKey Touch Required", keyEntryData.SignalUserCancel);
					return true;
				case KeyEntryRequest.VerifyFido2Pin:
					return CollectFido2Pin(keyEntryData);
				default:
					return false;
			}
		}

		private bool CollectFido2Pin(KeyEntryData keyEntryData)
		{
			byte[] pinBytes = null;

			bool ShowDialog()
			{
				using (var dialog = new Fido2PinDialogForm(keyEntryData.IsRetry,
					keyEntryData.RetriesRemaining.GetValueOrDefault()))
				{
					if (dialog.ShowDialog() != DialogResult.OK)
						return false;

					pinBytes = dialog.TakePinBytes();
					return pinBytes != null;
				}
			}

			bool submitted;
			if (_uiContext != null)
			{
				submitted = false;
				_uiContext.Send(_ => submitted = ShowDialog(), null);
			}
			else
			{
				submitted = ShowDialog();
			}

			if (!submitted || pinBytes == null) return false;

			try
			{
				keyEntryData.SubmitValue(pinBytes);
				return true;
			}
			finally
			{
				Array.Clear(pinBytes, 0, pinBytes.Length);
			}
		}

		private void ShowTouchPrompt(string message, string title, SignalUserCancel cancelAction)
		{
			lock (_touchPromptLock)
			{
				if (_touchPromptState != TouchPromptState.None)
					return;

				_touchPromptState = TouchPromptState.Shown;
			}

			Task.Run(() =>
			{
				Fido2TouchDialogForm form = null;
				try
				{
					using (form = new Fido2TouchDialogForm(message))
					{
						form.Text = title;
						form.TopMost = true;

						bool closeRequested;
						lock (_touchPromptLock)
						{
							closeRequested = _touchPromptState == TouchPromptState.CloseRequested;
						}

						if (!closeRequested)
						{
							_touchPromptForm = form;

							if (form.ShowDialog() == DialogResult.Cancel)
							{
								cancelAction?.Invoke();
							}
						}
					}
				}
				finally
				{
					lock (_touchPromptLock)
					{
						_touchPromptForm = null;
						_touchPromptState = TouchPromptState.None;
					}
				}
			});
		}

		private void CloseTouchPrompt()
		{
			Fido2TouchDialogForm form;
			lock (_touchPromptLock)
			{
				if (_touchPromptState == TouchPromptState.None)
					return;

				_touchPromptState = TouchPromptState.CloseRequested;
				form = _touchPromptForm;
			}

			if (form != null)
			{
				try
				{
					form.BeginInvoke((Action)(() =>
					{
						if (!form.IsDisposed)
							form.DialogResult = DialogResult.OK;
					}));
				}
				catch (InvalidOperationException)
				{
				}
			}
		}

		private IYubiKeyDevice FindYubiKeyOrPrompt()
		{
			IYubiKeyDevice key = FindYubiKey();
			if (key != null) return key;

			using (var inserted = new ManualResetEventSlim(false))
			{
				ShowTouchPrompt("Insert a YubiKey", "YubiKey Required", () => inserted.Set());
				YubiKeyDeviceListener listener = YubiKeyDeviceListener.Instance;
				EventHandler<YubiKeyDeviceEventArgs> arrivedHandler = (sender, args) => inserted.Set();
				listener.Arrived += arrivedHandler;

				try
				{
					inserted.Wait(YUBIKEY_WAIT_TIMEOUT_MS);
					return FindYubiKey();
				}
				finally
				{
					listener.Arrived -= arrivedHandler;
					CloseTouchPrompt();
				}
			}
		}

		private static IYubiKeyDevice FindYubiKey()
		{
			foreach (IYubiKeyDevice device in YubiKeyDevice.FindAll())
			{
				if (!device.HasFeature(YubiKeyFeature.Fido2Application)) continue;

				using (var session = new Fido2Session(device))
				{
					if (session.AuthenticatorInfo.IsExtensionSupported(Extensions.HmacSecret)
						&& session.AuthenticatorInfo.GetOptionValue(AuthenticatorOptions.rk) != OptionValue.False)
						return device;
				}
			}
			return null;
		}

		private static byte[] CreateRandomBytes(int length)
		{
			byte[] bytes = new byte[length];
			using (var rng = RandomNumberGenerator.Create())
			{
				rng.GetBytes(bytes);
			}
			return bytes;
		}

		private static byte[] CreateHmacSecretSalt()
		{
			byte[] input = new byte[Encoding.UTF8.GetByteCount(PasskeyHelper.WEBAUTHN_PRF_DOMAIN_SEPARATOR) + 1 + PasskeyHelper.PRF_SALT.Length];
			int offset = Encoding.UTF8.GetBytes(PasskeyHelper.WEBAUTHN_PRF_DOMAIN_SEPARATOR, 0, PasskeyHelper.WEBAUTHN_PRF_DOMAIN_SEPARATOR.Length, input, 0);
			input[offset++] = 0;
			Buffer.BlockCopy(PasskeyHelper.PRF_SALT, 0, input, offset, PasskeyHelper.PRF_SALT.Length);

			using (var sha256 = SHA256.Create())
			{
				byte[] result = sha256.ComputeHash(input);
				Array.Clear(input, 0, input.Length);
				return result;
			}
		}

		private static bool ContainsCredentialId(IList<byte[]> credentialIds, byte[] credentialId)
		{
			foreach (byte[] candidate in credentialIds)
			{
				if (ContainsCredentialId(candidate, credentialId)) return true;
			}
			return false;
		}

		private static bool ContainsCredentialId(byte[] left, byte[] right)
		{
			if (left == null || right == null || left.Length != right.Length) return false;
			for (int i = 0; i < left.Length; i++)
			{
				if (left[i] != right[i]) return false;
			}
			return true;
		}
	}
}
