using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NannyInc.Prototype
{
    /// <summary>
    /// Makes a button fire once on press and then repeat while it is held down,
    /// speeding up the longer you hold. Buying 40 upgrades one tap at a time is
    /// friction, not gameplay.
    ///
    /// Attach this *instead of* a Button.onClick listener: it acts on pointer-down
    /// rather than on release, which feels noticeably more responsive.
    /// </summary>
    public class HoldRepeatButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        /// <summary>Grace period before repeating, so a quick tap stays a single purchase.</summary>
        const float InitialDelay = 0.35f;

        const float SlowInterval = 0.16f;   // first repeats
        const float FastInterval = 0.03f;   // once you have been holding a while
        const float RampSeconds  = 1.5f;    // how long it takes to reach full speed

        Action _onFire;
        bool _held;
        float _heldFor;
        float _nextFireAt;

        public static HoldRepeatButton Attach(GameObject target, Action onFire)
        {
            var repeat = target.AddComponent<HoldRepeatButton>();
            repeat._onFire = onFire;
            return repeat;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _held = true;
            _heldFor = 0f;
            _nextFireAt = InitialDelay;
            _onFire?.Invoke();            // immediate response to the press
        }

        public void OnPointerUp(PointerEventData eventData) => _held = false;

        /// <summary>Dragging off the button cancels, matching how every OS button behaves.</summary>
        public void OnPointerExit(PointerEventData eventData) => _held = false;

        void OnDisable() => _held = false;

        void Update()
        {
            if (!_held) return;

            _heldFor += Time.deltaTime;
            if (_heldFor < _nextFireAt) return;

            _onFire?.Invoke();

            // Accelerate: holding longer buys faster, so late-game costs stay reachable.
            float ramp = Mathf.Clamp01(_heldFor / RampSeconds);
            _nextFireAt = _heldFor + Mathf.Lerp(SlowInterval, FastInterval, ramp);
        }
    }
}
