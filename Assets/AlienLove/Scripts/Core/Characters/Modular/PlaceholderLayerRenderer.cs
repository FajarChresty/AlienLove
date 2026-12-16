using UnityEngine;

namespace AlienLove.Matchmaking
{
    public static class PlaceholderLayerRenderer
    {
        public static void DrawLayer(Color[] buffer, int size, ModularPartDefinition part, Color tint, CharacterOrigin origin)
        {
            if (part == null || buffer == null) return;

            if (part.sprite != null && part.sprite.texture != null && part.sprite.texture.isReadable)
            {
                BlitSprite(buffer, size, part.sprite, tint);
                return;
            }

            switch (part.category)
            {
                case PortraitLayerCategory.Body:
                    DrawBody(buffer, size, part.providedBodyBuild, tint);
                    break;
                case PortraitLayerCategory.Head:
                    DrawHead(buffer, size, part.providedHeadShape, tint, origin);
                    break;
                case PortraitLayerCategory.Eyes:
                    DrawEyes(buffer, size, part.placeholderShapeTag, tint);
                    break;
                case PortraitLayerCategory.Hair:
                    DrawHair(buffer, size, part.placeholderShapeTag, tint);
                    break;
                case PortraitLayerCategory.BiologicalFeatures:
                    DrawBiologicalFeature(buffer, size, part.placeholderShapeTag, tint);
                    break;
                case PortraitLayerCategory.Clothing:
                    DrawClothing(buffer, size, part.placeholderShapeTag, tint);
                    break;
                case PortraitLayerCategory.Accessories:
                    DrawAccessory(buffer, size, part.placeholderShapeTag, tint);
                    break;
            }
        }

        private static void BlitSprite(Color[] dest, int size, Sprite sprite, Color tint)
        {
            Rect r = sprite.textureRect;
            Texture2D src = sprite.texture;
            for (int y = 0; y < size; y++)
            {
                float v = (float)y / size;
                int sy = Mathf.Clamp(Mathf.FloorToInt(r.y + v * r.height), 0, src.height - 1);
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    int sx = Mathf.Clamp(Mathf.FloorToInt(r.x + u * r.width), 0, src.width - 1);
                    Color c = src.GetPixel(sx, sy) * tint;
                    BlendPixel(dest, size, x, y, c);
                }
            }
        }

        private static void DrawBody(Color[] buf, int size, BodyBuildCategory build, Color skinTint)
        {
            float halfW = build == BodyBuildCategory.Slim ? 0.36f :
                          build == BodyBuildCategory.Average ? 0.44f :
                          build == BodyBuildCategory.Athletic ? 0.50f : 0.58f;
            float neckW = build == BodyBuildCategory.Slim ? 0.11f :
                          build == BodyBuildCategory.Broad ? 0.17f : 0.14f;

            Color neckShadow = skinTint * 0.85f;
            neckShadow.a = 1f;

            for (int y = 0; y < size; y++)
            {
                float v = Norm(y, size);
                for (int x = 0; x < size; x++)
                {
                    float u = Norm(x, size);
                    if (v >= -0.18f && v <= 0.04f && Mathf.Abs(u) < neckW)
                    {
                        BlendPixel(buf, size, x, y, neckShadow);
                    }
                    else if (v < -0.14f)
                    {
                        float shoulderDrop = (-0.14f - v) * 0.45f;
                        float maxU = Mathf.Min(halfW, 0.18f + shoulderDrop * 1.8f);
                        if (Mathf.Abs(u) < maxU)
                        {
                            BlendPixel(buf, size, x, y, skinTint);
                        }
                    }
                }
            }
        }

        private static void DrawHead(Color[] buf, int size, HeadShapeCategory shape, Color skinTint, CharacterOrigin origin)
        {
            float rx = shape == HeadShapeCategory.Round ? 0.34f :
                       shape == HeadShapeCategory.Elongated ? 0.27f :
                       shape == HeadShapeCategory.Angular ? 0.30f : 0.31f;
            float ry = shape == HeadShapeCategory.Elongated ? 0.40f :
                       shape == HeadShapeCategory.Round ? 0.34f : 0.36f;

            Color outline = skinTint * 0.65f;
            outline.a = 1f;

            for (int y = 0; y < size; y++)
            {
                float v = Norm(y, size) - 0.18f;
                for (int x = 0; x < size; x++)
                {
                    float u = Norm(x, size);
                    float effRx = rx;
                    if (shape == HeadShapeCategory.Angular && v < -0.05f)
                    {
                        effRx *= Mathf.Lerp(1f, 0.65f, (-0.05f - v) / ry);
                    }

                    float d = (u * u) / (effRx * effRx) + (v * v) / (ry * ry);
                    if (d <= 1.0f)
                    {
                        Color c = d > 0.88f ? outline : skinTint;
                        BlendPixel(buf, size, x, y, c);
                    }

                    if (origin == CharacterOrigin.Human && Mathf.Abs(u) > rx * 0.92f && Mathf.Abs(u) < rx * 1.12f && Mathf.Abs(v) < 0.08f)
                    {
                        BlendPixel(buf, size, x, y, skinTint);
                    }
                }
            }
        }

        private static void DrawEyes(Color[] buf, int size, string tag, Color eyeTint)
        {
            bool quad = tag == "quad_eyes";
            bool sharp = tag == "sharp";
            bool wide = tag == "wide";
            bool luminous = tag == "luminous";

            float rx = wide ? 0.075f : (sharp ? 0.068f : 0.058f);
            float ry = wide ? 0.062f : (sharp ? 0.036f : 0.050f);

            Color sclera = luminous ? Color.Lerp(eyeTint, Color.white, 0.55f) : new Color(0.95f, 0.97f, 1f, 1f);
            Color pupil = new Color(0.06f, 0.08f, 0.12f, 1f);

            DrawEyePair(buf, size, 0.13f, 0.20f, rx, ry, sclera, eyeTint, pupil);
            if (quad)
            {
                DrawEyePair(buf, size, 0.16f, 0.32f, rx * 0.68f, ry * 0.68f, sclera, eyeTint, pupil);
            }
        }

        private static void DrawEyePair(Color[] buf, int size, float offsetX, float centerY, float rx, float ry, Color sclera, Color iris, Color pupil)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                float cx = side * offsetX;
                for (int y = 0; y < size; y++)
                {
                    float v = Norm(y, size) - centerY;
                    if (Mathf.Abs(v) > ry * 1.2f) continue;
                    for (int x = 0; x < size; x++)
                    {
                        float u = Norm(x, size) - cx;
                        if (Mathf.Abs(u) > rx * 1.2f) continue;

                        float d = (u * u) / (rx * rx) + (v * v) / (ry * ry);
                        if (d <= 1.0f)
                        {
                            float irisD = (u * u + v * v) / (ry * ry * 0.72f);
                            Color c = irisD < 0.25f ? pupil : (irisD < 0.85f ? iris : sclera);
                            BlendPixel(buf, size, x, y, c);
                        }
                    }
                }
            }
        }

        private static void DrawHair(Color[] buf, int size, string tag, Color hairTint)
        {
            Color shadow = hairTint * 0.78f;
            shadow.a = 1f;

            for (int y = 0; y < size; y++)
            {
                float v = Norm(y, size);
                for (int x = 0; x < size; x++)
                {
                    float u = Norm(x, size);
                    bool draw = false;

                    if (tag == "short")
                    {
                        draw = v > 0.34f && v < 0.62f && (u * u / 0.12f + (v - 0.42f) * (v - 0.42f) / 0.05f) < 1f;
                    }
                    else if (tag == "bob")
                    {
                        bool top = v > 0.36f && v < 0.62f && Mathf.Abs(u) < 0.36f;
                        bool sides = v > -0.04f && v <= 0.42f && Mathf.Abs(u) > 0.26f && Mathf.Abs(u) < 0.38f;
                        draw = top || sides;
                    }
                    else if (tag == "long")
                    {
                        bool top = v > 0.36f && v < 0.64f && Mathf.Abs(u) < 0.36f;
                        bool sides = v > -0.45f && v <= 0.42f && Mathf.Abs(u) > 0.26f && Mathf.Abs(u) < 0.40f;
                        draw = top || sides;
                    }
                    else if (tag == "spiky")
                    {
                        float spike = Mathf.Abs(Mathf.Sin(u * 18f)) * 0.14f;
                        draw = v > 0.36f && v < (0.56f + spike) && Mathf.Abs(u) < 0.36f;
                    }
                    else // wave or default
                    {
                        float wave = Mathf.Sin(v * 14f) * 0.04f;
                        bool top = v > 0.35f && v < 0.62f && Mathf.Abs(u) < 0.35f;
                        bool sides = v > -0.25f && v <= 0.40f && Mathf.Abs(u - wave) > 0.25f && Mathf.Abs(u - wave) < 0.37f;
                        draw = top || sides;
                    }

                    if (draw)
                    {
                        BlendPixel(buf, size, x, y, v > 0.50f ? hairTint : shadow);
                    }
                }
            }
        }

        private static void DrawBiologicalFeature(Color[] buf, int size, string tag, Color accentTint)
        {
            Color bright = Color.Lerp(accentTint, Color.white, 0.25f);
            Color dark = accentTint * 0.72f;
            dark.a = 1f;

            for (int y = 0; y < size; y++)
            {
                float v = Norm(y, size);
                for (int x = 0; x < size; x++)
                {
                    float u = Norm(x, size);
                    if (tag == "horns")
                    {
                        float absU = Mathf.Abs(u);
                        if (v > 0.44f && v < 0.86f)
                        {
                            float center = 0.18f + (v - 0.44f) * 0.35f;
                            float width = Mathf.Lerp(0.065f, 0.01f, (v - 0.44f) / 0.42f);
                            if (Mathf.Abs(absU - center) < width)
                                BlendPixel(buf, size, x, y, v > 0.68f ? bright : dark);
                        }
                    }
                    else if (tag == "crest")
                    {
                        if (Mathf.Abs(u) < 0.055f && v > 0.48f && v < 0.78f)
                            BlendPixel(buf, size, x, y, bright);
                    }
                    else if (tag == "fins")
                    {
                        float absU = Mathf.Abs(u);
                        if (absU > 0.29f && absU < 0.48f && v > 0.04f && v < 0.34f)
                        {
                            float finEdge = 0.30f + Mathf.Sin((v - 0.04f) * 10f) * 0.15f;
                            if (absU < finEdge)
                                BlendPixel(buf, size, x, y, new Color(bright.r, bright.g, bright.b, 0.88f));
                        }
                    }
                    else if (tag == "antennae")
                    {
                        float absU = Mathf.Abs(u);
                        if (v > 0.48f && v < 0.84f && Mathf.Abs(absU - (0.14f + (v - 0.48f) * 0.25f)) < 0.02f)
                            BlendPixel(buf, size, x, y, bright);
                        if (v >= 0.82f && v < 0.90f && Mathf.Abs(absU - 0.23f) < 0.045f)
                            BlendPixel(buf, size, x, y, Color.white);
                    }
                    else if (tag == "tendrils" || tag == "spores")
                    {
                        float absU = Mathf.Abs(u);
                        if (v > 0.42f && v < 0.80f && Mathf.Abs(absU - 0.22f - Mathf.Sin(v * 12f) * 0.04f) < 0.035f)
                            BlendPixel(buf, size, x, y, bright);
                        if (tag == "spores" && v > 0.60f && v < 0.78f && absU < 0.24f && ((x + y) % 11 == 0))
                            BlendPixel(buf, size, x, y, new Color(0.95f, 1f, 0.65f, 0.95f));
                    }
                }
            }
        }

        private static void DrawClothing(Color[] buf, int size, string tag, Color clothTint)
        {
            Color trim = Color.Lerp(clothTint, Color.white, 0.32f);
            Color dark = clothTint * 0.7f;
            dark.a = 1f;

            for (int y = 0; y < size; y++)
            {
                float v = Norm(y, size);
                if (v > -0.10f) continue;

                for (int x = 0; x < size; x++)
                {
                    float u = Norm(x, size);
                    float maxU = 0.20f + (-0.10f - v) * 0.65f;
                    if (Mathf.Abs(u) > Mathf.Min(0.62f, maxU)) continue;

                    bool collar = v > -0.24f && Mathf.Abs(u) < 0.16f;
                    if (collar && tag == "coat")
                    {
                        BlendPixel(buf, size, x, y, trim);
                    }
                    else if (!collar || tag == "robe" || tag == "tunic")
                    {
                        Color c = (Mathf.Abs(u) < 0.04f && (tag == "harness" || tag == "vest")) ? trim :
                                  (v > -0.22f ? dark : clothTint);
                        BlendPixel(buf, size, x, y, c);
                    }
                }
            }
        }

        private static void DrawAccessory(Color[] buf, int size, string tag, Color accent)
        {
            if (string.IsNullOrEmpty(tag) || tag == "none") return;

            for (int y = 0; y < size; y++)
            {
                float v = Norm(y, size);
                for (int x = 0; x < size; x++)
                {
                    float u = Norm(x, size);

                    if (tag == "visor" || tag == "goggles" || tag == "press_lens")
                    {
                        if (v > 0.15f && v < 0.26f && Mathf.Abs(u) < 0.28f)
                        {
                            Color visorCol = tag == "goggles" ? new Color(0.95f, 0.65f, 0.2f, 0.72f) :
                                             tag == "press_lens" ? new Color(0.35f, 0.95f, 0.65f, 0.72f) :
                                             new Color(0.25f, 0.85f, 1f, 0.68f);
                            BlendPixel(buf, size, x, y, visorCol);
                        }
                    }
                    else if (tag == "monocle")
                    {
                        float d = (u - 0.13f) * (u - 0.13f) + (v - 0.20f) * (v - 0.20f);
                        if (d > 0.0045f && d < 0.0075f)
                            BlendPixel(buf, size, x, y, new Color(0.95f, 0.82f, 0.35f, 0.95f));
                    }
                    else if (tag == "scarf" || tag == "apron")
                    {
                        if (v > -0.26f && v < -0.10f && Mathf.Abs(u) < 0.24f)
                            BlendPixel(buf, size, x, y, accent);
                    }
                    else if (tag == "headphones")
                    {
                        bool band = v > 0.46f && v < 0.56f && Mathf.Abs(u) < 0.35f;
                        bool cups = v > 0.12f && v < 0.30f && Mathf.Abs(u) > 0.28f && Mathf.Abs(u) < 0.38f;
                        if (band || cups)
                            BlendPixel(buf, size, x, y, new Color(0.95f, 0.45f, 0.25f, 0.95f));
                    }
                    else if (tag == "horn_ring")
                    {
                        if (v > 0.58f && v < 0.63f && Mathf.Abs(Mathf.Abs(u) - 0.24f) < 0.055f)
                            BlendPixel(buf, size, x, y, new Color(1f, 0.84f, 0.3f, 0.95f));
                    }
                }
            }
        }

        private static float Norm(int px, int size)
        {
            return (px - size * 0.5f) / (size * 0.5f);
        }

        private static void BlendPixel(Color[] buf, int size, int x, int y, Color src)
        {
            if (x < 0 || x >= size || y < 0 || y >= size || src.a <= 0.001f) return;
            int idx = y * size + x;
            Color dst = buf[idx];
            float outA = src.a + dst.a * (1f - src.a);
            if (outA <= 0.0001f)
            {
                buf[idx] = Color.clear;
                return;
            }
            buf[idx] = new Color(
                (src.r * src.a + dst.r * dst.a * (1f - src.a)) / outA,
                (src.g * src.a + dst.g * dst.a * (1f - src.a)) / outA,
                (src.b * src.a + dst.b * dst.a * (1f - src.a)) / outA,
                outA);
        }
    }
}
