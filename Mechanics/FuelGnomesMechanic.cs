using System;
using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>Small, unexplained changes to whatever resource the gnomes find interesting.</summary>
    internal sealed class FuelGnomesMechanic : NonsenseMechanic
    {
        private float _minInterval = 25.0f;
        private float _maxInterval = 60.0f;
        private float _percent = 3.0f;
        private float _giftChance = 0.45f;
        private float _notifyChance = 0.55f;
        private float _timer;

        public override string Id { get { return "fuel_gnomes"; } }
        public override string DisplayName { get { return "Fuel Gnomes"; } }
        public override string Description { get { return "A small amount of a random resource is borrowed or returned. The gnomes keep no records."; } }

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

            Part part = VesselTools.RandomPart(vessel, candidate => candidate.Resources != null && candidate.Resources.Count > 0);
            if (part == null || part.Resources.Count == 0)
            {
                return;
            }

            PartResource resource = part.Resources[NonsenseRandom.Range(0, part.Resources.Count)];
            if (resource == null || resource.maxAmount <= 0.0)
            {
                return;
            }

            double delta = resource.maxAmount * (_percent / 100.0) * NonsenseRandom.Range(0.25, 1.0);
            bool gift = NonsenseRandom.Chance(_giftChance);

            if (gift)
            {
                resource.amount = Math.Min(resource.maxAmount, resource.amount + delta);
            }
            else
            {
                resource.amount = Math.Max(0.0, resource.amount - delta);
            }

            if (NonsenseRandom.Chance(_notifyChance))
            {
                string resourceName = resource.info != null && !string.IsNullOrEmpty(resource.info.displayName)
                    ? resource.info.displayName
                    : resource.resourceName;

                Notify(gift
                    ? "Fuel gnomes returned " + delta.ToString("0.0") + " units of " + resourceName + "."
                    : "Fuel gnomes borrowed " + delta.ToString("0.0") + " units of " + resourceName + ".");
            }
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 25.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 60.0f, _minInterval, 900.0f);
            _percent = GetFloat(node, "percent", 3.0f, 0.1f, 50.0f);
            _giftChance = GetFloat(node, "giftChance", 0.45f, 0.0f, 1.0f);
            _notifyChance = GetFloat(node, "notifyChance", 0.55f, 0.0f, 1.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "percent", _percent);
            SetValue(node, "giftChance", _giftChance);
            SetValue(node, "notifyChance", _notifyChance);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _percent = 1.0f;
                _giftChance = 0.6f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _percent = 8.0f;
                _giftChance = 0.5f;
                _minInterval = 10.0f;
                _maxInterval = 25.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Amount (% of capacity)", ref _percent, 0.1f, 25.0f, "0.0");
            NonsenseUI.Slider("Chance of a gift", ref _giftChance, 0.0f, 1.0f, "0%");
            NonsenseUI.Slider("Chance of a notification", ref _notifyChance, 0.0f, 1.0f, "0%");
        }
    }
}
