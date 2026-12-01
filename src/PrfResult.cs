namespace KeePassPasskeyKeyProvider
{
	/// <summary>
	/// MakeCredential / GetAssertion result: credential ID and PRF secret
	/// </summary>
	public class PrfResult
	{
		public byte[] CredentialId { get; set; }

		/// <summary>PRF secret (32 bytes). null at creation on API &lt; 8, then GetPrfSecret is needed</summary>
		public byte[] PrfSecret { get; set; }

		/// <summary>Authenticator transport (WEBAUTHN_CTAP_TRANSPORT_*); 0 if unknown</summary>
		public uint Transport { get; set; }
	}
}
