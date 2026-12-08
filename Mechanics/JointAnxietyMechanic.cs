using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>One structural joint briefly becomes less sure of itself.</summary>
    internal sealed class JointAnxietyMechanic : NonsenseMechanic
    {
        private float _minInterval = 25.0f;
        private float _maxInterval = 60.0f;
        private float _duration = 5.0f;
        private float _factor = 0.35f;
        private float _timer;
        private float _endTime = -1.0f;
        private PartJoint _joint;
        private float _originalForce;
        private float _originalTorque;

        public override string Id { get { return "joint_anxiety"; } }
        public override string DisplayName { get { return "Joint Anxiety"; } }
        public override string Description { get { return "A random structural joint temporarily loses some of its breaking strength. It is probably fine."; } }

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

            if (_joint != null && Time.time >= _endTime)
            {
                Restore();
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f || _joint != null)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);
            Part part = VesselTools.RandomPart(vessel, candidate => candidate.attachJoint != null && candidate.parent != null);
            if (part == null)
            {
                return;
            }

            _joint = part.attachJoint;
            _originalForce = Mathf.Min(part.breakingForce, part.parent != null ? part.parent.breakingForce : part.breakingForce);
            _originalTorque = Mathf.Min(part.breakingTorque, part.parent != null ? part.parent.breakingTorque : part.breakingTorque);
            _joint.SetBreakingForces(Mathf.Max(1.0f, _originalForce * _factor), Mathf.Max(1.0f, _originalTorque * _factor));
            _endTime = Time.time + _duration;
            Notify("A structural joint is feeling fragile.");
        }

        private void Restore()
        {
            if (_joint != null)
            {
                _joint.SetBreakingForces(Mathf.Max(1.0f, _originalForce), Mathf.Max(1.0f, _originalTorque));
                _joint = null;
            }

            _endTime = -1.0f;
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 25.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 60.0f, _minInterval, 900.0f);
            _duration = GetFloat(node, "duration", 5.0f, 0.5f, 30.0f);
            _factor = GetFloat(node, "factor", 0.35f, 0.01f, 1.0f);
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
                _duration = 12.0f;
                _factor = 0.10f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Duration (s)", ref _duration, 0.5f, 30.0f, "0.0");
            NonsenseUI.Slider("Strength factor", ref _factor, 0.01f, 1.0f, "0%");
        }
    }
}
