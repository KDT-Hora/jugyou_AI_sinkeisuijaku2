using System;
using System.Collections.Generic;
using System.Linq;
using Hanafuda.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Hanafuda.View
{
    /// <summary>和風の配色・書体と、共通の画面部品。</summary>
    public static class WaTheme
    {
        public static readonly Color Ink = new Color32(0x2b, 0x22, 0x1c, 0xff);
        public static readonly Color FadedInk = new Color32(0x6b, 0x58, 0x45, 0xff);
        public static readonly Color Cream = new Color32(0xf8, 0xec, 0xd0, 0xff);
        public static readonly Color Gold = new Color32(0xe3, 0xb9, 0x5f, 0xff);
        public static readonly Color Enji = new Color32(0x9c, 0x26, 0x20, 0xff);
        public static readonly Color Veil = new Color32(0x14, 0x0d, 0x08, 0xb4);

        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        private static Font brush;
        private static Font mincho;

        /// <summary>筆文字。見出しとボタンに使う。</summary>
        public static Font Brush => brush != null ? brush : brush = LoadFont("YujiSyuku-Regular");

        /// <summary>明朝。説明文と数字に使う。</summary>
        public static Font Mincho => mincho != null ? mincho : mincho = LoadFont("ShipporiMincho-Bold");

        public static Sprite Texture(string name) => Load("Textures/" + name);
        public static Sprite Face(Card card) => Load("Cards/" + card.ImageName);

        public static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        /// <summary>親いっぱいに広がる領域。</summary>
        public static RectTransform Fill(Transform parent, string name)
        {
            var rect = Rect(parent, name, 0, 0, 0, 0);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            return rect;
        }

        public static Image Image(Transform parent, string name, Sprite sprite,
            float x, float y, float width, float height, bool blocksClicks = false)
        {
            var image = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = sprite != null && sprite.border != Vector4.zero
                ? UnityEngine.UI.Image.Type.Sliced
                : UnityEngine.UI.Image.Type.Simple;
            image.raycastTarget = blocksClicks;
            return image;
        }

        /// <summary>画面全体を覆う背景。比率が違う画面でも隙間を作らない。</summary>
        public static void Background(Transform parent, string texture)
        {
            var image = Image(parent, "Background", Texture(texture), 0, 0, 1920, 1080, true);
            var fitter = image.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectRatio = 1920f / 1080f;
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        }

        /// <summary>後ろの画面を暗くし、操作も止める幕。</summary>
        public static RectTransform VeilLayer(Transform parent, string name)
        {
            var layer = Fill(parent, name);
            layer.gameObject.AddComponent<Image>().color = Veil;
            return layer;
        }

        public static Text Text(Transform parent, string text, Font font, int size, Color color,
            float x, float y, float width, float height,
            TextAnchor align = TextAnchor.MiddleCenter)
        {
            var label = Rect(parent, "Text", x, y, width, height).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.color = color;
            label.alignment = align;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.lineSpacing = 1.1f;
            label.text = text;
            return label;
        }

        /// <summary>幅に収まらないときだけ文字を小さくする。</summary>
        public static void ShrinkToFit(Text label)
        {
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 14;
            label.resizeTextMaxSize = label.fontSize;
        }

        /// <summary>左に役の名前、右に点を並べた表。</summary>
        public static (Text names, Text points) YakuTable(Transform parent, int size,
            float x, float y, float width, float height) => (
            Text(parent, "", Mincho, size, Ink, x, y, width, height, TextAnchor.UpperLeft),
            Text(parent, "", Mincho, size, Ink, x, y, width, height, TextAnchor.UpperRight));

        public static void FillYakuTable((Text names, Text points) table, IReadOnlyList<YakuResult> yaku, string empty)
        {
            table.names.text = yaku.Count == 0 ? empty : string.Join("\n", yaku.Select(y => Yaku.Info(y.Type).Name));
            table.points.text = string.Join("\n", yaku.Select(y => y.Points + "点"));
        }

        /// <summary>木札のボタン。</summary>
        public static Button Button(Transform parent, string label, float x, float y, float width, float height,
            Action onClick, int fontSize = 34)
        {
            var image = Image(parent, "Button " + label, Texture("wood_button"), x, y, width, height, true);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = button.colors;
            colors.normalColor = new Color(.88f, .88f, .88f);
            colors.highlightedColor = Color.white;
            colors.selectedColor = colors.normalColor;
            colors.pressedColor = new Color(.65f, .6f, .55f);
            colors.fadeDuration = .08f;
            button.colors = colors;
            button.onClick.AddListener(() => onClick());
            Text(image.transform, label, Brush, fontSize, Cream, 0, 0, width - 20, height);
            return button;
        }

        private static Sprite Load(string path)
        {
            if (Sprites.TryGetValue(path, out var sprite) && sprite != null) return sprite;
            sprite = Resources.Load<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException("画像がありません: " + path);
            return Sprites[path] = sprite;
        }

        private static Font LoadFont(string name)
        {
            var font = Resources.Load<Font>("Fonts/" + name);
            if (font == null) throw new InvalidOperationException("書体がありません: " + name);
            return font;
        }
    }
}
