using System;
using System.Collections.Generic;
using System.Linq;

namespace DiceFree.Threat
{
    public readonly struct ThreatTargetCandidate
    {
        public ThreatActorId Actor { get; }
        public bool Valid { get; }
        public bool HasEntry { get; }
        public double Threat { get; }
        public double Distance { get; }
        public ThreatTargetCandidate(ThreatActorId actor, bool valid, bool hasEntry, double threat, double boundaryDistance)
        {
            Actor=actor; Valid=valid; HasEntry=hasEntry;
            Threat=ThreatNumbers.Nonnegative(threat); Distance=ThreatNumbers.Nonnegative(boundaryDistance);
        }
    }
    public static class ThreatTargeting
    {
        public static ThreatActorId? Select(ThreatActorId? current, IEnumerable<ThreatTargetCandidate> candidates, double effectiveReach)
        {
            ThreatNumbers.Nonnegative(effectiveReach);
            var valid=candidates.Where(c=>c.Valid).ToArray();
            var reference=valid.Where(c=>current.HasValue && c.Actor.Equals(current.Value)).ToArray();
            if(reference.Length>0)
            {
                double baseline=reference[0].Threat;
                var challengers=valid.Where(c=>c.HasEntry && (!current.HasValue || !c.Actor.Equals(current.Value)) &&
                    c.Threat>baseline*(c.Distance<=effectiveReach?1.10:1.30))
                    .OrderByDescending(c=>c.Threat).ThenBy(c=>c.Distance).ThenBy(c=>c.Actor.Value,StringComparer.Ordinal).ToArray();
                return challengers.Length>0?challengers[0].Actor:current;
            }
            var positive=valid.Where(c=>c.HasEntry && c.Threat>0).OrderByDescending(c=>c.Threat)
                .ThenBy(c=>c.Distance).ThenBy(c=>c.Actor.Value,StringComparer.Ordinal).ToArray();
            if(positive.Length>0) return positive[0].Actor;
            var zero=valid.Where(c=>c.HasEntry).OrderBy(c=>c.Distance).ThenBy(c=>c.Actor.Value,StringComparer.Ordinal).ToArray();
            if(zero.Length>0) return zero[0].Actor;
            var fallback=valid.OrderBy(c=>c.Distance).ThenBy(c=>c.Actor.Value,StringComparer.Ordinal).ToArray();
            return fallback.Length>0?fallback[0].Actor:null;
        }
    }
}
