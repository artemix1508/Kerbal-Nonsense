using KerbalNonsense.Configuration;
using KerbalNonsense.Core;
using KerbalNonsense.UI;
using UnityEngine;

namespace KerbalNonsense.Mechanics
{
    /// <summary>Occasionally the space program is interrupted by an advertisement, or a fake crash dialog.</summary>
    internal sealed class MarketingDepartmentMechanic : NonsenseMechanic
    {
        private static readonly string[] Advertisements =
        {
            "KerbCo(TM): Because gravity is optional.",
            "Buy more boosters. Boosters are always the answer.",
            "Visit the Mun! It is definitely not cheese.",
            "Now hiring: one brave kerbal. No experience required.",
            "Try Snacks(TM) - the only snack with a 40% chance of returning.",
            "Your rocket called. It wants a bigger budget.",
            "Limited offer: free struts with every purchase of more struts.",
            "Science! Now with 20% more questions.",
            "Ask about our new warranty. It covers everything except the rocket.",
            "The Kraken denies all allegations. Please buy a T-shirt."
        };

        private static GUIStyle _adStyle;

        private float _minInterval = 45.0f;
        private float _maxInterval = 100.0f;
        private float _adDuration = 8.0f;
        private float _fakeCrashChance = 0.05f;
        private float _timer;
        private float _adEndTime = -1.0f;
        private bool _adVisible;
        private bool _crashVisible;
        private string _currentAd = string.Empty;

        public override string Id { get { return "marketing_department"; } }
        public override string DisplayName { get { return "Marketing Department"; } }
        public override string Description { get { return "The space program occasionally advertises itself, or pretends to crash. Neither is real. Probably."; } }

        public override bool HasOverlay { get { return true; } }
        protected override bool MildEnabled { get { return true; } }

        protected override void OnEnable()
        {
            _timer = NonsenseRandom.Range(_minInterval * 0.5f, _maxInterval);
        }

        protected override void OnDisable()
        {
            HideAll();
        }

        protected override void OnSceneStarted(GameScenes scene)
        {
            HideAll();
            _timer = NonsenseRandom.Range(_minInterval * 0.5f, _maxInterval);
        }

        protected override void OnUpdate()
        {
            if (!HighLogic.LoadedSceneIsFlight && HighLogic.LoadedScene != GameScenes.SPACECENTER)
            {
                return;
            }

            if (_adVisible && Time.realtimeSinceStartup >= _adEndTime)
            {
                _adVisible = false;
            }

            if (_crashVisible)
            {
                return;
            }

            _timer -= Time.unscaledDeltaTime;
            if (_timer > 0.0f || _adVisible)
            {
                return;
            }

            _timer = NonsenseRandom.Range(_minInterval, _maxInterval);

            if (NonsenseRandom.Chance(_fakeCrashChance))
            {
                _crashVisible = true;
                _adVisible = false;
                return;
            }

            _currentAd = NonsenseRandom.Pick(Advertisements);
            _adVisible = true;
            _adEndTime = Time.realtimeSinceStartup + _adDuration;
        }

        protected override void OnDrawOverlay()
        {
            if (_crashVisible)
            {
                DrawFakeCrash();
                GUI.depth = 0;
                return;
            }

            if (_adVisible)
            {
                DrawAdvertisement();
                GUI.depth = 0;
            }
        }

        private void DrawAdvertisement()
        {
            float width = Mathf.Min(380.0f, Screen.width - 40.0f);
            float height = Mathf.Min(130.0f, Screen.height - 40.0f);
            Rect rect = new Rect(Screen.width - width - 20.0f, Screen.height - height - 20.0f, width, height);

            GUI.depth = 1;
            GUI.Box(rect, "Advertisement");

            GUI.Label(
                new Rect(rect.x + 10.0f, rect.y + 24.0f, rect.width - 20.0f, rect.height - 58.0f),
                _currentAd,
                AdStyle);

            if (GUI.Button(new Rect(rect.x + rect.width - 70.0f, rect.y + rect.height - 28.0f, 60.0f, 22.0f), "Close"))
            {
                _adVisible = false;
            }
        }

        private void DrawFakeCrash()
        {
            Color oldColor = GUI.color;
            GUI.depth = -10;
            GUI.color = new Color(0.0f, 0.0f, 0.0f, 0.70f);
            GUI.DrawTexture(new Rect(0.0f, 0.0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = oldColor;

            float width = Mathf.Min(560.0f, Screen.width - 60.0f);
            float height = Mathf.Min(230.0f, Screen.height - 60.0f);
            Rect rect = new Rect(
                (Screen.width - width) * 0.5f,
                (Screen.height - height) * 0.5f,
                width,
                height);

            GUI.Box(rect, "Kerbal Space Program");
            GUI.Label(
                new Rect(rect.x + 20.0f, rect.y + 30.0f, rect.width - 40.0f, 90.0f),
                "Kerbal Space Program has stopped working.\n\nA problem caused the program to stop working correctly. Kerbal Nonsense will now pretend to close the program.",
                AdStyle);

            if (GUI.Button(new Rect(rect.x + 20.0f, rect.y + rect.height - 40.0f, 150.0f, 26.0f), "Ignore and continue"))
            {
                _crashVisible = false;
            }

            if (GUI.Button(new Rect(rect.x + 180.0f, rect.y + rect.height - 40.0f, 150.0f, 26.0f), "Send fake report"))
            {
                _crashVisible = false;
                Notify("Fake crash report sent to the fake crash department.");
            }
        }

        private static GUIStyle AdStyle
        {
            get
            {
                if (_adStyle == null)
                {
                    _adStyle = new GUIStyle(GUI.skin.label);
                    _adStyle.wordWrap = true;
                    _adStyle.alignment = TextAnchor.UpperLeft;
                }

                return _adStyle;
            }
        }

        private void HideAll()
        {
            _adVisible = false;
            _crashVisible = false;
            _adEndTime = -1.0f;
        }

        public override void Load(ConfigNode node)
        {
            base.Load(node);
            _minInterval = GetFloat(node, "minInterval", 45.0f, 2.0f, 900.0f);
            _maxInterval = GetFloat(node, "maxInterval", 100.0f, _minInterval, 1200.0f);
            _adDuration = GetFloat(node, "adDuration", 8.0f, 1.0f, 60.0f);
            _fakeCrashChance = GetFloat(node, "fakeCrashChance", 0.05f, 0.0f, 1.0f);
        }

        public override void Save(ConfigNode node)
        {
            base.Save(node);
            SetValue(node, "minInterval", _minInterval);
            SetValue(node, "maxInterval", _maxInterval);
            SetValue(node, "adDuration", _adDuration);
            SetValue(node, "fakeCrashChance", _fakeCrashChance);
        }

        protected override void ApplyPresetSettings(NonsensePreset preset)
        {
            if (preset == NonsensePreset.Mild)
            {
                _fakeCrashChance = 0.0f;
                _minInterval = 70.0f;
                _maxInterval = 160.0f;
                _adDuration = 5.0f;
            }
            else if (preset == NonsensePreset.Maximum)
            {
                _fakeCrashChance = 0.18f;
                _minInterval = 10.0f;
                _maxInterval = 25.0f;
                _adDuration = 12.0f;
            }
        }

        public override void DrawSettings()
        {
            NonsenseUI.Slider("Minimum interval", ref _minInterval, 2.0f, 600.0f, "0");
            NonsenseUI.Slider("Maximum interval", ref _maxInterval, _minInterval, 1200.0f, "0");
            NonsenseUI.Slider("Advertisement duration (s)", ref _adDuration, 1.0f, 30.0f, "0.0");
            NonsenseUI.Slider("Chance of a fake crash", ref _fakeCrashChance, 0.0f, 0.50f, "0%");
        }
    }
}
