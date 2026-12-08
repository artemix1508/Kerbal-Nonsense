using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using KerbalNonsense.Utilities;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>A solar panel briefly changes its mind about being deployed.</summary>
    internal sealed class SolarPanelStageFrightMechanic : NonsenseMechanic
    {
        private float _minInterval = 30.0f;
        private float _maxInterval = 70.0f;
        private float _duration = 5.0f;
        private float _timer;
        private float _endTime = -1.0f;
        private ModuleDeployableSolarPanel _panel;
        private ModuleDeployablePart.DeployState _originalState;

        public override string Id { get { return "solar_panel_stage_fright"; } }
        public override string DisplayName { get { return "Solar Panel Stage Fright"; } }
        public override string Description { get { return "A retractable solar panel temporarily folds or unfolds itself, then remembers what it was doing."; } }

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

            if (_panel != null && Time.time >= _endTime)
            {
                Restore();
            }

            _timer -= Time.deltaTime;
            if (_timer > 0.0f || _panel != null)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);
            Part part = VesselTools.RandomPart(vessel, candidate =>
            {
                ModuleDeployableSolarPanel candidatePanel = candidate.FindModuleImplementing<ModuleDeployableSolarPanel>();
                return candidatePanel != null
                    && candidatePanel.retractable
                    && (candidatePanel.deployState == ModuleDeployablePart.DeployState.EXTENDED
                        || candidatePanel.deployState == ModuleDeployablePart.DeployState.RETRACTED);
            });

            if (part == null)
            {
                return;
            }

            ModuleDeployableSolarPanel panel = part.FindModuleImplementing<ModuleDeployableSolarPanel>();
            if (panel == null)
            {
                return;
            }

            _panel = panel;
            _originalState = panel.deployState;

            if (_originalState == ModuleDeployablePart.DeployState.EXTENDED)
            {
                Guard("RetractPanel", panel.Retract);
            }
            else
            {
                Guard("ExtendPanel", panel.Extend);
            }

            _endTime = Time.time + _duration;
            Notify("A solar panel has stage fright.");
        }

        private void Restore()
        {
            if (_panel != null)
            {
                if (_originalState == ModuleDeployablePart.DeployState.EXTENDED)
                {
                    Guard("RestoreExtendPanel", _panel.Extend);
                }
                else if (_originalState == ModuleDeployablePart.DeployState.RETRACTED)
                {
                    Guard("RestoreRetractPanel", _panel.Retract);
                }

                _panel = null;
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
                _duration = 10.0f;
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
