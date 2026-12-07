using System;using System.Collections;using System.Collections.Generic;using System.Linq;
using DiceFree.Foundation;using DiceFree.Progression;using DiceFree.Skills;using UnityEngine;
using Kind=DiceFree.Progression.MageProgressionRules.Kind;
namespace DiceFree.Combat
{
 [DisallowMultipleComponent,RequireComponent(typeof(CombatActor),typeof(MageSkillProgression),typeof(ActorResourceController))]
 public sealed class MageSkillCaster:MonoBehaviour,IManifestationSessionState,IManaDamageAbsorber,IChannelingAbility
 {
  [SerializeField] MageCombatTuning tuning;
  readonly Dictionary<Kind,float> readyAt=new();readonly List<string> elements=new();
  readonly Dictionary<string,int> dotVersions=new();
  readonly Dictionary<string,GameObject> dotVisuals=new();
  readonly HashSet<(MageAfflictions target,string id)> ownedEffects=new();
  readonly List<GameObject> sessionVfx=new();
  CombatActor actor;MageSkillProgression skills;ActorResourceController resources;
  float nextDecay,barrierUntil;int barrierRank,serial;ElementalResistanceAura aura;
  float channelEnds,channelDuration;int channelVersion;Vector3 channelOrigin;GameObject channelVisual;
  public bool IsChanneling{get;private set;}
  public string ChannelLabel=>"Quicksand";
  public float ChannelDuration=>channelDuration;
  public float ChannelRemaining=>IsChanneling?Mathf.Max(0,channelEnds-Time.time):0;
  public void CancelChannel(){channelVersion++;IsChanneling=false;if(channelVisual!=null)Destroy(channelVisual);channelVisual=null;}
  public MageCombatTuning Tuning=>tuning;
  public Vector2 PreviewDamage(Kind kind,int rank)
  {
   var attack=tuning.attacks[(int)kind];
   var range=attack.RawDamageRange(actor.Stats.Attributes,MageProgressionRules.Coefficient(kind,rank));
   return (range+Vector2.one*MageProgressionRules.FlatDamage(kind,rank))*(1+WeavingStacks*.05f);
  }
  public string Feedback{get;private set;}="";
  public int WeavingStacks=>elements.Count;
  public string[] WovenElements=>elements.ToArray();
  public float DecayStartsAt=>nextDecay;
  public float BarrierRemaining=>Mathf.Max(0,barrierUntil-Time.time);
  public event Action<Kind> Casted;
  public void Configure(MageCombatTuning value)=>tuning=value;
  void Awake(){actor=GetComponent<CombatActor>();skills=GetComponent<MageSkillProgression>();resources=GetComponent<ActorResourceController>();aura=GetComponent<ElementalResistanceAura>()??gameObject.AddComponent<ElementalResistanceAura>();RefreshAura();}
  void OnEnable(){actor??=GetComponent<CombatActor>();if(actor.Health!=null)actor.Health.Died+=ResetForManifestationLoad;skills.Changed+=RefreshAura;RefreshAura();}
  void OnDisable(){if(actor?.Health!=null)actor.Health.Died-=ResetForManifestationLoad;if(skills!=null)skills.Changed-=RefreshAura;ResetForManifestationLoad();aura?.Clear();}
  void Update(){
   if(IsChanneling&&(!actor.CanAct||!skills.ActiveForCurrentClass||Time.time>=channelEnds||actor.Motor.Travelling||GetComponent<BasicAttack>()?.Target!=null||(transform.position-channelOrigin).sqrMagnitude>.0025f))CancelChannel();
   if(IsChanneling)foreach(var ability in GetComponents<MonoBehaviour>())if(ability!=this&&ability is IChannelingAbility channel&&channel.IsChanneling){CancelChannel();break;}
   for(int i=sessionVfx.Count-1;i>=0;i--)if(sessionVfx[i]==null)sessionVfx.RemoveAt(i);
   if(!skills.ActiveForCurrentClass){if(elements.Count>0||barrierUntil>0)ResetForManifestationLoad();return;}
   while(elements.Count>0&&Time.time>=nextDecay){elements.RemoveAt(0);nextDecay+=tuning.decayInterval;SyncWeaving();}
  }
  public float CooldownRemaining(Kind kind)=>readyAt.TryGetValue(kind,out float t)?Mathf.Max(0,t-Time.time):0;
  public bool CanPrepare(Kind kind){
   if(GetComponent<RunLoadoutLock>()?.AbilitiesBlocked==true)return Fail("Class abilities are sealed during this trial.");
   if(!skills.ActiveForCurrentClass||!actor.CanAct||tuning==null)return Fail("Mage skills are not available.");
   if(MageProgressionRules.For(kind).passive||skills.Rank(kind)==0)return Fail("Learn this spell first.");
   if(CooldownRemaining(kind)>0)return Fail("Spell is cooling down.");
   if(!resources.CanSpend(ResourceIds.Mana,MageProgressionRules.Cost(kind,skills.Rank(kind))))return Fail("Not enough Mana.");
   return true;
  }
  bool Fail(string message){Feedback=message;return false;}
  public bool Cast(Kind kind,CombatActor target=null){
   using var threatAction=DiceFree.Threat.WorldThreatSimulation.BeginResolvedAction();
   if(kind==Kind.Quicksand)return Fail("Choose a ground target.");
   if(!CanPrepare(kind))return false;
   if(kind!=Kind.MathBarrier&&(!actor.IsHostileTo(target)||Vector3.Distance(transform.position,target.transform.position)>tuning.range+actor.Radius+target.Radius||!actor.HasSightOf(target)))return Fail("Choose a visible hostile target within range.");
   int rank=skills.Rank(kind);
   Commit(kind,rank);
   switch(kind){
    case Kind.EmberBolt:StartCoroutine(Ember(target,rank));break;
    case Kind.FrostSnare:
   Hit(target,kind,rank);if(target.Alive)target.Effects?.TryApplyStun(MageProgressionRules.FrostFreezeDuration(rank),false,actor);
     sessionVfx.Add(MageSpellVfx.Frost(target.transform.position));break;
    case Kind.ArcLightning:
     var seen=new HashSet<CombatActor>();var current=target;Vector3 from=transform.position+Vector3.up;
     for(int i=0;i<MageProgressionRules.ArcLightningTargetCount(rank)&&current!=null;i++){
      seen.Add(current);sessionVfx.Add(MageSpellVfx.Line(from,current.transform.position+Vector3.up,new Color(.5f,.7f,1)));
      Hit(current,kind,rank,Mathf.Pow(.8f,i));from=current.transform.position+Vector3.up;
      var previous=current;
      current=CombatActor.All.Where(t=>actor.IsHostileTo(t)&&!seen.Contains(t)&&Vector3.Distance(previous.transform.position,t.transform.position)<=tuning.chainRange&&previous.HasSightOf(t)).OrderBy(t=>Vector3.Distance(previous.transform.position,t.transform.position)).ThenBy(t=>t.GetEntityId().ToString()).FirstOrDefault();
     }break;
    case Kind.HalfLife:
     var aff=target.GetComponent<MageAfflictions>()??target.gameObject.AddComponent<MageAfflictions>();
     string id=EffectId("half-life");aff.ApplyDefense(id,MageProgressionRules.HalfLifeDefenseReduction(rank),6+rank*2);ownedEffects.Add((aff,id));
     string targetKey=target.GetEntityId().ToString();
     if(dotVisuals.Remove(targetKey,out var oldVisual)&&oldVisual!=null)Destroy(oldVisual);
     var radiation=MageSpellVfx.Radiation(target,6+rank*2);dotVisuals[targetKey]=radiation;sessionVfx.Add(radiation);
     int version=++serial;dotVersions[targetKey]=version;StartCoroutine(HalfLife(target,rank,version));break;
    case Kind.MathBarrier:
     barrierRank=rank;barrierUntil=Time.time+MageProgressionRules.BarrierDuration(rank);
     sessionVfx.Add(MageSpellVfx.Barrier(transform,MageProgressionRules.BarrierDuration(rank)));break;
   }
   return true;
  }
  public bool CastQuicksand(Vector3 point){
   if(!CanPrepare(Kind.Quicksand))return false;
   if(!float.IsFinite(point.x)||!float.IsFinite(point.y)||!float.IsFinite(point.z)||Vector3.Distance(transform.position,point)>tuning.range+actor.Radius)return Fail("Choose ground within range.");
   var ray=point+Vector3.up*.2f-(transform.position+Vector3.up);
   if(Physics.Raycast(transform.position+Vector3.up,ray.normalized,ray.magnitude,1<<9,QueryTriggerInteraction.Ignore))return Fail("The ground is obstructed.");
   int rank=skills.Rank(Kind.Quicksand);Commit(Kind.Quicksand,rank);StartCoroutine(Quicksand(point,rank));return true;
  }
  void Commit(Kind kind,int rank){
   CancelChannel();
   GetComponent<BasicAttack>()?.Cancel();actor.Motor.Stop();
   if(!resources.TrySpend(ResourceIds.Mana,MageProgressionRules.Cost(kind,rank)))throw new InvalidOperationException("Mage cast resource validation changed.");
   readyAt[kind]=Time.time+MageProgressionRules.Cooldown(kind);
   if(skills.Rank(Kind.ElementalWeaving)>0){
    string element=tuning.attacks[(int)kind]?.element?.stableId;
    if(!string.IsNullOrWhiteSpace(element)&&!elements.Contains(element))elements.Add(element);
    nextDecay=Time.time+tuning.decayDelay;SyncWeaving();
    foreach(var other in readyAt.Keys.ToArray())if(other!=kind)readyAt[other]=Mathf.Max(Time.time,readyAt[other]-.2f);
   }
   Feedback=MageProgressionRules.Name(kind)+" cast.";Casted?.Invoke(kind);
  }
  void RefreshAura(){
   if(aura==null)return;
   if(!isActiveAndEnabled||tuning==null||!skills.ActiveForCurrentClass){aura.Clear();return;}
   aura.Configure(tuning.attacks.Select(a=>a.element).ToArray(),MageProgressionRules.WeavingResistanceReduction(skills.Rank(Kind.ElementalWeaving))*.01f,tuning.auraRadius);
  }
  void SyncWeaving()=>actor.Stats.SetBasicAttackDamagePercentContribution("mage.weaving",WeavingStacks*5);
  string EffectId(string name)=>"mage."+name+":"+actor.GetEntityId();
  void Hit(CombatActor target,Kind kind,int rank,float falloff=1){
   if(!actor.IsHostileTo(target))return;
   var attack=tuning.attacks[(int)kind];
   DamageResolver.Hit(actor,target,attack,coefficientOverride:MageProgressionRules.Coefficient(kind,rank),
    rawMultiplier:(1+WeavingStacks*.05f)*falloff,
    skillFlatDamage:MageProgressionRules.FlatDamage(kind,rank)*(1+WeavingStacks*.05f)*falloff);
  }
  IEnumerator Ember(CombatActor target,int rank){
   Vector3 from=transform.position+Vector3.up*1.2f;float delay=Mathf.Clamp(Vector3.Distance(transform.position,target.transform.position)/16,.1f,.7f);
   sessionVfx.Add(MageSpellVfx.Bolt(from,target,delay,new Color(1,.32f,.06f)));yield return new WaitForSeconds(delay);
   if(actor.Alive&&skills.ActiveForCurrentClass&&target!=null){Hit(target,Kind.EmberBolt,rank);sessionVfx.Add(MageSpellVfx.EmberImpact(target.transform.position));}
  }
  IEnumerator HalfLife(CombatActor target,int rank,int version){
   string key=target.GetEntityId().ToString();
   try{
    for(int i=0;i<6+rank*2;i++){
     yield return new WaitForSeconds(1);
     if(!actor.Alive||!skills.ActiveForCurrentClass||target==null||!target.Alive||!dotVersions.TryGetValue(key,out int active)||active!=version)yield break;
     Hit(target,Kind.HalfLife,rank);sessionVfx.Add(MageSpellVfx.RadiationTick(target.transform.position));
    }
   }finally{
    if(dotVersions.TryGetValue(key,out int current)&&current==version){
     dotVersions.Remove(key);if(dotVisuals.Remove(key,out var visual)&&visual!=null)Destroy(visual);
    }
   }
  }
  IEnumerator Quicksand(Vector3 point,int rank){
   int version=channelVersion;channelDuration=4+rank;channelEnds=Time.time+channelDuration;channelOrigin=transform.position;IsChanneling=true;
   channelVisual=MageSpellVfx.Ground(point,tuning.quicksandRadius,channelDuration);sessionVfx.Add(channelVisual);
   for(int i=0;i<4+rank;i++){
    if(!IsChanneling||version!=channelVersion||!actor.CanAct||!skills.ActiveForCurrentClass)yield break;
    using(DiceFree.Threat.WorldThreatSimulation.BeginResolvedAction()){
    foreach(var t in CombatActor.All.Where(t=>actor.IsHostileTo(t)&&Vector2.Distance(new Vector2(t.transform.position.x,t.transform.position.z),new Vector2(point.x,point.z))<=tuning.quicksandRadius+t.Radius).ToArray()){
    Hit(t,Kind.Quicksand,rank);if(t.Alive)t.Effects?.ApplyMovementSpeedDebuff(EffectId("quicksand"),MageProgressionRules.QuicksandSlowPercent(rank),1.2f,actor);
    }}yield return new WaitForSeconds(1);
   }
   if(version==channelVersion)CancelChannel();
  }
  public float RedirectDamage(float incoming){
   if(!isActiveAndEnabled||!skills.ActiveForCurrentClass||Time.time>=barrierUntil||incoming<=0)return incoming;
   float efficiency=MageProgressionRules.ManaPerDamage(barrierRank);
   float absorbed=Mathf.Min(incoming*MageProgressionRules.BarrierFraction(barrierRank),resources.Current(ResourceIds.Mana)/efficiency);
   return absorbed>0&&resources.TrySpend(ResourceIds.Mana,absorbed*efficiency)?incoming-absorbed:incoming;
  }
  public void ResetForManifestationLoad(){
   CancelChannel();
   StopAllCoroutines();readyAt.Clear();elements.Clear();dotVersions.Clear();dotVisuals.Clear();barrierUntil=0;barrierRank=0;
   if(actor!=null)actor.Stats.RemoveBasicAttackDamagePercentContribution("mage.weaving");
   foreach(var entry in ownedEffects)if(entry.target!=null)entry.target.Remove(entry.id);ownedEffects.Clear();foreach(var v in sessionVfx)if(v!=null)Destroy(v);sessionVfx.Clear();Feedback="";
  }
 }
}
