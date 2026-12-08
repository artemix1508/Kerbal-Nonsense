using System;
using KSP;
using KSP.UI.Screens;
using UnityEngine;

namespace KerbalNonsense.Core
{
    /// <summary>
    /// The only KSPAddon in the mod. It exists in every scene, tells the manager
    /// when a scene starts/ends, and drives Update/FixedUpdate/OnGUI.
    /// </summary>
    [KSPAddon(KSPAddon.Startup.EveryScene, false)]
    public sealed class KerbalNonsenseAddon : MonoBehaviour
    {
        private GameScenes _scene;
        private int _generation;
        private ApplicationLauncherButton _button;
        private Texture2D _icon;
        private bool _lastWindowOpen;

        private void Awake()
        {
            MechanicManager.Instance.Initialize();
        }

        private void Start()
        {
            _scene = HighLogic.LoadedScene;
            _generation = MechanicManager.Instance.OnSceneStarted(_scene);
            SyncLauncher();
        }

        private void Update()
        {
            MechanicManager.Instance.Update();
            SyncLauncher();
        }

        private void FixedUpdate()
        {
            MechanicManager.Instance.FixedUpdate();
        }

        private void OnGUI()
        {
            MechanicManager.Instance.OnGUI();
        }

        private void OnDestroy()
        {
            RemoveLauncher();

            if (_generation != 0)
            {
                MechanicManager.Instance.OnSceneEnding(_scene, _generation);
            }
        }

        private void OnApplicationQuit()
        {
            try
            {
                MechanicManager.Instance.Save();
            }
            catch (Exception exception)
            {
                NonsenseLog.Exception("OnApplicationQuit", exception);
            }
        }

        private void SyncLauncher()
        {
            MechanicManager manager = MechanicManager.Instance;
            if (manager == null || manager.Config == null)
            {
                return;
            }

            if (manager.Config.ShowAppLauncher)
            {
                if (_button == null)
                {
                    AddLauncher();
                }
            }
            else if (_button != null)
            {
                RemoveLauncher();
            }

            bool open = manager.WindowOpen;
            if (open != _lastWindowOpen)
            {
                if (_button != null)
                {
                    if (open)
                    {
                        _button.SetTrue(false);
                    }
                    else
                    {
                        _button.SetFalse(false);
                    }

                    _lastWindowOpen = open;
                }
            }
        }

        private void AddLauncher()
        {
            if (_button != null || ApplicationLauncher.Instance == null)
            {
                return;
            }

            try
            {
                _icon = CreateIcon();
                _button = ApplicationLauncher.Instance.AddModApplication(
                    OnLauncherTrue,
                    OnLauncherFalse,
                    null,
                    null,
                    null,
                    null,
                    ApplicationLauncher.AppScenes.ALWAYS,
                    _icon);
            }
            catch (Exception exception)
            {
                NonsenseLog.Exception("AddLauncher", exception);
                if (_icon != null)
                {
                    Destroy(_icon);
                    _icon = null;
                }
            }
        }

        private void RemoveLauncher()
        {
            try
            {
                if (_button != null && ApplicationLauncher.Instance != null)
                {
                    ApplicationLauncher.Instance.RemoveModApplication(_button);
                }
            }
            catch (Exception exception)
            {
                NonsenseLog.Exception("RemoveLauncher", exception);
            }

            _button = null;

            if (_icon != null)
            {
                Destroy(_icon);
                _icon = null;
            }
        }

        private void OnLauncherTrue()
        {
            MechanicManager.Instance.WindowOpen = true;
        }

        private void OnLauncherFalse()
        {
            MechanicManager.Instance.WindowOpen = false;
            MechanicManager.Instance.Save();
        }

        private static Texture2D CreateIcon()
        {
            Texture2D texture = new Texture2D(38, 38, TextureFormat.ARGB32, false);
            texture.name = "KerbalNonsenseIcon";

            for (int y = 0; y < texture.height; y++)
            {
                for (int x = 0; x < texture.width; x++)
                {
                    bool stripe = ((x + y) / 6) % 2 == 0;
                    texture.SetPixel(x, y, stripe ? new Color(0.95f, 0.75f, 0.05f) : new Color(0.10f, 0.10f, 0.10f));
                }
            }

            texture.Apply();
            return texture;
        }
    }
}
