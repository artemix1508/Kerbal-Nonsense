using System;
using System.Collections.Generic;
using KerbalNonsense.Core;
using UnityEngine;

namespace KerbalNonsense.Utilities
{
    /// <summary>Shared, defensive helpers for mechanics. Nothing here changes game state by itself.</summary>
    internal static class VesselTools
    {
        public static bool IsFlightVessel(Vessel vessel)
        {
            return vessel != null
                && vessel.loaded
                && vessel.state == Vessel.State.ACTIVE
                && !vessel.packed
                && vessel.parts != null
                && vessel.parts.Count > 0;
        }

        public static bool IsInFlightSituation(Vessel vessel)
        {
            if (!IsFlightVessel(vessel))
            {
                return false;
            }

            switch (vessel.situation)
            {
                case Vessel.Situations.FLYING:
                case Vessel.Situations.SUB_ORBITAL:
                case Vessel.Situations.ORBITING:
                case Vessel.Situations.ESCAPING:
                case Vessel.Situations.DOCKED:
                    return true;
                default:
                    return false;
            }
        }

        public static List<Part> FindParts<T>(Vessel vessel) where T : PartModule
        {
            List<Part> result = new List<Part>();
            if (vessel == null || vessel.parts == null)
            {
                return result;
            }

            for (int i = 0; i < vessel.parts.Count; i++)
            {
                Part part = vessel.parts[i];
                if (part == null || part.FindModuleImplementing<T>() == null)
                {
                    continue;
                }

                result.Add(part);
            }

            return result;
        }

        public static Part RandomPart(Vessel vessel, Func<Part, bool> predicate)
        {
            if (vessel == null || vessel.parts == null)
            {
                return null;
            }

            List<Part> candidates = new List<Part>();
            for (int i = 0; i < vessel.parts.Count; i++)
            {
                Part part = vessel.parts[i];
                if (part != null && (predicate == null || predicate(part)))
                {
                    candidates.Add(part);
                }
            }

            return candidates.Count == 0 ? null : candidates[NonsenseRandom.Range(0, candidates.Count)];
        }

        /// <summary>Applies a one-shot velocity change to a single part, keeping the rest of the ship intact.</summary>
        public static void Impulse(Part part, Vector3d deltaV)
        {
            if (part == null)
            {
                return;
            }

            Part bodyPart = part.RigidBodyPart;
            double mass = bodyPart != null && bodyPart.physicsMass > 0.0
                ? bodyPart.physicsMass
                : part.physicsMass;

            if (mass <= 0.0)
            {
                mass = part.mass;
            }

            part.AddImpulse(deltaV * mass);
        }

        /// <summary>Applies a smooth velocity change to the whole vessel.</summary>
        public static void ImpulseVessel(Vessel vessel, Vector3d deltaV)
        {
            if (vessel == null)
            {
                return;
            }

            vessel.ChangeWorldVelocity(deltaV);
        }

        public static Vector3d RandomDirection()
        {
            Vector3d direction = new Vector3d(
                NonsenseRandom.Range(-1.0, 1.0),
                NonsenseRandom.Range(-1.0, 1.0),
                NonsenseRandom.Range(-1.0, 1.0));

            return direction.sqrMagnitude > 0.0001 ? direction.normalized : Vector3d.up;
        }

        public static string FormatFunds(double amount)
        {
            return amount.ToString("N0");
        }

        public static string ShortName(Part part)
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
    }
}
