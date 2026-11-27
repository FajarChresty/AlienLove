using System;
using UnityEngine;
using UnityEngine.UI;

namespace AlienLove.UI
{
    public static class UIStyleHelper
    {
        public static readonly Color ColorBgDark = new Color(0.06f, 0.08f, 0.12f, 0.94f);
        public static readonly Color ColorCardDark = new Color(0.11f, 0.14f, 0.20f, 0.96f);
        public static readonly Color ColorCardHover = new Color(0.15f, 0.20f, 0.28f, 0.98f);
        public static readonly Color ColorCardSelected = new Color(0.14f, 0.24f, 0.38f, 1f);
        public static readonly Color ColorBorder = new Color(0.24f, 0.32f, 0.44f, 0.8f);
        public static readonly Color ColorBorderSelected = new Color(0.22f, 0.74f, 0.97f, 1f);

        public static readonly Color ColorTextPrimary = new Color(0.95f, 0.97f, 1.0f);
        public static readonly Color ColorTextSecondary = new Color(0.65f, 0.72f, 0.82f);
        public static readonly Color ColorTextMuted = new Color(0.45f, 0.52f, 0.62f);

        public static readonly Color ColorPrimary = new Color(0.06f, 0.55f, 0.85f);
        public static readonly Color ColorSuccess = new Color(0.12f, 0.68f, 0.38f);
        public static readonly Color ColorDanger = new Color(0.85f, 0.24f, 0.30f);
        public static readonly Color ColorWarning = new Color(0.92f, 0.62f, 0.15f);

        private static Font defaultFont;
        public static Font DefaultFont
        {
            get
            {
                if (defaultFont == null)
                {
                    defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    if (defaultFont == null) defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
                return defaultFont;
            }
        }

        private static Sprite whiteSprite;
        public static Sprite WhiteSprite
        {
            get
            {
                if (whiteSprite == null)
                {
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
                    tex.Apply();
                    whiteSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
                }
                return whiteSprite;
            }
        }

        public static GameObject CreatePanel(Transform parent, string name, Color bgColor, RectOffset padding = null)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            obj.transform.SetParent(parent, false);

            Image img = obj.GetComponent<Image>();
            img.sprite = WhiteSprite;
            img.color = bgColor;
            img.raycastTarget = false;

            VerticalLayoutGroup vlg = obj.GetComponent<VerticalLayoutGroup>();
            if (padding != null) vlg.padding = padding;
            vlg.spacing = 8;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            return obj;
        }

        public static Text CreateText(Transform parent, string name, string text, int fontSize, Color color, FontStyle style = FontStyle.Normal, TextAnchor alignment = TextAnchor.MiddleLeft, bool raycastTarget = false)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Text));
            obj.transform.SetParent(parent, false);

            Text t = obj.GetComponent<Text>();
            t.font = DefaultFont;
            t.text = text;
            t.fontSize = fontSize;
            t.color = color;
            t.fontStyle = style;
            t.alignment = alignment;
            t.raycastTarget = raycastTarget;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;

            return t;
        }

        public static Button CreateButton(Transform parent, string name, string labelText, Color btnColor, Action onClick)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);

            Image img = obj.GetComponent<Image>();
            img.sprite = WhiteSprite;
            img.color = btnColor;
            img.raycastTarget = true;

            Button btn = obj.GetComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock cb = btn.colors;
            cb.normalColor = btnColor;
            cb.highlightedColor = Color.Lerp(btnColor, Color.white, 0.25f);
            cb.pressedColor = Color.Lerp(btnColor, Color.black, 0.25f);
            cb.disabledColor = new Color(0.2f, 0.2f, 0.25f, 0.6f);
            btn.colors = cb;

            Text txt = CreateText(obj.transform, "Label", labelText, 13, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter, false);
            RectTransform tr = txt.rectTransform;
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.offsetMin = new Vector2(8, 4);
            tr.offsetMax = new Vector2(-8, -4);

            LayoutElement le = obj.AddComponent<LayoutElement>();
            le.minHeight = 36;
            le.preferredHeight = 40;

            if (onClick != null)
            {
                btn.onClick.AddListener(() =>
                {
                    if (Application.isPlaying)
                    {
                        AlienLove.Matchmaking.AudioManager.Instance.PlayButtonClick();
                    }
                    onClick();
                });
            }

            return btn;
        }

        public static GameObject CreateBadge(Transform parent, string text, Color bgColor, Color textColor)
        {
            GameObject obj = new GameObject("Badge_" + text, typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter), typeof(LayoutElement));
            obj.transform.SetParent(parent, false);

            Image img = obj.GetComponent<Image>();
            img.sprite = WhiteSprite;
            img.color = bgColor;

            HorizontalLayoutGroup hlg = obj.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 4, 4);
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            ContentSizeFitter csf = obj.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            LayoutElement le = obj.GetComponent<LayoutElement>();
            le.minHeight = 24;
            le.preferredHeight = 26;

            CreateText(obj.transform, "Label", text, 12, textColor, FontStyle.Bold, TextAnchor.MiddleCenter);

            return obj;
        }

        public static ScrollRect CreateScrollView(Transform parent, string name, out RectTransform contentRect)
        {
            GameObject scrollObj = new GameObject(name, typeof(RectTransform), typeof(ScrollRect));
            scrollObj.transform.SetParent(parent, false);

            RectTransform srt = scrollObj.GetComponent<RectTransform>();
            srt.anchorMin = Vector2.zero;
            srt.anchorMax = Vector2.one;
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;

            ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 25f;

            GameObject viewportObj = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewportObj.transform.SetParent(scrollObj.transform, false);

            RectTransform vprt = viewportObj.GetComponent<RectTransform>();
            vprt.anchorMin = Vector2.zero;
            vprt.anchorMax = Vector2.one;
            vprt.offsetMin = Vector2.zero;
            vprt.offsetMax = Vector2.zero;

            GameObject contentObj = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentObj.transform.SetParent(viewportObj.transform, false);

            contentRect = contentObj.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.offsetMin = Vector2.zero;
            contentRect.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = contentObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(6, 6, 6, 6);
            vlg.spacing = 8;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = contentObj.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = vprt;
            sr.content = contentRect;

            return sr;
        }

        public static void SetRectFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
