
namespace Aries.VRChat.Blurhashes
{
	internal static class Base83
	{
		private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz#$%*+,-.:;=?@[]^_{|}~";

		public static bool TryDecode(string input, out int output)
		{
			output = 0;
			for (int i = 0; i < input.Length; i++)
			{
				int index = Alphabet.IndexOf(input[i]);
				if (index == -1) return false;

				output = output * 83 + index;
			}

			return true;
		}
	}
}
