using System.Collections.Generic;
using System.Linq;
using DiceFree.Combat;
using UnityEngine;

namespace DiceFree.Threat
{
    /// <summary>Loaded navigation owners register authored extents, including additive maps.</summary>
    public static class ThreatSpaces
    {
        private sealed class Region { public Object Owner; public string Key; public Bounds Bounds; }
        private static readonly List<Region> regions=new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()=>regions.Clear();
        public static void Register(Object owner,string key,Bounds bounds)
        { Unregister(owner); regions.Add(new Region {Owner=owner,Key=key,Bounds=bounds}); }
        public static void Unregister(Object owner)=>regions.RemoveAll(r=>r.Owner==owner || r.Owner==null);
        public static string ContextOf(CombatActor actor)
        {
            var point=actor.transform.position;
            // Smaller explicitly registered rooms take priority over an enclosing world rectangle.
            var found=regions.Where(r=>r.Owner!=null && point.x>=r.Bounds.min.x && point.x<=r.Bounds.max.x &&
                point.z>=r.Bounds.min.z && point.z<=r.Bounds.max.z)
                .OrderBy(r=>r.Bounds.size.x*r.Bounds.size.z).ThenBy(r=>r.Key,System.StringComparer.Ordinal).FirstOrDefault();
            return found?.Key ?? (string.IsNullOrEmpty(actor.gameObject.scene.path)?actor.gameObject.scene.name:actor.gameObject.scene.path);
        }
    }
}
