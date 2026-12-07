using DiceFree.Combat;
using DiceFree.Threat;
using UnityEngine;

namespace DiceFree.AI
{
    [RequireComponent(typeof(CombatActor),typeof(BasicAttack))]
    public sealed class AggroBehaviour : MonoBehaviour,IChallengeTarget
    {
        [SerializeField,Min(1)] private float awareness=7;
        [SerializeField,Min(1)] private float leash=13;
        [SerializeField] private bool useAuthoredHome;
        [SerializeField] private Vector3 authoredHome;
        [SerializeField] private bool patrolControlled;
        [SerializeReference] private AutoAggroPolicy autoAggroPolicy=new();
        private CombatActor actor;
        private BasicAttack attack;
        private Vector3 home;
        private float nextPath,noTargetSince=-1;
        private bool hardReturning,ownsResetImmunity;
        public ThreatAgent SharedThreat {get;private set;}
        public AutoAggroPolicy AutoAggroPolicy=>autoAggroPolicy;
        public bool Returning {get;private set;}
        public Vector3 Home=>home;
        public float Awareness=>awareness;
        public float Leash=>leash;
        public bool PatrolControlled=>patrolControlled;
        public string State=>!actor.Alive?"Defeated":Returning?"Returning":SharedThreat.Primary!=null?"Aggro":"Idle";
        public void Configure(float awarenessRadius,float leashRadius){awareness=awarenessRadius;leash=leashRadius;}
        public void ConfigureAutoAggro(AutoAggroPolicy policy)=>autoAggroPolicy=policy??new AutoAggroPolicy();
        public void ConfigurePatrolMovement(bool enabled)=>patrolControlled=enabled;
        public void ConfigureHomePosition(Vector3 position){authoredHome=position;useAuthoredHome=true;home=position;}
        private void Awake()
        {
            actor=GetComponent<CombatActor>();attack=GetComponent<BasicAttack>();home=useAuthoredHome?authoredHome:transform.position;
            SharedThreat=GetComponent<ThreatAgent>()??gameObject.AddComponent<ThreatAgent>();
            SharedThreat.InsideBoundary=target=>Vector3.Distance(target.transform.position,home)<=leash;
            SharedThreat.ReengageOrdinaryReset=()=>{if(isActiveAndEnabled && Returning && !hardReturning){Returning=false;SharedThreat.Resetting=false;noTargetSince=-1;}};
        }
        private void OnEnable()
        {
            actor.Health.Restored+=ClearState;SharedThreat.TargetChanged+=ApplyTarget;SharedThreat.Resetting=false;
        }
        private void OnDisable()
        {
            actor.Health.Restored-=ClearState;SharedThreat.TargetChanged-=ApplyTarget;
            if(WorldThreatSimulation.IsAuthoritative){SharedThreat.Resetting=true;SharedThreat.Clear();attack.Cancel();}
        }
        private void ApplyTarget(CombatActor target)
        {
            if(!isActiveAndEnabled || !WorldThreatSimulation.IsAuthoritative)return;
            if(target==null)attack.Cancel();else if(actor.CanAct)attack.Order(target);
        }
        private void ClearState()
        {
            if(ownsResetImmunity){actor.Health.Invulnerable=false;ownsResetImmunity=false;}hardReturning=false;
            SharedThreat.Clear();SharedThreat.Resetting=false;attack.ResetForSpawn();Returning=false;nextPath=0;noTargetSince=-1;
        }
        public bool TryChallenge(CombatActor source,float duration,float extraThreat)
        {
            if((!isActiveAndEnabled && !SharedThreat.ExternalController)||Returning)return false;
            var receiver=GetComponent<IChallengeThreatReceiver>();
            bool boss=System.Array.IndexOf(actor.Stats.Definition.tags,"boss")>=0;
            return SharedThreat.Challenge(source,duration,extraThreat,receiver?.AllowsForcedChallenge??!boss);
        }
        public bool Engage(CombatActor source)
        {
            if(Returning || !SharedThreat.Valid(source))return false;
            SharedThreat.Engage(source);SharedThreat.Reevaluate();return SharedThreat.Primary!=null;
        }
        private void Update()
        {
            if(!WorldThreatSimulation.IsAuthoritative)return;
            if(!actor.Alive){attack.Cancel();return;}
            if(Returning)
            {
                // Ordinary reset never snaps HP to full on reaching home.
                actor.Health.Heal(actor.Health.Maximum*.01f*Time.deltaTime,false);
                if(Vector3.Distance(transform.position,home)<.5f){actor.Motor.Stop();ClearState();}
                else if(Time.time>=nextPath){nextPath=Time.time+.5f;actor.Motor.MoveTo(home);}
                return;
            }
            var target=SharedThreat.Primary;
            if(target!=null && !SharedThreat.Valid(target)){SharedThreat.Reevaluate();target=SharedThreat.Primary;}
            if(Vector3.Distance(transform.position,home)>leash){ReturnHome();return;}
            if(target!=null)
            {
                noTargetSince=-1;
                if(attack.Target!=target && actor.CanAct)attack.Order(target);
                return;
            }
            if(SharedThreat.HasEngagement)
            {
                if(noTargetSince<0)noTargetSince=Time.time;
                if(!SharedThreat.HasPotentialParticipant || Time.time-noTargetSince>=15){ReturnHome();return;}
            }
            CombatActor nearest=null;double distance=double.PositiveInfinity;string tie=null;
            foreach(var candidate in CombatActor.All)
            {
                if(!SharedThreat.Valid(candidate)||!actor.HasSightOf(candidate)||!autoAggroPolicy.Allows(actor,candidate)||
                    Vector3.Distance(transform.position,candidate.transform.position)>awareness)continue;
                double d=WorldThreatSimulation.BoundaryDistance(actor,candidate);
                string id=WorldThreatSimulation.Current.Identity(candidate).Value;
                if(d<distance || d==distance && string.CompareOrdinal(id,tie)<0){nearest=candidate;distance=d;tie=id;}
            }
            if(nearest!=null)Engage(nearest);
            else if(!SharedThreat.HasEngagement && !patrolControlled && Vector3.Distance(transform.position,home)>.6f)ReturnHome();
        }
        private void ReturnHome()
        {
            attack.Cancel();
            string context=ThreatSpaces.ContextOf(actor);
            bool boss=System.Array.IndexOf(actor.Stats.Definition.tags,"boss")>=0;
            bool instance=context.IndexOf("Dungeon",System.StringComparison.OrdinalIgnoreCase)>=0 ||
                context.IndexOf("Lair",System.StringComparison.OrdinalIgnoreCase)>=0 || context.IndexOf("Crucible",System.StringComparison.OrdinalIgnoreCase)>=0;
            if(boss && instance)
            {
                bool alreadyImmune=actor.Health.Invulnerable;actor.Health.Restore();
                ownsResetImmunity=!alreadyImmune;actor.Health.Invulnerable=true;hardReturning=true;
            }
            SharedThreat.Clear();SharedThreat.Resetting=true;Returning=true;nextPath=0;
        }
        public bool ResetEncounter()
        {
            attack.Cancel();if(!actor.Motor.Teleport(home))return false;
            actor.Stats.ResetTransientModifiers();actor.Health.Restore();Returning=false;return true;
        }
    }
}
