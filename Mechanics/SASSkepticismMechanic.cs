using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>SAS occasionally needs a moment to reconsider the whole situation.</summary>
    internal sealed class SASSkepticismMechanic : NonsenseMechanic
    {
        private float _minInterval = 30.0f;
        private float _maxInterval = 70.0f;
        private float _duration = 5.0f;
        private float _chance = 0.50f;
        private float _timer;
        private float _endTime = -1.0f;
        private Vessel _vessel;
        private VesselAutopilot.AutopilotMode _savedMode;

        public override string Id { get { return "sas_skepticism"; } }
        public override string DisplayName { get { return "SAS Skepticism"; } }
        public override string Description { get { return "SAS briefly turns itself off to think. It usually comes back with the same opinion."; } }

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

            if (_vessel != null && Time.time >= _endTime)
            {
                Restore();
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f || _vessel != null)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);

            if (vessel.Autopilot == null || !vessel.Autopilot.Enabled)
            {
                return;
            }

            if (!NonsenseRandom.Chance(_chance))
            {
                return;
            }

            _vessel = vessel;
            _savedMode = vessel.Autopilot.Mode;
            vessel.ActionGroups.SetGroup(KSPActionGroup.SAS, false);
            vessel.Autopilot.Disable();
            _endTime = Time.time + _duration;
            Notify("SAS has doubts about the current plan.");
        }

        private void Restore()
        {
            if (_vessel != null && _vessel.Autopilot != null)
            {
                _vessel.ActionGroups.SetGroup(KSPActionGroup.SAS, true);
                _vessel.Autopilot.Enable(_savedMode);
                _vessel = null;
            }

            _endTime = -1.0f;
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 30.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 70.0f, _minInterval, 900.0f);
            _duration = GetFloat(node, "duration", 5.0f, 0.5f, 30.0f);
            _chance = GetFloat(node, "chance", 0.50f, 0.0f, 1.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "duration", _duration);
            SetValue(node, "chance", _chance);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _chance = 0.25f;
                _duration = 2.5f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _chance = 0.90f;
                _duration = 10.0f;
                _minInterval = 8.0f;
                _maxInterval = 20.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Duration (s)", ref _duration, 0.5f, 20.0f, "0.0");
            NonsenseUI.Slider("Chance", ref _chance, 0.0f, 1.0f, "0%");
        }
    }
}
