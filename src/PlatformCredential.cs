namespace KeePassPasskeyKeyProvider
{
	/// <summary>
	/// Windows Hello credential from WebAuthNGetPlatformCredentialList
	/// </summary>
	public class PlatformCredential
	{
		public byte[] CredentialId { get; set; }
		public string UserName { get; set; }
		/// <summary>Full database path (plugin credential) or user name</summary>
		public string DisplayName { get; set; }
	}
}
