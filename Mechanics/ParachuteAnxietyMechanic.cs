using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>A parachute sometimes decides that now is the moment, regardless of altitude.</summary>
    internal sealed class ParachuteAnxietyMechanic : NonsenseMechanic
    {
        private float _checkInterval = 1.0f;
        private float _chancePerCheck = 0.02f;
        private float _minAltitude = 250.0f;
        private float _maxAltitude = 2500.0f;
        private float _maxDescentSpeed = 60.0f;
        private float _timer;

        public override string Id { get { return "parachute_anxiety"; } }
        public override string DisplayName { get { return "Parachute Anxiety"; } }
        public override string Description { get { return "While descending, a stowed parachute may panic and deploy early. It is trying to help."; } }

        protected override bool MildEnabled { get { return true; } }

        protected override void OnEnable()
        {
            _timer = _checkInterval;
        }

        protected override void OnSceneStarted(GameScenes scene)
        {
            _timer = _checkInterval;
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

            _timer = _checkInterval;

            double altitude = vessel.altitude;
            double verticalSpeed = vessel.verticalSpeed;

            if (altitude < _minAltitude || altitude > _maxAltitude)
            {
                return;
            }

            if (verticalSpeed > -1.0 || verticalSpeed < -_maxDescentSpeed)
            {
                return;
            }

            if (!NonsenseRandom.Chance(_chancePerCheck))
            {
                return;
            }

            Part part = VesselTools.RandomPart(vessel, candidate =>
            {
                ModuleParachute parachute = candidate.FindModuleImplementing<ModuleParachute>();
                return parachute != null && parachute.deploymentState == ModuleParachute.deploymentStates.STOWED;
            });

            if (part == null)
            {
                return;
            }

            ModuleParachute selected = part.FindModuleImplementing<ModuleParachute>();
            if (selected == null)
            {
                return;
            }

            Guard("DeployParachute", selected.Deploy);
            Notify("A parachute panicked early. It means well.");
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _checkInterval = GetFloat(node, "checkInterval", 1.0f, 0.2f, 10.0f);
            _chancePerCheck = GetFloat(node, "chancePerCheck", 0.02f, 0.0f, 1.0f);
            _minAltitude = GetFloat(node, "minAltitude", 250.0f, 50.0f, 5000.0f);
            _maxAltitude = GetFloat(node, "maxAltitude", 2500.0f, _minAltitude, 10000.0f);
            _maxDescentSpeed = GetFloat(node, "maxDescentSpeed", 60.0f, 10.0f, 500.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "checkInterval", _checkInterval);
            SetValue(node, "chancePerCheck", _chancePerCheck);
            SetValue(node, "minAltitude", _minAltitude);
            SetValue(node, "maxAltitude", _maxAltitude);
            SetValue(node, "maxDescentSpeed", _maxDescentSpeed);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _chancePerCheck = 0.005f;
                _maxAltitude = 1800.0f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _chancePerCheck = 0.08f;
                _maxAltitude = 4000.0f;
                _maxDescentSpeed = 120.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Check interval (s)", ref _checkInterval, 0.2f, 5.0f, "0.0");
            NonsenseUI.Slider("Chance per check", ref _chancePerCheck, 0.0f, 0.25f, "0.0%");
            NonsenseUI.Slider("Minimum altitude", ref _minAltitude, 50.0f, 5000.0f, "0");
            NonsenseUI.Slider("Maximum altitude", ref _maxAltitude, _minAltitude, 10000.0f, "0");
            NonsenseUI.Slider("Maximum descent speed", ref _maxDescentSpeed, 10.0f, 300.0f, "0");
        }
    }
}
