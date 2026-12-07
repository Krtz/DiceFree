using System;
using System.Collections.Generic;
using UnityEngine;
using DiceFree.Threat;

namespace DiceFree.Combat
{
    [DisallowMultipleComponent, RequireComponent(typeof(CombatActor))]
    public sealed class CombatStatusController : MonoBehaviour
    {
        private readonly struct TimedValue
        {
            public readonly float value;
            public readonly float until;
            public TimedValue(float amount, float expiresAt) { value = amount; until = expiresAt; }
        }

        private readonly struct TimedAttackAugment
        {
            public readonly AttackDefinition attack;
            public readonly float coefficient;
            public readonly float flatDamage;
            public readonly float until;
            public TimedAttackAugment(AttackDefinition definition, float coefficientOverride, float flatDamage, float expiresAt)
            {
                attack = definition;
                coefficient = coefficientOverride;
                this.flatDamage=flatDamage;
                until = expiresAt;
            }
        }

        [SerializeField, Range(0, 1)] private float stunResistance;
        [SerializeField] private bool stunImmune;

        private readonly SortedDictionary<string, TimedValue> accuracyPenalties = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, TimedValue> attackSpeedBuffs = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, TimedValue> movementSpeedBuffs = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, TimedValue> movementSpeedDebuffs = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, TimedValue> damageReductionBuffs = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, TimedAttackAugment> basicAttackAugments = new(StringComparer.Ordinal);
        private readonly List<string> expired = new();
        private CombatActor actor;
        private float stunnedUntil;
        public event Action<ResolvedControl> ControlResolved;
        private bool stunBlockApplied;
        private const string StunMotionBlock = "status.stun";

        public bool Stunned => Time.time < stunnedUntil;
        public bool StunImmune => stunImmune;
        public float StunResistance => stunResistance;
        public float AccuracyMissChance
        {
            get
            {
                CleanupExpired();
                float total = 0;
                foreach (var effect in accuracyPenalties.Values) total += effect.value;
                return Mathf.Clamp01(total);
            }
        }

        private void Awake() => actor = GetComponent<CombatActor>();

        private void OnEnable()
        {
            if (actor == null) actor = GetComponent<CombatActor>();
            if (actor?.Health != null) actor.Health.Restored += OnRestored;
        }

        private void OnDisable()
        {
            if (actor?.Health != null) actor.Health.Restored -= OnRestored;
            ClearTransient();
        }

        private void Update()
        {
            CleanupExpired();
            SyncStunBlock();
        }

        public void ConfigureControl(float ordinaryStunResistance, bool hardStunImmune)
        {
            stunResistance = Mathf.Clamp01(ordinaryStunResistance);
            stunImmune = hardStunImmune;
        }

        public float ResolveStunDuration(float requestedSeconds, bool ignoreOrdinaryResistance)
        {
            if (requestedSeconds <= 0 || stunImmune) return 0;
            return ignoreOrdinaryResistance
                ? requestedSeconds
                : requestedSeconds * (1 - Mathf.Clamp01(stunResistance));
        }

        public bool TryApplyStun(float requestedSeconds, bool ignoreOrdinaryResistance, CombatActor source = null, double? threatWeight = null)
        {
            if(threatWeight.HasValue) ThreatNumbers.Nonnegative(threatWeight.Value);
            float duration = ResolveStunDuration(requestedSeconds, ignoreOrdinaryResistance);
            if (duration <= 0 || actor == null || !actor.Alive) return false;
            float before = Mathf.Max(0, stunnedUntil - Time.time);
            stunnedUntil = Mathf.Max(stunnedUntil, Time.time + duration);
            actor.GetComponent<BasicAttack>()?.Cancel();
            actor.Motor.Stop();
            SyncStunBlock();
            var visual=GetComponent<StunSpiralVisual>();
            if(visual==null)visual=gameObject.AddComponent<StunSpiralVisual>();
            visual.ShowUntil(stunnedUntil);
            if(source!=null) ControlResolved?.Invoke(new ResolvedControl(source,actor,"status.stun",ThreatControl.Hard,before,Mathf.Max(0,stunnedUntil-Time.time),threatWeight));
            return true;
        }

        public void ApplyAccuracyPenalty(string effectId, float missChance, float durationSeconds, CombatActor source = null, double? threatWeight = null)
        {
            if(threatWeight.HasValue) ThreatNumbers.Nonnegative(threatWeight.Value);
            ValidateEffect(effectId, durationSeconds);
            // Reapplying the same stable effect refreshes/replaces it; duplicate copies do not stack.
            float before = accuracyPenalties.TryGetValue(effectId,out var previous) && previous.value>0 ? Mathf.Max(0,previous.until-Time.time) : 0;
            accuracyPenalties[effectId] = new TimedValue(Mathf.Clamp01(missChance), Time.time + durationSeconds);
            if(source!=null && missChance>0 && actor!=null && actor.Alive)
                ControlResolved?.Invoke(new ResolvedControl(source,actor,effectId,ThreatControl.Soft,before,Mathf.Max(0,accuracyPenalties[effectId].until-Time.time),threatWeight));
        }

        public void ApplyAttackSpeedBuff(string effectId, float percent, float durationSeconds)
        {
            ValidateEffect(effectId, durationSeconds);
            if (float.IsNaN(percent) || float.IsInfinity(percent) || percent < 0)
                throw new ArgumentOutOfRangeException(nameof(percent));
            // Reapplying the same stable effect refreshes/replaces it; duplicate copies do not stack.
            attackSpeedBuffs[effectId] = new TimedValue(percent, Time.time + durationSeconds);
            actor.Stats.SetAttackSpeedPercentModifier("status:" + effectId, percent);
        }

        public void ApplyMovementSpeedBuff(string effectId, float percent, float durationSeconds)
        {
            ValidateEffect(effectId, durationSeconds);
            if (float.IsNaN(percent) || float.IsInfinity(percent) || percent < 0)
                throw new ArgumentOutOfRangeException(nameof(percent));
            movementSpeedBuffs[effectId] = new TimedValue(percent, Time.time + durationSeconds);
            actor.Stats.SetMovementSpeedPercentModifier("status:" + effectId, percent);
        }

        public void ApplyDamageReduction(string effectId, float fraction, float durationSeconds)
        {
            ValidateEffect(effectId, durationSeconds);
            if (float.IsNaN(fraction) || float.IsInfinity(fraction) || fraction < 0 || fraction >= 1)
                throw new ArgumentOutOfRangeException(nameof(fraction));
            damageReductionBuffs[effectId] = new TimedValue(fraction, Time.time + durationSeconds);
            actor.Stats.SetDamageTakenModifier("status:" + effectId + ":physical", new DamageTakenModifier(DamageChannel.Physical, fraction));
            actor.Stats.SetDamageTakenModifier("status:" + effectId + ":magical", new DamageTakenModifier(DamageChannel.Magical, fraction));
        }

        public void ApplyMovementSpeedDebuff(string effectId, float slowPercent, float durationSeconds, CombatActor source = null, double? threatWeight = null)
        {
            if(threatWeight.HasValue) ThreatNumbers.Nonnegative(threatWeight.Value);
            ValidateEffect(effectId, durationSeconds);
            if (float.IsNaN(slowPercent) || float.IsInfinity(slowPercent) || slowPercent < 0 || slowPercent >= 95)
                throw new ArgumentOutOfRangeException(nameof(slowPercent));
            float before = movementSpeedDebuffs.TryGetValue(effectId,out var previous) && previous.value>0 ? Mathf.Max(0,previous.until-Time.time) : 0;
            movementSpeedDebuffs[effectId] = new TimedValue(slowPercent, Time.time + durationSeconds);
            actor.Stats.SetMovementSpeedPercentModifier("status:" + effectId, -slowPercent);
            if(source!=null && slowPercent>0 && actor.Alive)
                ControlResolved?.Invoke(new ResolvedControl(source,actor,effectId,ThreatControl.Soft,before,Mathf.Max(0,movementSpeedDebuffs[effectId].until-Time.time),threatWeight));
        }

        public void ApplyBasicAttackAugment(
            string effectId,
            AttackDefinition attack,
            float coefficient,
            float durationSeconds,
            float flatDamage = 0)
        {
            ValidateEffect(effectId, durationSeconds);
            if (attack == null || float.IsNaN(coefficient) || float.IsInfinity(coefficient) || coefficient < 0)
                throw new ArgumentException("Basic-attack augment requires attack data and a finite non-negative coefficient.");
            if(float.IsNaN(flatDamage)||float.IsInfinity(flatDamage)||flatDamage<0)
                throw new ArgumentOutOfRangeException(nameof(flatDamage));
            basicAttackAugments[effectId] = new TimedAttackAugment(attack, coefficient,flatDamage,Time.time + durationSeconds);
        }

        public void ResolveBasicAttackAugments(CombatActor source, CombatActor target)
        {
            if (source == null || target == null || source != actor || !source.IsHostileTo(target)) return;
            CleanupExpired();
            foreach (var augment in basicAttackAugments.Values)
                if (augment.attack != null)
                    DamageResolver.Hit(source, target, augment.attack, null,
                        augment.coefficient,augment.flatDamage);
        }

        // Snapshot supported positive timed buffs without copying control effects or emitters.
        // Each copy keeps its original remaining timer, bounded by the summon lifetime.
        internal void CopyPositiveBuffsTo(CombatStatusController recipient,float potency,float maximumDuration)
        {
            if(recipient==null||recipient==this||potency<=0||maximumDuration<=0)return;
            CleanupExpired();
            float Duration(float until)=>Mathf.Min(maximumDuration,until-Time.time);
            foreach(var pair in attackSpeedBuffs)
                recipient.ApplyAttackSpeedBuff("image-copy:"+pair.Key,pair.Value.value*potency,Duration(pair.Value.until));
            foreach(var pair in movementSpeedBuffs)
                recipient.ApplyMovementSpeedBuff("image-copy:"+pair.Key,pair.Value.value*potency,Duration(pair.Value.until));
            foreach(var pair in damageReductionBuffs)
                recipient.ApplyDamageReduction("image-copy:"+pair.Key,pair.Value.value*potency,Duration(pair.Value.until));
            foreach(var pair in basicAttackAugments)
                recipient.ApplyBasicAttackAugment("image-copy:"+pair.Key,pair.Value.attack,pair.Value.coefficient*potency,Duration(pair.Value.until),pair.Value.flatDamage*potency);
        }

        public void ClearTransient()
        {
            if (actor != null)
            {
                foreach (var effectId in attackSpeedBuffs.Keys)
                    actor.Stats.RemoveAttackSpeedPercentModifier("status:" + effectId);
                foreach (var effectId in movementSpeedBuffs.Keys)
                    actor.Stats.RemoveMovementSpeedPercentModifier("status:" + effectId);
                foreach (var effectId in movementSpeedDebuffs.Keys)
                    actor.Stats.RemoveMovementSpeedPercentModifier("status:" + effectId);
                foreach (var effectId in damageReductionBuffs.Keys)
                {
                    actor.Stats.RemoveDamageTakenModifier("status:" + effectId + ":physical");
                    actor.Stats.RemoveDamageTakenModifier("status:" + effectId + ":magical");
                }
            }
            accuracyPenalties.Clear();
            attackSpeedBuffs.Clear();
            movementSpeedBuffs.Clear();
            movementSpeedDebuffs.Clear();
            damageReductionBuffs.Clear();
            basicAttackAugments.Clear();
            stunnedUntil = 0;
            GetComponent<StunSpiralVisual>()?.Clear();
            SyncStunBlock();
        }

        private void CleanupExpired()
        {
            float now = Time.time;
            expired.Clear();
            foreach (var pair in accuracyPenalties)
                if (now >= pair.Value.until) expired.Add(pair.Key);
            foreach (string id in expired) accuracyPenalties.Remove(id);

            expired.Clear();
            foreach (var pair in attackSpeedBuffs)
                if (now >= pair.Value.until) expired.Add(pair.Key);
            foreach (string id in expired)
            {
                attackSpeedBuffs.Remove(id);
                actor?.Stats.RemoveAttackSpeedPercentModifier("status:" + id);
            }

            expired.Clear();
            foreach (var pair in movementSpeedBuffs)
                if (now >= pair.Value.until) expired.Add(pair.Key);
            foreach (string id in expired)
            {
                movementSpeedBuffs.Remove(id);
                actor?.Stats.RemoveMovementSpeedPercentModifier("status:" + id);
            }

            expired.Clear();
            foreach (var pair in movementSpeedDebuffs)
                if (now >= pair.Value.until) expired.Add(pair.Key);
            foreach (string id in expired)
            {
                movementSpeedDebuffs.Remove(id);
                actor?.Stats.RemoveMovementSpeedPercentModifier("status:" + id);
            }

            expired.Clear();
            foreach (var pair in damageReductionBuffs)
                if (now >= pair.Value.until) expired.Add(pair.Key);
            foreach (string id in expired)
            {
                damageReductionBuffs.Remove(id);
                actor?.Stats.RemoveDamageTakenModifier("status:" + id + ":physical");
                actor?.Stats.RemoveDamageTakenModifier("status:" + id + ":magical");
            }

            expired.Clear();
            foreach (var pair in basicAttackAugments)
                if (now >= pair.Value.until) expired.Add(pair.Key);
            foreach (string id in expired) basicAttackAugments.Remove(id);
        }

        private void SyncStunBlock()
        {
            if (actor == null) return;
            bool shouldBlock = actor.Alive && Stunned;
            if (shouldBlock == stunBlockApplied) return;
            stunBlockApplied = shouldBlock;
            actor.Motor.SetMotionBlocked(StunMotionBlock, shouldBlock);
        }

        private void OnRestored()
        {
            ClearTransient();
        }

        private static void ValidateEffect(string effectId, float durationSeconds)
        {
            if (string.IsNullOrWhiteSpace(effectId)) throw new ArgumentException("Stable effect identity required.");
            if (float.IsNaN(durationSeconds) || float.IsInfinity(durationSeconds) || durationSeconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationSeconds));
        }
    }
}
