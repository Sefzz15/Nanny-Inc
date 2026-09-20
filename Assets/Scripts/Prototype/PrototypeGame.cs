using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NannyInc.Prototype
{
    /// <summary>
    /// The whole prototype: builds the scene from nothing at play time and runs the loop.
    ///
    /// Scope on purpose (plan section 13, trimmed further): one house, three care
    /// stations, tap-to-care, upgrades with exponential cost, x2 milestones, one
    /// helper per station, and enough juice to judge the feel. No saving, no ads,
    /// no chests, no art.
    ///
    /// You do not need to touch the scene. Press Play in any scene and it appears.
    /// </summary>
    public class PrototypeGame : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindAnyObjectByType<PrototypeGame>() != null) return;
            var go = new GameObject("PrototypeGame");
            go.AddComponent<PrototypeGame>();
        }

        readonly Wallet _wallet = new Wallet();
        readonly List<StationCard> _cards = new List<StationCard>();

        Transform _canvas;
        Text _coinLabel;

        // The coin counter eases toward the real balance instead of snapping, so
        // earning reads as a little animation rather than a number swap.
        double _displayedCoins;
        float _coinPunch;

        void Start()
        {
            EnsureEventSystem();
            _canvas = BuildCanvas();
            BuildHeader();

            var content = BuildStationList();
            AddStation(content, new Station("Bottle", Theme.Bottle, baseIncome: 4d, baseCost: 12d, serveSeconds: 1.2f));
            AddStation(content, new Station("Diaper", Theme.Diaper, baseIncome: 14d, baseCost: 90d, serveSeconds: 2.0f));
            AddStation(content, new Station("Bath",   Theme.Bath,   baseIncome: 55d, baseCost: 700d, serveSeconds: 3.2f));

            BuildFooterHint();

            _wallet.Add(20d);   // just enough to buy the first upgrade and feel movement
        }

        void Update()
        {
            float dt = Time.deltaTime;

            for (int i = 0; i < _cards.Count; i++)
                _cards[i].Refresh(dt);

            // Ease the displayed balance toward the true one.
            double gap = _wallet.Coins - _displayedCoins;
            _displayedCoins = System.Math.Abs(gap) < 0.5d
                ? _wallet.Coins
                : _displayedCoins + gap * Mathf.Min(1f, dt * 12f);

            _coinLabel.text = Num.Money(_displayedCoins);

            _coinPunch = Mathf.Max(0f, _coinPunch - dt * 5f);
            float s = 1f + 0.12f * Mathf.Sin(_coinPunch * Mathf.PI);
            _coinLabel.rectTransform.localScale = new Vector3(s, s, 1f);
        }

        void AddStation(Transform parent, Station station)
        {
            _cards.Add(new StationCard(parent, station, _wallet, SpawnFloatingCoins));
        }

        // ---- scene construction -------------------------------------------------

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;

            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();

#if ENABLE_INPUT_SYSTEM
            // The project runs on the Input System backend, so the legacy
            // StandaloneInputModule would silently receive nothing.
            var module = go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            // Adding the module from script leaves its actions unassigned, and an
            // unassigned module never reports a click. Creating it from the menu
            // does this for you; doing it ourselves is the price of a code-built UI.
            module.AssignDefaultActions();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        Transform BuildCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0f;   // portrait: scale by width (plan section 11)

            var bg = UiKit.Box(go.transform, "Background", Theme.Background);
            UiKit.Stretch(bg.rectTransform);
            bg.raycastTarget = false;

            return go.transform;
        }

        void BuildHeader()
        {
            var header = UiKit.Box(_canvas, "Header", Theme.Header);
            UiKit.Anchor(header.rectTransform, new Vector2(0f, 0.88f), new Vector2(1f, 1f));
            header.raycastTarget = false;

            var title = UiKit.Label(header.transform, "Title", "NANNY INC.", 34, Theme.TextDim, TextAnchor.UpperCenter, FontStyle.Bold);
            UiKit.Stretch(title.rectTransform, 24f);

            _coinLabel = UiKit.Label(header.transform, "Coins", "$0", 90, Theme.Coin, TextAnchor.LowerCenter, FontStyle.Bold);
            UiKit.Anchor(_coinLabel.rectTransform, Vector2.zero, new Vector2(1f, 0.72f), new Vector4(0, 24, 0, 0));

            _wallet.Changed += delta => { if (delta > 0d) _coinPunch = 1f; };
        }

        Transform BuildStationList()
        {
            var list = UiKit.Rect(_canvas, "Stations");
            UiKit.Anchor(list, new Vector2(0f, 0.06f), new Vector2(1f, 0.87f), new Vector4(24, 0, 24, 0));

            var layout = list.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 22f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            layout.childAlignment = TextAnchor.UpperCenter;

            return list;
        }

        void BuildFooterHint()
        {
            var hint = UiKit.Label(_canvas, "Hint", "Tap a card to care for a baby", 30, Theme.TextDim, TextAnchor.MiddleCenter);
            UiKit.Anchor(hint.rectTransform, Vector2.zero, new Vector2(1f, 0.06f));
        }

        // ---- juice ---------------------------------------------------------------

        /// <summary>A "+$12" that floats up and fades. Cheap, and it sells every payout.</summary>
        void SpawnFloatingCoins(Vector3 screenPosition, double amount)
        {
            var label = UiKit.Label(_canvas, "Floater", "+" + Num.Money(amount), 44, Theme.Coin,
                                    TextAnchor.MiddleCenter, FontStyle.Bold);
            label.rectTransform.position = screenPosition;
            StartCoroutine(FloatAndFade(label));
        }

        static IEnumerator FloatAndFade(Text label)
        {
            const float duration = 0.9f;
            var rt = label.rectTransform;
            Vector3 start = rt.position;
            Vector3 drift = new Vector3(Random.Range(-40f, 40f), 160f, 0f);

            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                rt.position = start + drift * Mathf.Sqrt(k);   // fast at first, then settles
                var c = label.color;
                c.a = 1f - k * k;                              // holds opaque, then drops away
                label.color = c;
                yield return null;
            }

            Destroy(label.gameObject);
        }
    }
}
