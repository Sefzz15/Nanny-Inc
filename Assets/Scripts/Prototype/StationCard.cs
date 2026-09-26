using System;
using UnityEngine;
using UnityEngine.UI;

namespace NannyInc.Prototype
{
    /// <summary>
    /// The on-screen card for one <see cref="Station"/>: builds its widgets once,
    /// then refreshes them every frame. Owns the small "juice" animations too.
    /// </summary>
    public class StationCard
    {
        public const float Height = 340f;

        readonly Station _station;
        readonly Wallet _wallet;
        readonly Action<Vector3, double> _spawnFloatingCoins;
        readonly Action<Vector3, int> _awardDiamonds;

        readonly RectTransform _root;
        readonly Image _background;
        readonly Image _icon;
        readonly Text _nameLabel;
        readonly Text _levelLabel;
        readonly Text _incomeLabel;
        readonly RectTransform _progressFill;
        readonly Button _upgradeButton;
        readonly Text _upgradeCaption;
        readonly Button _helperButton;
        readonly Text _helperCaption;

        // Drives the squash-and-stretch. 1 = just tapped, decays to 0.
        float _punch;

        public StationCard(Transform parent, Station station, Wallet wallet,
                           Action<Vector3, double> spawnFloatingCoins,
                           Action<Vector3, int> awardDiamonds)
        {
            _station = station;
            _wallet = wallet;
            _spawnFloatingCoins = spawnFloatingCoins;
            _awardDiamonds = awardDiamonds;

            _background = UiKit.Box(parent, "Card_" + station.Name, Theme.Card);
            _root = _background.rectTransform;

            // The whole card is the tap target. Child buttons sit on top of it and
            // swallow their own clicks, so they never double-fire.
            var tap = _background.gameObject.AddComponent<Button>();
            tap.targetGraphic = _background;
            tap.transition = Selectable.Transition.None;   // we animate the punch ourselves
            tap.onClick.AddListener(OnTapCard);

            // The vertical layout group sizes the card; this is how we tell it how tall.
            var layout = _background.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = Height;
            layout.minHeight = Height;

            _icon = UiKit.Box(_root, "Icon", station.Color);
            UiKit.Anchor(_icon.rectTransform, new Vector2(0f, 0.34f), new Vector2(0.26f, 1f), new Vector4(22, 12, 12, 22));

            _nameLabel = UiKit.Label(_root, "Name", station.Name, 40, Theme.Text, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiKit.Anchor(_nameLabel.rectTransform, new Vector2(0.28f, 0.76f), new Vector2(0.62f, 1f), new Vector4(0, 0, 0, 22));

            _levelLabel = UiKit.Label(_root, "Level", "", 30, Theme.TextDim, TextAnchor.MiddleRight);
            UiKit.Anchor(_levelLabel.rectTransform, new Vector2(0.62f, 0.76f), new Vector2(1f, 1f), new Vector4(0, 0, 22, 22));

            var track = UiKit.Box(_root, "ProgressTrack", Theme.Track);
            UiKit.Anchor(track.rectTransform, new Vector2(0.28f, 0.58f), new Vector2(1f, 0.72f), new Vector4(0, 0, 22, 0));

            // The fill is resized by its anchor rather than Image.fillAmount, because
            // fillAmount only works on an Image that actually has a sprite.
            var fill = UiKit.Box(track.transform, "ProgressFill", station.Color);
            _progressFill = fill.rectTransform;
            _progressFill.anchorMin = Vector2.zero;
            _progressFill.anchorMax = new Vector2(0f, 1f);
            _progressFill.offsetMin = Vector2.zero;
            _progressFill.offsetMax = Vector2.zero;

            _incomeLabel = UiKit.Label(_root, "Income", "", 32, Theme.Coin, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiKit.Anchor(_incomeLabel.rectTransform, new Vector2(0.28f, 0.36f), new Vector2(1f, 0.56f), new Vector4(0, 0, 22, 0));

            _upgradeButton = UiKit.TextButton(_root, "Upgrade", "", 30, Theme.Upgrade, out _upgradeCaption);
            UiKit.Anchor((RectTransform)_upgradeButton.transform, new Vector2(0.02f, 0.05f), new Vector2(0.49f, 0.32f));

            // Press-and-hold to keep buying, instead of one tap per level.
            HoldRepeatButton.Attach(_upgradeButton.gameObject, OnUpgrade);

            _helperButton = UiKit.TextButton(_root, "Helper", "", 30, Theme.Helper, out _helperCaption);
            UiKit.Anchor((RectTransform)_helperButton.transform, new Vector2(0.51f, 0.05f), new Vector2(0.98f, 0.32f));
            _helperButton.onClick.AddListener(OnHireHelper);
        }

        void OnTapCard()
        {
            if (_station.TryStartCare()) _punch = 1f;
        }

        void OnUpgrade()
        {
            if (_station.IsMaxed) return;
            if (!_wallet.TrySpend(_station.UpgradeCost)) return;

            bool milestone = _station.NextLevelIsMilestone;
            _station.Upgrade();

            if (milestone)
            {
                // Every x2 pays a diamond. This is the whole diamond economy:
                // the number a house is worth falls out of its level cap.
                _punch = 2f;
                _awardDiamonds(_root.position, 1);
            }
            else if (_punch < 0.35f)
            {
                _punch = 1f;   // during a hold, pulse instead of restarting the
            }                  // squash every frame
        }

        void OnHireHelper()
        {
            if (_station.HasHelper) return;
            if (!_wallet.TrySpend(_station.HelperCost)) return;
            _station.HireHelper();
            _punch = 1.5f;
        }

        /// <summary>Called once per frame by the game loop.</summary>
        public void Refresh(float deltaTime)
        {
            double earned = _station.Tick(deltaTime);
            if (earned > 0d)
            {
                _wallet.Add(earned);
                _spawnFloatingCoins(_root.position, earned);
                _punch = Mathf.Max(_punch, 0.6f);
            }

            float progress = _station.IsBusy ? Mathf.Clamp01(_station.Progress) : 0f;
            _progressFill.anchorMax = new Vector2(progress, 1f);

            RefreshLevelLabel();

            _incomeLabel.text = Num.Money(_station.IncomePerBaby) + " / baby";

            if (_station.IsMaxed)
            {
                _upgradeCaption.text = "MAXED";
                _upgradeButton.interactable = false;
            }
            else
            {
                _upgradeCaption.text = "UPGRADE\n" + Num.Money(_station.UpgradeCost);
                _upgradeButton.interactable = _wallet.CanAfford(_station.UpgradeCost);
            }

            if (_station.HasHelper)
            {
                _helperCaption.text = "HELPER\nHIRED";
                _helperButton.interactable = false;
            }
            else
            {
                _helperCaption.text = "HELPER\n" + Num.Money(_station.HelperCost);
                _helperButton.interactable = _wallet.CanAfford(_station.HelperCost);
            }

            // Squash on tap, then spring back. This one line is most of why
            // tapping feels good -- see section 4 of the plan.
            _punch = Mathf.Max(0f, _punch - deltaTime * 6f);
            float squash = 1f - 0.05f * Mathf.Sin(_punch * Mathf.PI);
            _root.localScale = new Vector3(1f / squash, squash, 1f);

            Color idle = _station.IsComplete ? Theme.CardDone : Theme.Card;
            _background.color = Color.Lerp(idle, Theme.CardHot, Mathf.Clamp01(_punch));
        }

        void RefreshLevelLabel()
        {
            string level = "Lv " + _station.Level + " / " + _station.MaxLevel;

            if (_station.IsComplete)
            {
                _levelLabel.text = "COMPLETE";
                _levelLabel.color = Theme.Upgrade;
            }
            else if (_station.MilestoneMultiplier > 1)
            {
                _levelLabel.text = level + "   x" + _station.MilestoneMultiplier;
                _levelLabel.color = Theme.Coin;
            }
            else
            {
                _levelLabel.text = level;
                _levelLabel.color = Theme.TextDim;
            }
        }
    }
}
