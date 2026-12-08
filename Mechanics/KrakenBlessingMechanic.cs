using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>The Kraken is real, and it has a favourite part.</summary>
    internal sealed class KrakenBlessingMechanic : NonsenseMechanic
    {
        private float _minInterval = 35.0f;
        private float _maxInterval = 80.0f;
        private float _minImpulse = 0.10f;
        private float _maxImpulse = 0.45f;
        private float _timer;

        public override string Id { get { return "kraken_blessing"; } }
        public override string DisplayName { get { return "Kraken's Blessing"; } }
        public override string Description { get { return "Occasionally a random part receives a small, entirely unexplained velocity change. The Kraken has chosen it."; } }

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

            Part part = VesselTools.RandomPart(vessel, candidate => candidate.rb != null && (candidate.physicsMass > 0.01 || candidate.mass > 0.01f));
            if (part == null)
            {
                return;
            }

            Vector3d deltaV = VesselTools.RandomDirection() * NonsenseRandom.Range(_minImpulse, _maxImpulse);
            VesselTools.Impulse(part, deltaV);

            if (NonsenseRandom.Chance(0.45))
            {
                Notify("The Kraken stirs near " + VesselTools.ShortName(part) + ".");
            }
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 35.0f, 5.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 80.0f, _minInterval, 900.0f);
            _minImpulse = GetFloat(node, "minImpulse", 0.10f, 0.01f, 5.0f);
            _maxImpulse = GetFloat(node, "maxImpulse", 0.45f, _minImpulse, 10.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "minImpulse", _minImpulse);
            SetValue(node, "maxImpulse", _maxImpulse);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _minInterval = 70.0f;
                _maxInterval = 140.0f;
                _minImpulse = 0.05f;
                _maxImpulse = 0.20f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _minInterval = 12.0f;
                _maxInterval = 30.0f;
                _minImpulse = 0.25f;
                _maxImpulse = 0.90f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 5.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Minimum nudge (m/s)", ref _minImpulse, 0.01f, 2.0f, "0.00");
            NonsenseUI.Slider("Maximum nudge (m/s)", ref _maxImpulse, _minImpulse, 5.0f, "0.00");
        }
    }
}
