using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using KerbalNonsense.Core;

namespace KerbalNonsense.Configuration
{
    /// <summary>
    /// Persistent mod settings. The file lives in
    /// GameData/KerbalNonsense/PluginData/KerbalNonsense.cfg and nowhere else.
    /// Missing keys fall back to per-mechanic defaults, so old configs keep working.
    /// </summary>
    internal sealed class NonsenseConfig
    {
        public const int CurrentVersion = 1;

        public bool NotificationsEnabled = true;
        public float NotificationDuration = 3.5f;
        public float NotificationMinInterval = 0.7f;
        public bool ShowAppLauncher = true;
        public string LastPreset = "Custom";

        private ConfigNode _root;

        public string FilePath { get; private set; }

        public NonsenseConfig()
        {
            FilePath = ResolveFilePath();
        }

        public void Load()
        {
            _root = null;

            try
            {
                if (File.Exists(FilePath))
                {
                    _root = ConfigNode.Load(FilePath);
                }
            }
            catch (Exception exception)
            {
                NonsenseLog.Exception("NonsenseConfig.Load", exception);
            }

            if (_root == null)
            {
                _root = new ConfigNode("KERBAL_NONSENSE");
            }

            ConfigNode global = _root.GetNode("global");
            NotificationsEnabled = GetBool(global, "notifications", true);
            NotificationDuration = GetFloat(global, "notificationDuration", 3.5f, 0.5f, 30.0f);
            NotificationMinInterval = GetFloat(global, "notificationMinInterval", 0.7f, 0.05f, 10.0f);
            ShowAppLauncher = GetBool(global, "showAppLauncher", true);
            LastPreset = GetString(global, "lastPreset", "Custom");

            ApplyRuntime();
        }

        public ConfigNode GetMechanicNode(string id)
        {
            if (_root == null)
            {
                return null;
            }

            ConfigNode mechanics = _root.GetNode("mechanics");
            return mechanics != null ? mechanics.GetNode(id) : null;
        }

        public void Save(IList<NonsenseMechanic> mechanics)
        {
            try
            {
                ConfigNode root = new ConfigNode("KERBAL_NONSENSE");
                root.AddValue("version", CurrentVersion);

                ConfigNode global = root.AddNode("global");
                global.AddValue("notifications", NotificationsEnabled);
                global.AddValue("notificationDuration", NotificationDuration);
                global.AddValue("notificationMinInterval", NotificationMinInterval);
                global.AddValue("showAppLauncher", ShowAppLauncher);
                global.AddValue("lastPreset", LastPreset ?? "Custom");

                ConfigNode mechanicsNode = root.AddNode("mechanics");
                if (mechanics != null)
                {
                    for (int i = 0; i < mechanics.Count; i++)
                    {
                        NonsenseMechanic mechanic = mechanics[i];
                        if (mechanic == null)
                        {
                            continue;
                        }

                        ConfigNode mechanicNode = mechanicsNode.AddNode(mechanic.Id);
                        mechanic.Save(mechanicNode);
                    }
                }

                string directory = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                if (!root.Save(FilePath, "Kerbal Nonsense settings"))
                {
                    NonsenseLog.Warn("Could not save settings to " + FilePath);
                }
            }
            catch (Exception exception)
            {
                NonsenseLog.Exception("NonsenseConfig.Save", exception);
            }
        }

        public void ApplyRuntime()
        {
            NonsenseNotifications.Configure(NotificationsEnabled, NotificationDuration, NotificationMinInterval);
        }

        private static string ResolveFilePath()
        {
            try
            {
                string assemblyPath = Assembly.GetExecutingAssembly().Location;
                if (!string.IsNullOrEmpty(assemblyPath))
                {
                    string assemblyDirectory = Path.GetDirectoryName(assemblyPath);
                    if (!string.IsNullOrEmpty(assemblyDirectory))
                    {
                        // Normal layout: GameData/KerbalNonsense/Plugins/KerbalNonsense.dll
                        // Also tolerate a DLL placed directly in GameData/KerbalNonsense.
                        string modDirectory = assemblyDirectory;
                        if (string.Equals(Path.GetFileName(assemblyDirectory), "Plugins", StringComparison.OrdinalIgnoreCase))
                        {
                            string parent = Path.GetDirectoryName(assemblyDirectory);
                            if (!string.IsNullOrEmpty(parent))
                            {
                                modDirectory = parent;
                            }
                        }

                        return Path.Combine(modDirectory, "PluginData", "KerbalNonsense.cfg");
                    }
                }
            }
            catch (Exception exception)
            {
                NonsenseLog.Exception("NonsenseConfig.ResolveFilePath", exception);
            }

            return Path.Combine(KSPUtil.ApplicationRootPath, "GameData", "KerbalNonsense", "PluginData", "KerbalNonsense.cfg");
        }

        private static bool GetBool(ConfigNode node, string key, bool defaultValue)
        {
            if (node == null)
            {
                return defaultValue;
            }

            bool value = false;
            return node.TryGetValue(key, ref value) ? value : defaultValue;
        }

        private static float GetFloat(ConfigNode node, string key, float defaultValue, float minimum, float maximum)
        {
            if (node == null)
            {
                return defaultValue;
            }

            float value = 0.0f;
            if (!node.TryGetValue(key, ref value) || float.IsNaN(value) || float.IsInfinity(value))
            {
                return defaultValue;
            }

            return (float)Math.Min(maximum, Math.Max(minimum, value));
        }

        private static string GetString(ConfigNode node, string key, string defaultValue)
        {
            if (node == null)
            {
                return defaultValue;
            }

            string value = null;
            return node.TryGetValue(key, ref value) && !string.IsNullOrEmpty(value) ? value : defaultValue;
        }
    }
}
