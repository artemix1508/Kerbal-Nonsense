using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>An engine briefly forgets how much thrust it is supposed to produce.</summary>
    internal sealed class EngineIndigestionMechanic : NonsenseMechanic
    {
        private float _minInterval = 18.0f;
        private float _maxInterval = 45.0f;
        private float _duration = 3.0f;
        private float _minPercent = 35.0f;
        private float _maxPercent = 100.0f;
        private float _timer;
        private float _endTime = -1.0f;
        private ModuleEngines _engine;
        private float _originalPercent;

        public override string Id { get { return "engine_indigestion"; } }
        public override string DisplayName { get { return "Engine Indigestion"; } }
        public override string Description { get { return "A running engine temporarily changes its thrust limit to something it found funny. It usually recovers."; } }

        protected override bool MildEnabled { get { return true; } }

        protected override void OnEnable()
        {
            _timer = NonsenseRandom.Range(_minInterval * 0.5f, _maxInterval);
        }

        protected override void OnDisable()
        {
            Restore();
        }

        protected override void OnSceneStarted(GameScenes scene)
        {
            Restore();
            _timer = NonsenseRandom.Range(_minInterval * 0.5f, _maxInterval);
        }

        protected override void OnUpdate()
        {
            Vessel vessel = ActiveVessel;
            if (!IsFlight || !VesselTools.IsInFlightSituation(vessel))
            {
                Restore();
                return;
            }

            if (_engine != null && Time.time >= _endTime)
            {
                Restore();
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f || _engine != null)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);
            Part part = VesselTools.RandomPart(vessel, candidate =>
            {
                ModuleEngines engine = candidate.FindModuleImplementing<ModuleEngines>();
                return engine != null && engine.EngineIgnited && engine.isOperational;
            });

            if (part == null)
            {
                return;
            }

            ModuleEngines selected = part.FindModuleImplementing<ModuleEngines>();
            if (selected == null)
            {
                return;
            }

            _engine = selected;
            _originalPercent = selected.thrustPercentage;
            selected.thrustPercentage = NonsenseRandom.Range(_minPercent, _maxPercent);
            _endTime = Time.time + _duration;

            if (NonsenseRandom.Chance(0.55))
            {
                Notify("An engine is having second thoughts.");
            }
        }

        private void Restore()
        {
            if (_engine != null)
            {
                _engine.thrustPercentage = _originalPercent;
                _engine = null;
            }

            _endTime = -1.0f;
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 18.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 45.0f, _minInterval, 900.0f);
            _duration = GetFloat(node, "duration", 3.0f, 0.5f, 30.0f);
            _minPercent = GetFloat(node, "minPercent", 35.0f, 1.0f, 100.0f);
            _maxPercent = GetFloat(node, "maxPercent", 100.0f, _minPercent, 100.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "duration", _duration);
            SetValue(node, "minPercent", _minPercent);
            SetValue(node, "maxPercent", _maxPercent);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _minInterval = 35.0f;
                _maxInterval = 80.0f;
                _duration = 2.0f;
                _minPercent = 65.0f;
                _maxPercent = 100.0f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _minInterval = 7.0f;
                _maxInterval = 18.0f;
                _duration = 6.0f;
                _minPercent = 10.0f;
                _maxPercent = 100.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Duration (s)", ref _duration, 0.5f, 20.0f, "0.0");
            NonsenseUI.Slider("Minimum thrust limit", ref _minPercent, 1.0f, 100.0f, "0");
            NonsenseUI.Slider("Maximum thrust limit", ref _maxPercent, _minPercent, 100.0f, "0");
        }
    }
}
