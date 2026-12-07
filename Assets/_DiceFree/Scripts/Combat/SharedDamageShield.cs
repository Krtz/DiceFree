using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace DiceFree.Combat
{
    /// <summary>A cast-owned capacity that multiple Health components can spend.</summary>
    public sealed class SharedDamageShield
    {
        private readonly float expires;
        private readonly string elementId;
        private float capacity;
        private bool applicationPublished;
        public float Remaining => Time.time < expires ? capacity : 0;
        public float DurationRemaining => Mathf.Max(0,expires-Time.time);

        public SharedDamageShield(float amount, float duration, ElementDefinition element)
        {
            capacity = Mathf.Max(0, amount);
            expires = Time.time + duration;
            elementId = element != null ? element.stableId : null;
        }

        public void Expire() => capacity = 0;
        // The cast reports once after attaching the complete recipient set. Later
        // membership changes, capacity consumption and expiry never mint threat.
        public void PublishApplication(CombatActor source, IEnumerable<CombatActor> recipients,
            float previousRemaining, bool allyCapable, string effectId, double? threatCoefficient = null)
        {
            if(threatCoefficient.HasValue) DiceFree.Threat.ThreatNumbers.Nonnegative(threatCoefficient.Value);
            if(applicationPublished) return;
            applicationPublished=true;
            if(source!=null) source.Health.PublishShield(new ResolvedShieldApplication(source,effectId,
                recipients.ToArray(),previousRemaining,Remaining,allyCapable,threatCoefficient));
        }

        internal static float CostPerDamage(string shieldElement, ElementDefinition incoming) =>
            string.IsNullOrEmpty(shieldElement) ? 1f : incoming != null && incoming.stableId == shieldElement ? .8f : 1.2f;

        internal float Absorb(float incoming, ElementDefinition element)
        {
            float cost = CostPerDamage(elementId, element);
            float blocked = Mathf.Min(incoming, Remaining / cost);
            capacity = Mathf.Max(0, capacity - blocked * cost);
            return incoming - blocked;
        }
    }
}
