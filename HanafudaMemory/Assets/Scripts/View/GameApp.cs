using System;
using System.Collections;
using System.Linq;
using Hanafuda.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Hanafuda.View
{
    /// <summary>画面の切り替えと、対戦の進行。</summary>
    public sealed class GameApp : MonoBehaviour
    {
        private const float MismatchSeconds = 1.5f;
        private const float MatchedSeconds = .5f;
        private const float NoticeSeconds = 1.5f;
        private const float CpuThinkSeconds = .7f;
        private const int CpuSeat = 1;

        private Transform canvas;
        private GameObject screen;
        private GameObject overlay;
        private Coroutine running;
        private CpuLevel? cpuLevel;
        private CpuPlayer cpu;
        private string[] names;
        private int clickedPosition = -1;

        public Match Match { get; private set; }
        public BoardView Board { get; private set; }

        /// <summary>役の一覧や確認が開いている間は、対戦の進行を止める。</summary>
        public bool IsPaused => overlay != null;

        public bool IsCpuTurn => cpu != null && Match != null && Match.CurrentPlayer == CpuSeat;

        private void Awake()
        {
            var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            canvas = canvasObject.transform;

            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(transform, false);
            ShowTitle();
        }

        public void ShowTitle()
        {
            Clear();
            screen = TitleView.Create(canvas, StartMatch, ShowYakuList,
                () => OpenOverlay(TitleView.Credits(canvas, CloseOverlay)), Application.Quit);
        }

        /// <param name="level">CPU 対戦なら強さ。2人対戦なら null。</param>
        public void StartMatch(CpuLevel? level) => StartMatch(level, Environment.TickCount);

        public void StartMatch(CpuLevel? level, int seed)
        {
            Clear();
            cpuLevel = level;
            cpu = level.HasValue ? new CpuPlayer(level.Value, seed + 1) : null;
            names = level.HasValue
                ? new[] { "あなた", "CPU（" + LevelName(level.Value) + "）" }
                : new[] { "一の席", "二の席" };
            Match = new Match(seed);
            Board = BoardView.Create(canvas, Match, names, seed + 2, ClickCard, ShowYakuList, ConfirmQuit);
            screen = Board.gameObject;
            running = StartCoroutine(RunMatch());
        }

        public void ShowYakuList() => OpenOverlay(YakuListView.Create(canvas, CloseOverlay));

        public void ConfirmQuit() => OpenOverlay(Overlays.ConfirmQuit(canvas, ShowTitle, CloseOverlay));

        public void CloseOverlay()
        {
            if (overlay != null) Destroy(overlay);
            overlay = null;
        }

        private void ClickCard(int position)
        {
            var waiting = Match.Phase == MatchPhase.WaitingFirst || Match.Phase == MatchPhase.WaitingSecond;
            if (waiting && !IsPaused && !IsCpuTurn) clickedPosition = position;
        }

        private IEnumerator RunMatch()
        {
            while (Match.Phase != MatchPhase.Finished)
            {
                clickedPosition = -1;
                yield return FlipNext();
                yield return FlipNext();
                yield return ResolveTurn();
            }
            running = null;
            OpenOverlay(Overlays.Result(canvas, Match, names, () => StartMatch(cpuLevel), ShowTitle));
        }

        private IEnumerator FlipNext()
        {
            int position;
            if (IsCpuTurn)
            {
                yield return Wait(CpuThinkSeconds);
                position = ChooseForCpu();
                Match.Flip(position);
            }
            else
            {
                while (clickedPosition < 0 || !Match.Flip(clickedPosition)) yield return null;
                position = clickedPosition;
            }

            cpu?.Observe(position, Match.CardAt(position));

            // 1枚目の動きの途中でも、2枚目をすぐにめくれるようにする
            var flip = Board.StartCoroutine(Board.Cards[position].Flip(true));
            if (Match.Phase == MatchPhase.Resolving) yield return flip;
        }

        private int ChooseForCpu()
        {
            var faceDown = Match.FaceDownPositions().ToList();
            var captured = Match.Players[CpuSeat].Captured;
            return Match.Phase == MatchPhase.WaitingFirst
                ? cpu.ChooseFirst(faceDown, captured)
                : cpu.ChooseSecond(Match.CardAt(Match.FirstPosition), faceDown, captured);
        }

        private IEnumerator ResolveTurn()
        {
            yield return Wait(Match.IsMatchPending ? MatchedSeconds : MismatchSeconds);

            var result = Match.Resolve();
            if (!result.Matched)
            {
                var first = StartCoroutine(Board.Cards[result.FirstPosition].Flip(false));
                yield return Board.Cards[result.SecondPosition].Flip(false);
                yield return first;
                Board.Refresh();
                yield break;
            }

            cpu?.Forget(result.FirstPosition);
            cpu?.Forget(result.SecondPosition);
            yield return Board.Capture(result);
            Board.Refresh();
            if (result.NewYaku.Count == 0) yield break;

            var notice = Overlays.YakuNotice(Board.transform, names[result.Player], result.NewYaku);
            yield return Overlays.PopIn(notice);
            yield return Wait(NoticeSeconds);
            Destroy(notice.gameObject);
        }

        /// <summary>重ねた表示が開いている時間は数えずに待つ。</summary>
        private IEnumerator Wait(float seconds)
        {
            for (var elapsed = 0f; elapsed < seconds || IsPaused;)
            {
                yield return null;
                if (!IsPaused) elapsed += Time.deltaTime * Tween.Speed;
            }
        }

        private void OpenOverlay(GameObject created)
        {
            CloseOverlay();
            overlay = created;
        }

        private void Clear()
        {
            if (running != null) StopCoroutine(running);
            running = null;
            CloseOverlay();
            if (screen != null) Destroy(screen);
            screen = null;
            Board = null;
            Match = null;
            cpu = null;
        }

        private static string LevelName(CpuLevel level) =>
            level == CpuLevel.Weak ? "弱" : level == CpuLevel.Normal ? "中" : "強";
    }
}
