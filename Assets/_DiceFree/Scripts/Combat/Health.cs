using System;
using UnityEngine;
using DiceFree.Threat;

namespace DiceFree.Combat
{
    [DefaultExecutionOrder(-110), RequireComponent(typeof(ActorStats))]
    public sealed class Health : MonoBehaviour
    {
        private ActorStats stats;
        private IIncomingDamageRedirector[] redirectors;
        private readonly System.Collections.Generic.List<SharedDamageShield> sharedShields = new();
        private readonly System.Collections.Generic.SortedDictionary<string,(float amount,float until,string elementId)> shields = new(System.StringComparer.Ordinal);
        public float TemporaryShield
        {
            get
            {
                var expired=new System.Collections.Generic.List<string>();
                float total=0;
                foreach(var pair in shields)if(Time.time>=pair.Value.until)expired.Add(pair.Key);else total+=pair.Value.amount;
                foreach(string id in expired)shields.Remove(id);
                sharedShields.RemoveAll(pool => pool.Remaining <= 0);
                foreach (var pool in sharedShields) total += pool.Remaining;
                return total;
            }
        }
        public void RemoveTemporaryShield(string source)=>shields.Remove(source);
        public float TemporaryShieldFrom(string source) =>
            shields.TryGetValue(source, out var shield) && Time.time < shield.until ? shield.amount : 0;
        public void AddTemporaryShield(string source,float amount,float seconds,string elementId=null,
            CombatActor caster=null,bool allyCapable=false,double? threatCoefficient=null)
        {
            if(string.IsNullOrWhiteSpace(source)||!float.IsFinite(amount)||!float.IsFinite(seconds)||amount<0||seconds<=0)
                throw new System.ArgumentException("Shield requires finite positive tuning and stable source.");
            if(threatCoefficient.HasValue) ThreatNumbers.Nonnegative(threatCoefficient.Value);
            if(Alive)
            {
                float before=TemporaryShieldFrom(source);
                shields[source]=(amount,Time.time+seconds,elementId);
                if(caster!=null) PublishShield(new ResolvedShieldApplication(caster,source,
                    new[]{GetComponent<CombatActor>()},before,amount,allyCapable,threatCoefficient));
            }
        }
        public void AddSharedShield(SharedDamageShield pool)
        {
            if (Alive && pool != null && pool.Remaining > 0 && !sharedShields.Contains(pool)) sharedShields.Add(pool);
        }

        private float Absorb(float damage,ElementDefinition incomingElement)
        {
            _=TemporaryShield;
            float remaining=damage;
            foreach(string id in new System.Collections.Generic.List<string>(shields.Keys))
            {
                var value=shields[id];
                float shieldPerDamage=SharedDamageShield.CostPerDamage(value.elementId,incomingElement);
                float blocked=Mathf.Min(remaining,value.amount/shieldPerDamage);
                remaining-=blocked;float spent=blocked*shieldPerDamage;
                if(value.amount<=spent)shields.Remove(id);else shields[id]=(value.amount-spent,value.until,value.elementId);
                if(remaining<=0)break;
            }
            foreach (var pool in sharedShields)
            {
                if (remaining <= 0) break;
                remaining = pool.Absorb(remaining, incomingElement);
            }
            return remaining;
        }
        public bool Invulnerable { get; set; }
        public void SetEncounterHp(float value) => Current = Mathf.Clamp(value, 1, Maximum);
        public float Current { get; private set; }
        public float Maximum => stats.MaximumHp;
        public bool Alive => Current > 0;
        public uint DeathSequence { get; private set; }
        public event Action Died;
        public event Action<CombatActor> Defeated;
        public event Action Restored;
        public event Action<CombatActor, DamageResult> Damaged;
        // Connected packet, including zero damage or resistance restoration. Distinct from ordinary healing.
        public event Action<CombatActor, DamageResult> PacketResolved;
        public event Action<CombatActor, DamageResult> ZeroHostileAttempt;
        public event Action<float> Healed;
        public event Action<ResolvedHealing> HealingResolved;
        public event Action<ResolvedShieldApplication> ShieldApplied;
        internal void PublishShield(ResolvedShieldApplication outcome) => ShieldApplied?.Invoke(outcome);
        private void Awake() { stats = GetComponent<ActorStats>(); Current = Maximum;
            var list=new System.Collections.Generic.List<IIncomingDamageRedirector>();
            foreach(var c in GetComponents<MonoBehaviour>())if(c is IIncomingDamageRedirector r)list.Add(r);
            redirectors=list.ToArray();
        }
        private void OnEnable() => stats.Changed += RefreshMaximum;
        private void OnDisable() => stats.Changed -= RefreshMaximum;
        private void Update() { if (Alive) Heal(stats.Regeneration * Time.deltaTime, false); }
        public float ApplyDamage(CombatActor source, DamageResult result) => ApplyPacket(source, result).applied;
        public DamageResult ApplyPacket(CombatActor source, DamageResult result)
        {
            result.applied = result.restored = result.absorbed = 0;
            result.conventionalAbsorbed = result.manaAbsorbed = result.redirected = 0;
            result.resolutionId = Guid.NewGuid();
            if (!Alive) return result;
            if (Invulnerable || result.Missed) { ZeroHostileAttempt?.Invoke(source,result); return result; }
            if (result.Outcome == PacketOutcome.ResistanceRestoration)
            {
                // Not Heal(): no Healing Done/Received, ordinary-heal event or resurrection.
                result.restored = Mathf.Min(Maximum - Current, result.RestorationPotential);
                Current += result.restored;
            }
            else
            {
                float unshielded=Absorb(result.DamagePotential,result.element);
                result.conventionalAbsorbed=result.DamagePotential-unshielded;
                foreach(var redirector in redirectors)
                {
                    float before=unshielded;
                    unshielded=Mathf.Clamp(redirector.RedirectDamage(unshielded),0,unshielded);
                    if(redirector is IManaDamageAbsorber) result.manaAbsorbed+=before-unshielded;
                    else result.redirected+=before-unshielded;
                }
                result.absorbed=result.DamagePotential-unshielded;
                result.applied = Mathf.Min(Current, unshielded);
                Current -= result.applied;
                if (result.applied > 0) Damaged?.Invoke(source, result);
            }
            PacketResolved?.Invoke(source, result);
            if (!Alive) { sharedShields.Clear(); DeathSequence++; Died?.Invoke(); Defeated?.Invoke(source); }
            return result;
        }
        public float Heal(float amount, bool present = true)
            => HealAttributed(null, amount, ThreatRecovery.Environment, present);
        // Amount is already source-scaled. Used by potions/drain to retain their existing math.
        public float HealAttributed(CombatActor source, float amount, ThreatRecovery kind, bool present = true,
            string threatEffectId = null, double? threatCoefficient = null)
        {
            if(threatCoefficient.HasValue) ThreatNumbers.Nonnegative(threatCoefficient.Value);
            if (!Alive) return 0; // Healing is not resurrection.
            var applied = Mathf.Min(Maximum - Current, Mathf.Max(0, amount) * stats.HealingReceived);
            Current += applied;
            if (present && applied > 0) Healed?.Invoke(applied);
            if(source!=null) HealingResolved?.Invoke(new ResolvedHealing(source,GetComponent<CombatActor>(),applied,kind,threatEffectId,threatCoefficient));
            return applied;
        }
        // Environmental healing/regeneration uses Heal; an authored healer supplies its current stats here.
        public float HealFrom(ActorStats source, float amount, bool present = true, string threatEffectId = null, double? threatCoefficient = null) =>
            HealAttributed(source==null?null:source.GetComponent<CombatActor>(),
                amount * (source == null ? 1 : source.HealingDone), ThreatRecovery.Active, present,threatEffectId,threatCoefficient);
        public void Restore(float fraction = 1)
        {
            shields.Clear();
            sharedShields.Clear();
            Current = Maximum * Mathf.Clamp(fraction, 0.01f, 1);
            Restored?.Invoke();
        }
        public void RefreshMaximum(float previousMaximum)
        {
            // Preserve missing HP when possible; a maximum change itself is neither damage nor resurrection.
            if (Alive) Current = Mathf.Clamp(Current + Maximum - previousMaximum, Mathf.Min(1, Maximum), Maximum);
        }
    }
}
