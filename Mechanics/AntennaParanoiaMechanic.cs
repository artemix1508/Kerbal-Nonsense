using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>An antenna briefly loses all of its effective power.</summary>
    internal sealed class AntennaParanoiaMechanic : NonsenseMechanic
    {
        private float _minInterval = 30.0f;
        private float _maxInterval = 70.0f;
        private float _duration = 5.0f;
        private float _timer;
        private float _endTime = -1.0f;
        private ModuleDataTransmitter _transmitter;
        private double _originalPower;

        public override string Id { get { return "antenna_paranoia"; } }
        public override string DisplayName { get { return "Antenna Paranoia"; } }
        public override string Description { get { return "A transmitter briefly becomes convinced that nobody is listening and drops its power to zero."; } }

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

            if (_transmitter != null && Time.time >= _endTime)
            {
                Restore();
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f || _transmitter != null)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);
            Part part = VesselTools.RandomPart(vessel, candidate =>
            {
                ModuleDataTransmitter candidateTransmitter = candidate.FindModuleImplementing<ModuleDataTransmitter>();
                return candidateTransmitter != null && candidateTransmitter.antennaPower > 0.0;
            });

            if (part == null)
            {
                return;
            }

            ModuleDataTransmitter transmitter = part.FindModuleImplementing<ModuleDataTransmitter>();
            if (transmitter == null)
            {
                return;
            }

            _transmitter = transmitter;
            _originalPower = transmitter.antennaPower;
            transmitter.antennaPower = 0.0;
            _endTime = Time.time + _duration;
            Notify("An antenna is convinced nobody is listening.");
        }

        private void Restore()
        {
            if (_transmitter != null)
            {
                _transmitter.antennaPower = _originalPower;
                _transmitter = null;
            }

            _endTime = -1.0f;
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 30.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 70.0f, _minInterval, 900.0f);
            _duration = GetFloat(node, "duration", 5.0f, 0.5f, 30.0f);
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
                _minInterval = 50.0f;
                _maxInterval = 110.0f;
                _duration = 3.0f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _minInterval = 8.0f;
                _maxInterval = 20.0f;
                _duration = 12.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Duration (s)", ref _duration, 0.5f, 30.0f, "0.0");
        }
    }
}
