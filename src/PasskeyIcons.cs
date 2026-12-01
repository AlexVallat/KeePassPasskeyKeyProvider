using System;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace KeePassPasskeyKeyProvider
{
	internal static class PasskeyIcons
	{
		private const string PasskeyImageResourceName = "KeePassPasskeyKeyProvider.passkey.png";
		private const string PasskeyIconResourceName = "KeePassPasskeyKeyProvider.passkey.ico";

		private static readonly Lazy<Bitmap> s_smallImage = new Lazy<Bitmap>(LoadSmallImage);
		private static readonly Lazy<Icon> s_formIcon = new Lazy<Icon>(LoadFormIcon);

		internal static Image SmallImage => s_smallImage.Value;
		internal static Icon FormIcon => s_formIcon.Value;

		private static Bitmap LoadSmallImage()
		{
			using (Stream stream = GetResourceStream(PasskeyImageResourceName))
			{
				return new Bitmap(stream);
			}
		}

		private static Icon LoadFormIcon()
		{
			using (Stream stream = GetResourceStream(PasskeyIconResourceName))
			{
				return new Icon(stream);
			}
		}

		private static Stream GetResourceStream(string resourceName)
		{
			Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
			if (stream == null)
			{
				throw new InvalidOperationException("Missing embedded passkey icon resource: " + resourceName);
			}

			return stream;
		}
	}
}
