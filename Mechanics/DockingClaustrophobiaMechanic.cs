using System;
using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>A docking port temporarily loses its magnetic confidence.</summary>
    internal sealed class DockingClaustrophobiaMechanic : NonsenseMechanic
    {
        private float _minInterval = 30.0f;
        private float _maxInterval = 70.0f;
        private float _duration = 6.0f;
        private float _factor = 0.10f;
        private float _timer;
        private float _endTime = -1.0f;
        private ModuleDockingNode _node;
        private float _originalForce;
        private float _originalTorque;

        public override string Id { get { return "docking_claustrophobia"; } }
        public override string DisplayName { get { return "Docking Claustrophobia"; } }
        public override string Description { get { return "A free docking port temporarily loses most of its acquisition force. It needs some personal space."; } }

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

            if (_node != null && Time.time >= _endTime)
            {
                Restore();
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f || _node != null)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);
            Part part = VesselTools.RandomPart(vessel, candidate =>
            {
                ModuleDockingNode dockingNode = candidate.FindModuleImplementing<ModuleDockingNode>();
                if (dockingNode == null || dockingNode.IsDisabled || string.IsNullOrEmpty(dockingNode.state))
                {
                    return false;
                }

                return dockingNode.state.IndexOf("Docked", StringComparison.OrdinalIgnoreCase) < 0
                    && dockingNode.state.IndexOf("PreAttached", StringComparison.OrdinalIgnoreCase) < 0;
            });

            if (part == null)
            {
                return;
            }

            ModuleDockingNode node = part.FindModuleImplementing<ModuleDockingNode>();
            if (node == null)
            {
                return;
            }

            _node = node;
            _originalForce = node.acquireForce;
            _originalTorque = node.acquireTorque;
            node.acquireForce = _originalForce * _factor;
            node.acquireTorque = _originalTorque * _factor;
            _endTime = Time.time + _duration;
            Notify("A docking port is refusing to make eye contact.");
        }

        private void Restore()
        {
            if (_node != null)
            {
                _node.acquireForce = _originalForce;
                _node.acquireTorque = _originalTorque;
                _node = null;
            }

            _endTime = -1.0f;
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 30.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 70.0f, _minInterval, 900.0f);
            _duration = GetFloat(node, "duration", 6.0f, 0.5f, 30.0f);
            _factor = GetFloat(node, "factor", 0.10f, 0.0f, 1.0f);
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
                _minInterval = 10.0f;
                _maxInterval = 25.0f;
                _duration = 12.0f;
                _factor = 0.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Duration (s)", ref _duration, 0.5f, 30.0f, "0.0");
            NonsenseUI.Slider("Acquisition force factor", ref _factor, 0.0f, 1.0f, "0%");
        }
    }
}
