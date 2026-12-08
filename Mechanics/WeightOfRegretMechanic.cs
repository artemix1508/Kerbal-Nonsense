using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>The vessel briefly becomes heavier for no reason it is willing to discuss.</summary>
    internal sealed class WeightOfRegretMechanic : NonsenseMechanic
    {
        private float _minInterval = 20.0f;
        private float _maxInterval = 50.0f;
        private float _duration = 6.0f;
        private float _factor = 0.25f;
        private float _timer;
        private float _endTime = -1.0f;
        private bool _active;

        public override string Id { get { return "weight_of_regret"; } }
        public override string DisplayName { get { return "Weight of Regret"; } }
        public override string Description { get { return "For a few seconds the vessel becomes noticeably heavier, as if it has remembered every bad decision."; } }

        protected override void OnEnable()
        {
            _timer = NonsenseRandom.Range(_minInterval * 0.5f, _maxInterval);
        }

        protected override void OnDisable()
        {
            _active = false;
            _endTime = -1.0f;
        }

        protected override void OnSceneStarted(GameScenes scene)
        {
            _active = false;
            _endTime = -1.0f;
            _timer = NonsenseRandom.Range(_minInterval * 0.5f, _maxInterval);
        }

        protected override void OnUpdate()
        {
            Vessel vessel = ActiveVessel;
            if (!IsFlight || !VesselTools.IsInFlightSituation(vessel))
            {
                _active = false;
                return;
            }

            if (_active && Time.time >= _endTime)
            {
                _active = false;
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f || _active)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);
            _active = true;
            _endTime = Time.time + _duration;
            Notify("The vessel suddenly remembers every bad decision.");
        }

        protected override void OnFixedUpdate()
        {
            if (!_active)
            {
                return;
            }

            Vessel vessel = ActiveVessel;
            if (!VesselTools.IsInFlightSituation(vessel))
            {
                return;
            }

            vessel.ChangeWorldVelocity(-vessel.upAxis * (9.81 * _factor * TimeWarp.fixedDeltaTime));
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 20.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 50.0f, _minInterval, 900.0f);
            _duration = GetFloat(node, "duration", 6.0f, 0.5f, 30.0f);
            _factor = GetFloat(node, "factor", 0.25f, 0.01f, 2.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "duration", _duration);
            SetValue(node, "factor", _factor);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Maximum)
            {
                _minInterval = 8.0f;
                _maxInterval = 20.0f;
                _duration = 14.0f;
                _factor = 0.80f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Duration (s)", ref _duration, 0.5f, 30.0f, "0.0");
            NonsenseUI.Slider("Extra gravity factor", ref _factor, 0.01f, 2.0f, "0.00");
        }
    }
}
