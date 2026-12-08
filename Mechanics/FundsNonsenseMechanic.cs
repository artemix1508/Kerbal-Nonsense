using System;
using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>Small, mysterious adjustments to the space program's bank balance.</summary>
    internal sealed class FundsNonsenseMechanic : NonsenseMechanic
    {
        private float _minInterval = 40.0f;
        private float _maxInterval = 90.0f;
        private float _minAmount = 500.0f;
        private float _maxAmount = 5000.0f;
        private float _gainChance = 0.50f;
        private float _notifyChance = 0.80f;
        private float _timer;

        public override string Id { get { return "funds_nonsense"; } }
        public override string DisplayName { get { return "Funds Nonsense"; } }
        public override string Description { get { return "A mysterious benefactor, or a mysterious invoice, adjusts the space program's funds by a small amount."; } }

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
            if (!HighLogic.LoadedSceneIsFlight && HighLogic.LoadedScene != GameScenes.SPACECENTER)
            {
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);

            if (Funding.Instance == null)
            {
                return;
            }

            double amount = Math.Round(NonsenseRandom.Range(_minAmount, _maxAmount));
            bool gain = NonsenseRandom.Chance(_gainChance);

            Guard("AdjustFunds", () => Funding.Instance.AddFunds(gain ? amount : -amount, TransactionReasons.Cheating));

            if (NonsenseRandom.Chance(_notifyChance))
            {
                Notify(gain
                    ? "A mysterious benefactor deposited " + VesselTools.FormatFunds(amount) + " funds."
                    : "A mysterious invoice arrived for " + VesselTools.FormatFunds(amount) + " funds.");
            }
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 40.0f, 2.0f, 900.0f);
            _maxInterval = GetFloat(node, "maxInterval", 90.0f, _minInterval, 1200.0f);
            _minAmount = GetFloat(node, "minAmount", 500.0f, 1.0f, 100000.0f);
            _maxAmount = GetFloat(node, "maxAmount", 5000.0f, _minAmount, 100000.0f);
            _gainChance = GetFloat(node, "gainChance", 0.50f, 0.0f, 1.0f);
            _notifyChance = GetFloat(node, "notifyChance", 0.80f, 0.0f, 1.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "minAmount", _minAmount);
            SetValue(node, "maxAmount", _maxAmount);
            SetValue(node, "gainChance", _gainChance);
            SetValue(node, "notifyChance", _notifyChance);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _minAmount = 100.0f;
                _maxAmount = 1000.0f;
                _gainChance = 0.55f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _minAmount = 2000.0f;
                _maxAmount = 25000.0f;
                _minInterval = 10.0f;
                _maxInterval = 25.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Minimum amount", ref _minAmount, 1.0f, 100000.0f, "0");
            NonsenseUI.Slider("Maximum amount", ref _maxAmount, _minAmount, 100000.0f, "0");
            NonsenseUI.Slider("Chance of a gain", ref _gainChance, 0.0f, 1.0f, "0%");
            NonsenseUI.Slider("Chance of a notification", ref _notifyChance, 0.0f, 1.0f, "0%");
        }
    }
}
