using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DiceFree.Combat;
using DiceFree.Characters;
using DiceFree.Threat;
using DiceFree.Quests;
using UnityEngine;
using Object = UnityEngine.Object;

public static class ThreatGenerationValidation
{
    [Serializable] public sealed class Case { public string name; public double actual, expected; public bool passed; }
    [Serializable] public sealed class Report { public bool passed; public string error; public int assertions; public List<Case> cases = new(); }
    static Report report;
    static readonly List<Object> owned = new();
    static void Check(bool value, string label) => Equal(value ? 1 : 0, 1, label);
    static void Equal(double actual, double expected, string label)
    {
        bool passed = Math.Abs(actual - expected) <= Math.Max(1, Math.Abs(expected)) * 1e-10;
        report.assertions++; report.cases.Add(new Case { name = label, actual = actual, expected = expected, passed = passed });
        if (!passed) throw new Exception(label + ": " + actual + " != " + expected);
    }
    static void Reject(Action action, string label)
    { bool rejected = false; try { action(); } catch (ArgumentException) { rejected = true; } Check(rejected, label); }
    static T Own<T>(T value) where T : Object { owned.Add(value); return value; }
    static ThreatSupportCandidate Candidate(ThreatEncounterId enemy, double source = 0, bool sourceLos = true,
        double recipient = 0, bool recipientLos = true, bool engaged = true) => new(enemy, engaged, source, sourceLos, recipient, recipientLos);
    static CombatActor Actor(string name, int faction)
    {
        var tuning = Own(ScriptableObject.CreateInstance<CombatTuning>());
        tuning.healingDonePerSpirit = tuning.healingReceivedPerSpirit = tuning.regenerationPerVitality = 0;
        var definition = Own(ScriptableObject.CreateInstance<ActorDefinition>());
        definition.stableId = name; definition.tuning = tuning; definition.baseAttributes = definition.growth = new AttributeValues(0);
        var go = Own(new GameObject(name)); go.SetActive(false);
        go.AddComponent<ActorStats>().Configure(definition, 60);
        go.GetComponent<ActorStats>().SetEncounterMaximumHp(150000);
        go.AddComponent<Health>(); go.AddComponent<UnityEngine.AI.NavMeshAgent>().enabled=false; go.AddComponent<TraversalMotor>();
        var actor = go.AddComponent<CombatActor>(); actor.Configure(faction, .5f);
        go.AddComponent<CombatStatusController>(); go.SetActive(true);
        return actor;
    }
    sealed class ManaBarrier : IManaDamageAbsorber
    {
        public float mana = 900;
        public float RedirectDamage(float amount) { float blocked = Math.Min(amount * .6f, mana / 1.5f); mana -= blocked * 1.5f; return amount - blocked; }
    }
    sealed class Redirect : IIncomingDamageRedirector { public float RedirectDamage(float amount) => amount * .5f; }
    sealed class Policy : IThreatGenerationPolicy
    {
        public ThreatEncounterId[] enemies;
        public bool eligible = true;
        public double multiplier = 1;
        public ThreatFactors Factors(CombatActor source, ThreatCategory category, string effect) => new(1, new[] { multiplier });
        public IEnumerable<ThreatSupportCandidate> SupportCandidates(CombatActor source, CombatActor recipient) =>
            enemies.Select(e => Candidate(e, engaged: eligible));
    }
    static void Redirectors(Health health, params IIncomingDamageRedirector[] values) =>
        typeof(Health).GetField("redirectors", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(health, values);
    static double Value(ThreatAuthority authority, ThreatEncounterId enemy, ThreatActorId source) =>
        authority.Snapshot(enemy).Entries.FirstOrDefault(e => e.Actor.Equals(source)).Value;

    public static string Run()
    {
        if (!Application.isPlaying) throw new Exception("Run in Play Mode from StartMenu; fixtures use no saved characters.");
        report = new Report();
        try
        {
            Formulas(); Runtime(); SupportWorld(); report.passed = true;
        }
        catch (Exception e) { report.error = e.ToString(); throw; }
        finally
        {
            foreach (var item in owned.AsEnumerable().Reverse()) if (item != null) Object.DestroyImmediate(item);
            owned.Clear();
            // JsonUtility omits nested generic data from ephemeral script assemblies.
            File.WriteAllText("T:/TEMP/DiceFree-Threat/2026-12-07-generation/Output/generation-tests.json",
                Newtonsoft.Json.JsonConvert.SerializeObject(report,Newtonsoft.Json.Formatting.Indented));
        }
        return "PASS: " + report.assertions + " generation formula and Unity combat integration assertions.";
    }
    static void Formulas()
    {
        Equal(ThreatGeneration.Damage(150, 250, 0), 400, "G01 mitigation is not threat");
        Equal(ThreatGeneration.Damage(0, 1000, 0), 1000, "G01 full absorption counts");
        Equal(ThreatGeneration.Damage(50, 100, 0), 150, "G02 HP loss already capped to remaining HP");
        Equal(ThreatGeneration.Damage(400, 0, 600), 1000, "G03 Mana absorption uses damage, not Mana spent");
        foreach (ThreatControl kind in Enum.GetValues(typeof(ThreatControl)))
        {
            double expected = kind == ThreatControl.Hard ? 2700 : kind == ThreatControl.ActionRestriction ? 1620 : kind == ThreatControl.MovementRestriction ? 1080 : 540;
            Equal(ThreatGeneration.Control(150000, 60, 0, 3, kind), expected, "G05 control " + kind);
        }
        Equal(ThreatGeneration.ControlBasis(100000, 60), 750, "G05 HP cap");
        Equal(ThreatGeneration.Control(150000, 60, 0, 1.5, ThreatControl.Hard), 1350, "G06 effective Tenacity duration");
        Equal(ThreatGeneration.Control(150000, 60, 3, 5, ThreatControl.Soft), 360, "G07 two added slow seconds");
        Equal(ThreatGeneration.Control(150000, 60, 3, 3, ThreatControl.MovementRestriction), 0, "G07 strength-only refresh zero");
        Equal(ThreatGeneration.Control(150000, 60, 3, 2, ThreatControl.Hard), 0, "G07 shorter replacement zero");
        Equal(ThreatGeneration.Control(150000, 60, 0, 5, ThreatControl.MovementRestriction) + ThreatGeneration.Control(150000, 60, 0, 3, ThreatControl.Hard), 4500, "G07 distinct root and stun");
        Equal(500 + ThreatGeneration.Displacement(150000, 60, true) + ThreatGeneration.Control(150000, 60, 0, 2, ThreatControl.Hard), 2750, "G08 damage plus displacement plus stun");
        Equal(ThreatGeneration.Displacement(150000, 60, false), 0, "G08 blocked displacement zero");
        Equal(ThreatGeneration.Control(150000, 60, 0, 1, ThreatControl.Hard, .2), 180, "G09 authored weight replaces default");
        Equal(new ThreatFactors(4, new[] { 2d }).Apply(1000), 8000, "G09 independent modifiers once");
        Equal(new ThreatFactors(4, new[] { 2d }).Apply(0), 0, "G18 zero-default basis stays zero");
        Equal(ThreatGeneration.Healing(1000, ThreatRecovery.Active), 500, "G10 active healing");
        Equal(ThreatGeneration.Healing(1000, ThreatRecovery.Potion), 200, "G10 potion healing");
        Equal(ThreatGeneration.Healing(1000, ThreatRecovery.Active, .75), 750, "authored healing coefficient replaces default");
        foreach (var kind in new[] { ThreatRecovery.Drain, ThreatRecovery.Passive, ThreatRecovery.Environment })
            Equal(ThreatGeneration.Healing(1000, kind), 0, "G10 excluded " + kind);
        Equal(ThreatGeneration.Shield(0, 5000, true), 1250, "G16 ally-capable self shield");
        Equal(ThreatGeneration.Shield(0, 5000, false), 0, "G16 self-only shield");
        Equal(ThreatGeneration.Shield(0, 5000, false, .1), 500, "authored shield coefficient replaces default");
        Equal(ThreatGeneration.Shield(3000, 5000, true), 500, "G16 new replacement capacity only");
        Equal(ThreatGeneration.Shield(5000, 5000, true), 0, "G16 duration refresh zero");
        Equal(ThreatGeneration.Control(150000, 1, 0, 3, ThreatControl.Hard), 45, "G19 approved advancement cap reset");
        var source = new ThreatActorId("healer");
        var enemies = Enumerable.Range(1, 5).Select(i => new ThreatEncounterId("formula", new ThreatActorId("e" + i), 1)).ToArray();
        var four = ThreatGeneration.RouteSupport(source, "heal", ThreatCategory.Healing, 2000, enemies.Take(4).Select(e => Candidate(e)));
        Check(four.Count == 4 && four.All(c => c.Amount == 500), "G11 equal eligible shares");
        Equal(ThreatGeneration.RouteSupport(source, "none", ThreatCategory.Healing, 2000, new[] { Candidate(enemies[0], engaged: false) }).Count, 0, "G11 idle/reset/invalid party excluded");
        var a = ThreatGeneration.RouteSupport(source, "A", ThreatCategory.Healing, 2000, enemies.Take(2).Select(e => Candidate(e)));
        var b = ThreatGeneration.RouteSupport(source, "B", ThreatCategory.Healing, 1000, enemies.Skip(1).Take(2).Select(e => Candidate(e)));
        var summed = a.Concat(b).GroupBy(c => c.Encounter).ToDictionary(g => g.Key, g => g.Sum(c => c.Amount));
        Equal(summed[enemies[0]], 1000, "G12 first recipient budget"); Equal(summed[enemies[1]], 1500, "G12 overlapping budget"); Equal(summed[enemies[2]], 500, "G12 last recipient budget");
        Check(Candidate(enemies[0], 30, true, 50, false).Eligible, "G13 inclusive 30m");
        Check(!Candidate(enemies[0], 20, false, 40, true).Eligible, "G13 cannot combine range at one endpoint with LOS at another");
        Check(Candidate(enemies[0], 50, false, 10, true).Eligible, "G13 recipient can qualify distant source");
        var union = ThreatGeneration.RouteSupport(source, "shared", ThreatCategory.ShieldApplication, 1250, enemies.Concat(enemies).Select(e => Candidate(e)));
        Check(union.Count == 5 && union.All(c => c.Amount == 250), "G17 shared pool deduplicated union");
        double ticks = Enumerable.Range(0, 10).Sum(i => new ThreatFactors(1, new[] { i < 5 ? 1.5 : 1 }).Apply(1000));
        Equal(ticks, 12500, "G15 live modifiers per tick");
        foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, -1d })
            Reject(() => ThreatGeneration.Damage(invalid, 0, 0), "invalid resolved amount rejected");
    }
    static void Runtime()
    {
        var tank = Actor("generation.tank", 0); var healer = Actor("generation.healer", 0);
        var enemy = Actor("generation.enemy", 1); var other = Actor("generation.other", 1);
        var authority = new ThreatAuthority("unity-generation", () => true);
        var enemyId = authority.OpenEnemy(new ThreatActorId("enemy")); var otherId = authority.OpenEnemy(new ThreatActorId("other"));
        var tankId = new ThreatActorId("tank"); var healerId = new ThreatActorId("healer");
        var policy = new Policy { enemies = new[] { enemyId, otherId } };
        using var session = new CombatThreatSession(authority, policy, () => Time.frameCount, () => Time.realtimeSinceStartupAsDouble);
        session.Register(tank, tankId, false); session.Register(healer, healerId, false);
        session.Register(enemy, enemyId.Enemy, true); session.Register(other, otherId.Enemy, true);
        enemy.Health.AddTemporaryShield("ordinary", 250, 5);
        var hit = enemy.Health.ApplyPacket(tank, new DamageResult { raw = 1000, mitigated = 400 });
        Equal(hit.applied, 150, "runtime shield does not change HP formula"); Equal(hit.conventionalAbsorbed, 250, "runtime conventional provenance");
        Equal(Value(authority, enemyId, tankId), 400, "runtime HP plus shield credited once");
        Check(hit.resolutionId != Guid.Empty, "runtime causal packet identity");
        enemy.Health.Restore(); enemy.Health.AddTemporaryShield("a", 100, 5); enemy.Health.AddTemporaryShield("b", 200, 5);
        hit = enemy.Health.ApplyPacket(tank, new DamageResult { mitigated = 1000 });
        Equal(hit.conventionalAbsorbed, 300, "runtime multiple shields once");
        enemy.Health.Restore(); var mana = new ManaBarrier(); Redirectors(enemy.Health, mana);
        hit = enemy.Health.ApplyPacket(tank, new DamageResult { mitigated = 1000 });
        Equal(hit.manaAbsorbed, 600, "runtime actual Mana absorption"); Equal(mana.mana, 0, "runtime Mana efficiency unchanged"); Equal(hit.applied, 400, "runtime HP after Mana absorption");
        enemy.Health.Restore(); mana.mana = .75f;
        hit = enemy.Health.ApplyPacket(tank, new DamageResult { mitigated = 1000 });
        Equal(hit.manaAbsorbed, .5, "runtime insufficient Mana uses actual absorption"); Equal(hit.applied, 999.5, "runtime insufficient Mana HP");
        enemy.Health.Restore(); Redirectors(enemy.Health, new Redirect());
        double before = Value(authority, enemyId, tankId);
        hit = enemy.Health.ApplyPacket(tank, new DamageResult { mitigated = 1000 });
        Equal(hit.redirected, 500, "runtime redirection distinct from absorption"); Equal(hit.absorbed, 500, "legacy absorbed callback retained");
        Equal(Value(authority, enemyId, tankId) - before, 500, "runtime redirected part excluded from original target");
        Redirectors(enemy.Health); enemy.Health.Restore(); enemy.Health.SetEncounterHp(50); enemy.Health.AddTemporaryShield("overkill", 100, 5);
        before = Value(authority, enemyId, tankId); enemy.Health.ApplyPacket(tank, new DamageResult { mitigated = 1000 });
        Equal(Value(authority, enemyId, tankId) - before, 150, "runtime overkill excluded");
        enemy.Health.Restore(); before = Value(authority, enemyId, tankId); enemy.Health.Invulnerable = true;
        enemy.Health.ApplyPacket(tank, new DamageResult { mitigated = 1000 }); enemy.Health.Invulnerable = false;
        Equal(Value(authority, enemyId, tankId), before, "runtime immunity zero");
        tank.Health.SetEncounterHp(149000); tank.Health.HealFrom(healer.Stats, 4000);
        Equal(Value(authority, enemyId, healerId), 250, "runtime effective heal split enemy1"); Equal(Value(authority, otherId, healerId), 250, "runtime effective heal split enemy2");
        tank.Health.HealFrom(healer.Stats, 4000); Equal(Value(authority, enemyId, healerId), 250, "runtime overheal zero");
        tank.Health.SetEncounterHp(149000); tank.Health.HealAttributed(tank, 1000, ThreatRecovery.Potion);
        before = Value(authority, enemyId, tankId);
        tank.Health.SetEncounterHp(149000); tank.Health.HealAttributed(tank, 1000, ThreatRecovery.Drain);
        Equal(Value(authority, enemyId, tankId), before, "runtime drain zero");
        tank.Health.SetEncounterHp(149000); tank.Health.Heal(1000);
        Equal(Value(authority, enemyId, tankId), before, "runtime environmental healing zero");
        policy.eligible = false; tank.Health.SetEncounterHp(149000); tank.Health.HealFrom(healer.Stats, 1000);
        policy.eligible = true; Equal(Value(authority, enemyId, healerId), 250, "runtime discarded support not banked");
        tank.Health.AddTemporaryShield("aegis", 5000, 8, caster: healer, allyCapable: true);
        Equal(Value(authority, enemyId, healerId), 875, "runtime independent shield budget");
        tank.Health.AddTemporaryShield("aegis", 5000, 8, caster: healer, allyCapable: true);
        Equal(Value(authority, enemyId, healerId), 875, "runtime duration refresh zero");
        tank.Health.AddTemporaryShield("self", 5000, 8, caster: healer, allyCapable: false);
        Equal(Value(authority, enemyId, healerId), 875, "runtime exclusively self-only shield zero");
        var pool = new SharedDamageShield(5000, 8, null); tank.Health.AddSharedShield(pool); healer.Health.AddSharedShield(pool);
        pool.PublishApplication(healer, new[] { tank, healer }, 0, true, "shared");
        Equal(Value(authority, enemyId, healerId), 1500, "runtime shared capacity once across recipients");
        pool.PublishApplication(healer, new[] { tank, healer }, 0, true, "shared"); pool.Expire();
        Equal(Value(authority, enemyId, healerId), 1500, "runtime shared publication and expiry do not duplicate");
        enemy.Effects.ClearTransient(); enemy.Effects.ConfigureControl(.5f, false);
        ResolvedControl control=default;
        enemy.Effects.ControlResolved+=outcome=>control=outcome;
        before = Value(authority, enemyId, tankId); enemy.Effects.TryApplyStun(3, false, tank);
        Check(Math.Abs(control.After-1.5f)<.001,"runtime Tenacity resolves nominal 1.5s within float clock precision");
        Equal(Value(authority, enemyId, tankId) - before, 900d*(control.After-control.Before), "runtime Tenacity actual duration applied once");
        before = Value(authority, enemyId, tankId); enemy.Effects.TryApplyStun(2, false, healer);
        Equal(Value(authority, enemyId, healerId), 1500, "runtime shorter cross-caster stun no new duration");
        enemy.Effects.ConfigureControl(0, true); enemy.Effects.TryApplyStun(20, true, tank);
        Equal(Value(authority, enemyId, tankId), before, "runtime stun immunity zero");
        enemy.Effects.ClearTransient(); enemy.Effects.ConfigureControl(0, false);
        before = Value(authority, enemyId, tankId);
        enemy.Effects.ApplyMovementSpeedDebuff("same-slow",20,3,tank);
        Equal(Value(authority, enemyId, tankId)-before, 900d*(control.After-control.Before)*.2, "runtime slow uses approved soft category");
        enemy.Effects.ApplyMovementSpeedDebuff("same-slow",50,5,healer);
        Equal(Value(authority, enemyId, healerId)-1500, 900d*(control.After-control.Before)*.2, "runtime cross-caster slow extension only");
        before=Value(authority,enemyId,healerId);
        enemy.Effects.ApplyMovementSpeedDebuff("same-slow",60,5,healer);
        Equal(Value(authority,enemyId,healerId),before,"runtime strength-only slow upgrade zero");
        enemy.Effects.TryApplyStun(1,false,tank,.2);
        enemy.Effects.ClearTransient();
        before=Value(authority,enemyId,healerId);
        tank.Health.SetEncounterHp(149000);tank.Health.HealFrom(healer.Stats,1000,threatCoefficient:.75);
        Equal(Value(authority,enemyId,healerId)-before,375,"runtime healing coefficient override");
        before=Value(authority,enemyId,healerId);
        tank.Health.AddTemporaryShield("self-override",1000,8,caster:healer,threatCoefficient:.1);
        Equal(Value(authority,enemyId,healerId)-before,50,"runtime shield coefficient override");
        int commits = 0; session.Committed += c => { commits++; Check(c.ChangedEnemies.Count == 1, "runtime one enemy notification after composite"); };
        before = Value(authority, enemyId, tankId);
        using (session.BeginAction(Guid.NewGuid()))
        {
            enemy.Health.ApplyPacket(tank, new DamageResult { mitigated = 500 });
            enemy.Effects.TryApplyStun(2, false, tank);
            Equal(Value(authority, enemyId, tankId), before, "runtime complete action staged before commit");
        }
        Equal(Value(authority, enemyId, tankId) - before, 500+900d*(control.After-control.Before), "runtime damage plus CC atomic"); Equal(commits, 1, "runtime one composite commit");
        session.Dispose(); before = Value(authority, enemyId, tankId);
        enemy.Health.ApplyPacket(tank, new DamageResult { mitigated = 100 });
        Equal(Value(authority, enemyId, tankId), before, "runtime disposed adapter unsubscribed");
    }
    static void SupportWorld()
    {
        var source=Actor("support.cross-party-healer",0); var recipient=Actor("support.recipient",0);
        var member=Actor("support.recipient-member",0); var enemy=Actor("support.enemy",1);
        source.gameObject.AddComponent<LocalPartyMember>().partyId="party.B";
        recipient.gameObject.AddComponent<LocalPartyMember>().partyId="party.A";
        member.gameObject.AddComponent<LocalPartyMember>().partyId="party.A";
        var id=new ThreatEncounterId("support",new ThreatActorId("enemy"),1);
        var geometry=new PhysicsThreatSupportGeometry((a,b)=>Math.Max(0,Vector3.Distance(a.transform.position,b.transform.position)-a.Radius-b.Radius),
            a=>a.transform.position+Vector3.up*.8f,1<<9);
        enemy.transform.position=new Vector3(10000,0,0);
        recipient.transform.position=enemy.transform.position+Vector3.right*10;
        source.transform.position=enemy.transform.position+Vector3.right*50;
        var active=new ThreatSupportEncounter(enemy,id,new[]{member});
        bool Eligible(ThreatSupportEncounter frame, Func<CombatActor,string> context=null) =>
            ThreatSupportRouting.Candidates(source,recipient,new[]{frame},context??(_=>"world.instance"),geometry).Any(c=>c.Eligible);
        Physics.SyncTransforms();
        Check(Eligible(active),"approved cross-party support uses recipient party");
        Check(!Eligible(new ThreatSupportEncounter(enemy,id,new[]{source})),"caster party engagement alone does not qualify recipient");
        Check(!Eligible(new ThreatSupportEncounter(enemy,id,Array.Empty<CombatActor>())),"support cannot pull idle enemies");
        Check(!Eligible(new ThreatSupportEncounter(enemy,id,new[]{member},true)),"resetting encounter excluded");
        Check(!Eligible(active,a=>a==enemy?"another.instance":"world.instance"),"different enemy instance excluded");
        Check(!Eligible(active,a=>a==source?"another.world":"world.instance"),"source in another world excluded");
        var solo=Actor("support.solo",0);
        Check(ThreatSupportRouting.SameRecipientParty(solo,solo),"solo is its own party");
        Check(!ThreatSupportRouting.SameRecipientParty(solo,source),"friendly solo actors are not automatically a party");
        var wall=Own(GameObject.CreatePrimitive(PrimitiveType.Cube)); wall.layer=9;
        wall.transform.position=enemy.transform.position+new Vector3(5,.8f,0);wall.transform.localScale=new Vector3(1,4,8);
        Physics.SyncTransforms(); Check(!Eligible(active),"G14 closed world geometry blocks eligible recipient endpoint");
        wall.GetComponent<Collider>().enabled=false;Physics.SyncTransforms();
        Check(Eligible(active),"G14 open door does not block");
        wall.GetComponent<Collider>().enabled=true;wall.layer=10;Physics.SyncTransforms();
        Check(Eligible(active),"G14 actor collision layer does not block support LOS");
        wall.layer=0;Physics.SyncTransforms();Check(Eligible(active),"G14 decoration layer does not block support LOS");
        wall.layer=9;wall.transform.position=enemy.transform.position+new Vector3(7,.8f,0);
        source.transform.position=enemy.transform.position+Vector3.right*15;
        recipient.transform.position=enemy.transform.position+Vector3.right*40;Physics.SyncTransforms();
        Check(!Eligible(active),"G13 blocked near source cannot borrow distant recipient LOS");
        wall.GetComponent<Collider>().enabled=false;enemy.Configure(1,10);
        source.transform.position=enemy.transform.position+Vector3.right*60;
        recipient.transform.position=enemy.transform.position+Vector3.right*40.5f;Physics.SyncTransforms();
        Equal(geometry.BoundaryDistance(enemy,recipient),30,"G14 configured collision boundary, not center distance");
        Check(Eligible(active),"G13 inclusive boundary with large enemy");
        enemy.gameObject.SetActive(false); Check(!Eligible(active),"dead or inactive encounter excluded");
        enemy.gameObject.SetActive(true);
    }
}
