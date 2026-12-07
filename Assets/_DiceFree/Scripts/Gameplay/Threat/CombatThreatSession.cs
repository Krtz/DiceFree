using System;
using System.Collections.Generic;
using System.Linq;
using DiceFree.Combat;

namespace DiceFree.Threat
{
    public interface IThreatGenerationPolicy
    {
        ThreatFactors Factors(CombatActor source, ThreatCategory category, string effectId);
        // Must supply authoritative living/non-resetting engagement, instance,
        // approved party scope and both independent geometry endpoints.
        IEnumerable<ThreatSupportCandidate> SupportCandidates(CombatActor source, CombatActor recipient);
    }
    public interface IThreatDirectPolicy
    {
        bool PrepareHostile(CombatActor source,CombatActor target,bool positiveOutcome);
    }
    public interface IThreatCommitPolicy
    {
        IEnumerable<ThreatContribution> PrepareCommit(IEnumerable<ThreatContribution> resolved);
    }

    /// <summary>Explicitly installed by an authoritative simulation. Does not select AI targets.</summary>
    public sealed class CombatThreatSession : IDisposable
    {
        private sealed class Binding
        {
            public CombatActor Actor;
            public ThreatActorId Id;
            public ThreatEncounterId? Enemy;
            public Action<CombatActor, DamageResult> Damage;
            public CombatStatusController Status;
        }
        private sealed class ActionScope : IDisposable
        {
            private CombatThreatSession owner;
            public ActionScope(CombatThreatSession owner) { this.owner = owner; }
            public void Dispose() { var session = owner; owner = null; session?.FinishAction(); }
        }
        private readonly ThreatAuthority authority;
        private readonly IThreatGenerationPolicy policy;
        private readonly Dictionary<CombatActor, Binding> actors = new();
        private readonly List<ThreatContribution> pending = new();
        private readonly Func<long> tick;
        private readonly Func<double> clock;
        private Guid actionId;
        private bool disposed;
        public event Action<ThreatCommit> Committed;
        public CombatThreatSession(ThreatAuthority authority, IThreatGenerationPolicy policy, Func<long> tick, Func<double> clock)
        {
            this.authority = authority ?? throw new ArgumentNullException(nameof(authority));
            this.policy = policy ?? throw new ArgumentNullException(nameof(policy));
            this.tick = tick ?? throw new ArgumentNullException(nameof(tick));
            this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }
        public void Register(CombatActor actor, ThreatActorId hostIdentity, bool enemy)
        {
            if (disposed) throw new ObjectDisposedException(nameof(CombatThreatSession));
            if (actor == null || !hostIdentity.IsValid || actors.ContainsKey(actor) || actors.Values.Any(b => b.Id.Equals(hostIdentity)))
                throw new ArgumentException("Register each actor once using a unique host-assigned identity.");
            var binding = new Binding { Actor = actor, Id = hostIdentity, Status = actor.GetComponent<CombatStatusController>() };
            if (enemy) binding.Enemy = authority.OpenEnemy(hostIdentity);
            binding.Damage = (source, result) => Damage(actor, source, result);
            actors.Add(actor, binding);
            actor.Health.PacketResolved += binding.Damage;
            actor.Health.ZeroHostileAttempt += binding.Damage;
            actor.Health.HealingResolved += Healing;
            actor.Health.ShieldApplied += Shield;
            if (binding.Status != null) binding.Status.ControlResolved += Control;
        }
        public ThreatEncounterId PromoteEnemy(CombatActor actor)
        {
            var binding=actors[actor];
            binding.Enemy=authority.OpenEnemy(binding.Id);
            var status=actor.GetComponent<CombatStatusController>();
            if(binding.Status!=status)
            {
                if(binding.Status!=null) binding.Status.ControlResolved-=Control;
                binding.Status=status;
                if(status!=null) status.ControlResolved+=Control;
            }
            return binding.Enemy.Value;
        }
        public ThreatEncounterId ResetEnemy(CombatActor actor)
        {
            var binding=actors[actor]; binding.Enemy=authority.ResetEnemy(binding.Enemy.Value); return binding.Enemy.Value;
        }
        public void DemoteEnemy(CombatActor actor){if(actors.TryGetValue(actor,out var binding))binding.Enemy=null;}
        public void Unregister(CombatActor actor)
        {
            if(!actors.Remove(actor,out var b)) return;
            if(b.Actor!=null && b.Actor.Health!=null)
            {
                b.Actor.Health.PacketResolved-=b.Damage; b.Actor.Health.ZeroHostileAttempt-=b.Damage;
                b.Actor.Health.HealingResolved-=Healing; b.Actor.Health.ShieldApplied-=Shield;
                if(b.Status!=null) b.Status.ControlResolved-=Control;
            }
        }
        public IDisposable BeginAction(Guid id)
        {
            if (disposed) throw new ObjectDisposedException(nameof(CombatThreatSession));
            if (id == Guid.Empty || actionId != Guid.Empty) throw new InvalidOperationException("Use one scope around the complete resolved composite action.");
            actionId = id; return new ActionScope(this);
        }
        private void FinishAction()
        {
            var id = actionId; actionId = Guid.Empty;
            if (pending.Count == 0) return;
            var contributions = pending.ToArray(); pending.Clear();
            if (!disposed) { var commit = Resolve(id, contributions); Committed?.Invoke(commit); }
        }
        private ThreatCommit Resolve(Guid id, IEnumerable<ThreatContribution> contributions)
        {
            var prepared=(policy is IThreatCommitPolicy batch ? batch.PrepareCommit(contributions) : contributions).ToArray();
            // Death/reset may invalidate every staged outcome before an action closes.
            return prepared.Length==0?new ThreatCommit(id,authority.Sequence,false,Array.Empty<ThreatEncounterId>(),Array.Empty<ThreatTrace>()):
                authority.Resolve(new ResolvedThreatAction(id,tick(),clock(),prepared));
        }
        private void Submit(IEnumerable<ThreatContribution> contributions)
        {
            var copy = contributions.ToArray();
            if (disposed || copy.Length == 0) return;
            if (actionId != Guid.Empty) pending.AddRange(copy);
            else { var commit = Resolve(Guid.NewGuid(), copy); Committed?.Invoke(commit); }
        }
        private bool Source(CombatActor source, out Binding binding)
        {
            binding = null;
            return !disposed && source != null && source.Alive && actors.TryGetValue(source, out binding);
        }
        private void Direct(CombatActor source, CombatActor target, Guid cause, ThreatCategory category, string effect, double basis)
        {
            if(policy is IThreatDirectPolicy filter && !filter.PrepareHostile(source,target,basis>0)) return;
            if (cause == Guid.Empty || !Source(source, out var from) || target == null || source.Faction == target.Faction ||
                !actors.TryGetValue(target, out var to) || !to.Enemy.HasValue) return;
            double amount = policy.Factors(source, category, effect).Apply(basis);
            Submit(new[] { ThreatContribution.Generated(to.Enemy.Value, from.Id, cause.ToString("N"), category, amount) });
        }
        private void Damage(CombatActor target, CombatActor source, DamageResult result) =>
            Direct(source, target, result.resolutionId, ThreatCategory.Damage, result.threatSkillId,
                ThreatGeneration.Damage(result.applied, result.conventionalAbsorbed, result.manaAbsorbed));
        private void Control(ResolvedControl outcome)
        {
            if (outcome.Source == null || outcome.Target == null) return;
            Direct(outcome.Source, outcome.Target, outcome.Id, ThreatCategory.TimedControl, outcome.EffectId,
                ThreatGeneration.Control(outcome.Target.Health.Maximum, outcome.Source.Stats.Level, outcome.Before, outcome.After, outcome.Kind,outcome.AuthoredWeight));
        }
        private void Support(CombatActor source, Guid id, string effect, ThreatCategory category, double basis, IEnumerable<CombatActor> recipients)
        {
            if (!Source(source, out var from) || basis == 0) return;
            var candidates = recipients.Where(r => r != null && r.Alive).Distinct()
                .SelectMany(r => policy.SupportCandidates(source, r)).ToArray();
            var amount = policy.Factors(source, category, effect).Apply(basis);
            Submit(ThreatGeneration.RouteSupport(from.Id, id.ToString("N"), category, amount, candidates));
        }
        private void Healing(ResolvedHealing outcome) =>
            Support(outcome.Source, outcome.Id, outcome.EffectId, ThreatCategory.Healing, ThreatGeneration.Healing(outcome.Restored, outcome.Kind,outcome.AuthoredCoefficient), new[] { outcome.Recipient });
        private void Shield(ResolvedShieldApplication outcome) =>
            Support(outcome.Source, outcome.Id, outcome.EffectId, ThreatCategory.ShieldApplication,
                ThreatGeneration.Shield(outcome.Before, outcome.After, outcome.AllyCapable,outcome.AuthoredCoefficient), outcome.Recipients);
        // Explicit successful displacement is reported by the movement resolver,
        // never inferred from ordinary locomotion, teleports or collision separation.
        public void Displacement(CombatActor source, CombatActor target, Guid causalOutcome, bool succeeded, double equivalentSeconds = .5)
        {
            if (source == null || target == null) return;
            Direct(source, target, causalOutcome, ThreatCategory.Displacement, null,
                ThreatGeneration.Displacement(target.Health.Maximum, source.Stats.Level, succeeded, equivalentSeconds));
        }
        public void Dispose()
        {
            if (disposed) return; disposed = true; pending.Clear();
            foreach (var b in actors.Values)
            {
                if (b.Actor == null) continue;
                b.Actor.Health.PacketResolved -= b.Damage;
                b.Actor.Health.ZeroHostileAttempt -= b.Damage;
                b.Actor.Health.HealingResolved -= Healing;
                b.Actor.Health.ShieldApplied -= Shield;
                if (b.Status != null) b.Status.ControlResolved -= Control;
            }
            actors.Clear(); Committed = null;
        }
    }
}
