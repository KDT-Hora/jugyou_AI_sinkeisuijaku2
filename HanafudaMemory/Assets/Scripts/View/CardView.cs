using System;
using System.Collections;
using Hanafuda.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hanafuda.View
{
    /// <summary>場の札1枚。めくる動きと、獲得札の欄へ移る動きを持つ。</summary>
    public sealed class CardView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public const float Width = 100;
        public const float Height = 164;
        private const float FlipSeconds = .26f;
        private const float MoveSeconds = .45f;

        private Image face;
        private Image glow;
        private Card card;
        private Action<int> clicked;

        public int Position { get; private set; }
        public bool ShowsFace { get; private set; }
        public RectTransform Rect => (RectTransform)transform;

        public static CardView Create(Transform parent, int position, Card card, Vector2 at, float angle,
            Action<int> clicked)
        {
            var rect = WaTheme.Rect(parent, "Card " + position, at.x, at.y, Width, Height);
            rect.localRotation = Quaternion.Euler(0, 0, angle);
            var view = rect.gameObject.AddComponent<CardView>();
            view.Position = position;
            view.card = card;
            view.clicked = clicked;

            var shadow = WaTheme.Image(rect, "Shadow", WaTheme.Texture("shadow"), 3, -4, Width + 36, Height + 36);
            shadow.color = new Color(1, 1, 1, .55f);
            view.glow = WaTheme.Image(rect, "Glow", null, 0, 0, Width + 8, Height + 8);
            view.glow.color = WaTheme.Gold;
            view.glow.enabled = false;
            view.face = WaTheme.Image(rect, "Face", WaTheme.Texture("card_back"), 0, 0, Width, Height, true);
            return view;
        }

        public void OnPointerClick(PointerEventData eventData) => clicked?.Invoke(Position);

        public void OnPointerEnter(PointerEventData eventData) => glow.enabled = clicked != null && !ShowsFace;

        public void OnPointerExit(PointerEventData eventData) => glow.enabled = false;

        public IEnumerator Flip(bool showFace)
        {
            glow.enabled = false;
            ShowsFace = showFace;
            transform.SetAsLastSibling();
            yield return Tween.Run(FlipSeconds / 2, t => SetFlip(1 - t));
            face.sprite = showFace ? WaTheme.Face(card) : WaTheme.Texture("card_back");
            yield return Tween.Run(FlipSeconds / 2, SetFlip);
        }

        private void SetFlip(float t) =>
            transform.localScale = new Vector3(Mathf.Max(.02f, t), 1 + .08f * (1 - t), 1);

        /// <summary>獲得札の欄へ移る。移った後は押せない。</summary>
        public IEnumerator MoveTo(Transform parent, Vector2 target, float scale)
        {
            clicked = null;
            face.raycastTarget = false;
            transform.SetParent(parent, true);
            transform.SetAsLastSibling();
            var fromPosition = Rect.anchoredPosition;
            var fromRotation = transform.localRotation;
            var fromScale = transform.localScale;
            yield return Tween.Run(MoveSeconds, t =>
            {
                var eased = 1 - (1 - t) * (1 - t) * (1 - t);
                Rect.anchoredPosition = Vector2.Lerp(fromPosition, target, eased);
                transform.localRotation = Quaternion.Slerp(fromRotation, Quaternion.identity, eased);
                transform.localScale = Vector3.Lerp(fromScale, Vector3.one * scale, eased);
            });
        }
    }

    /// <summary>時間をかけて値を変える処理。</summary>
    public static class Tween
    {
        /// <summary>全体の速さ。自動テストでは大きくして待ち時間を縮める。</summary>
        public static float Speed = 1;

        public static IEnumerator Run(float seconds, Action<float> apply)
        {
            for (var t = 0f; t < 1; t += Time.deltaTime * Speed / seconds)
            {
                apply(t);
                yield return null;
            }
            apply(1);
        }
    }
}
