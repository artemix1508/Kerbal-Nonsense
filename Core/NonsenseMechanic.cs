using System;
using KerbalNonsense.Configuration;
using UnityEngine;

namespace KerbalNonsense.Core
{
    /// <summary>
    /// Base class for every mechanic. The manager owns the lifecycle:
    /// Initialize -> Load -> Activate (scene start / toggle on) -> Update/FixedUpdate
    /// -> Deactivate (toggle off / scene end) -> Save.
    /// </summary>
    internal abstract class NonsenseMechanic
    {
        protected NonsenseContext Context;

        public abstract string Id { get; }
        public abstract string DisplayName { get; }
        public abstract string Description { get; }

        public bool Enabled { get; set; }
        public bool IsActive { get; private set; }
        public virtual bool HasOverlay { get { return false; } }
        protected virtual bool DefaultEnabled { get { return false; } }

        public virtual void Initialize(NonsenseContext context)
        {
            Context = context;
        }

        public virtual void Load(ConfigNode node)
        {
            Enabled = GetBool(node, "enabled", DefaultEnabled);
        }

        public virtual void Save(ConfigNode node)
        {
            SetValue(node, "enabled", Enabled);
        }

        public void Activate()
        {
            if (IsActive || !Enabled)
            {
                return;
            }

            IsActive = true;
            OnEnable();
        }

        public void Deactivate()
        {
            if (!IsActive)
            {
                return;
            }

            IsActive = false;
            OnDisable();
        }

        public void SceneStarted(GameScenes scene)
        {
            OnSceneStarted(scene);
        }

        public void SceneEnding(GameScenes scene)
        {
            OnSceneEnding(scene);
        }

        public void Update()
        {
            OnUpdate();
        }

        public void FixedUpdate()
        {
            OnFixedUpdate();
        }

        public void DrawOverlay()
        {
            if (HasOverlay)
            {
                OnDrawOverlay();
            }
        }

        public abstract void DrawSettings();

        public void ApplyPreset(NonsensePreset preset)
        {
            switch (preset)
            {
                case NonsensePreset.Normal:
                    Enabled = false;
                    break;
                case NonsensePreset.Mild:
                    Enabled = MildEnabled;
                    break;
                case NonsensePreset.Maximum:
                    Enabled = true;
                    break;
                default:
                    return;
            }

            ApplyPresetSettings(preset);
        }

        protected virtual bool MildEnabled
        {
            get { return false; }
        }

        protected virtual void ApplyPresetSettings(NonsensePreset preset)
        {
        }

        protected virtual void OnEnable()
        {
        }

        protected virtual void OnDisable()
        {
        }

        protected virtual void OnSceneStarted(GameScenes scene)
        {
        }

        protected virtual void OnSceneEnding(GameScenes scene)
        {
        }

        protected virtual void OnUpdate()
        {
        }

        protected virtual void OnFixedUpdate()
        {
        }

        protected virtual void OnDrawOverlay()
        {
        }

        protected void Notify(string message)
        {
            NonsenseNotifications.Post(message);
        }

        protected void Notify(string message, float duration)
        {
            NonsenseNotifications.Post(message, duration);
        }

        protected void Guard(string where, Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                NonsenseLog.Exception(Id + "." + where, exception);
            }
        }

        protected static bool IsFlight
        {
            get { return HighLogic.LoadedSceneIsFlight; }
        }

        protected static Vessel ActiveVessel
        {
            get { return FlightGlobals.ActiveVessel; }
        }

        protected static bool IsUsableVessel(Vessel vessel)
        {
            return vessel != null
                && vessel.loaded
                && vessel.state == Vessel.State.ACTIVE
                && !vessel.packed
                && vessel.parts != null
                && vessel.parts.Count > 0;
        }

        protected static string PartName(Part part)
        {
            if (part == null)
            {
                return "a mysterious part";
            }

            if (part.partInfo != null && !string.IsNullOrEmpty(part.partInfo.title))
            {
                return part.partInfo.title;
            }

            return string.IsNullOrEmpty(part.name) ? "an unnamed part" : part.name;
        }

        protected static bool GetBool(ConfigNode node, string key, bool defaultValue)
        {
            if (node == null)
            {
                return defaultValue;
            }

            bool value = false;
            return node.TryGetValue(key, ref value) ? value : defaultValue;
        }

        protected static float GetFloat(ConfigNode node, string key, float defaultValue, float minimum, float maximum)
        {
            if (node == null)
            {
                return Mathf.Clamp(defaultValue, minimum, maximum);
            }

            float value = 0.0f;
            if (!node.TryGetValue(key, ref value) || float.IsNaN(value) || float.IsInfinity(value))
            {
                return Mathf.Clamp(defaultValue, minimum, maximum);
            }

            return Mathf.Clamp(value, minimum, maximum);
        }

        protected static int GetInt(ConfigNode node, string key, int defaultValue, int minimum, int maximum)
        {
            if (node == null)
            {
                return Mathf.Clamp(defaultValue, minimum, maximum);
            }

            int value = 0;
            if (!node.TryGetValue(key, ref value))
            {
                return Mathf.Clamp(defaultValue, minimum, maximum);
            }

            return Mathf.Clamp(value, minimum, maximum);
        }

        protected static string GetString(ConfigNode node, string key, string defaultValue)
        {
            if (node == null)
            {
                return defaultValue;
            }

            string value = null;
            return node.TryGetValue(key, ref value) && value != null ? value : defaultValue;
        }

        protected static void SetValue(ConfigNode node, string key, bool value)
        {
            if (node != null)
            {
                node.SetValue(key, value, true);
            }
        }

        protected static void SetValue(ConfigNode node, string key, float value)
        {
            if (node != null)
            {
                node.SetValue(key, value, true);
            }
        }

        protected static void SetValue(ConfigNode node, string key, int value)
        {
            if (node != null)
            {
                node.SetValue(key, value, true);
            }
        }

        protected static void SetValue(ConfigNode node, string key, string value)
        {
            if (node != null)
            {
                node.SetValue(key, value ?? string.Empty, true);
            }
        }
    }
}
