using System;
using System.Collections.Generic;

namespace KeePassPasskeyKeyProvider
{
	/// <summary>
	/// Abstraction for passkey operations that depend on a platform WebAuthn implementation.
	/// </summary>
	public interface IPasskeyHelper
	{
		/// <summary>
		/// Gets the display name of the passkey implementation.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Gets or sets the logging delegate used by the passkey implementation.
		/// </summary>
		Action<string> Logger { get; set; }

		/// <summary>
		/// Creates a new credential with the hmac-secret/PRF extension.
		/// The credential is discoverable (resident): the key stores it itself, and on GetAssertion
		/// with an empty allowList the authenticator returns the credential ID in the response.
		/// </summary>
		/// <param name="windowHandle">Handle of the window that owns the passkey dialog.</param>
		/// <param name="userId">Unique identifier for the database or user.</param>
		/// <param name="userName">User/database name shown in Windows dialogs and on the phone.</param>
		/// <param name="displayName">Full database path, used by cleanup to find orphaned credentials.</param>
		/// <returns>Credential ID and, if supported, the PRF secret right away; otherwise, a result without one.</returns>
		PrfResult CreateCredential(IntPtr windowHandle, byte[] userId, string userName, string displayName = null);

		/// <summary>
		/// Gets the PRF secret (32 bytes, deterministic) from the authenticator.
		/// </summary>
		/// <param name="windowHandle">Handle of the window that owns the passkey dialog.</param>
		/// <param name="allowList">Credential IDs the authenticator chooses from. Null or empty means discoverable mode,
		/// in which the authenticator presents credentials for the relying party itself.</param>
		/// <returns>PRF secret and the credential ID it was obtained with.</returns>
		PrfResult GetPrfSecret(IntPtr windowHandle, IList<byte[]> allowList = null);

		/// <summary>
		/// Lists discoverable platform credentials for the KeePass passkey relying party.
		/// </summary>
		/// <returns>An empty list if no credentials are found.</returns>
		List<PlatformCredential> ListPlatformCredentials();

		/// <summary>
		/// Deletes a platform credential.
		/// </summary>
		/// <param name="credentialId">Identifier of the credential to delete.</param>
		/// <returns><see langword="true"/> if the credential was deleted; otherwise, <see langword="false"/>.</returns>
		bool DeletePlatformCredential(byte[] credentialId);

		/// <summary>
		/// Checks whether a platform authenticator that verifies the user is available.
		/// </summary>
		/// <param name="isAvailable">When the check succeeds, indicates whether a platform authenticator is available.</param>
		/// <param name="hresult">HRESULT returned by the platform availability check.</param>
		/// <returns><see langword="true"/> if the availability check completed; otherwise, <see langword="false"/>.</returns>
		bool TryGetPlatformAuthenticatorAvailability(out bool isAvailable, out int hresult);

		/// <summary>
		/// Gets the time to wait for a newly created credential to become available.
		/// </summary>
		/// <param name="transport">Authenticator transport identifier.</param>
		/// <returns>Time to wait before retrieving the credential secret.</returns>
		TimeSpan GetPlatformCredentialWaitTimeout(uint transport);
	}
}
