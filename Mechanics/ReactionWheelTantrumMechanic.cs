using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>A reaction wheel briefly refuses to participate in attitude control.</summary>
    internal sealed class ReactionWheelTantrumMechanic : NonsenseMechanic
    {
        private float _minInterval = 25.0f;
        private float _maxInterval = 60.0f;
        private float _duration = 4.0f;
        private float _timer;
        private float _endTime = -1.0f;
        private ModuleReactionWheel _wheel;
        private ModuleReactionWheel.WheelState _originalState;

        public override string Id { get { return "reaction_wheel_tantrum"; } }
        public override string DisplayName { get { return "Reaction Wheel Tantrum"; } }
        public override string Description { get { return "One reaction wheel temporarily stops talking to the rest of the attitude-control team."; } }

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

            if (_wheel != null && Time.time >= _endTime)
            {
                Restore();
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f || _wheel != null)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);
            Part part = VesselTools.RandomPart(vessel, candidate => candidate.FindModuleImplementing<ModuleReactionWheel>() != null);
            if (part == null)
            {
                return;
            }

            ModuleReactionWheel wheel = part.FindModuleImplementing<ModuleReactionWheel>();
            if (wheel == null)
            {
                return;
            }

            _wheel = wheel;
            _originalState = wheel.wheelState;
            wheel.wheelState = ModuleReactionWheel.WheelState.Disabled;
            _endTime = Time.time + _duration;
            Notify("A reaction wheel is having a moment.");
        }

        private void Restore()
        {
            if (_wheel != null)
            {
                _wheel.wheelState = _originalState;
                _wheel = null;
            }

            _endTime = -1.0f;
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 25.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 60.0f, _minInterval, 900.0f);
            _duration = GetFloat(node, "duration", 4.0f, 0.5f, 30.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "duration", _duration);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _minInterval = 45.0f;
                _maxInterval = 100.0f;
                _duration = 2.0f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _minInterval = 8.0f;
                _maxInterval = 20.0f;
                _duration = 8.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Duration (s)", ref _duration, 0.5f, 20.0f, "0.0");
        }
    }
}
