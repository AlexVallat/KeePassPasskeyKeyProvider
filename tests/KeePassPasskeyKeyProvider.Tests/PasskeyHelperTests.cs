using KeePassPasskeyKeyProvider.WebAuthn;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Reflection;

namespace KeePassPasskeyKeyProvider.Tests
{
	[TestClass]
	public class PasskeyHelperTests
	{
		[TestInitialize]
		public void TestInitialize()
		{
			PasskeyHelper.Clear();
		}

		[TestCleanup]
		public void TestCleanup()
		{
			PasskeyHelper.Clear();
		}

		[TestMethod]
		public void InstanceIsAlwaysUnavailableStubBeforeInitialization()
		{
			Assert.IsNotNull(PasskeyHelper.Instance);
			Assert.IsInstanceOfType(PasskeyHelper.Instance, typeof(UnavailablePasskeyHelper));
			Assert.IsFalse(string.IsNullOrEmpty(PasskeyHelper.Instance.Name));
			Assert.AreEqual(0, PasskeyHelper.Instance.ListPlatformCredentials().Count);
		}

		[TestMethod]
		public void UnavailableStubPreservesDistinctReasons()
		{
			var unavailable = new UnavailablePasskeyHelper(new[]
			{
				"Windows WebAuthn API v3 is below the required v4.",
				"",
				"Windows WebAuthn API v3 is below the required v4.",
				"Another passkey implementation is unavailable."
			});

			var reasons = new System.Collections.Generic.List<string>(unavailable.UnavailableReasons);
			Assert.AreEqual(2, reasons.Count);
			Assert.AreEqual("Windows WebAuthn API v3 is below the required v4.", reasons[0]);
			Assert.AreEqual("Another passkey implementation is unavailable.", reasons[1]);
		}

		[TestMethod]
		public void InitializeWithNullUsesUnavailableStub()
		{
			PasskeyHelper.Initialize(null);

			Assert.IsNotNull(PasskeyHelper.Instance);
			Assert.IsInstanceOfType(PasskeyHelper.Instance, typeof(UnavailablePasskeyHelper));
			Assert.IsFalse(string.IsNullOrEmpty(PasskeyHelper.Instance.Name));
		}

		[TestMethod]
		public void UnavailableStubHasNoCredentialWait()
		{
			var unavailable = new UnavailablePasskeyHelper();

			Assert.AreEqual(TimeSpan.Zero,
				unavailable.GetPlatformCredentialWaitTimeout(WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_INTERNAL));
		}

		[TestMethod]
		public void WebAuthnWaitTimeoutDependsOnInternalTransport()
		{
			ConstructorInfo constructor = typeof(WebAuthnHelper).GetConstructor(
				BindingFlags.Instance | BindingFlags.NonPublic,
				null,
				new[] { typeof(uint) },
				null);
			Assert.IsNotNull(constructor);

			var helper = (IPasskeyHelper)constructor.Invoke(new object[] { WebAuthnApi.WEBAUTHN_API_VERSION_4 });

			Assert.AreEqual(TimeSpan.FromSeconds(30),
				helper.GetPlatformCredentialWaitTimeout(WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_INTERNAL));
			Assert.AreEqual(TimeSpan.FromMilliseconds(500),
				helper.GetPlatformCredentialWaitTimeout(WebAuthnApi.WEBAUTHN_CTAP_TRANSPORT_USB));
		}
	}
}
