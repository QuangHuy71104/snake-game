using UnityEngine;

namespace Platformer2D
{
    public static class AutoPlatformerRuntimeBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BuildIfSceneNeedsGame()
        {
            RuntimePlatformerComposer.BuildIfSceneNeedsGame();
        }
    }

    internal static class RuntimeSpriteLibrary
    {
        private static Sprite square;
        private static Sprite circle;

        public static Sprite Square
        {
            get
            {
                if (square == null)
                {
                    square = CreateSquareSprite();
                }

                return square;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (circle == null)
                {
                    circle = CreateCircleSprite(48);
                }

                return circle;
            }
        }

        private static Sprite CreateSquareSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }

        private static Sprite CreateCircleSprite(int diameter)
        {
            Texture2D texture = new Texture2D(diameter, diameter, TextureFormat.RGBA32, false);

            float radius = diameter * 0.5f;
            Vector2 center = new Vector2(radius, radius);

            for (int y = 0; y < diameter; y++)
            {
                for (int x = 0; x < diameter; x++)
                {
                    Vector2 point = new Vector2(x + 0.5f, y + 0.5f);
                    float distance = Vector2.Distance(point, center);
                    Color pixel = distance <= radius ? Color.white : new Color(0f, 0f, 0f, 0f);
                    texture.SetPixel(x, y, pixel);
                }
            }

            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            return Sprite.Create(
                texture,
                new Rect(0f, 0f, diameter, diameter),
                new Vector2(0.5f, 0.5f),
                diameter);
        }
    }
}
