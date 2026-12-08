using System;
using System.Collections.Generic;
using UnityEngine;

namespace KerbalNonsense.Core
{
    /// <summary>
    /// Central notification queue. Mechanics never talk to ScreenMessages directly,
    /// which keeps the screen from being flooded when several things happen at once.
    /// </summary>
    internal static class NonsenseNotifications
    {
        private sealed class QueuedMessage
        {
            public string Text;
            public float Duration;
        }

        private static readonly Queue<QueuedMessage> Queue = new Queue<QueuedMessage>();
        private static bool _enabled = true;
        private static float _duration = 3.5f;
        private static float _minimumInterval = 0.7f;
        private static float _nextPostTime;

        public static void Configure(bool enabled, float duration, float minimumInterval)
        {
            _enabled = enabled;
            _duration = Mathf.Clamp(duration, 0.5f, 30.0f);
            _minimumInterval = Mathf.Clamp(minimumInterval, 0.05f, 10.0f);

            if (!_enabled)
            {
                Queue.Clear();
            }
        }

        public static void Post(string text)
        {
            Post(text, _duration);
        }

        public static void Post(string text, float duration)
        {
            if (!_enabled || string.IsNullOrEmpty(text))
            {
                return;
            }

            // Ten queued messages is already more than a player can read.
            while (Queue.Count >= 10)
            {
                Queue.Dequeue();
            }

            Queue.Enqueue(new QueuedMessage
            {
                Text = text,
                Duration = Mathf.Clamp(duration, 0.5f, 30.0f)
            });
        }

        public static void Update()
        {
            if (!_enabled)
            {
                Queue.Clear();
                return;
            }

            if (Queue.Count == 0)
            {
                return;
            }

            float now = Time.realtimeSinceStartup;
            if (now < _nextPostTime)
            {
                return;
            }

            QueuedMessage message = Queue.Dequeue();
            try
            {
                ScreenMessages.PostScreenMessage(message.Text, message.Duration, ScreenMessageStyle.UPPER_CENTER);
            }
            catch (Exception exception)
            {
                NonsenseLog.Exception("NotificationCenter.Update", exception);
            }

            _nextPostTime = now + _minimumInterval;
        }

        public static void Clear()
        {
            Queue.Clear();
            _nextPostTime = 0.0f;
        }
    }
}
