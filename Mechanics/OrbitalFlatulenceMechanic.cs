using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>Tiny, polite velocity changes that make an orbit feel slightly haunted.</summary>
    internal sealed class OrbitalFlatulenceMechanic : NonsenseMechanic
    {
        private float _minInterval = 50.0f;
        private float _maxInterval = 110.0f;
        private float _impulse = 0.08f;
        private float _timer;

        public override string Id { get { return "orbital_flatulence"; } }
        public override string DisplayName { get { return "Orbital Flatulence"; } }
        public override string Description { get { return "The vacuum of space occasionally produces a small, unexplained push. Orbital mechanics are not amused."; } }

        protected override bool MildEnabled { get { return true; } }

        protected override void OnEnable()
        {
            _timer = NonsenseRandom.Range(_minInterval * 0.5f, _maxInterval);
        }

        protected override void OnSceneStarted(GameScenes scene)
        {
            _timer = NonsenseRandom.Range(_minInterval * 0.5f, _maxInterval);
        }

        protected override void OnUpdate()
        {
            Vessel vessel = ActiveVessel;
            if (!IsFlight || !VesselTools.IsInFlightSituation(vessel))
            {
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);
            VesselTools.ImpulseVessel(vessel, VesselTools.RandomDirection() * _impulse);

            if (NonsenseRandom.Chance(0.30))
            {
                Notify("A suspicious breeze nudges the orbit.");
            }
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 50.0f, 5.0f, 900.0f);
            _maxInterval = GetFloat(node, "maxInterval", 110.0f, _minInterval, 1200.0f);
            _impulse = GetFloat(node, "impulse", 0.08f, 0.001f, 2.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "impulse", _impulse);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _minInterval = 90.0f;
                _maxInterval = 180.0f;
                _impulse = 0.03f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _minInterval = 18.0f;
                _maxInterval = 45.0f;
                _impulse = 0.25f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 5.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Nudge (m/s)", ref _impulse, 0.001f, 1.0f, "0.000");
        }
    }
}
