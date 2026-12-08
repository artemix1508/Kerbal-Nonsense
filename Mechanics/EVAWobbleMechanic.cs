using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>An EVA kerbal occasionally receives a small, unexplained shove.</summary>
    internal sealed class EVAWobbleMechanic : NonsenseMechanic
    {
        private float _minInterval = 15.0f;
        private float _maxInterval = 40.0f;
        private float _impulse = 0.12f;
        private float _timer;

        public override string Id { get { return "eva_wobble"; } }
        public override string DisplayName { get { return "EVA Wobble"; } }
        public override string Description { get { return "Kerbals on EVA occasionally drift a little more than they intended. Their inner ear files a complaint."; } }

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
            if (!IsFlight || vessel == null || !vessel.isEVA || !VesselTools.IsInFlightSituation(vessel))
            {
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);

            if (vessel.rootPart == null)
            {
                return;
            }

            VesselTools.Impulse(vessel.rootPart, VesselTools.RandomDirection() * _impulse);

            if (NonsenseRandom.Chance(0.25))
            {
                Notify("The kerbal's inner ear files a complaint.");
            }
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 15.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 40.0f, _minInterval, 900.0f);
            _impulse = GetFloat(node, "impulse", 0.12f, 0.01f, 2.0f);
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
                _impulse = 0.05f;
                _minInterval = 30.0f;
                _maxInterval = 70.0f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _impulse = 0.45f;
                _minInterval = 5.0f;
                _maxInterval = 14.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Wobble (m/s)", ref _impulse, 0.01f, 1.0f, "0.00");
        }
    }
}
