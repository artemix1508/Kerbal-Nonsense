using System;
using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>A random part gets a sudden, unexplained temperature increase.</summary>
    internal sealed class ThermalNonsenseMechanic : NonsenseMechanic
    {
        private float _minInterval = 20.0f;
        private float _maxInterval = 50.0f;
        private float _heatFraction = 0.12f;
        private float _notifyChance = 0.45f;
        private float _timer;

        public override string Id { get { return "thermal_nonsense"; } }
        public override string DisplayName { get { return "Thermal Nonsense"; } }
        public override string Description { get { return "A part briefly heats up for no reason. It is kept below the destruction threshold, mostly."; } }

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
            Part part = VesselTools.RandomPart(vessel, candidate =>
                candidate.maxTemp > 0.0 && candidate.temperature < candidate.maxTemp * 0.80);

            if (part == null)
            {
                return;
            }

            double ceiling = part.maxTemp * 0.92;
            part.temperature = Math.Min(ceiling, part.temperature + part.maxTemp * _heatFraction);

            if (NonsenseRandom.Chance(_notifyChance))
            {
                Notify(VesselTools.ShortName(part) + " is feeling the heat.");
            }
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 20.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 50.0f, _minInterval, 900.0f);
            _heatFraction = GetFloat(node, "heatFraction", 0.12f, 0.01f, 0.30f);
            _notifyChance = GetFloat(node, "notifyChance", 0.45f, 0.0f, 1.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "heatFraction", _heatFraction);
            SetValue(node, "notifyChance", _notifyChance);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Maximum)
            {
                _minInterval = 7.0f;
                _maxInterval = 18.0f;
                _heatFraction = 0.25f;
                _notifyChance = 0.80f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Heat added (% of max temp)", ref _heatFraction, 0.01f, 0.30f, "0%");
            NonsenseUI.Slider("Chance of a notification", ref _notifyChance, 0.0f, 1.0f, "0%");
        }
    }
}
