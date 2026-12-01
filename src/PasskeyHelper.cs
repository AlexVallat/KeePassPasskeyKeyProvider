using KeePassPasskeyKeyProvider.WebAuthn;
using System;
using System.Collections.Generic;

namespace KeePassPasskeyKeyProvider
{
	/// <summary>
	/// Plugin-wide passkey implementation selected during plugin initialization.
	/// </summary>
	public static class PasskeyHelper
	{
		// IMPORTANT: RP_ID and PRF_SALT are part of the key "format". Changing them makes existing databases unopenable!
		// Unique RP ID: with discoverable credentials an empty allowList shows ALL credentials for the RP,
		// and with "localhost" the list would include passkeys from local web development.
		public const string RP_ID = "keepass-fido2.local";
		public const string RP_NAME = "KeePassPasskeyKeyProvider";

		/// <summary>
		/// WebAuthn PRF domain separator. Windows WebAuthn applies this separator and NUL byte
		/// to PRF_SALT internally; direct callers must apply the same transform to
		/// SHA-256("WebAuthn PRF" || 0x00 || PRF_SALT) so both implementations derive the same secret.
		/// </summary>
		public const string WEBAUTHN_PRF_DOMAIN_SEPARATOR = "WebAuthn PRF";

		// PRF salt (32 bytes). Windows transforms it per the WebAuthn PRF spec:
		// hmac-secret salt = SHA-256(WEBAUTHN_PRF_DOMAIN_SEPARATOR || 0x00 || PRF_SALT)
		public static readonly byte[] PRF_SALT =
		{
			0x4B, 0x65, 0x65, 0x50, 0x61, 0x73, 0x73, 0x46,
			0x49, 0x44, 0x4F, 0x32, 0x50, 0x52, 0x46, 0x53,
			0x61, 0x6C, 0x74, 0x76, 0x31, 0x00, 0x00, 0x00,
			0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
		};

		public static IPasskeyHelper Instance { get; private set; } =
			new UnavailablePasskeyHelper(new[] { Strings.PasskeyAuthenticationUnavailable });

		public static void Initialize()
		{
			var unavailableReasons = new List<string>();

			string webAuthnReason;
			IPasskeyHelper webAuthn = WebAuthnHelper.CreateIfAvailable(out webAuthnReason);
			if (webAuthn != null)
			{
				Instance = webAuthn;
				return;
			}
			if (!string.IsNullOrEmpty(webAuthnReason)) unavailableReasons.Add(webAuthnReason);

			string yubiKeyReason;
			IPasskeyHelper yubiKey = YubiKeyPasskeyHelper.CreateIfAvailable(out yubiKeyReason);
			if (yubiKey != null)
			{
				Instance = yubiKey;
				return;
			}
			if (!string.IsNullOrEmpty(yubiKeyReason)) unavailableReasons.Add(yubiKeyReason);


			Instance = new UnavailablePasskeyHelper(unavailableReasons);
		}

		public static void Initialize(IPasskeyHelper helper)
		{
			Instance = helper ?? new UnavailablePasskeyHelper(new[] { Strings.PasskeyAuthenticationUnavailable });
		}

		public static void Clear()
		{
			Instance = new UnavailablePasskeyHelper(new[] { Strings.PasskeyAuthenticationUnavailable });
		}

		/// <summary>
		/// Device type name by transport (WEBAUTHN_CTAP_TRANSPORT_*), used as a label in the device list
		/// </summary>
		public static string TransportName(uint transport)
		{
			if ((transport & WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_INTERNAL) != 0) return "Windows Hello";
			if ((transport & WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_HYBRID) != 0) return Strings.TransportPhone;
			if ((transport & WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_USB) != 0) return Strings.TransportUsb;
			if ((transport & WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_NFC) != 0) return Strings.TransportNfc;
			if ((transport & WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_BLE) != 0) return Strings.TransportBluetooth;
			return Strings.TransportDefault;
		}
	}

	public class PasskeyException : Exception
	{
		public PasskeyException(string message) : base(message)
		{
		}

		public PasskeyException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}

	public sealed class UnavailablePasskeyHelper : IPasskeyHelper
	{
		private readonly List<string> _unavailableReasons;

		public UnavailablePasskeyHelper(IEnumerable<string> unavailableReasons = null)
		{
			_unavailableReasons = new List<string>();
			if (unavailableReasons == null) return;

			foreach (string reason in unavailableReasons)
			{
				if (!string.IsNullOrEmpty(reason) && !_unavailableReasons.Contains(reason))
					_unavailableReasons.Add(reason);
			}
		}

		/// <inheritdoc />
		public string Name => Strings.PasskeyAuthenticationName;
		public string RpId => "keepass-fido2.local";
		public IEnumerable<string> UnavailableReasons => _unavailableReasons;

		/// <inheritdoc />
		public Action<string> Logger { get; set; }

		/// <inheritdoc />
		public PrfResult CreateCredential(IntPtr windowHandle, byte[] userId, string userName, string displayName = null)
		{
			throw new PasskeyException(Strings.PasskeyAuthenticationUnavailable);
		}

		/// <inheritdoc />
		public PrfResult GetPrfSecret(IntPtr windowHandle, IList<byte[]> allowList = null)
		{
			throw new PasskeyException(Strings.PasskeyAuthenticationUnavailable);
		}

		/// <inheritdoc />
		public List<PlatformCredential> ListPlatformCredentials()
		{
			return new List<PlatformCredential>();
		}

		/// <inheritdoc />
		public bool DeletePlatformCredential(byte[] credentialId)
		{
			return false;
		}

		/// <inheritdoc />
		public bool TryGetPlatformAuthenticatorAvailability(out bool isAvailable, out int hresult)
		{
			isAvailable = false;
			hresult = -1;
			return false;
		}

		/// <inheritdoc />
		public TimeSpan GetPlatformCredentialWaitTimeout(uint transport)
		{
			return TimeSpan.Zero;
		}
	}
}
