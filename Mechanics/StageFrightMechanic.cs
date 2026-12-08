using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>Staging works, but the ship gets a little startled every time.</summary>
    internal sealed class StageFrightMechanic : NonsenseMechanic
    {
        private float _chance = 0.30f;
        private float _impulse = 0.15f;
        private bool _subscribed;

        public override string Id { get { return "stage_fright"; } }
        public override string DisplayName { get { return "Stage Fright"; } }
        public override string Description { get { return "Every stage separation has a chance to give the vessel a small, startled shove."; } }

        protected override bool MildEnabled { get { return true; } }

        protected override void OnEnable()
        {
            if (_subscribed)
            {
                return;
            }

            GameEvents.onStageSeparation.Add(OnStageSeparation);
            _subscribed = true;
        }

        protected override void OnDisable()
        {
            if (!_subscribed)
            {
                return;
            }

            GameEvents.onStageSeparation.Remove(OnStageSeparation);
            _subscribed = false;
        }

        private void OnStageSeparation(EventReport report)
        {
            if (!IsFlight || !VesselTools.IsInFlightSituation(ActiveVessel))
            {
                return;
            }

            if (!NonsenseRandom.Chance(_chance))
            {
                return;
            }

            VesselTools.ImpulseVessel(ActiveVessel, VesselTools.RandomDirection() * _impulse);
            Notify("Stage separation gave the ship stage fright.");
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _chance = GetFloat(node, "chance", 0.30f, 0.0f, 1.0f);
            _impulse = GetFloat(node, "impulse", 0.15f, 0.01f, 3.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "chance", _chance);
            SetValue(node, "impulse", _impulse);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _chance = 0.12f;
                _impulse = 0.06f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _chance = 0.85f;
                _impulse = 0.60f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Chance per separation", ref _chance, 0.0f, 1.0f, "0%");
            NonsenseUI.Slider("Shove (m/s)", ref _impulse, 0.01f, 2.0f, "0.00");
        }
    }
}
