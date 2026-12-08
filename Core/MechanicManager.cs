using System;
using System.Collections.Generic;
using KerbalNonsense.Configuration;
using KerbalNonsense.Mechanics;
using KerbalNonsense.UI;
using UnityEngine;

namespace KerbalNonsense.Core
{
    /// <summary>
    /// Owns every mechanic. It is deliberately a plain singleton rather than a
    /// DontDestroyOnLoad object: KSP destroys scene objects, and the addon tells
    /// this manager when a new scene is ready.
    /// </summary>
    internal sealed class MechanicManager
    {
        private static MechanicManager _instance;

        public static MechanicManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new MechanicManager();
                }

                return _instance;
            }
        }

        private readonly List<NonsenseMechanic> _mechanics = new List<NonsenseMechanic>();
        private readonly HashSet<string> _loggedErrors = new HashSet<string>();
        private NonsenseConfig _config;
        private bool _initialized;
        private bool _sceneActive;
        private int _sceneGeneration;

        public IList<NonsenseMechanic> Mechanics
        {
            get { return _mechanics; }
        }

        public NonsenseConfig Config
        {
            get { return _config; }
        }

        public bool WindowOpen { get; set; }

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _config = new NonsenseConfig();
            _config.Load();

            _mechanics.Clear();
            CreateMechanics();

            NonsenseContext context = new NonsenseContext(_config, this);
            for (int i = 0; i < _mechanics.Count; i++)
            {
                NonsenseMechanic mechanic = _mechanics[i];
                try
                {
                    mechanic.Initialize(context);
                    mechanic.Load(_config.GetMechanicNode(mechanic.Id));
                }
                catch (Exception exception)
                {
                    LogOnce(mechanic.Id + ".Initialize", exception);
                }
            }

            _config.ApplyRuntime();
            _initialized = true;
            NonsenseLog.Info("Initialized " + _mechanics.Count + " mechanics.");
        }

        /// <summary>
        /// Starts a scene and returns a generation token. The token lets an old
        /// scene's addon notice that it is being destroyed after a newer scene has
        /// already started, so it does not tear down the new scene's mechanics.
        /// </summary>
        public int OnSceneStarted(GameScenes scene)
        {
            Initialize();

            DeactivateAll();
            NonsenseNotifications.Clear();

            _sceneActive = true;
            _sceneGeneration++;

            for (int i = 0; i < _mechanics.Count; i++)
            {
                NonsenseMechanic mechanic = _mechanics[i];
                CallSceneStarted(mechanic, scene);
                if (mechanic.Enabled)
                {
                    CallActivate(mechanic);
                }
            }

            return _sceneGeneration;
        }

        public void OnSceneEnding(GameScenes scene, int generation)
        {
            if (!_initialized || generation != _sceneGeneration)
            {
                return;
            }

            DeactivateAll();

            for (int i = 0; i < _mechanics.Count; i++)
            {
                CallSceneEnding(_mechanics[i], scene);
            }

            _sceneActive = false;
            NonsenseNotifications.Clear();
            Save();
        }

        public void Update()
        {
            if (!_initialized)
            {
                return;
            }

            NonsenseNotifications.Update();

            if (Input.GetKeyDown(KeyCode.F10) && GUIUtility.keyboardControl == 0)
            {
                ToggleWindow();
            }

            for (int i = 0; i < _mechanics.Count; i++)
            {
                NonsenseMechanic mechanic = _mechanics[i];
                if (mechanic.IsActive)
                {
                    CallUpdate(mechanic);
                }
            }
        }

        public void FixedUpdate()
        {
            if (!_initialized || !_sceneActive)
            {
                return;
            }

            for (int i = 0; i < _mechanics.Count; i++)
            {
                NonsenseMechanic mechanic = _mechanics[i];
                if (mechanic.IsActive)
                {
                    CallFixedUpdate(mechanic);
                }
            }
        }

        public void OnGUI()
        {
            if (!_initialized)
            {
                return;
            }

            NonsenseUI.Draw(this);

            for (int i = 0; i < _mechanics.Count; i++)
            {
                NonsenseMechanic mechanic = _mechanics[i];
                if (mechanic.IsActive && mechanic.HasOverlay)
                {
                    CallOverlay(mechanic);
                }
            }
        }

        public void ToggleWindow()
        {
            WindowOpen = !WindowOpen;
            if (!WindowOpen)
            {
                Save();
            }
        }

        public void SetEnabled(NonsenseMechanic mechanic, bool enabled)
        {
            if (mechanic == null || mechanic.Enabled == enabled)
            {
                return;
            }

            mechanic.Enabled = enabled;
            if (_sceneActive)
            {
                if (enabled)
                {
                    CallActivate(mechanic);
                }
                else
                {
                    CallDeactivate(mechanic);
                }
            }

            Save();
        }

        public void ApplyPreset(NonsensePreset preset)
        {
            for (int i = 0; i < _mechanics.Count; i++)
            {
                try
                {
                    _mechanics[i].ApplyPreset(preset);
                }
                catch (Exception exception)
                {
                    LogOnce(_mechanics[i].Id + ".ApplyPreset", exception);
                }
            }

            _config.LastPreset = preset.ToString();
            ReapplyActivation();
            Save();
        }

        public void Save()
        {
            if (_config != null)
            {
                _config.Save(_mechanics);
            }
        }

        private void CreateMechanics()
        {
            _mechanics.Add(new KrakenBlessingMechanic());
            _mechanics.Add(new OrbitalFlatulenceMechanic());
            _mechanics.Add(new EngineIndigestionMechanic());
            _mechanics.Add(new StageFrightMechanic());
            _mechanics.Add(new ParachuteAnxietyMechanic());
            _mechanics.Add(new FuelGnomesMechanic());
            _mechanics.Add(new ReactionWheelTantrumMechanic());
            _mechanics.Add(new SASSkepticismMechanic());
            _mechanics.Add(new RCSGremlinsMechanic());
            _mechanics.Add(new DockingClaustrophobiaMechanic());
            _mechanics.Add(new WeightOfRegretMechanic());
            _mechanics.Add(new JointAnxietyMechanic());
            _mechanics.Add(new ThermalNonsenseMechanic());
            _mechanics.Add(new SolarPanelStageFrightMechanic());
            _mechanics.Add(new AntennaParanoiaMechanic());
            _mechanics.Add(new KerbalChatterMechanic());
            _mechanics.Add(new EVAWobbleMechanic());
            _mechanics.Add(new FundsNonsenseMechanic());
            _mechanics.Add(new ReputationNonsenseMechanic());
            _mechanics.Add(new MarketingDepartmentMechanic());
        }

        private void ReapplyActivation()
        {
            if (!_sceneActive)
            {
                return;
            }

            for (int i = 0; i < _mechanics.Count; i++)
            {
                NonsenseMechanic mechanic = _mechanics[i];
                if (mechanic.Enabled)
                {
                    CallActivate(mechanic);
                }
                else
                {
                    CallDeactivate(mechanic);
                }
            }
        }

        private void DeactivateAll()
        {
            for (int i = 0; i < _mechanics.Count; i++)
            {
                CallDeactivate(_mechanics[i]);
            }
        }

        private void CallActivate(NonsenseMechanic mechanic)
        {
            try
            {
                mechanic.Activate();
            }
            catch (Exception exception)
            {
                LogOnce(mechanic.Id + ".Activate", exception);
            }
        }

        private void CallDeactivate(NonsenseMechanic mechanic)
        {
            try
            {
                mechanic.Deactivate();
            }
            catch (Exception exception)
            {
                LogOnce(mechanic.Id + ".Deactivate", exception);
            }
        }

        private void CallSceneStarted(NonsenseMechanic mechanic, GameScenes scene)
        {
            try
            {
                mechanic.SceneStarted(scene);
            }
            catch (Exception exception)
            {
                LogOnce(mechanic.Id + ".SceneStarted", exception);
            }
        }

        private void CallSceneEnding(NonsenseMechanic mechanic, GameScenes scene)
        {
            try
            {
                mechanic.SceneEnding(scene);
            }
            catch (Exception exception)
            {
                LogOnce(mechanic.Id + ".SceneEnding", exception);
            }
        }

        private void CallUpdate(NonsenseMechanic mechanic)
        {
            try
            {
                mechanic.Update();
            }
            catch (Exception exception)
            {
                LogOnce(mechanic.Id + ".Update", exception);
            }
        }

        private void CallFixedUpdate(NonsenseMechanic mechanic)
        {
            try
            {
                mechanic.FixedUpdate();
            }
            catch (Exception exception)
            {
                LogOnce(mechanic.Id + ".FixedUpdate", exception);
            }
        }

        private void CallOverlay(NonsenseMechanic mechanic)
        {
            try
            {
                mechanic.DrawOverlay();
            }
            catch (Exception exception)
            {
                LogOnce(mechanic.Id + ".DrawOverlay", exception);
            }
        }

        private void LogOnce(string key, Exception exception)
        {
            if (_loggedErrors.Add(key))
            {
                NonsenseLog.Exception(key, exception);
            }
        }
    }
}
