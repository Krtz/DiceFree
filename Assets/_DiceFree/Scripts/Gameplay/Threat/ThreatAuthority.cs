using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceFree.Threat
{
    /// <summary>
    /// Authoritative resolved-event store. The host supplies authority and ordering;
    /// combat adapters supply final outcomes. No Unity, AI, transport or save dependency.
    /// </summary>
    public sealed class ThreatAuthority
    {
        private sealed class Entry
        {
            public double Value, Since;
            public bool HasTimer;
            public Entry Copy() => new() { Value = Value, Since = Since, HasTimer = HasTimer };
        }
        private sealed class Table
        {
            public ThreatEncounterId Id;
            public long Sequence;
            public readonly Dictionary<ThreatActorId, Entry> Entries = new();
            public readonly HashSet<string> Causes = new(StringComparer.Ordinal);
            public readonly HashSet<Guid> Actions = new();
        }
        private sealed class Pending
        {
            public Table Table;
            public double Highest;
            public bool Changed;
            public readonly Dictionary<ThreatActorId, Entry> Entries = new();
            public readonly HashSet<string> Causes = new(StringComparer.Ordinal);
            public readonly List<ThreatContribution> Contributions = new();
            public Entry Read(ThreatActorId source)
            {
                if (!Entries.TryGetValue(source, out var value))
                {
                    value = Table.Entries.TryGetValue(source, out var before) ? before.Copy() : new Entry();
                    Entries.Add(source, value);
                }
                return value;
            }
        }
        private readonly Func<bool> isAuthoritative;
        private readonly int simulationThread = Environment.CurrentManagedThreadId;
        private readonly Dictionary<ThreatActorId, Table> tables = new();
        private long sequence, lastTick;
        private double lastTime;
        public string Session { get; }
        public long Sequence => sequence;
        public ThreatAuthority(string session, Func<bool> isAuthoritative)
        {
            if (string.IsNullOrWhiteSpace(session)) throw new ArgumentException("Session identity required.");
            Session = session; this.isAuthoritative = isAuthoritative ?? throw new ArgumentNullException(nameof(isAuthoritative));
        }
        private void RequireAuthority()
        {
            if (!isAuthoritative()) throw new InvalidOperationException("Only the authoritative simulation may mutate threat.");
            if (Environment.CurrentManagedThreadId != simulationThread) throw new InvalidOperationException("Resolve threat on the owning simulation thread.");
        }
        public ThreatEncounterId OpenEnemy(ThreatActorId enemy)
        {
            RequireAuthority();
            if (!enemy.IsValid) throw new ArgumentException("Stable enemy identity required.");
            if (!tables.TryGetValue(enemy, out var table))
            { table = new Table { Id = new ThreatEncounterId(Session, enemy, 1) }; tables.Add(enemy, table); }
            return table.Id;
        }
        private Table Find(ThreatEncounterId encounter)
        {
            if (encounter.Session != Session || !tables.TryGetValue(encounter.Enemy, out var table) || !table.Id.Equals(encounter))
                throw new InvalidOperationException("Unknown or stale threat encounter.");
            return table;
        }
        /// <summary>Invalidates old resolution handles; lifecycle profiles decide when to call this.</summary>
        public ThreatEncounterId ResetEnemy(ThreatEncounterId encounter)
        {
            RequireAuthority(); var before = Find(encounter);
            var next = new Table { Id = new ThreatEncounterId(Session, encounter.Enemy, checked(encounter.Generation + 1)), Sequence = sequence };
            tables[encounter.Enemy] = next; return next.Id;
        }
        public ThreatSnapshot Snapshot(ThreatEncounterId encounter)
        {
            var table = Find(encounter);
            return new ThreatSnapshot(table.Id, table.Sequence, table.Entries.OrderBy(e => e.Key.Value, StringComparer.Ordinal)
                .Select(e => new ThreatEntrySnapshot(e.Key, e.Value.Value, e.Value.HasTimer, e.Value.Since)));
        }
        public void RemoveActor(ThreatActorId actor)
        {
            RequireAuthority();
            foreach(var table in tables.Values)
                if(table.Entries.Remove(actor)) table.Sequence=checked(++sequence);
        }
        public void CloseEnemy(ThreatEncounterId encounter)
        { RequireAuthority();Find(encounter);tables.Remove(encounter.Enemy); }
        public void Retain(ThreatEncounterId encounter,ThreatActorId actor,double fraction)
        {
            RequireAuthority(); ThreatNumbers.Nonnegative(fraction);
            if(fraction>1) throw new ArgumentOutOfRangeException(nameof(fraction));
            var table=Find(encounter);
            if(table.Entries.TryGetValue(actor,out var entry))
            { entry.Value*=fraction; table.Sequence=checked(++sequence); }
        }
        public ThreatCommit Resolve(ResolvedThreatAction action)
        {
            RequireAuthority();
            if (action == null) throw new ArgumentNullException(nameof(action));
            var work = new Dictionary<ThreatEncounterId, Pending>();
            // Validate and deduplicate the entire batch before changing any table.
            foreach (var contribution in action.Contributions)
            {
                var table = Find(contribution.Encounter);
                if (!contribution.Source.IsValid || string.IsNullOrWhiteSpace(contribution.CauseId))
                    throw new ArgumentException("A default/unidentified contribution is not a resolved outcome.");
                if (table.Actions.Contains(action.Id)) continue;
                if (!work.TryGetValue(table.Id, out var pending))
                {
                    pending = new Pending { Table = table, Highest = table.Entries.Count == 0 ? 0 : table.Entries.Values.Max(e => e.Value) };
                    work.Add(table.Id, pending);
                }
                if (table.Causes.Contains(contribution.CauseId) || !pending.Causes.Add(contribution.CauseId)) continue;
                pending.Contributions.Add(contribution);
            }
            if (work.Values.All(w => w.Contributions.Count == 0))
            {
                foreach (var pending in work.Values) pending.Table.Actions.Add(action.Id);
                return new ThreatCommit(action.Id, sequence, true, Array.Empty<ThreatEncounterId>(), Array.Empty<ThreatTrace>());
            }
            if (action.Tick < lastTick || action.ResolvedAt < lastTime)
                throw new InvalidOperationException("Resolve in authoritative execution order; delayed effects use their impact time.");
            var trace = new List<ThreatTrace>();
            foreach (var pending in work.Values)
            {
                var taunts = pending.Contributions.Where(c => c.Kind == ThreatContributionKind.NumericalTaunt).ToArray();
                if (taunts.Length > 1)
                    throw new InvalidOperationException("Multiple independent taunts on one enemy in a composite action require a separately approved ordering policy.");
                // Catch-up reads the pre-action table, regardless of callback/list order.
                foreach (var contribution in taunts.Concat(pending.Contributions.Where(c => c.Kind == ThreatContributionKind.Generated)))
                {
                    var entry = pending.Read(contribution.Source); double before = entry.Value;
                    double after = contribution.Kind == ThreatContributionKind.NumericalTaunt ?
                        ThreatNumbers.TauntTotal(pending.Highest, before, contribution.FlatBonus, contribution.FractionBonus) :
                        ThreatNumbers.Add(before, contribution.Amount);
                    entry.Value = after;
                    // Numerical catch-up is outside ordinary multipliers but still refreshes inactivity.
                    if (after > before) { entry.HasTimer = true; entry.Since = action.ResolvedAt; pending.Changed = true; }
                    if (contribution.Kind == ThreatContributionKind.NumericalTaunt && !pending.Table.Entries.ContainsKey(contribution.Source)) pending.Changed = true;
                    trace.Add(new ThreatTrace(contribution, before, after));
                }
            }
            long committedSequence = checked(sequence + 1);
            // No callbacks during commit. The returned unique changed-enemy list is
            // the notification boundary; consumers reevaluate after the whole action.
            foreach (var pending in work.Values)
            {
                foreach (var pair in pending.Entries)
                    if (pair.Value.Value > 0 || pending.Table.Entries.ContainsKey(pair.Key) ||
                        pending.Contributions.Any(c => c.Source.Equals(pair.Key) && c.Kind == ThreatContributionKind.NumericalTaunt))
                        pending.Table.Entries[pair.Key] = pair.Value;
                pending.Table.Causes.UnionWith(pending.Causes);
                pending.Table.Actions.Add(action.Id);
                if (pending.Changed) pending.Table.Sequence = committedSequence;
            }
            sequence = committedSequence; lastTick = action.Tick; lastTime = action.ResolvedAt;
            return new ThreatCommit(action.Id, sequence, false, work.Values.Where(w => w.Changed).Select(w => w.Table.Id), trace);
        }
    }

    /// <summary>Client presentation can receive frozen state, never resolve contributions.</summary>
    public sealed class ThreatReplica
    {
        private readonly Dictionary<ThreatActorId, ThreatSnapshot> tables = new();
        public string Session { get; }
        public ThreatReplica(string session)
        { if (string.IsNullOrWhiteSpace(session)) throw new ArgumentException("Session required."); Session = session; }
        public bool Accept(ThreatSnapshot snapshot)
        {
            if (snapshot == null || snapshot.Encounter.Session != Session) return false;
            if (tables.TryGetValue(snapshot.Encounter.Enemy, out var old) &&
                (snapshot.Encounter.Generation < old.Encounter.Generation ||
                 (snapshot.Encounter.Generation == old.Encounter.Generation && snapshot.Sequence <= old.Sequence))) return false;
            tables[snapshot.Encounter.Enemy] = snapshot; return true;
        }
        public ThreatSnapshot Read(ThreatActorId enemy) => tables.TryGetValue(enemy, out var value) ? value : null;
    }
}
