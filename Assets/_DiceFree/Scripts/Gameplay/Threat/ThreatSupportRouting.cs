using System;
using System.Collections.Generic;
using System.Linq;
using DiceFree.Combat;
using UnityEngine;

namespace DiceFree.Threat
{
    /// <summary>Engagement comes from the authoritative encounter, never from who has a threat entry.</summary>
    public sealed class ThreatSupportEncounter
    {
        public CombatActor Enemy { get; }
        public ThreatEncounterId Encounter { get; }
        public bool Resetting { get; }
        public IReadOnlyList<CombatActor> Participants { get; }
        public ThreatSupportEncounter(CombatActor enemy, ThreatEncounterId encounter, IEnumerable<CombatActor> participants, bool resetting = false)
        {
            if(enemy==null || !encounter.Enemy.IsValid) throw new ArgumentException("Authoritative enemy and encounter required.");
            Enemy=enemy; Encounter=encounter; Resetting=resetting;
            Participants=Array.AsReadOnly(participants.Distinct().ToArray());
        }
    }
    public interface IThreatSupportGeometry
    {
        double BoundaryDistance(CombatActor enemy, CombatActor endpoint);
        bool Visible(CombatActor enemy, CombatActor endpoint);
    }
    /// <summary>Explicit geometry configuration; no change to skill cast-range or cast LOS.</summary>
    public sealed class PhysicsThreatSupportGeometry : IThreatSupportGeometry
    {
        private readonly Func<CombatActor, CombatActor, double> distance;
        private readonly Func<CombatActor, Vector3> rayOrigin;
        private readonly int worldBlockerMask;
        public PhysicsThreatSupportGeometry(Func<CombatActor, CombatActor, double> boundaryDistance,
            Func<CombatActor, Vector3> rayOrigin, int worldBlockerMask)
        {
            distance=boundaryDistance ?? throw new ArgumentNullException(nameof(boundaryDistance));
            this.rayOrigin=rayOrigin ?? throw new ArgumentNullException(nameof(rayOrigin));
            this.worldBlockerMask=worldBlockerMask;
        }
        public double BoundaryDistance(CombatActor enemy, CombatActor endpoint) => ThreatNumbers.Nonnegative(distance(enemy,endpoint));
        public bool Visible(CombatActor enemy, CombatActor endpoint) =>
            !Physics.Linecast(rayOrigin(enemy),rayOrigin(endpoint),worldBlockerMask,QueryTriggerInteraction.Ignore);
    }
    public static class ThreatSupportRouting
    {
        public static bool SameRecipientParty(CombatActor recipient, CombatActor participant) =>
            recipient!=null && participant!=null && (recipient==participant ||
                recipient.GetComponent<ICombatPartyMembership>()?.SameParty(participant)==true);

        public static IEnumerable<ThreatSupportCandidate> Candidates(CombatActor source, CombatActor recipient,
            IEnumerable<ThreatSupportEncounter> encounters, Func<CombatActor,string> worldInstance,
            IThreatSupportGeometry geometry)
        {
            if(source==null || recipient==null || !source.Alive || !recipient.Alive) yield break;
            string context=worldInstance(recipient);
            if(string.IsNullOrEmpty(context) || worldInstance(source)!=context) yield break;
            foreach(var frame in encounters)
            {
                if(frame.Resetting || frame.Enemy==null || !frame.Enemy.Alive || worldInstance(frame.Enemy)!=context ||
                    !frame.Participants.Any(a=>a!=null && a.Alive && SameRecipientParty(recipient,a))) continue;
                double sourceDistance=geometry.BoundaryDistance(frame.Enemy,source);
                double recipientDistance=geometry.BoundaryDistance(frame.Enemy,recipient);
                yield return new ThreatSupportCandidate(frame.Encounter,true,
                    sourceDistance,sourceDistance<=30 && geometry.Visible(frame.Enemy,source),
                    recipientDistance,recipientDistance<=30 && geometry.Visible(frame.Enemy,recipient));
            }
        }
    }
}
