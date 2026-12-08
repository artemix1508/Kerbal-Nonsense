using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>RCS briefly turns itself off, leaving the vessel to ponder its translation.</summary>
    internal sealed class RCSGremlinsMechanic : NonsenseMechanic
    {
        private float _minInterval = 30.0f;
        private float _maxInterval = 70.0f;
        private float _duration = 4.0f;
        private float _chance = 0.40f;
        private float _timer;
        private float _endTime = -1.0f;
        private Vessel _vessel;

        public override string Id { get { return "rcs_gremlins"; } }
        public override string DisplayName { get { return "RCS Gremlins"; } }
        public override string Description { get { return "The RCS system occasionally switches itself off to check whether anyone is still holding the controls."; } }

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

            if (!vessel.ActionGroups[KSPActionGroup.RCS] || !NonsenseRandom.Chance(_chance))
            {
                return;
            }

            _vessel = vessel;
            vessel.ActionGroups.SetGroup(KSPActionGroup.RCS, false);
            _endTime = Time.time + _duration;
            Notify("RCS thrusters are seeing things.");
        }

        private void Restore()
        {
            if (_vessel != null)
            {
                _vessel.ActionGroups.SetGroup(KSPActionGroup.RCS, true);
                _vessel = null;
            }

            _endTime = -1.0f;
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 30.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 70.0f, _minInterval, 900.0f);
            _duration = GetFloat(node, "duration", 4.0f, 0.5f, 30.0f);
            _chance = GetFloat(node, "chance", 0.40f, 0.0f, 1.0f);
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
                _chance = 0.20f;
                _duration = 2.0f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _chance = 0.85f;
                _duration = 8.0f;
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
