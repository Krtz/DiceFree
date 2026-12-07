using System;
using System.Collections.Generic;
using System.Linq;
using DiceFree.Threat;

namespace DiceFree.Combat
{
    public readonly struct ResolvedHealing
    {
        public Guid Id { get; }
        public CombatActor Source { get; }
        public CombatActor Recipient { get; }
        public float Restored { get; }
        public ThreatRecovery Kind { get; }
        public string EffectId { get; }
        public double? AuthoredCoefficient { get; }
        public ResolvedHealing(CombatActor source, CombatActor recipient, float restored, ThreatRecovery kind, string effectId = null, double? authoredCoefficient = null)
        { Id = Guid.NewGuid(); Source = source; Recipient = recipient; Restored = restored; Kind = kind; EffectId = effectId; AuthoredCoefficient = authoredCoefficient; }
    }
    public sealed class ResolvedShieldApplication
    {
        public Guid Id { get; } = Guid.NewGuid();
        public CombatActor Source { get; }
        public string EffectId { get; }
        public IReadOnlyList<CombatActor> Recipients { get; }
        public float Before { get; }
        public float After { get; }
        public bool AllyCapable { get; }
        public double? AuthoredCoefficient { get; }
        public ResolvedShieldApplication(CombatActor source, string effect, IEnumerable<CombatActor> recipients,
            float before, float after, bool allyCapable, double? authoredCoefficient = null)
        {
            Source = source; EffectId = effect;
            Recipients = Array.AsReadOnly(recipients.Where(a => a != null).Distinct().ToArray());
            Before = before; After = after; AllyCapable = allyCapable; AuthoredCoefficient = authoredCoefficient;
        }
    }
    public readonly struct ResolvedControl
    {
        public Guid Id { get; }
        public CombatActor Source { get; }
        public CombatActor Target { get; }
        public string EffectId { get; }
        public ThreatControl Kind { get; }
        public float Before { get; }
        public float After { get; }
        public double? AuthoredWeight { get; }
        public ResolvedControl(CombatActor source, CombatActor target, string effect, ThreatControl kind, float before, float after, double? authoredWeight = null)
        { Id = Guid.NewGuid(); Source = source; Target = target; EffectId = effect; Kind = kind; Before = before; After = after; AuthoredWeight = authoredWeight; }
    }
}
