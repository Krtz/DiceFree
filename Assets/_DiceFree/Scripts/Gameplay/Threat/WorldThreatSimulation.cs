using System;
using System.Collections.Generic;
using System.Linq;
using DiceFree.Combat;
using UnityEngine;

namespace DiceFree.Threat
{
    /// <summary>Local/host lifetime and adapters. Storage and selection rules remain separate services.</summary>
    public sealed class WorldThreatSimulation : MonoBehaviour,IThreatGenerationPolicy,IThreatDirectPolicy,IThreatCommitPolicy
    {
        private static WorldThreatSimulation current;
        private static bool authoritative=true;
        private readonly Dictionary<CombatActor,ThreatActorId> actors=new();
        private readonly Dictionary<ThreatActorId,CombatActor> byId=new();
        private readonly Dictionary<ThreatActorId,ThreatAgent> enemies=new();
        private long nextId;
        public ThreatAuthority Authority { get; private set; }
        private CombatThreatSession session;
        private int batchDepth;
        private IDisposable batch;
        private sealed class BatchScope : IDisposable
        {
            private WorldThreatSimulation owner;
            public BatchScope(WorldThreatSimulation owner){this.owner=owner;}
            public void Dispose(){var value=owner;owner=null;if(value!=null && --value.batchDepth==0){var pending=value.batch;value.batch=null;pending.Dispose();}}
        }
        public static IDisposable BeginResolvedAction()
        {
            if(current==null || !authoritative)return new BatchScope(null);
            if(current.batchDepth++==0)current.batch=current.session.BeginAction(Guid.NewGuid());
            return new BatchScope(current);
        }
        private readonly PhysicsThreatSupportGeometry geometry=new(BoundaryDistance,a=>a.transform.position+Vector3.up*.8f,1<<9);
        public static bool IsAuthoritative=>authoritative;
        public static WorldThreatSimulation Current=>current;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            current=null; var args=Environment.GetCommandLineArgs(); int index=Array.IndexOf(args,"-diceFreeNetwork");
            authoritative=!(index>=0 && index+1<args.Length && args[index+1]=="client");
        }
        public static void SetAuthority(bool host)
        {
            authoritative=host;
            if(!host && current!=null){var previous=current;current=null;previous.session?.Dispose();Destroy(previous.gameObject);}
        }
        private static WorldThreatSimulation Ensure()
        {
            if(!authoritative || !Application.isPlaying) return null;
            if(current==null)
            { var go=new GameObject("Authoritative world threat"); DontDestroyOnLoad(go); current=go.AddComponent<WorldThreatSimulation>(); }
            return current;
        }
        private void Awake()
        {
            Authority=new ThreatAuthority(Guid.NewGuid().ToString("N"),()=>authoritative && this!=null);
            session=new CombatThreatSession(Authority,this,()=>Time.frameCount,()=>Time.realtimeSinceStartupAsDouble);
            session.Committed+=Committed;
            CombatActor.ThreatReduced+=Reduce;
        }
        public static void Register(CombatActor actor)=>Ensure()?.AddActor(actor);
        private void AddActor(CombatActor actor)
        {
            if(actors.ContainsKey(actor))return;
            var id=new ThreatActorId("actor."+(++nextId).ToString("D12",System.Globalization.CultureInfo.InvariantCulture));
            actors.Add(actor,id);byId.Add(id,actor);session.Register(actor,id,false);
        }
        public static void Unregister(CombatActor actor)
        {
            if(current==null || !current.actors.Remove(actor,out var id)) return;
            current.session.Unregister(actor);current.Authority.RemoveActor(id);current.byId.Remove(id);
            if(current.enemies.Remove(id,out var enemy)) current.Authority.CloseEnemy(enemy.Encounter);
            foreach(var node in current.enemies.Values.ToArray()){node.Forget(actor);node.Reevaluate();}
        }
        public static void ActorDied(CombatActor actor)
        {
            if(current==null || !current.actors.TryGetValue(actor,out var id) || !authoritative)return;
            current.Authority.RemoveActor(id);
            foreach(var node in current.enemies.Values.ToArray())
            { if(node.Actor==actor)node.Clear();else node.Reevaluate(); }
        }
        public static void ValidityChanged(CombatActor actor)
        {
            if(current==null || !authoritative)return;
            foreach(var node in current.enemies.Values.ToArray())node.Reevaluate();
        }
        internal static void Attach(ThreatAgent agent)
        {
            var world=Ensure(); if(world==null)return;
            world.AddActor(agent.Actor);var id=world.actors[agent.Actor];
            agent.Bind(world,id,world.session.PromoteEnemy(agent.Actor),(world.nextId%127)/127f*.5f);
            world.enemies[id]=agent;
        }
        internal static void Detach(ThreatAgent agent)
        {
            if(current==null || !authoritative || !current.enemies.Remove(agent.Identity))return;
            current.Authority.CloseEnemy(agent.Encounter);current.session.DemoteEnemy(agent.Actor);
        }
        public ThreatActorId Identity(CombatActor actor) {AddActor(actor);return actors[actor];}
        internal bool TryIdentity(CombatActor actor,out ThreatActorId id)=>actors.TryGetValue(actor,out id);
        internal bool Contains(CombatActor actor)=>actor!=null && actors.ContainsKey(actor);
        public CombatActor Actor(ThreatActorId id)=>byId.TryGetValue(id,out var actor)?actor:null;
        internal ThreatEncounterId ResetEnemy(CombatActor actor)=>session.ResetEnemy(actor);
        public static double BoundaryDistance(CombatActor a,CombatActor b)=>Math.Max(0,(double)Vector3.Distance(a.transform.position,b.transform.position)-a.Radius-b.Radius);
        public bool SameSpace(CombatActor a,CombatActor b)=>ThreatSpaces.ContextOf(a)==ThreatSpaces.ContextOf(b);
        public ThreatFactors Factors(CombatActor source,ThreatCategory category,string effectId)=>ThreatFactors.Identity;
        public IEnumerable<ThreatSupportCandidate> SupportCandidates(CombatActor source,CombatActor recipient)=>
            ThreatSupportRouting.Candidates(source,recipient,enemies.Values.Where(n=>n!=null && n.HasEngagement)
                .Select(n=>new ThreatSupportEncounter(n.Actor,n.Encounter,n.Participants,n.Resetting)),ThreatSpaces.ContextOf,geometry);
        public bool PrepareHostile(CombatActor source,CombatActor target,bool positiveOutcome)
        {
            if(!authoritative || source==null || target==null || !source.Alive || !actors.TryGetValue(target,out var id) ||
                !enemies.TryGetValue(id,out var node) || !(node.AbsoluteValid(source) || positiveOutcome && node.CanReceiveFinalOutcome(source)))return false;
            if(node.Resetting)node.ReengageOrdinaryReset?.Invoke();
            if(node.Resetting)return false;
            node.Engage(source,false);return true;
        }
        public void Resolve(params ThreatContribution[] parts)
        {
            var commit=Authority.Resolve(new ResolvedThreatAction(Guid.NewGuid(),Time.frameCount,Time.realtimeSinceStartupAsDouble,PrepareCommit(parts)));
            Committed(commit);
        }
        public IEnumerable<ThreatContribution> PrepareCommit(IEnumerable<ThreatContribution> resolved)
        {
            var parts=resolved.Where(p=>byId.TryGetValue(p.Source,out var source) && source!=null && source.Alive &&
                enemies.TryGetValue(p.Encounter.Enemy,out var enemy) && enemy!=null && enemy.Encounter.Equals(p.Encounter)).ToList();
            foreach(var encounter in parts.Select(p=>p.Encounter).Distinct().ToArray())
            {
                if(!enemies.TryGetValue(encounter.Enemy,out var node) || node.OpeningActor==null)continue;
                var source=Identity(node.OpeningActor);
                bool positive=parts.Any(p=>p.Encounter.Equals(encounter) && p.Source.Equals(source) &&
                    (p.Kind==ThreatContributionKind.Generated?p.Amount>0:p.FlatBonus>0 || p.FractionBonus>0 || node.Snapshot.Entries.Any(e=>e.Value>0)));
                if(!positive)parts.Add(ThreatContribution.Generated(encounter,source,Guid.NewGuid().ToString("N"),ThreatCategory.Authored,1));
            }
            return parts;
        }
        private void Committed(ThreatCommit commit)
        { foreach(var id in commit.ChangedEnemies.Concat(commit.Trace.Select(t=>t.Contribution.Encounter)).Distinct())
            if(enemies.TryGetValue(id.Enemy,out var node)){node.ConsumeOpening();node.Reevaluate();} }
        private void Reduce(CombatActor actor,float retained)
        {
            if(!authoritative || !actors.TryGetValue(actor,out var id))return;
            foreach(var node in enemies.Values.ToArray()) {Authority.Retain(node.Encounter,id,Mathf.Clamp01(retained));node.Reevaluate();}
        }
        private void OnDestroy()
        { CombatActor.ThreatReduced-=Reduce;session?.Dispose();if(current==this)current=null; }
    }
}
