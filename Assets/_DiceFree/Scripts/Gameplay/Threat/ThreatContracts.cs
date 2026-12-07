using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceFree.Threat
{
    /// <summary>Server-assigned entity identity within a session, never a Unity instance ID.</summary>
    public readonly struct ThreatActorId : IEquatable<ThreatActorId>
    {
        public string Value { get; }
        public bool IsValid => !string.IsNullOrWhiteSpace(Value);
        public ThreatActorId(string value)
        { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Stable actor identity required."); Value = value; }
        public bool Equals(ThreatActorId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is ThreatActorId other && Equals(other);
        public override int GetHashCode() => Value == null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
        public override string ToString() => Value ?? "";
    }

    public readonly struct ThreatEncounterId : IEquatable<ThreatEncounterId>
    {
        public string Session { get; }
        public ThreatActorId Enemy { get; }
        public long Generation { get; }
        public ThreatEncounterId(string session, ThreatActorId enemy, long generation)
        {
            if (string.IsNullOrWhiteSpace(session) || !enemy.IsValid || generation < 1)
                throw new ArgumentException("Session, enemy and positive encounter generation required.");
            Session = session; Enemy = enemy; Generation = generation;
        }
        public bool Equals(ThreatEncounterId other) => Session == other.Session && Enemy.Equals(other.Enemy) && Generation == other.Generation;
        public override bool Equals(object obj) => obj is ThreatEncounterId other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Session, Enemy, Generation);
    }

    public enum ThreatCategory { Damage, TimedControl, Displacement, Healing, ShieldApplication, Authored }
    public enum ThreatContributionKind { Generated, NumericalTaunt }

    /// <summary>One deduplicated resolved outcome, not a cast request or client-supplied command.</summary>
    public readonly struct ThreatContribution
    {
        public ThreatEncounterId Encounter { get; }
        public ThreatActorId Source { get; }
        public string CauseId { get; }
        public ThreatCategory Category { get; }
        public ThreatContributionKind Kind { get; }
        public double Amount { get; }
        public double FlatBonus { get; }
        public double FractionBonus { get; }
        private ThreatContribution(ThreatEncounterId encounter, ThreatActorId source, string cause,
            ThreatCategory category, ThreatContributionKind kind, double amount, double flat, double fraction)
        {
            if (!source.IsValid || string.IsNullOrWhiteSpace(cause)) throw new ArgumentException("Source and causal outcome identity required.");
            ThreatNumbers.Nonnegative(amount); ThreatNumbers.Nonnegative(flat); ThreatNumbers.Nonnegative(fraction);
            if (!Enum.IsDefined(typeof(ThreatCategory), category)) throw new ArgumentException("Unknown category.");
            Encounter = encounter; Source = source; CauseId = cause; Category = category;
            Kind = kind; Amount = amount; FlatBonus = flat; FractionBonus = fraction;
        }
        public static ThreatContribution Generated(ThreatEncounterId encounter, ThreatActorId source, string cause,
            ThreatCategory category, double resolvedThreat) =>
            new(encounter, source, cause, category, ThreatContributionKind.Generated, resolvedThreat, 0, 0);
        public static ThreatContribution Taunt(ThreatEncounterId encounter, ThreatActorId source, string cause,
            double flat, double fraction) =>
            new(encounter, source, cause, ThreatCategory.Authored, ThreatContributionKind.NumericalTaunt, 0, flat, fraction);
    }

    public sealed class ResolvedThreatAction
    {
        public Guid Id { get; }
        public long Tick { get; }
        public double ResolvedAt { get; }
        public IReadOnlyList<ThreatContribution> Contributions { get; }
        public ResolvedThreatAction(Guid id, long tick, double resolvedAt, IEnumerable<ThreatContribution> contributions)
        {
            if (id == Guid.Empty || tick < 0) throw new ArgumentException("Authoritative resolution identity/tick required.");
            ThreatNumbers.Nonnegative(resolvedAt);
            var copy = contributions?.ToArray() ?? throw new ArgumentNullException(nameof(contributions));
            if (copy.Length == 0) throw new ArgumentException("At least one resolved contribution required.");
            Id = id; Tick = tick; ResolvedAt = resolvedAt; Contributions = Array.AsReadOnly(copy);
        }
    }

    public readonly struct ThreatEntrySnapshot
    {
        public ThreatActorId Actor { get; }
        public double Value { get; }
        public bool HasInactivityTimer { get; }
        public double InactivitySince { get; }
        public ThreatEntrySnapshot(ThreatActorId actor, double value, bool hasTimer, double since)
        {
            if (!actor.IsValid) throw new ArgumentException("Actor required.");
            ThreatNumbers.Nonnegative(value); ThreatNumbers.Nonnegative(since);
            Actor = actor; Value = value; HasInactivityTimer = hasTimer; InactivitySince = since;
        }
    }
    /// <summary>Frozen read model. It contains no primary target, fixate or forced-target state.</summary>
    public sealed class ThreatSnapshot
    {
        public ThreatEncounterId Encounter { get; }
        public long Sequence { get; }
        public IReadOnlyList<ThreatEntrySnapshot> Entries { get; }
        public ThreatSnapshot(ThreatEncounterId encounter, long sequence, IEnumerable<ThreatEntrySnapshot> entries)
        {
            if (string.IsNullOrWhiteSpace(encounter.Session) || !encounter.Enemy.IsValid || encounter.Generation < 1)
                throw new ArgumentException("Valid encounter identity required.");
            if (sequence < 0) throw new ArgumentOutOfRangeException(nameof(sequence));
            Encounter = encounter; Sequence = sequence;
            var copy = entries?.ToArray() ?? throw new ArgumentNullException(nameof(entries));
            if (copy.Any(e => !e.Actor.IsValid) || copy.Select(e => e.Actor).Distinct().Count() != copy.Length)
                throw new ArgumentException("Snapshot identities must be valid and unique.");
            Entries = Array.AsReadOnly(copy);
        }
    }
    public readonly struct ThreatTrace
    {
        public ThreatContribution Contribution { get; }
        public double Before { get; }
        public double After { get; }
        public double Delta => After - Before;
        public ThreatTrace(ThreatContribution contribution, double before, double after)
        { Contribution = contribution; Before = before; After = after; }
    }
    public sealed class ThreatCommit
    {
        public Guid ActionId { get; }
        public long Sequence { get; }
        public bool Duplicate { get; }
        public IReadOnlyList<ThreatEncounterId> ChangedEnemies { get; }
        public IReadOnlyList<ThreatTrace> Trace { get; }
        internal ThreatCommit(Guid action, long sequence, bool duplicate, IEnumerable<ThreatEncounterId> enemies, IEnumerable<ThreatTrace> trace)
        { ActionId = action; Sequence = sequence; Duplicate = duplicate; ChangedEnemies = Array.AsReadOnly(enemies.ToArray()); Trace = Array.AsReadOnly(trace.ToArray()); }
    }
    public static class ThreatNumbers
    {
        public static double Nonnegative(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Threat values must be finite and nonnegative.");
            return value;
        }
        public static double Add(double left, double right) => Nonnegative(Nonnegative(left) + Nonnegative(right));
        public static double TauntTotal(double highest, double current, double flat, double fraction)
        {
            Nonnegative(highest); Nonnegative(current); Nonnegative(flat); Nonnegative(fraction);
            double basis = Math.Max(highest, current);
            return Add(Add(basis, flat), Nonnegative(basis * fraction));
        }
    }
}
