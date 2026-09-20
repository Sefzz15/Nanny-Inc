using UnityEngine;
using UnityEngine.UI;

namespace NannyInc.Prototype
{
    /// <summary>
    /// Small helpers for building uGUI entirely from code.
    ///
    /// Building the UI in script rather than in the scene is a prototype choice:
    /// the whole layout stays reviewable as text, nothing lives in a .unity file
    /// that is painful to diff, and there is no art to wire up. Once the feel is
    /// proven, the real game should move this into prefabs.
    /// </summary>
    public static class UiKit
    {
        static Font _font;

        /// <summary>Unity's built-in fallback font. (Arial.ttf was removed in 2022+.)</summary>
        public static Font Font
        {
            get
            {
                if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _font;
            }
        }

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        /// <summary>A flat coloured box. No sprite, so it costs nothing and needs no art.</summary>
        public static Image Box(Transform parent, string name, Color color)
        {
            var rt = Rect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static Text Label(Transform parent, string name, string text, int size, Color color,
                                 TextAnchor anchor = TextAnchor.MiddleLeft, FontStyle style = FontStyle.Normal)
        {
            var rt = Rect(parent, name);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;   // labels must never eat taps meant for the card
            return t;
        }

        /// <summary>A coloured button with a centred caption. Returns both so callers can retint later.</summary>
        public static Button TextButton(Transform parent, string name, string caption, int size,
                                        Color background, out Text captionText)
        {
            var img = Box(parent, name, background);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;

            captionText = Label(img.transform, "Caption", caption, size, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(captionText.rectTransform);
            return btn;
        }

        /// <summary>Makes a RectTransform fill its parent.</summary>
        public static void Stretch(RectTransform rt, float padding = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
        }

        /// <summary>Anchors a rect to a fractional box of its parent, then insets it by pixels.</summary>
        public static void Anchor(RectTransform rt, Vector2 min, Vector2 max, Vector4 inset = default)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = new Vector2(inset.x, inset.y);
            rt.offsetMax = new Vector2(-inset.z, -inset.w);
        }
    }
}
