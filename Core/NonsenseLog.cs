using System;
using UnityEngine;

namespace KerbalNonsense.Core
{
    /// <summary>Small logging wrapper so every message is easy to find in KSP.log.</summary>
    internal static class NonsenseLog
    {
        private const string Prefix = "[KerbalNonsense] ";

        public static void Info(string message)
        {
            Debug.Log(Prefix + message);
        }

        public static void Warn(string message)
        {
            Debug.LogWarning(Prefix + message);
        }

        public static void Error(string message)
        {
            Debug.LogError(Prefix + message);
        }

        public static void Exception(string where, Exception exception)
        {
            Debug.LogError(Prefix + where + " failed: " + exception);
        }
    }
}
