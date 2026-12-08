using System.Collections.Generic;
using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>Crew members occasionally say exactly what they are thinking.</summary>
    internal sealed class KerbalChatterMechanic : NonsenseMechanic
    {
        private static readonly string[] Lines =
        {
            "{0}: \"I have a bad feeling about this.\"",
            "{0}: \"Was that supposed to happen?\"",
            "{0}: \"I am not saying it was the Kraken, but...\"",
            "{0}: \"Could we maybe point the rocket the other way?\"",
            "{0}: \"I packed snacks. I did not pack a plan.\"",
            "{0}: \"The manual said this was a bad idea.\"",
            "{0}: \"I can see my house from here. I would rather not.\"",
            "{0}: \"Are we there yet?\"",
            "{0}: \"I have decided to remain calm. Loudly.\"",
            "{0}: \"Next time, I am flying the booster.\""
        };

        private float _minInterval = 20.0f;
        private float _maxInterval = 50.0f;
        private float _chance = 0.70f;
        private float _gComplaintThreshold = 4.0f;
        private float _timer;

        public override string Id { get { return "kerbal_chatter"; } }
        public override string DisplayName { get { return "Kerbal Chatter"; } }
        public override string Description { get { return "Crew members occasionally comment on the situation. They are not reassured by it."; } }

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

            List<ProtoCrewMember> crew = vessel.GetVesselCrew();
            if (crew == null || crew.Count == 0)
            {
                return;
            }

            ProtoCrewMember member = crew[NonsenseRandom.Range(0, crew.Count)];
            if (member == null)
            {
                return;
            }

            if (member.geeForce >= _gComplaintThreshold)
            {
                Notify(member.name + ": \"I am currently experiencing several feelings, all of them heavy.\"");
                return;
            }

            if (NonsenseRandom.Chance(_chance))
            {
                Notify(string.Format(NonsenseRandom.Pick(Lines), member.name));
            }
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 20.0f, 2.0f, 600.0f);
            _maxInterval = GetFloat(node, "maxInterval", 50.0f, _minInterval, 900.0f);
            _chance = GetFloat(node, "chance", 0.70f, 0.0f, 1.0f);
            _gComplaintThreshold = GetFloat(node, "gComplaintThreshold", 4.0f, 1.0f, 20.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "chance", _chance);
            SetValue(node, "gComplaintThreshold", _gComplaintThreshold);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _chance = 0.35f;
                _minInterval = 40.0f;
                _maxInterval = 90.0f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _chance = 0.95f;
                _minInterval = 6.0f;
                _maxInterval = 16.0f;
                _gComplaintThreshold = 2.5f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Chance", ref _chance, 0.0f, 1.0f, "0%");
            NonsenseUI.Slider("G-force complaint threshold", ref _gComplaintThreshold, 1.0f, 15.0f, "0.0");
        }
    }
}
