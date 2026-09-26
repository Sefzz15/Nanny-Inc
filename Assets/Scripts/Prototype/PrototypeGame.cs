using System;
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
    /// Scope: one house at a time, three care stations, tap-to-care, upgrades with
    /// exponential cost, x2 milestones, one helper per station, saving, offline
    /// earnings, and moving to the next house. No ads, chests, gem upgrades or art.
    ///
    /// You do not need to touch the scene. Press Play in any scene and it appears.
    /// </summary>
    public class PrototypeGame : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindAnyObjectByType<PrototypeGame>() != null) return;
            new GameObject("PrototypeGame").AddComponent<PrototypeGame>();
        }

        const float AutosaveSeconds = 30f;

        readonly Wallet _wallet = new Wallet();
        readonly List<StationCard> _cards = new List<StationCard>();
        List<Station> _stations = new List<Station>();

        Transform _canvas;
        Transform _stationList;
        Text _coinLabel, _houseLabel, _diamondLabel, _goalLabel;
        RectTransform _goalFill;
        GameObject _housePanel, _offlinePanel;
        Text _houseRewardLabel, _offlineLabel;

        int _diamonds;
        int _houseIndex;
        float _autosaveTimer;

        /// <summary>True while a modal is up. Stations keep their state but stop ticking.</summary>
        bool _modalOpen;

        double _displayedCoins;
        float _coinPunch;

        void Start()
        {
            EnsureEventSystem();
            _canvas = BuildCanvas();
            BuildHeader();
            _stationList = BuildStationList();
            BuildFooterHint();
            BuildHouseCompletePanel();
            BuildOfflinePanel();

            LoadOrStartNew();
        }

        void Update()
        {
            float dt = Time.deltaTime;

            if (!_modalOpen)
            {
                for (int i = 0; i < _cards.Count; i++)
                    _cards[i].Refresh(dt);

                if (AllStationsComplete())
                    ShowHouseComplete();
            }

            RefreshHeader(dt);

            _autosaveTimer += dt;
            if (_autosaveTimer >= AutosaveSeconds)
            {
                _autosaveTimer = 0f;
                SaveNow();
            }
        }

        // ---- persistence ---------------------------------------------------------

        void LoadOrStartNew()
        {
            var data = SaveSystem.Load();

            if (data == null)
            {
                _diamonds = 0;
                EnterHouse(0, Houses.StartingCashFor(0));
                return;
            }

            _diamonds = data.diamonds;
            EnterHouse(data.houseIndex, data.coins);

            foreach (var station in _stations)
            {
                var record = data.stations.Find(r => r.name == station.Name);
                if (record != null) station.Restore(record.level, record.helper);
            }

            _wallet.Restore(data.coins, data.earnedThisHouse);
            _displayedCoins = data.coins;

            GrantOfflineEarnings(data.lastSaveUtcTicks);
        }

        /// <summary>Pays out what the helpers would have earned while the app was closed.</summary>
        void GrantOfflineEarnings(long lastSaveUtcTicks)
        {
            TimeSpan away = SaveSystem.TimeAway(lastSaveUtcTicks);
            if (away.TotalSeconds < 60d) return;   // not worth a popup

            // Only automated stations earn while away; tapping obviously does not happen.
            double perSecond = 0d;
            foreach (var station in _stations)
                if (station.HasHelper) perSecond += station.IncomePerSecond;

            if (perSecond <= 0d) return;

            double earned = perSecond * away.TotalSeconds * SaveSystem.OfflineRate;
            if (earned < 1d) return;

            _wallet.Add(earned);
            ShowOfflinePopup(earned, away);
        }

        SaveData BuildSaveData()
        {
            var data = new SaveData
            {
                diamonds = _diamonds,
                houseIndex = _houseIndex,
                coins = _wallet.Coins,
                earnedThisHouse = _wallet.EarnedThisHouse,
            };

            foreach (var station in _stations)
                data.stations.Add(new StationSave
                {
                    name = station.Name,
                    level = station.Level,
                    helper = station.HasHelper,
                });

            return data;
        }

        void SaveNow() => SaveSystem.Save(BuildSaveData());

        // On Android this is the only dependable "app is closing" signal.
        void OnApplicationPause(bool paused) { if (paused) SaveNow(); }
        void OnApplicationFocus(bool focused) { if (!focused) SaveNow(); }

        // Desktop convenience only -- Android often never calls this.
        void OnApplicationQuit() => SaveNow();

        // ---- houses --------------------------------------------------------------

        void EnterHouse(int index, double startingCoins)
        {
            _houseIndex = Mathf.Max(0, index);

            _wallet.ResetForNewHouse(startingCoins);
            _displayedCoins = startingCoins;

            _stations = new List<Station>(Houses.CreateStations(_houseIndex));
            RebuildCards();

            _houseLabel.text = Houses.NameFor(_houseIndex);
        }

        void RebuildCards()
        {
            _cards.Clear();
            for (int i = _stationList.childCount - 1; i >= 0; i--)
            {
                var child = _stationList.GetChild(i);

                // Destroy() only takes effect at the end of the frame, so unparent
                // first -- otherwise the layout group briefly lays out six cards.
                child.SetParent(null, false);
                Destroy(child.gameObject);
            }

            foreach (var station in _stations)
                _cards.Add(new StationCard(_stationList, station, _wallet, SpawnFloatingCoins, AwardDiamonds));
        }

        bool AllStationsComplete()
        {
            if (_stations.Count == 0) return false;
            foreach (var station in _stations)
                if (!station.IsComplete) return false;
            return true;
        }

        int CompletedStationCount()
        {
            int done = 0;
            foreach (var station in _stations)
                if (station.IsComplete) done++;
            return done;
        }

        /// <summary>Aggregate level progress across the house, for a bar that moves smoothly.</summary>
        float HouseLevelProgress()
        {
            int level = 0, max = 0;
            foreach (var station in _stations)
            {
                level += station.Level;
                max += station.MaxLevel;
            }
            return max == 0 ? 0f : Mathf.Clamp01((float)level / max);
        }

        void AwardDiamonds(Vector3 screenPosition, int count)
        {
            _diamonds += count;
            SpawnFloatingDiamonds(screenPosition, count);
        }

        void ShowHouseComplete()
        {
            _modalOpen = true;
            _houseRewardLabel.text = "+" + Houses.CompletionBonusFor(_houseIndex) + "  DIAMONDS";
            _housePanel.SetActive(true);
            SaveNow();
        }

        void MoveToNextHouse()
        {
            _diamonds += Houses.CompletionBonusFor(_houseIndex);

            int next = _houseIndex + 1;
            EnterHouse(next, Houses.StartingCashFor(next));

            _housePanel.SetActive(false);
            _modalOpen = false;
            SaveNow();
        }

        // ---- scene construction --------------------------------------------------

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
            UiKit.Anchor(header.rectTransform, new Vector2(0f, 0.84f), new Vector2(1f, 1f));
            header.raycastTarget = false;

            _houseLabel = UiKit.Label(header.transform, "House", "", 36, Theme.Text, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiKit.Anchor(_houseLabel.rectTransform, new Vector2(0f, 0.72f), new Vector2(0.6f, 1f), new Vector4(28, 0, 0, 14));

            _diamondLabel = UiKit.Label(header.transform, "Diamonds", "", 36, Theme.Diamond, TextAnchor.MiddleRight, FontStyle.Bold);
            UiKit.Anchor(_diamondLabel.rectTransform, new Vector2(0.6f, 0.72f), new Vector2(1f, 1f), new Vector4(0, 0, 28, 14));

            _coinLabel = UiKit.Label(header.transform, "Coins", "$0", 86, Theme.Coin, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiKit.Anchor(_coinLabel.rectTransform, new Vector2(0f, 0.30f), new Vector2(1f, 0.72f));

            var goalTrack = UiKit.Box(header.transform, "GoalTrack", Theme.Track);
            UiKit.Anchor(goalTrack.rectTransform, new Vector2(0.06f, 0.10f), new Vector2(0.94f, 0.24f));
            goalTrack.raycastTarget = false;

            var goalFill = UiKit.Box(goalTrack.transform, "GoalFill", Theme.Coin);
            _goalFill = goalFill.rectTransform;
            _goalFill.anchorMin = Vector2.zero;
            _goalFill.anchorMax = new Vector2(0f, 1f);
            _goalFill.offsetMin = Vector2.zero;
            _goalFill.offsetMax = Vector2.zero;
            goalFill.raycastTarget = false;

            _goalLabel = UiKit.Label(goalTrack.transform, "GoalLabel", "", 24, Theme.Text, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiKit.Stretch(_goalLabel.rectTransform);

            _wallet.Changed += delta => { if (delta > 0d) _coinPunch = 1f; };
        }

        void RefreshHeader(float dt)
        {
            double gap = _wallet.Coins - _displayedCoins;
            _displayedCoins = Math.Abs(gap) < 0.5d
                ? _wallet.Coins
                : _displayedCoins + gap * Mathf.Min(1f, dt * 12f);

            _coinLabel.text = Num.Money(_displayedCoins);
            _diamondLabel.text = "◆ " + _diamonds;

            _goalFill.anchorMax = new Vector2(HouseLevelProgress(), 1f);
            _goalLabel.text = CompletedStationCount() + " / " + _stations.Count + " STATIONS COMPLETE";

            _coinPunch = Mathf.Max(0f, _coinPunch - dt * 5f);
            float s = 1f + 0.12f * Mathf.Sin(_coinPunch * Mathf.PI);
            _coinLabel.rectTransform.localScale = new Vector3(s, s, 1f);
        }

        Transform BuildStationList()
        {
            var list = UiKit.Rect(_canvas, "Stations");
            UiKit.Anchor(list, new Vector2(0f, 0.055f), new Vector2(1f, 0.83f), new Vector4(24, 0, 24, 0));

            var layout = list.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 20f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            layout.childAlignment = TextAnchor.UpperCenter;

            return list;
        }

        void BuildFooterHint()
        {
            var hint = UiKit.Label(_canvas, "Hint", "Tap a card to care for a baby  -  hold UPGRADE to keep buying",
                                   26, Theme.TextDim, TextAnchor.MiddleCenter);
            UiKit.Anchor(hint.rectTransform, Vector2.zero, new Vector2(1f, 0.05f));
        }

        // ---- modals --------------------------------------------------------------

        /// <summary>A full-screen dim layer with a centred card. Returns the card to fill in.</summary>
        Transform BuildModal(string name, out GameObject root)
        {
            var dim = UiKit.Box(_canvas, name, new Color(0f, 0f, 0f, 0.72f));
            UiKit.Stretch(dim.rectTransform);
            dim.raycastTarget = true;   // swallows taps meant for the cards behind it

            var card = UiKit.Box(dim.transform, "Card", Theme.Card);
            UiKit.Anchor(card.rectTransform, new Vector2(0.08f, 0.34f), new Vector2(0.92f, 0.66f));

            root = dim.gameObject;
            root.SetActive(false);
            return card.transform;
        }

        void BuildHouseCompletePanel()
        {
            var card = BuildModal("HouseCompletePanel", out _housePanel);

            var title = UiKit.Label(card, "Title", "HOUSE COMPLETE!", 54, Theme.Text, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiKit.Anchor(title.rectTransform, new Vector2(0f, 0.62f), new Vector2(1f, 0.92f));

            _houseRewardLabel = UiKit.Label(card, "Reward", "", 44, Theme.Diamond, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiKit.Anchor(_houseRewardLabel.rectTransform, new Vector2(0f, 0.38f), new Vector2(1f, 0.60f));

            Text caption;
            var button = UiKit.TextButton(card, "NextHouse", "MOVE IN", 36, Theme.Upgrade, out caption);
            UiKit.Anchor((RectTransform)button.transform, new Vector2(0.12f, 0.10f), new Vector2(0.88f, 0.32f));
            button.onClick.AddListener(MoveToNextHouse);
        }

        void BuildOfflinePanel()
        {
            var card = BuildModal("OfflinePanel", out _offlinePanel);

            var title = UiKit.Label(card, "Title", "WELCOME BACK", 54, Theme.Text, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiKit.Anchor(title.rectTransform, new Vector2(0f, 0.62f), new Vector2(1f, 0.92f));

            _offlineLabel = UiKit.Label(card, "Amount", "", 38, Theme.Coin, TextAnchor.MiddleCenter, FontStyle.Bold);
            UiKit.Anchor(_offlineLabel.rectTransform, new Vector2(0f, 0.34f), new Vector2(1f, 0.60f));

            Text caption;
            var button = UiKit.TextButton(card, "Collect", "COLLECT", 36, Theme.Upgrade, out caption);
            UiKit.Anchor((RectTransform)button.transform, new Vector2(0.12f, 0.10f), new Vector2(0.88f, 0.32f));
            button.onClick.AddListener(CloseOfflinePopup);
        }

        void ShowOfflinePopup(double earned, TimeSpan away)
        {
            string duration = away.TotalMinutes < 60d
                ? Mathf.RoundToInt((float)away.TotalMinutes) + " min"
                : away.TotalHours.ToString("0.0") + " h";

            _offlineLabel.text = "Your helpers earned\n" + Num.Money(earned) + "\nin " + duration;
            _offlinePanel.SetActive(true);
            _modalOpen = true;
        }

        void CloseOfflinePopup()
        {
            _offlinePanel.SetActive(false);
            _modalOpen = false;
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

        void SpawnFloatingDiamonds(Vector3 screenPosition, int count)
        {
            var label = UiKit.Label(_canvas, "DiamondFloater", "+" + count + " ◆", 52, Theme.Diamond,
                                    TextAnchor.MiddleCenter, FontStyle.Bold);
            label.rectTransform.position = screenPosition;
            StartCoroutine(FloatAndFade(label));
        }

        static IEnumerator FloatAndFade(Text label)
        {
            const float duration = 0.9f;
            var rt = label.rectTransform;
            Vector3 start = rt.position;
            Vector3 drift = new Vector3(UnityEngine.Random.Range(-40f, 40f), 160f, 0f);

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
