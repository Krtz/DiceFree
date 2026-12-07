using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DiceFree.Threat;

public static class ThreatFoundationValidation
{
    static int checks;
    static readonly ThreatActorId Tank = new("fixture.tank"), Dps = new("fixture.dps");
    static void Check(bool value, string label) { checks++; if (!value) throw new Exception(label); }
    static void Close(double actual, double expected, string label) => Check(Math.Abs(actual - expected) <= Math.Max(1, Math.Abs(expected)) * 1e-10, label);
    static void Reject(Action action, string label)
    { bool rejected = false; try { action(); } catch (ArgumentException) { rejected = true; } catch (InvalidOperationException) { rejected = true; } Check(rejected, label); }
    static ResolvedThreatAction Action(double time, params ThreatContribution[] parts) => new(Guid.NewGuid(), (long)time, time, parts);
    static ThreatContribution Add(ThreatEncounterId e, ThreatActorId actor, double amount, string cause = null) =>
        ThreatContribution.Generated(e, actor, cause ?? Guid.NewGuid().ToString("N"), ThreatCategory.Damage, amount);
    static double Value(ThreatAuthority store, ThreatEncounterId e, ThreatActorId actor) => store.Snapshot(e).Entries.FirstOrDefault(x => x.Actor.Equals(actor)).Value;
    static (ThreatAuthority store, ThreatEncounterId enemy) Seed()
    {
        var store = new ThreatAuthority("fixture.session", () => true); var enemy = store.OpenEnemy(new ThreatActorId("fixture.enemy"));
        store.Resolve(Action(0, Add(enemy, Tank, 10000), Add(enemy, Dps, 20000))); return (store, enemy);
    }
    public static string Run()
    {
        checks = 0;
        // F01: authority can be revoked; replicas expose only frozen read models.
        bool host = true; var guarded = new ThreatAuthority("guarded", () => host);
        var guardedEnemy = guarded.OpenEnemy(new ThreatActorId("enemy"));
        guarded.Resolve(Action(0, Add(guardedEnemy, Tank, 1))); host = false;
        Reject(() => guarded.Resolve(Action(1, Add(guardedEnemy, Tank, 100))), "client-side writes rejected");
        Reject(() => guarded.OpenEnemy(new ThreatActorId("other")), "client cannot create authoritative table");
        Reject(() => guarded.ResetEnemy(guardedEnemy), "client cannot reset table"); Close(Value(guarded, guardedEnemy, Tank), 1, "authority rejection leaves state intact");
        host = true;
        bool threadRejected = Task.Run(() => { try { guarded.Resolve(Action(1, Add(guardedEnemy, Tank, 5))); return false; } catch (InvalidOperationException) { return true; } }).GetAwaiter().GetResult();
        Check(threadRejected, "simulation-thread ordering enforced");
        var snapshot = guarded.Snapshot(guardedEnemy); var replica = new ThreatReplica("guarded");
        Check(replica.Accept(snapshot), "initial read snapshot accepted");
        Check(!replica.Accept(snapshot), "duplicate snapshot rejected");
        Check(!new ThreatReplica("other-session").Accept(snapshot), "cross-session snapshot rejected");
        bool immutable = false; try { ((IList<ThreatEntrySnapshot>)snapshot.Entries)[0] = new ThreatEntrySnapshot(Dps, 999, true, 0); } catch (NotSupportedException) { immutable = true; }
        Check(immutable, "snapshot entries immutable");
        guarded.Resolve(Action(2, Add(guardedEnemy, Tank, 2))); Close(snapshot.Entries[0].Value, 1, "snapshot not live mutable state");
        Check(replica.Accept(guarded.Snapshot(guardedEnemy)), "new authoritative snapshot accepted");

        // F02: same-tick order follows resolution, with no tank/category priority.
        var first = Seed(); var reverse = Seed();
        first.store.Resolve(Action(1, ThreatContribution.Taunt(first.enemy, Tank, "taunt", 2500, .1)));
        first.store.Resolve(Action(1, Add(first.enemy, Dps, 10000)));
        reverse.store.Resolve(Action(1, Add(reverse.enemy, Dps, 10000)));
        reverse.store.Resolve(Action(1, ThreatContribution.Taunt(reverse.enemy, Tank, "taunt", 2500, .1)));
        Close(Value(first.store, first.enemy, Tank), 24500, "taunt-before-damage sequence");
        Close(Value(reverse.store, reverse.enemy, Tank), 35500, "damage-before-taunt sequence");

        // F03: callback order inside an action cannot move damage before catch-up.
        var composite = Seed(); var otherEnemy = composite.store.OpenEnemy(new ThreatActorId("fixture.other"));
        var action = Action(10, Add(composite.enemy, Tank, 4000, "strike"),
            ThreatContribution.Generated(composite.enemy, Tank, "suppression", ThreatCategory.TimedControl, 1080),
            ThreatContribution.Taunt(composite.enemy, Tank, "catch-up", 2500, .1), Add(otherEnemy, Dps, 12));
        var commit = composite.store.Resolve(action);
        Close(Value(composite.store, composite.enemy, Tank), 29580, "atomic composite total");
        Check(commit.ChangedEnemies.Count == 2 && commit.ChangedEnemies.Distinct().Count() == 2, "one notification per changed enemy");
        Check(commit.Trace[0].Contribution.Kind == ThreatContributionKind.NumericalTaunt, "trace catches up first");
        Check(commit.Sequence == 2, "server assigns resolution sequence");
        Close(Value(composite.store, otherEnemy, Dps), 12, "all enemies visible after commit");

        // F04: action replay and causal replay through a different legacy wrapper.
        Check(composite.store.Resolve(action).Duplicate, "same action replay ignored");
        var wrapper = Action(11, Add(composite.enemy, Tank, 4000, "strike"));
        var replay = composite.store.Resolve(wrapper);
        Check(replay.Duplicate && replay.ChangedEnemies.Count == 0, "causal duplicate in new wrapper ignored");
        Check(composite.store.Resolve(new ResolvedThreatAction(wrapper.Id, 11, 11,
            new[] { Add(composite.enemy, Tank, 999, "late-part-of-replayed-wrapper") })).Duplicate, "resolved wrapper cannot acquire later partial outcomes");
        Close(Value(composite.store, composite.enemy, Tank), 29580, "replay does not generate threat");
        composite.store.Resolve(Action(12, Add(composite.enemy, Tank, 7, "dot-tick-1")));
        composite.store.Resolve(Action(13, Add(composite.enemy, Tank, 7, "dot-tick-2")));
        Close(Value(composite.store, composite.enemy, Tank), 29594, "delayed ticks are distinct resolutions");
        Check(composite.store.Resolve(action).Duplicate, "old duplicate after later actions is safe");

        // F05: fractional accounting and fail-atomic cross-enemy overflow.
        var precision = new ThreatAuthority("precision", () => true); var enemy = precision.OpenEnemy(new ThreatActorId("enemy"));
        var actors = new[] { Tank, Dps, new ThreatActorId("fixture.healer") };
        precision.Resolve(Action(1, actors.Select(a => Add(enemy, a, 500d / 3)).ToArray()));
        Close(precision.Snapshot(enemy).Entries.Sum(e => e.Value), 500, "fractional shares conserved");
        Check(precision.Snapshot(enemy).Entries.All(e => e.Value != Math.Truncate(e.Value)), "no contribution integer rounding");
        foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, -1d })
        { Reject(() => Add(enemy, Tank, invalid), "invalid generation rejected"); Reject(() => ThreatContribution.Taunt(enemy, Tank, "invalid", invalid, 0), "invalid taunt rejected"); }
        var huge = precision.OpenEnemy(new ThreatActorId("huge")); precision.Resolve(Action(2, Add(huge, Tank, double.MaxValue)));
        var beforeSequence = precision.Sequence; var before = Value(precision, enemy, Tank);
        Reject(() => precision.Resolve(Action(3, Add(enemy, Tank, 100, "rollback-me"), Add(huge, Tank, double.MaxValue))), "overflow rejects entire multi-enemy transaction");
        Close(Value(precision, enemy, Tank), before, "no partially committed first enemy");
        Check(precision.Sequence == beforeSequence, "failed transaction has no sequence mutation");
        precision.Resolve(Action(3, Add(enemy, Tank, 100, "rollback-me"))); Close(Value(precision, enemy, Tank), before + 100, "failed action did not consume causal identity");
        Reject(() => precision.Resolve(Action(2, Add(enemy, Tank, 1))), "new out-of-order outcome rejected");

        // Positive numerical catch-up resets inactivity, zero catch-up/zero generation do not.
        var timer = Seed(); timer.store.Resolve(Action(20, ThreatContribution.Taunt(timer.enemy, Tank, "positive", 2500, .1)));
        Close(timer.store.Snapshot(timer.enemy).Entries.Single(e => e.Actor.Equals(Tank)).InactivitySince, 20, "positive catch-up refreshes inactivity");
        timer.store.Resolve(Action(30, ThreatContribution.Taunt(timer.enemy, Tank, "zero", 0, 0), Add(timer.enemy, Tank, 0)));
        Close(timer.store.Snapshot(timer.enemy).Entries.Single(e => e.Actor.Equals(Tank)).InactivitySince, 20, "zero contributions preserve timer");
        timer.store.Resolve(Action(31, Add(timer.enemy, Tank, 1)));
        Close(timer.store.Snapshot(timer.enemy).Entries.Single(e => e.Actor.Equals(Tank)).InactivitySince, 31, "positive generation refreshes inactivity");
        var reset = guarded.ResetEnemy(guardedEnemy); Check(replica.Accept(guarded.Snapshot(reset)), "new encounter generation accepted");
        Check(!replica.Accept(snapshot), "old encounter cannot overwrite reset snapshot");
        Reject(() => guarded.Resolve(Action(32, Add(guardedEnemy, Tank, 100))), "stale encounter outcome rejected");
        Check(guarded.Snapshot(reset).Entries.Count == 0, "reset preserves no stale entries");
        Reject(() => guarded.Resolve(Action(33, ThreatContribution.Taunt(reset, Tank, "one", 1, 0), ThreatContribution.Taunt(reset, Dps, "two", 1, 0))), "unresolved multiple-taunt policy not invented");
        Check(guarded.Snapshot(reset).Entries.Count == 0, "ambiguous action has no partial state");
        return $"PASS: {checks} foundation assertions. F01 authority/read-model unit boundary, F02 order, F03 atomic composition, F04 causal deduplication, F05 precision/rollback; positive-taunt inactivity, stale encounters and simulation-thread guards. Network proof is separate.";
    }
}
