using System.Collections.Generic;
using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using UnityEngine;

namespace KerbalNonsense.UI
{
    /// <summary>IMGUI configuration window. Works at any resolution via a scroll view.</summary>
    internal static class NonsenseUI
    {
        private const int WindowId = 0x4B4E5345;
        private static readonly HashSet<string> Expanded = new HashSet<string>();
        private static Rect _rect;
        private static Vector2 _scroll;
        private static GUIStyle _wrapStyle;
        private static int _lastScreenWidth;
        private static int _lastScreenHeight;

        public static void Draw(MechanicManager manager)
        {
            if (manager == null || !manager.WindowOpen)
            {
                return;
            }

            EnsureRect();

            GUI.depth = 0;
            _rect = GUILayout.Window(
                WindowId,
                _rect,
                DrawWindow,
                "Kerbal Nonsense",
                GUILayout.Width(_rect.width),
                GUILayout.Height(_rect.height));

            _rect.x = Mathf.Clamp(_rect.x, 0.0f, Mathf.Max(0.0f, Screen.width - _rect.width));
            _rect.y = Mathf.Clamp(_rect.y, 0.0f, Mathf.Max(0.0f, Screen.height - _rect.height));
        }

        internal static void Slider(string label, ref float value, float minimum, float maximum, string format)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(200.0f));
            float newValue = GUILayout.HorizontalSlider(value, minimum, maximum, GUILayout.ExpandWidth(true));
            if (!Mathf.Approximately(newValue, value))
            {
                value = newValue;
            }

            GUILayout.Label(value.ToString(format), GUILayout.Width(60.0f));
            GUILayout.EndHorizontal();
        }

        internal static void IntSlider(string label, ref int value, int minimum, int maximum)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(200.0f));
            float newValue = GUILayout.HorizontalSlider(value, minimum, maximum, GUILayout.ExpandWidth(true));
            int rounded = Mathf.RoundToInt(newValue);
            if (rounded != value)
            {
                value = Mathf.Clamp(rounded, minimum, maximum);
            }

            GUILayout.Label(value.ToString(), GUILayout.Width(60.0f));
            GUILayout.EndHorizontal();
        }

        internal static void Toggle(string label, ref bool value)
        {
            bool newValue = GUILayout.Toggle(value, label);
            if (newValue != value)
            {
                value = newValue;
            }
        }

        internal static void WrappedLabel(string text)
        {
            GUILayout.Label(text, WrapStyle);
        }

        private static GUIStyle WrapStyle
        {
            get
            {
                if (_wrapStyle == null)
                {
                    _wrapStyle = new GUIStyle(GUI.skin.label);
                    _wrapStyle.wordWrap = true;
                }

                return _wrapStyle;
            }
        }

        private static void EnsureRect()
        {
            if (_lastScreenWidth != Screen.width || _lastScreenHeight != Screen.height || _rect.width < 1.0f)
            {
                _lastScreenWidth = Screen.width;
                _lastScreenHeight = Screen.height;

                float width = Mathf.Clamp(Screen.width - 120.0f, 460.0f, 780.0f);
                float height = Mathf.Clamp(Screen.height - 140.0f, 420.0f, 860.0f);
                _rect = new Rect(
                    Mathf.Max(20.0f, (Screen.width - width) * 0.5f),
                    Mathf.Max(20.0f, (Screen.height - height) * 0.5f),
                    width,
                    height);
            }
        }

        private static void DrawWindow(int id)
        {
            MechanicManager manager = MechanicManager.Instance;
            if (manager == null || manager.Config == null)
            {
                GUILayout.Label("Kerbal Nonsense is still loading...");
                GUI.DragWindow(new Rect(0.0f, 0.0f, 10000.0f, 22.0f));
                return;
            }

            GUILayout.BeginVertical();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Kerbal Nonsense", GUILayout.ExpandWidth(true));
            if (GUILayout.Button("X", GUILayout.Width(26.0f)))
            {
                manager.WindowOpen = false;
                manager.Save();
            }
            GUILayout.EndHorizontal();

            WrappedLabel("Twenty independently configurable ways to make a perfectly good space program behave badly.");
            GUILayout.Space(4.0f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Normal"))
            {
                manager.ApplyPreset(NonsensePreset.Normal);
            }

            if (GUILayout.Button("Mild Nonsense"))
            {
                manager.ApplyPreset(NonsensePreset.Mild);
            }

            if (GUILayout.Button("Maximum Nonsense"))
            {
                manager.ApplyPreset(NonsensePreset.Maximum);
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            bool notifications = manager.Config.NotificationsEnabled;
            bool newNotifications = GUILayout.Toggle(notifications, "Notifications", GUILayout.Width(120.0f));
            if (newNotifications != notifications)
            {
                manager.Config.NotificationsEnabled = newNotifications;
                manager.Config.ApplyRuntime();
            }

            GUILayout.Label("Duration", GUILayout.Width(60.0f));
            float duration = manager.Config.NotificationDuration;
            float newDuration = GUILayout.HorizontalSlider(duration, 1.0f, 10.0f, GUILayout.Width(120.0f));
            if (!Mathf.Approximately(newDuration, duration))
            {
                manager.Config.NotificationDuration = newDuration;
                manager.Config.ApplyRuntime();
            }

            GUILayout.Label(newDuration.ToString("0.0") + "s", GUILayout.Width(44.0f));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            bool showLauncher = manager.Config.ShowAppLauncher;
            bool newShowLauncher = GUILayout.Toggle(showLauncher, "App launcher button", GUILayout.Width(150.0f));
            if (newShowLauncher != showLauncher)
            {
                manager.Config.ShowAppLauncher = newShowLauncher;
                manager.Save();
            }

            GUILayout.Label("Last preset: " + manager.Config.LastPreset, GUILayout.Width(160.0f));
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Save", GUILayout.Width(70.0f)))
            {
                manager.Save();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(4.0f);
            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandHeight(true));

            for (int i = 0; i < manager.Mechanics.Count; i++)
            {
                DrawMechanic(manager, manager.Mechanics[i]);
            }

            GUILayout.EndScrollView();
            GUILayout.Space(2.0f);
            WrappedLabel("F10 toggles this window. The app launcher icon opens it too. Settings are saved when the window closes or a scene changes.");
            GUILayout.EndVertical();

            GUI.DragWindow(new Rect(0.0f, 0.0f, 10000.0f, 22.0f));
        }

        private static void DrawMechanic(MechanicManager manager, NonsenseMechanic mechanic)
        {
            if (mechanic == null)
            {
                return;
            }

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.BeginHorizontal();

            bool enabled = mechanic.Enabled;
            bool newEnabled = GUILayout.Toggle(enabled, "", GUILayout.Width(20.0f));
            if (newEnabled != enabled)
            {
                manager.SetEnabled(mechanic, newEnabled);
            }

            bool expanded = Expanded.Contains(mechanic.Id);
            string label = (expanded ? "\u25BC " : "\u25B6 ") + mechanic.DisplayName;
            if (GUILayout.Button(label, GUI.skin.label, GUILayout.ExpandWidth(true)))
            {
                if (expanded)
                {
                    Expanded.Remove(mechanic.Id);
                }
                else
                {
                    Expanded.Add(mechanic.Id);
                }
            }

            GUILayout.EndHorizontal();
            WrappedLabel(mechanic.Description);

            if (expanded)
            {
                GUILayout.Space(2.0f);
                GUILayout.BeginVertical(GUI.skin.box);
                mechanic.DrawSettings();
                GUILayout.EndVertical();
            }

            GUILayout.EndVertical();
            GUILayout.Space(2.0f);
        }
    }
}
