
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Aries.VRChat.Blurhashes
{
	[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
	public class Blurhash : UdonSharpBehaviour
	{
		[SerializeField] private Material material;

		public bool TryDecode(string blurhash, Vector2Int size, float punch, out Sprite sprite, out BlurhashError error)
		{
			sprite = null;
			if (!TryDecode(blurhash, size, punch, out Texture2D texture, out error))
				return false;

			sprite = Sprite.Create(
				texture,
				new Rect(0, 0, texture.width, texture.height),
				new Vector2(0.5f, 0.5f),
				100f
			);

			sprite.name = $"Blurhash ({blurhash})";
			return true;
		}

		public bool TryDecode(string blurhash, Vector2Int size, float punch, out Texture2D texture, out BlurhashError error)
		{
			error = BlurhashError.None;
			texture = null;

			if (string.IsNullOrEmpty(blurhash) || blurhash.Length < 6)
			{
				error = BlurhashError.TooShort;
				return false;
			}

			if (!Base83.TryDecode(blurhash.Substring(0, 1), out int sizeFlag))
			{
				error = BlurhashError.UnknownCharacter;
				return false;
			}

			int numY = Mathf.FloorToInt(sizeFlag / 9) + 1;
			int numX = (sizeFlag % 9) + 1;

			if (blurhash.Length != 4 + 2 * numX * numY)
			{
				error = BlurhashError.LengthMismatch;
				return false;
			}

			if (!Base83.TryDecode(blurhash.Substring(1, 1), out int quantisedMaximumValue))
			{
				error = BlurhashError.UnknownCharacter;
				return false;
			}

			float maximumValue = (quantisedMaximumValue + 1) / 166f;

			Color[] colors = new Color[numX * numY];

			if (!Base83.TryDecode(blurhash.Substring(2, 4), out int componentValue))
			{
				error = BlurhashError.UnknownCharacter;
				return false;
			}

			colors[0] = DecodeDC(componentValue);

			for (int colorIndex = 1; colorIndex < colors.Length; colorIndex++)
			{
				if (!Base83.TryDecode(blurhash.Substring(4 + colorIndex * 2, 2), out componentValue))
				{
					error = BlurhashError.UnknownCharacter;
					return false;
				}

				colors[colorIndex] = DecodeAC(componentValue, maximumValue * punch);
			}

			material.SetVector("_Size", new Vector4(numX, numY, 0, 0));
			material.SetFloat("_MaximumValue", maximumValue);
			material.SetFloat("_Punch", punch);
			material.SetColorArray("_Colors", colors);

			RenderTexture renderTexture = VRCRenderTexture.GetTemporary(size.x, size.y, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Default, 1);

			VRCGraphics.Blit(null, renderTexture, material);

			texture = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
			texture.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0);
			texture.Apply();

			VRCRenderTexture.ReleaseTemporary(renderTexture);

			return true;
		}

		public static float SRGBToLinear(float value)
		{
			float v = value / 255f;

			return v <= 0.04045f
					? v / 12.92f
					: Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
		}

		public static int LinearToSRGB(float value)
		{
			float v = Mathf.Max(0f, Mathf.Min(1f, value));

			return v <= 0.0031308f
					? Mathf.RoundToInt(v * 12.92f * 255f)
					: Mathf.RoundToInt((1.055f * Mathf.Pow(v, 1f / 2.4f) - 0.055f) * 255f);
		}

		public static float SignPow(float val, float exp)
				=> Mathf.Sign(val) * Mathf.Pow(Mathf.Abs(val), exp);

		public static Color DecodeDC(int value)
		{
			int intR = value >> 16;
			int intG = (value >> 8) & 255;
			int intB = value & 255;

			return new Color(SRGBToLinear(intR), SRGBToLinear(intG), SRGBToLinear(intB));
		}

		public static Color DecodeAC(int value, float maximumValue)
		{
			int quantR = Mathf.FloorToInt(value / (19 * 19));
			int quantG = Mathf.FloorToInt(value / 19) % 19;
			int quantB = value % 19;

			return new Color(
					SignPow((quantR - 9) / 9f, 2f) * maximumValue,
					SignPow((quantG - 9) / 9f, 2f) * maximumValue,
					SignPow((quantB - 9) / 9f, 2f) * maximumValue
			);
		}
	}
}
