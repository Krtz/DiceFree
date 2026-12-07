using System;
using System.Collections.Generic;
using System.Linq;
using DiceFree.Combat;
using UnityEngine;

namespace DiceFree.Threat
{
    [DisallowMultipleComponent,RequireComponent(typeof(CombatActor))]
    public sealed class ThreatAgent : MonoBehaviour,IActiveThreatSource
    {
        private WorldThreatSimulation world;
        private readonly HashSet<CombatActor> participants=new();
        private CombatActor forced,fixate,savedReference;
        private float forcedUntil,fixateUntil,nextSpatial;
        private bool hardFixate,selecting;
        public CombatActor Actor { get; private set; }
        public CombatActor Primary { get; private set; }
        public ThreatActorId Identity { get; private set; }
        public ThreatEncounterId Encounter { get; private set; }
        public Func<CombatActor,bool> InsideBoundary { get; set; }=_=>true;
        public bool Resetting { get; set; }
        public Action ReengageOrdinaryReset { get; set; }
        public bool ExternalController { get; set; }
        internal CombatActor OpeningActor { get; private set; }
        internal void ConsumeOpening()=>OpeningActor=null;
        public bool HasEngagement=>participants.Count>0;
        public IEnumerable<CombatActor> Participants=>participants;
        public bool HasPotentialParticipant=>participants.Any(a=>a!=null && a.Alive && world!=null && world.SameSpace(Actor,a));
        public bool ForcedActive=>forced!=null && Time.time<forcedUntil && Valid(forced);
        public event Action<CombatActor> TargetChanged;
        public event Action<CombatActor> Engaged;
        private void Awake()=>Actor=GetComponent<CombatActor>();
        private void OnEnable() { if(Actor==null)Actor=GetComponent<CombatActor>(); WorldThreatSimulation.Attach(this); }
        internal void Bind(WorldThreatSimulation owner,ThreatActorId id,ThreatEncounterId encounter,float stagger)
        {world=owner;Identity=id;Encounter=encounter;nextSpatial=Time.time+stagger;}
        public bool Threatens(CombatActor target)=>Actor.Alive && Primary==target;
        public bool AbsoluteValid(CombatActor target)=>Actor!=null && Actor.IsHostileTo(target) && world!=null && world.SameSpace(Actor,target) && InsideBoundary(target);
        internal bool CanReceiveFinalOutcome(CombatActor source)=>Actor!=null && Actor.isActiveAndEnabled && source!=null && source.Alive &&
            Actor.Faction!=source.Faction && world!=null && world.SameSpace(Actor,source) && InsideBoundary(source);
        public bool Valid(CombatActor target)=>AbsoluteValid(target) && !target.Concealed;
        public void Engage(CombatActor source,bool seed=true)
        {
            if(!WorldThreatSimulation.IsAuthoritative || !AbsoluteValid(source) || Resetting)return;
            bool idle=!HasEngagement;
            if(idle)OpeningActor=source;
            participants.Add(source);
            // Independent summon entries stay independent. Ownership only admits
            // the owner's party as engaged fallback participants, never copies threat.
            var partyReference=source.GetComponent<DefeatReporter>()?.CreditOwner ?? source;
            foreach(var member in CombatActor.All)
                if(member.Alive && world.SameSpace(Actor,member) && ThreatSupportRouting.SameRecipientParty(partyReference,member))participants.Add(member);
            Engaged?.Invoke(source);
            if(idle && seed)world.Resolve(ThreatContribution.Generated(Encounter,world.Identity(source),Guid.NewGuid().ToString("N"),ThreatCategory.Authored,1));
        }
        public ThreatSnapshot Snapshot=>world?.Authority.Snapshot(Encounter);
        public double ValueFor(CombatActor actor)=>actor==null || world==null || !world.TryIdentity(actor,out var id)?0:Snapshot.Entries.FirstOrDefault(e=>e.Actor.Equals(id)).Value;
        public IEnumerable<(CombatActor actor,double value)> Ranked()=>Snapshot==null?Enumerable.Empty<(CombatActor,double)>():
            Snapshot.Entries.Select(e=>(actor:world.Actor(e.Actor),value:e.Value)).Where(e=>Valid(e.actor))
                .OrderByDescending(e=>e.value).ThenBy(e=>WorldThreatSimulation.BoundaryDistance(Actor,e.actor)).ThenBy(e=>world.Identity(e.actor).Value,StringComparer.Ordinal);
        public void Reevaluate()
        {
            if(world==null || !WorldThreatSimulation.IsAuthoritative || selecting)return;
            selecting=true;
            try
            {
                if(!Actor.Alive || Resetting){SetPrimary(null);return;}
                var referenceTarget=Primary;
                if(forced!=null && !Valid(forced)){forced=null;forcedUntil=0;}
                if(fixate!=null && (Time.time>=fixateUntil || !AbsoluteValid(fixate)))
                {fixate=null;referenceTarget=Valid(savedReference)?savedReference:null;savedReference=null;}
                if(fixate!=null && hardFixate && AbsoluteValid(fixate)){SetPrimary(fixate);return;}
                if(ForcedActive){SetPrimary(forced);return;}
                if(fixate!=null && Valid(fixate)){SetPrimary(fixate);return;}
                var snapshot=Snapshot;
                var known=snapshot.Entries.ToDictionary(e=>e.Actor);
                var candidates=participants.Concat(snapshot.Entries.Select(e=>world.Actor(e.Actor))).Where(a=>a!=null).Distinct()
                    .Select(a=>{var id=world.Identity(a);bool has=known.TryGetValue(id,out var entry);
                        return new ThreatTargetCandidate(id,Valid(a),has,has?entry.Value:0,WorldThreatSimulation.BoundaryDistance(Actor,a));}).ToArray();
                var attack=Actor.GetComponent<BasicAttack>();double reach=attack!=null && attack.Definition!=null?attack.Reach:2;
                ThreatActorId? reference=referenceTarget!=null?world.Identity(referenceTarget):null;
                var selected=ThreatTargeting.Select(reference,candidates,reach);
                var chosen=selected.HasValue?world.Actor(selected.Value):null;
                SetPrimary(chosen);
                if(selected.HasValue && !known.ContainsKey(selected.Value))
                    world.Resolve(ThreatContribution.Generated(Encounter,selected.Value,Guid.NewGuid().ToString("N"),ThreatCategory.Authored,1));
            }
            finally {selecting=false;}
        }
        private void SetPrimary(CombatActor target)
        {if(Primary==target)return;Primary=target;TargetChanged?.Invoke(target);}
        public bool Challenge(CombatActor source,float duration,float flat,bool allowsForce)
        {
            if(!Valid(source) || Resetting || !WorldThreatSimulation.IsAuthoritative)return false;
            if(!float.IsFinite(duration) || !float.IsFinite(flat) || duration<0 || flat<0)return false;
            Engage(source,false);
            float before=ForcedActive?Mathf.Max(0,forcedUntil-Time.time):0;
            float effective=allowsForce?duration*(1-(Actor.Effects?.StunResistance??0)):0;
            if(effective>0){forced=source;forcedUntil=Time.time+effective;}
            var cause=Guid.NewGuid().ToString("N");var sourceId=world.Identity(source);
            var parts=new List<ThreatContribution>{ThreatContribution.Taunt(Encounter,sourceId,cause+".catchup",flat,0)};
            if(effective>0)parts.Add(ThreatContribution.Generated(Encounter,sourceId,cause+".suppression",ThreatCategory.TimedControl,
                ThreatGeneration.Control(Actor.Health.Maximum,source.Stats.Level,before,effective,ThreatControl.ActionRestriction)));
            world.Resolve(parts.ToArray());
            if(effective>0)
                foreach(var behaviour in Actor.GetComponents<MonoBehaviour>())if(behaviour is IInterruptibleCombatCast cast)cast.TryInterruptCast();
            return true;
        }
        public void SetFixate(CombatActor target,float seconds,bool hardScript=false)
        {
            if(fixate!=null && Time.time<fixateUntil)throw new InvalidOperationException("Nested fixate policy is not authored.");
            savedReference=Primary;fixate=target;fixateUntil=Time.time+seconds;hardFixate=hardScript;Reevaluate();
        }
        public void Forget(CombatActor actor)=>participants.Remove(actor);
        public void Clear()
        {
            participants.Clear();OpeningActor=null;forced=fixate=savedReference=null;forcedUntil=fixateUntil=0;SetPrimary(null);
            if(world!=null && world.Contains(Actor) && WorldThreatSimulation.IsAuthoritative)Encounter=world.ResetEnemy(Actor);
        }
        private void Update()
        {
            if(world==null || !WorldThreatSimulation.IsAuthoritative)return;
            if(Time.time>=nextSpatial || forced!=null && Time.time>=forcedUntil || fixate!=null && Time.time>=fixateUntil)
            {nextSpatial=Time.time+.5f;if(forced!=null && Time.time>=forcedUntil)forced=null;Reevaluate();}
        }
        private void OnDisable()
        {Clear();WorldThreatSimulation.Detach(this);world=null;}
    }
}
