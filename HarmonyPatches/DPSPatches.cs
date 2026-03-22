using System.Collections.Generic;
using UnityEngine;

namespace CKHud.HarmonyPatches {
    /// <summary>
    /// DPS Tracking for CK 1.2
    /// NOTE: In CK 1.2, DealDamageToEntity changed to a static method with 27+ params.
    /// Harmony patching via runtime-compiled mods appears to be non-functional.
    /// This is a placeholder - DPS tracking needs a different approach for CK 1.2.
    /// Possible solutions: ECS system query, damage number monitoring, or game update adding API.
    /// </summary>
    public class DPSPatches {
        public static List<(float time, int damage)> damageInstances = new List<(float, int)>();

        public static float smoothingCoefficient = 0.0f;
        public static float maxDPSHoldTime = 0.0f;

        public static int smoothedDPS = 0;
        public static int maxDPS = 0;
        public static float lastMaxDPSTime = -1.0f;

        /// <summary>
        /// Called externally to register damage (for future use when a working hook is found)
        /// </summary>
        public static void RegisterDamage(int damage) {
            if (damage > 0) {
                damageInstances.Add((Time.time, damage));
            }
        }

        public static int GetDPS(float timeFrame, float _smoothingCoefficient, float _maxDPSHoldTime) {
            smoothingCoefficient = _smoothingCoefficient;
            maxDPSHoldTime = _maxDPSHoldTime;
            
            while (damageInstances.Count > 0 && damageInstances[0].time < Time.time - timeFrame) {
                damageInstances.RemoveAt(0);
            }

            int sum = 0;
            foreach ((float time, int damage) damageInstance in damageInstances) {
                sum += damageInstance.damage;
            }
            int effectiveDPS = Mathf.FloorToInt(sum / timeFrame);
            
            if (effectiveDPS > 0) {
                lastMaxDPSTime = Time.time;
            }
            maxDPS = Mathf.FloorToInt(Mathf.Max(maxDPS, effectiveDPS));
            
            int smoothingStep = Mathf.FloorToInt(maxDPS * smoothingCoefficient * Time.deltaTime);
            smoothedDPS = Mathf.FloorToInt(Mathf.MoveTowards(smoothedDPS, effectiveDPS, smoothingStep));

            if (lastMaxDPSTime >= 0.0f && Time.time - lastMaxDPSTime > Mathf.Max(smoothingCoefficient, maxDPSHoldTime)) {
                lastMaxDPSTime = -1.0f;
                maxDPS = 0;
            }
            
            return smoothedDPS;
        }
    }
}
