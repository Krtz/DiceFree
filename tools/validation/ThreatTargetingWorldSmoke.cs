using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using DiceFree.Combat;
using DiceFree.AI;
using DiceFree.Threat;
using DiceFree.Characters;
using UnityEngine;
using Object=UnityEngine.Object;

public static class ThreatTargetingWorldSmoke
{
    public static string Run()
    {
        if(!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="Cornberg" ||
            DiceFree.Persistence.EchoSaveLocation.TemporaryRootOverride==null)throw new Exception("Use isolated Cornberg Play Mode.");
        var checks=new List<object>();
        void Check(bool value,string label){checks.Add(new{label,passed=value});if(!value)throw new Exception(label);}
        var player=CombatActor.All.First(a=>a.Faction==0);player.GetComponent<BasicAttack>().Cancel();player.Health.Invulnerable=true;
        var go=new GameObject("Temporary shared-AI challenger");go.SetActive(false);
        go.AddComponent<ActorStats>().Configure(player.Stats.Definition,1);go.GetComponent<ActorStats>().SetEncounterMaximumHp(100000);
        go.AddComponent<Health>();go.AddComponent<UnityEngine.AI.NavMeshAgent>().enabled=false;go.AddComponent<TraversalMotor>();
        var dps=go.AddComponent<CombatActor>();dps.Configure(0,.5f);go.SetActive(true);string error=null;
        void Place(CombatActor enemy)
        {
            Check(player.Motor.TeleportAcrossMaps(enemy.transform.position+Vector3.right*2),"reachable authored combat location");
            dps.transform.position=enemy.transform.position+Vector3.right*2;
            Check(ThreatSpaces.ContextOf(player)==ThreatSpaces.ContextOf(enemy),"hero and enemy resolve same loaded navigation context");
        }
        try
        {
            var generic=Object.FindObjectsByType<AggroBehaviour>().Where(a=>a.isActiveAndEnabled &&
                a.GetComponent<CombatActor>().Faction==1 && a.GetComponent<DiceFree.Ironpine.IronpineWildlife>()==null)
                .OrderBy(a=>a.GetComponent<ActorStats>().Level).First();
            var actor=generic.GetComponent<CombatActor>();Place(actor);actor.Stats.SetEncounterMaximumHp(100000);actor.Health.Restore();
            generic.SharedThreat.Clear();generic.GetComponent<BasicAttack>().ReachOverride=100;
            actor.Health.ApplyPacket(player,new DamageResult{mitigated=10000});actor.Health.ApplyPacket(dps,new DamageResult{mitigated=9000});
            Check(generic.SharedThreat.Primary==player,"authored normal enemy holds below threshold");
            actor.Health.ApplyPacket(dps,new DamageResult{mitigated=2001});
            Check(generic.SharedThreat.Primary==dps,"authored normal enemy switches above threshold");
            var wildlife=Object.FindObjectsByType<DiceFree.Ironpine.IronpineWildlife>()
                .First(w=>w.Kind!=DiceFree.Ironpine.WildlifeKind.AlphaWolf && w.Actor.Alive);
            actor=wildlife.Actor;Place(actor);actor.Stats.SetEncounterMaximumHp(100000);actor.Health.Restore();
            var node=actor.GetComponent<ThreatAgent>();node.Clear();actor.GetComponent<BasicAttack>().ReachOverride=100;
            Check(node.ExternalController && !actor.GetComponent<AggroBehaviour>().enabled,"authored wildlife uses shared selector with custom controller");
            actor.Health.ApplyPacket(player,new DamageResult{mitigated=10000});actor.Health.ApplyPacket(dps,new DamageResult{mitigated=9000});
            Check(node.Primary==player && wildlife.Threatens(player),"wildlife no longer chooses the latest smaller attacker");
            actor.Health.ApplyPacket(dps,new DamageResult{mitigated=2001});
            Check(node.Primary==dps && wildlife.Threatens(dps),"wildlife receives shared primary switch");
            var boss=Object.FindAnyObjectByType<DiceFree.Briarback.BriarbackChieftainEncounter>();actor=boss.GetComponent<CombatActor>();
            Place(actor);dps.transform.position=actor.transform.position+Vector3.right*10;actor.Health.Restore();
            var bossAI=actor.GetComponent<AggroBehaviour>();bossAI.SharedThreat.Clear();
            actor.Health.ApplyPacket(player,new DamageResult{mitigated=1000});actor.Health.ApplyPacket(dps,new DamageResult{mitigated=2000});
            Check(bossAI.TryChallenge(player,2,43) && !bossAI.SharedThreat.ForcedActive,"authored Chieftain remains forced-taunt immune");
            Check(bossAI.SharedThreat.ValueFor(player)==2043,"Chieftain numerical catchup exists once in shared table");
            var flags=BindingFlags.NonPublic|BindingFlags.Instance;
            Check((CombatActor)boss.GetType().GetMethod("HighestThreatOutsideMelee",flags).Invoke(boss,null)==dps,"Chieftain axe ranking reads shared table");
            boss.GetType().GetMethod("BeginSmash",flags).Invoke(boss,new object[]{player});
            actor.Health.ApplyPacket(dps,new DamageResult{mitigated=100});
            Check((CombatActor)boss.GetType().GetField("smashTarget",flags).GetValue(boss)==player,"locked smash target survives numerical changes");
            boss.GetType().GetMethod("CancelSmash",flags).Invoke(boss,null);
        }
        catch(Exception e){error=e.ToString();throw;}
        finally
        {
            Object.DestroyImmediate(go);
            File.WriteAllText("T:/TEMP/DiceFree-Threat/2026-12-07-targeting/Output/cornberg-smoke.json",
                Newtonsoft.Json.JsonConvert.SerializeObject(new{passed=error==null,error,checks},Newtonsoft.Json.Formatting.Indented));
        }
        return "PASS: "+checks.Count+" authored Cornberg, wildlife and Chieftain assertions.";
    }
}
