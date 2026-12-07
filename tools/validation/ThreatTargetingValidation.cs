using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using DiceFree.Combat;
using DiceFree.Characters;
using DiceFree.AI;
using DiceFree.Threat;
using DiceFree.Quests;
using UnityEngine;
using Object=UnityEngine.Object;

public static class ThreatTargetingValidation
{
    static int checks;
    static readonly List<Object> owned=new();
    static readonly List<object> evidence=new();
    static void Check(bool value,string label){checks++;evidence.Add(new{label,passed=value});if(!value)throw new Exception(label);}
    static void Equal(double actual,double expected,string label){Check(Math.Abs(actual-expected)<=Math.Max(1,Math.Abs(expected))*1e-10,label+" actual="+actual+" expected="+expected);}
    static T Own<T>(T obj)where T:Object{owned.Add(obj);return obj;}
    static void Invoke(object obj,string method)=>obj.GetType().GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(obj,null);
    static void Field(object obj,string field,object value)=>obj.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(obj,value);
    static CombatActor Actor(string name,int faction,Vector3 position,bool enemy=false)
    {
        var tuning=Own(ScriptableObject.CreateInstance<CombatTuning>());tuning.regenerationPerVitality=tuning.healingDonePerSpirit=tuning.healingReceivedPerSpirit=0;
        var attack=Own(ScriptableObject.CreateInstance<AttackDefinition>());attack.stableId=name+".aa";attack.reach=2;
        var definition=Own(ScriptableObject.CreateInstance<ActorDefinition>());definition.stableId=name;definition.tuning=tuning;definition.basicAttack=attack;
        definition.baseAttributes=definition.growth=new AttributeValues(0);
        var go=Own(new GameObject(name));go.SetActive(false);go.transform.position=position;
        go.AddComponent<ActorStats>().Configure(definition,60);go.GetComponent<ActorStats>().SetEncounterMaximumHp(150000);
        go.AddComponent<Health>();go.AddComponent<UnityEngine.AI.NavMeshAgent>().enabled=false;go.AddComponent<TraversalMotor>();
        var actor=go.AddComponent<CombatActor>();actor.Configure(faction,.5f);go.AddComponent<CombatStatusController>();go.AddComponent<BasicAttack>();
        if(enemy)go.AddComponent<AggroBehaviour>();go.SetActive(true);
        if(enemy)actor.GetComponent<AggroBehaviour>().Configure(.01f,50);
        return actor;
    }
    public static string Run()
    {
        if(!Application.isPlaying)throw new Exception("Use isolated StartMenu Play Mode.");
        checks=0;evidence.Clear();string error=null;
        try{Rules();Runtime();}
        catch(Exception e){error=e.ToString();throw;}
        finally
        {
            foreach(var o in owned.AsEnumerable().Reverse())if(o!=null)Object.DestroyImmediate(o);owned.Clear();
            File.WriteAllText("T:/TEMP/DiceFree-Threat/2026-12-07-targeting/Output/targeting-tests.json",
                Newtonsoft.Json.JsonConvert.SerializeObject(new{passed=error==null,checks,error,evidence},Newtonsoft.Json.Formatting.Indented));
        }
        return "PASS: "+checks+" target-selection and normal AI integration assertions.";
    }
    static void Rules()
    {
        var a=new ThreatActorId("a");var b=new ThreatActorId("b");var c=new ThreatActorId("c");
        ThreatTargetCandidate A(double value=10000,bool valid=true,bool has=true,double distance=1)=>new(a,valid,has,value,distance);
        ThreatTargetCandidate B(double value,bool valid=true,bool has=true,double distance=1)=>new(b,valid,has,value,distance);
        bool Picks(ThreatActorId? current,ThreatActorId? wanted,params ThreatTargetCandidate[] candidates)=>Nullable.Equals(ThreatTargeting.Select(current,candidates,2),wanted);
        Check(Picks(a,a,A(),B(11000)),"T01 exact 110 percent does not switch");
        double above=BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(11000d)+1);
        Check(Picks(a,b,A(),B(above)),"T01 nearest representable value above threshold switches");
        Check(Picks(a,a,A(),B(13000,distance:3)),"T01 exact 130 percent does not switch");
        Check(Picks(a,b,A(),B(13001,distance:3)),"T01 outside reach above threshold switches");
        Check(Picks(a,b,A(),B(11001,distance:2)),"T03 inclusive effective reach");
        Check(Picks(a,c,A(),B(12000),new(c,true,true,13500,3)),"T02 highest qualifying challenger regardless of distance");
        Check(Picks(a,b,A(),B(11500),new(c,true,true,12900,3)),"T02 exclude numerically larger nonqualifier");
        Check(Picks(null,b,B(100,distance:1),new(c,true,true,100,2)),"T02 closest tie");
        Check(Picks(null,b,B(100),new(c,true,true,100,1)),"T02 stable identity tie");
        Check(Picks(a,b,A(valid:false),B(1)),"T05 invalid reference loses threshold protection");
        Check(Picks(null,b,A(0),B(1)),"T05 positive before zero");
        Check(Picks(null,a,A(0),B(0,has:false)),"T05 zero entry before no entry");
        Check(Picks(null,b,B(0,has:false)),"T05 engaged no-entry fallback");
        Check(Picks(null,null,A(valid:false)),"T05 no valid targets");
    }
    static void Runtime()
    {
        var tank=Actor("target.tank",0,new Vector3(0,0,2));var dps=Actor("target.dps",0,new Vector3(1,0,2));
        var healer=Actor("target.healer",0,new Vector3(2,0,2));var enemy=Actor("target.enemy",1,Vector3.zero,true);
        foreach(var actor in new[]{tank,dps,healer})actor.gameObject.AddComponent<LocalPartyMember>().partyId="target.party";
        var ai=enemy.GetComponent<AggroBehaviour>();var brain=ai.SharedThreat;var basic=enemy.GetComponent<BasicAttack>();
        enemy.Health.ApplyPacket(tank,new DamageResult{mitigated=10000});
        Equal(brain.ValueFor(tank),10000,"real damage, no extra seed on positive opening");
        Check(brain.Primary==tank && basic.Target==tank,"real AI adopts primary after committed damage");
        enemy.Health.ApplyPacket(dps,new DamageResult{mitigated=9000});
        Check(brain.Primary==tank,"latest damage does not automatically steal aggro");
        enemy.Health.ApplyPacket(dps,new DamageResult{mitigated=2001});
        Check(brain.Primary==dps,"qualifying ordinary challenger switches immediately");
        enemy.Health.ApplyPacket(healer,new DamageResult{mitigated=1});
        Check(brain.Primary==dps,"tiny recent attacker does not replace primary");
        tank.Health.SetEncounterHp(149000);tank.Health.HealFrom(healer.Stats,1000);
        Equal(brain.ValueFor(healer),501,"real party support adds heal threat to engaged enemy");
        tank.Health.AddTemporaryShield("test.aegis",1000,8,caster:healer,allyCapable:true);
        Equal(brain.ValueFor(healer),751,"real shield support uses same table");
        double leading=brain.ValueFor(dps);
        Check(ai.TryChallenge(tank,2,43),"existing Challenge enters shared store");
        Check(brain.Primary==tank && brain.ForcedActive,"successful taunt owns primary");
        Check(brain.ValueFor(tank)>leading+43,"independent suppression threat included");
        enemy.Health.ApplyPacket(dps,new DamageResult{mitigated=20000});
        Check(brain.Primary==tank,"forced taunt precedes larger numerical threat");
        tank.Health.Invulnerable=true;brain.Reevaluate();Check(brain.Primary==tank,"invulnerability is not untargetability");tank.Health.Invulnerable=false;
        tank.Conceal(1);Check(!brain.ForcedActive && brain.Primary==dps,"invalid concealed taunter terminates force immediately");
        double retained=brain.ValueFor(tank);tank.Reveal();Equal(brain.ValueFor(tank),retained,"reveal retains stored threat");
        double prior=brain.ValueFor(dps);dps.Conceal(.05f);
        Equal(brain.ValueFor(dps),prior*(double).05f,"historical float-authored reduction applied once in shared store");
        Check(brain.Primary!=dps,"conditional invalidity excludes concealed actor");dps.Reveal();
        dps.Health.ApplyPacket(enemy,new DamageResult{mitigated=200000});
        Equal(brain.ValueFor(dps),0,"death removes personal threat");dps.Health.Restore();
        Equal(brain.ValueFor(dps),0,"resurrection restores no old threat");
        var immune=Actor("target.boss",1,new Vector3(10,0,0),true);immune.Stats.Definition.tags=new[]{"boss"};
        var bossAI=immune.GetComponent<AggroBehaviour>();immune.Health.ApplyPacket(dps,new DamageResult{mitigated=1000});
        Check(bossAI.TryChallenge(tank,2,43),"immune target accepts numerical catchup");
        Equal(bossAI.SharedThreat.ValueFor(tank),1043,"immune numerical catchup is unmultiplied");
        Check(!bossAI.SharedThreat.ForcedActive,"immune boss has no forced taunt");
        var reference=Actor("target.reference",1,new Vector3(20,0,0),true);var refAI=reference.GetComponent<AggroBehaviour>();
        reference.Health.ApplyPacket(tank,new DamageResult{mitigated=10000});reference.Health.ApplyPacket(dps,new DamageResult{mitigated=9000});
        var refBrain=refAI.SharedThreat;refBrain.SetFixate(dps,10);
        Check(refBrain.Primary==dps,"ordinary scripted fixate precedes numbers");
        Field(refBrain,"fixateUntil",Time.time-1);Invoke(refBrain,"Update");
        Check(refBrain.Primary==tank && reference.GetComponent<BasicAttack>().Target==tank,"T08 fixate expiry restores valid pre-fixate reference and publishes final target");
        tank.transform.position=new Vector3(100,0,0);brain.Reevaluate();
        Check(brain.Primary!=tank && !ai.Returning,"escaped current retargets in-boundary alternative");tank.transform.position=new Vector3(0,0,2);
        // No incoming action: movement alone changes the threshold at the periodic update.
        var spatial=Actor("target.spatial",1,new Vector3(0,0,10),true);var spatialAI=spatial.GetComponent<AggroBehaviour>();
        spatial.Health.ApplyPacket(tank,new DamageResult{mitigated=10000});spatial.Health.ApplyPacket(dps,new DamageResult{mitigated=12000});
        Check(spatialAI.SharedThreat.Primary==tank,"outside reach 120 percent not enough");
        dps.transform.position=new Vector3(0,0,11);Field(spatialAI.SharedThreat,"nextSpatial",Time.time-1);Invoke(spatialAI.SharedThreat,"Update");
        Check(spatialAI.SharedThreat.Primary==dps,"T03 periodic movement into reach switches without new threat");
        enemy.Health.SetEncounterHp(100);Invoke(ai,"ReturnHome");Invoke(ai,"Update");
        Check(enemy.Health.Current<enemy.Health.Maximum,"return home does not instantly refill ordinary HP");
        Check(brain.Snapshot.Entries.Count==0,"reset clears shared entries");
        enemy.transform.position=new Vector3(3,0,0);Invoke(ai,"ReturnHome");enemy.Health.ApplyPacket(tank,new DamageResult{mitigated=1});
        Check(!ai.Returning && brain.Primary==tank,"valid hostile outcome freshly reengages ordinary reset");enemy.transform.position=Vector3.zero;
        var bossRegion=Own(new GameObject("boss.reset.region"));
        ThreatSpaces.Register(bossRegion,"ShamanDungeon",new Bounds(immune.transform.position,new Vector3(2,20,2)));
        try
        {
            immune.Health.SetEncounterHp(100);Invoke(bossAI,"ReturnHome");
            Check(immune.Health.Current==immune.Health.Maximum && immune.Health.Invulnerable,"instanced boss reset restores HP and blocks damage");
            Invoke(bossAI,"Update");Check(!immune.Health.Invulnerable && !bossAI.Returning,"owned reset immunity released on completion");
        }
        finally{ThreatSpaces.Unregister(bossRegion);}
        var composite=Actor("target.composite",1,new Vector3(5,0,0),true);var compBrain=composite.GetComponent<AggroBehaviour>().SharedThreat;
        composite.Health.Invulnerable=true;composite.Health.ApplyPacket(tank,new DamageResult{mitigated=100});
        Equal(compBrain.ValueFor(tank),1,"valid immune opening seeds one threat");
        compBrain.Clear();int notifications=0;compBrain.TargetChanged+=_=>notifications++;
        ResolvedControl control=default;composite.Effects.ControlResolved+=value=>control=value;
        using(WorldThreatSimulation.BeginResolvedAction())
        {
            composite.Health.ApplyPacket(tank,new DamageResult{mitigated=100});
            composite.Effects.TryApplyStun(2,true,tank);
            Equal(compBrain.ValueFor(tank),0,"composite world generation remains staged");
        }
        Equal(compBrain.ValueFor(tank),900d*(control.After-control.Before),"zero damage plus positive CC does not add an extra opening seed");
        Check(notifications==1,"one primary notification after composite world commit");
        var owner=Actor("target.summon-owner",0,new Vector3(30,0,2));var image=Actor("target.image",0,new Vector3(30,0,1));
        image.gameObject.AddComponent<DefeatReporter>().SetCreditOwner(owner);
        var pack=Actor("target.pack",1,new Vector3(30,0,0),true);var packBrain=pack.GetComponent<AggroBehaviour>().SharedThreat;
        pack.Health.ApplyPacket(image,new DamageResult{mitigated=100});
        Equal(packBrain.ValueFor(owner),0,"independent image damage does not credit owner threat");
        image.Health.ApplyPacket(pack,new DamageResult{mitigated=200000});
        Check(packBrain.Primary==owner,"image death selects eligible engaged owner instead of losing combat");
        Equal(packBrain.ValueFor(owner),1,"owner receives only fallback seed, not vanished image total");
        var victim=Actor("target.lethal-composite",1,new Vector3(31,0,0),true);
        using(WorldThreatSimulation.BeginResolvedAction())victim.Health.ApplyPacket(owner,new DamageResult{mitigated=200000});
        Check(!victim.Alive && victim.GetComponent<AggroBehaviour>().SharedThreat.Snapshot.Entries.Count==0,"lethal scoped hit safely discards its reset encounter handle");
        using(WorldThreatSimulation.BeginResolvedAction())
        {
            pack.Health.ApplyPacket(owner,new DamageResult{mitigated=100});
            owner.Health.ApplyPacket(pack,new DamageResult{mitigated=200000});
        }
        Equal(packBrain.ValueFor(owner),0,"source death inside a composite cannot reintroduce cleared threat");
        // Registered navigation bounds resolve actual position, not the persistent hero's owning scene.
        var regionA=Own(new GameObject("region.a"));var regionB=Own(new GameObject("region.b"));
        ThreatSpaces.Register(regionA,"world.A",new Bounds(Vector3.zero,new Vector3(40,20,40)));
        ThreatSpaces.Register(regionB,"world.B",new Bounds(new Vector3(100,0,0),new Vector3(40,20,40)));
        try{tank.transform.position=new Vector3(100,0,0);Check(ThreatSpaces.ContextOf(tank)=="world.B","persistent actor follows loaded navigation context");
            Check(!brain.AbsoluteValid(tank),"different world absolute invalidity");}
        finally{ThreatSpaces.Unregister(regionA);ThreatSpaces.Unregister(regionB);}
        Check(typeof(DiceFree.Briarback.BriarbackChieftainEncounter).GetFields(BindingFlags.NonPublic|BindingFlags.Instance)
            .All(f=>f.FieldType!=typeof(Dictionary<CombatActor,float>)),"Chieftain duplicate float table removed");
    }
}
