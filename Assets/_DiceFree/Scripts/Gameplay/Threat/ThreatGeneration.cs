using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceFree.Threat
{
    public enum ThreatRecovery { Active, Potion, Drain, Passive, Environment }
    public enum ThreatControl { Hard, ActionRestriction, MovementRestriction, Soft }

    public readonly struct ThreatFactors
    {
        public double Skill { get; }
        public double Categories { get; }
        public static ThreatFactors Identity => new(1, Array.Empty<double>());
        public ThreatFactors(double skill, IEnumerable<double> independentCategoryModifiers)
        {
            Skill = ThreatNumbers.Nonnegative(skill);
            double product = 1;
            foreach (double modifier in independentCategoryModifiers ?? throw new ArgumentNullException(nameof(independentCategoryModifiers)))
                product = ThreatNumbers.Nonnegative(product * ThreatNumbers.Nonnegative(modifier));
            Categories = product;
        }
        public double Apply(double resolvedBase) => ThreatNumbers.Nonnegative(ThreatNumbers.Nonnegative(resolvedBase) * Skill * Categories);
    }

    /// <summary>Facts supplied by the authoritative spatial/engagement adapter, not inferred from threat entries.</summary>
    public readonly struct ThreatSupportCandidate
    {
        public ThreatEncounterId Enemy { get; }
        public bool EligibleEncounter { get; }
        public double SourceBoundaryDistance { get; }
        public double RecipientBoundaryDistance { get; }
        public bool SourceVisible { get; }
        public bool RecipientVisible { get; }
        public ThreatSupportCandidate(ThreatEncounterId enemy, bool aliveEngagedSameInstanceAndPermittedParty,
            double sourceBoundaryDistance, bool sourceVisible, double recipientBoundaryDistance, bool recipientVisible)
        {
            Enemy = enemy; EligibleEncounter = aliveEngagedSameInstanceAndPermittedParty;
            SourceBoundaryDistance = ThreatNumbers.Nonnegative(sourceBoundaryDistance);
            RecipientBoundaryDistance = ThreatNumbers.Nonnegative(recipientBoundaryDistance);
            SourceVisible = sourceVisible; RecipientVisible = recipientVisible;
        }
        public bool Eligible => EligibleEncounter &&
            ((SourceBoundaryDistance <= 30 && SourceVisible) || (RecipientBoundaryDistance <= 30 && RecipientVisible));
    }

    public static class ThreatGeneration
    {
        public static double Damage(double hpLoss, double conventionalAbsorption, double manaAbsorption) =>
            ThreatNumbers.Add(ThreatNumbers.Add(hpLoss, conventionalAbsorption), manaAbsorption);
        public static double ControlBasis(double enemyMaximumHp, int currentClassLevel)
        {
            if (currentClassLevel < 1) throw new ArgumentOutOfRangeException(nameof(currentClassLevel));
            return Math.Min(.0075 * ThreatNumbers.Nonnegative(enemyMaximumHp), 15d * currentClassLevel);
        }
        public static double Control(double enemyMaximumHp, int level, double beforeSeconds, double afterSeconds,
            ThreatControl kind, double? authoredWeight = null)
        {
            ThreatNumbers.Nonnegative(beforeSeconds); ThreatNumbers.Nonnegative(afterSeconds);
            double weight = kind switch {
                ThreatControl.Hard => 1, ThreatControl.ActionRestriction => .6,
                ThreatControl.MovementRestriction => .4, ThreatControl.Soft => .2,
                _ => throw new ArgumentOutOfRangeException(nameof(kind)) };
            if (authoredWeight.HasValue) weight = ThreatNumbers.Nonnegative(authoredWeight.Value);
            return ThreatNumbers.Nonnegative(ControlBasis(enemyMaximumHp, level) * Math.Max(0, afterSeconds - beforeSeconds) * weight);
        }
        public static double Displacement(double enemyMaximumHp, int level, bool actuallySucceeded, double equivalentSeconds = .5) =>
            ThreatNumbers.Nonnegative(ControlBasis(enemyMaximumHp, level) * ThreatNumbers.Nonnegative(equivalentSeconds) * (actuallySucceeded ? 1 : 0));
        public static double Healing(double actualRestored, ThreatRecovery kind, double? authoredCoefficient = null)
        {
            double coefficient = kind switch {
                ThreatRecovery.Active => .5, ThreatRecovery.Potion => .2,
                ThreatRecovery.Drain or ThreatRecovery.Passive or ThreatRecovery.Environment => 0,
                _ => throw new ArgumentOutOfRangeException(nameof(kind)) };
            if(authoredCoefficient.HasValue) coefficient=ThreatNumbers.Nonnegative(authoredCoefficient.Value);
            return ThreatNumbers.Nonnegative(ThreatNumbers.Nonnegative(actualRestored) * coefficient);
        }
        public static double Shield(double remainingBefore, double remainingAfter, bool allyCapable, double? authoredCoefficient = null) =>
            ThreatNumbers.Nonnegative(Math.Max(0, ThreatNumbers.Nonnegative(remainingAfter) - ThreatNumbers.Nonnegative(remainingBefore)) *
                (authoredCoefficient.HasValue ? ThreatNumbers.Nonnegative(authoredCoefficient.Value) : allyCapable ? .25 : 0));

        // Call once per healed recipient, once per independent shield, or once
        // for the union of a shared pool's recipients. Empty sets discard budget.
        public static IReadOnlyList<ThreatContribution> RouteSupport(ThreatActorId source, string cause,
            ThreatCategory category, double budget, IEnumerable<ThreatSupportCandidate> candidates)
        {
            ThreatNumbers.Nonnegative(budget);
            if (category != ThreatCategory.Healing && category != ThreatCategory.ShieldApplication)
                throw new ArgumentException("Only healing and shield application use support routing.");
            var targets = candidates.Where(c => c.Eligible).Select(c => c.Enemy).Distinct().ToArray();
            if (targets.Length == 0 || budget == 0) return Array.Empty<ThreatContribution>();
            return Array.AsReadOnly(targets.Select(e => ThreatContribution.Generated(e, source, cause, category, budget / targets.Length)).ToArray());
        }
    }
}
