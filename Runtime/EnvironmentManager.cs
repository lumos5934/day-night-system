using System.Collections.Generic;
using UnityEngine;

namespace LLib
{
    public class EnvironmentManager : MonoBehaviour
    {
        public static EnvironmentManager Instance { get; private set; }

        internal List<EnvironmentLight> environmentLights = new();

        [Header("Day / Night")] 
        [SerializeField, Range(0f, 24f)] private float _dayStartHour = 6f;
        [SerializeField, Range(0f, 24f)] private float _nightStartHour = 18f;

        [Header("Transition")] 
        [SerializeField, Min(0f)] private float _transitionHour = 2f;
        [SerializeField] private AnimationCurve _transitionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        [Header("Time")] [SerializeField] private bool _timeFlowEnabled = true;
        [SerializeField, Min(1f)] private float _realSecondsPerGameDay = 60f;
        [SerializeField, Range(0f, 24f)] private float _currentHour = 7;

        public int CurrentHour => Mathf.FloorToInt(_currentHour);
        public int CurrentMinute => Mathf.FloorToInt((_currentHour -  CurrentHour) * 60f);
        
        
        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }


        private void Update()
        {
            UpdateGameTime();

            float t = GetDayNightTransitionValue();
            foreach (var environmentLight in environmentLights)
            {
                environmentLight.Apply(t);
            }
        }

        public bool IsDayTime()
        {
            if (_dayStartHour < _nightStartHour)
            {
                return _currentHour >= _dayStartHour && _currentHour < _nightStartHour;
            }

            return _currentHour >= _dayStartHour || _currentHour < _nightStartHour;
        }

        private float GetDayNightTransitionValue()
        {
            float transition = _transitionHour;

            bool IsInRange(float current, float start, float duration)
            {
                float elapsed = Mathf.Repeat(current - start, 24f);
                return elapsed >= 0f && elapsed < duration;
            }

            float GetElapsedHours(float start, float current)
            {
                return Mathf.Repeat(current - start, 24f);
            }

            // 낮 → 밤
            float nightStart = _nightStartHour;

            if (IsInRange(_currentHour, nightStart, transition))
            {
                float elapsed = GetElapsedHours(
                    nightStart,
                    _currentHour
                );

                float t = Mathf.Clamp01(elapsed / transition);

                return _transitionCurve.Evaluate(t);
            }

            // 밤 → 낮
            float dayStart = _dayStartHour;

            if (IsInRange(_currentHour, dayStart, transition))
            {
                float elapsed = GetElapsedHours(
                    dayStart,
                    _currentHour
                );

                float t = Mathf.Clamp01(elapsed / transition);

                return 1f - _transitionCurve.Evaluate(t);
            }

            if (IsDayTime())
                return 0f;

            return 1f;
        }

        private void UpdateGameTime()
        {
            if (!_timeFlowEnabled)
                return;

            float gameHoursPerSecond = 24f / _realSecondsPerGameDay;

            _currentHour += gameHoursPerSecond * Time.deltaTime;

            if (_currentHour >= 24f)
            {
                _currentHour -= 24f;
            }
        }
    }
}