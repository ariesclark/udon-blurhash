using static Aries.VRChat.Blurhashes.BlurhashError;

namespace Aries.VRChat.Blurhashes
{
	public enum BlurhashError
	{
		None,
		TooShort,
		LengthMismatch,
		UnknownCharacter,
	}

	public static class BlurhashErrorExtensions
	{
		public static string ToDisplayName(this BlurhashError error)
		{
			switch (error)
			{
				case None: return nameof(None);
				case TooShort: return nameof(TooShort);
				case LengthMismatch: return nameof(LengthMismatch);
				case UnknownCharacter: return nameof(UnknownCharacter);
				default: return null;
			}
		}
	}
}
