# Shared threat foundation — 2026-12-07

The first implementation slice adds a server-owned, transactional threat store and an isolated multiplayer diagnostic fixture. Normal world enemies still use their existing AI threat logic. Generation adapters, targeting, manipulation, encounter lifecycle, disengagement and player-facing UI remain later migration gates; this is not a completed combat migration.

Branch: `feat/verdant-wilds`, local base `3c041005`, with existing unrelated working-tree changes preserved. The approved remote [implementation specification](THREAT_SYSTEM_IMPLEMENTATION_SPEC.md) and [acceptance matrix](THREAT_SYSTEM_ACCEPTANCE_TESTS.md) were fetched before editing. The specification blob was `bb108c63ed5d79aea50eaa9112ed3a4b68b2987a`. Their historical “not executed” status describes the design documents; this report records implementation evidence separately.

The approved current-class-level CC cap and advancement reset remain unchanged. CC/taunt chaining has no new global restriction. Mana, skill costs, class damage coefficients and authored encounter balance were not changed.

## Foundation implementation

- `Assets/_DiceFree/Scripts/Gameplay/Threat/ThreatContracts.cs`: immutable resolved actions, contributions, encounter handles, snapshots, traces and commits; finite nonnegative double accounting; host-assigned string actor identities scoped by session and encounter generation.
- `Assets/_DiceFree/Scripts/Gameplay/Threat/ThreatAuthority.cs`: independently keyed enemy tables, injected authority check, simulation-thread mutation guard, ordered resolution, whole-action staging and atomic commit. Numerical catch-up reads the pre-action table before independent contributions, regardless of callback/list order. A commit returns each changed enemy once for subsequent targeting reevaluation; AI dispatch is not connected yet.
- `ThreatReplica`: frozen client read models with session, generation and sequence checks. Clients cannot submit contributions through this API.
- `Assets/_DiceFree/Scripts/Application/NetworkWorldLab.cs`: opt-in development fixture (`-diceFreeThreatProbe 1`) using the existing real host/client transport. Only the server creates an authority. The guest receives committed values and inactivity state. Its probe request selects two fixed server-authored resolutions; client amounts are ignored, arbitrary numerical commands rejected, further probe steps rejected. Probe hosts bind localhost. Normal lab operation without the flag retains its existing behavior.

The core lives in the existing Gameplay assembly and depends on no Unity objects, network transport, editor, save system or UI. Application owns the network adapter. No new assembly dependency cycle was introduced.

Actions and causal outcome IDs are deduplicated per enemy encounter. Adapters must assign canonical IDs at the original resolution boundary; generating a new ID at each legacy callback would defeat causal deduplication. Distinct delayed impacts/ticks need distinct resolutions and current authoritative impact time. Old encounter handles cannot write after reset. Reset clears storage and dedup state through a new encounter generation; actual reset gameplay remains Gate L.

Positive credited deltas, including numerical taunt catch-up, refresh inactivity. Zero deltas do not. This stores the approved timer state without implementing provisional decay yet. More than one independent numerical taunt against one enemy inside one composite action is rejected atomically until its ordering policy is approved; ordinary independent chained taunts remain valid.

## Source audit and migration points

The current source was audited before implementing the store. A searchable file/count index is included in the evidence directory; the following findings guide the remaining adapters.

| Producer or consumer | Current behavior and migration requirement |
| --- | --- |
| `AI/AggroBehaviour.cs` | Owns a float threat dictionary, HP-only damage callback, recent-attacker behavior, challenge and concealment paths. Replace coherently during generation/targeting migration rather than run two live tables. Preserve authored pursuit/reset distinctions. |
| `Application/BriarbackChieftainEncounter.cs` | Separate float table and challenge receiver; scripted axe/smash targeting differs from ordinary primary aggro. Preserve wind-up target and explicit immunity/script exceptions. |
| `Combat/Health.cs` | `PacketResolved` is richer than `Damaged`, but its absorbed amount currently conflates incoming redirection with absorption. Separate conventional shield absorption, Mana absorption and redirected packet provenance before using it as damage threat. Healing notifications lose original caster and recovery category; add resolved attribution rather than infer the healer from the recipient. |
| `Combat/MageSkillCaster.cs` | Mana absorption shares `IIncomingDamageRedirector`; record actual absorbed damage without changing Mana consumption or treating all redirects as shields. |
| `Combat/CombatStatusController.cs` | Record canonical effect identity, before/after remaining duration and actual post-resistance outcome without changing status stacking. |
| `Combat/DefenderSkillCaster.cs` | Existing challenge has authored margin/duration and Resolve reward. Preserve values; do not silently invent a flat/percentage curve or duplicate rewards. |
| `Combat/CombatActor.cs` | Current combat state partly derives from attack targets; concealment affects targeting and cancels attacks. Separate engagement, stored threat and validity in later phases. Unity runtime entity IDs are not stable network actor identities. |
| `Application/QuilboarCombat.cs` | Protect-ranged-ally behavior directly orders attacks. Treat as an authored assist exception, not universal social aggro. |
| `Application/IronpineWildlife.cs` | Preserve existing Howl range/cap/cooldown and hard-CC interruption when social recruitment migrates. |
| Psion/Acolyte summons and image lifecycles | Give independent targetable summons their own host identities; implement attribution, disappearance and approved transfers at their lifecycle boundaries. No new transfer fractions were invented. |
| Existing multiplayer lab | Server owns simulation and guests consume snapshots; suitable for the isolated transport proof, not evidence that all class skills or normal world enemies are already migrated. |

## Validation and scope

Validation used the Unity 6000.6.3f1 QA checkout at `T:/TEMP/DiceFree-Roadwarden-QA`, with implementation source hashes matched to the main checkout. Reusable runners are under `tools/validation/`.

| Gate row | Evidence and result |
| --- | --- |
| F01 | Authority revocation, thread ownership, immutable snapshot and stale/cross-session rejection checks; separate Windows host and guest verify replicated values, inactivity state and rejection of arbitrary client threat. This is a controlled resolved-event fixture, not full class gameplay. |
| F02 | Same-tick taunt-before-damage gives 24500; damage-before-taunt gives 35500, following execution order without role priority. |
| F03 | Composite catch-up plus 4000 damage and 1080 already-resolved CC gives 29580. Multi-enemy commit exposes complete state and one changed-enemy notification each. Ordinary AI reevaluation wiring remains Gate T. |
| F04 | Same-action and causal replays credit once; old duplicates safely no-op after later actions; resolved wrapper cannot acquire later partial outcomes; distinct delayed ticks count independently. |
| F05 | Fractional `500/3` shares preserve the budget. Nonfinite, negative and overflowing input is rejected without partial table/sequence mutation; valid retry succeeds. |

The core harness passed **48 assertions**, and the final two-process transport run passed **7 checks**. The final development Windows build succeeded with **zero build errors and zero build-report warnings**; editor recompilation also succeeded, with preexisting compiler/package warnings recorded separately. The final host and guest logs contained no exception/error/warning matches. Final results, logs and build metadata are stored in [the evidence directory](validation/threat-foundation-2026-12-07/).

Earlier sandboxed runs passed transport checks but logged an existing audio `PlayerPrefs` write failure under restricted registry access. A repeat outside that restriction exposed a runner race: a fresh guest report was compared against an older host report. The runner now waits for matching committed sequences before checking values. That corrected run passed with clean logs; the earlier reports remain in the external work directory for diagnosis. No gameplay fix was needed for this report-publication race.

Reproduce the core harness with:

```powershell
unity command run_script --project-path T:\TEMP\DiceFree-Roadwarden-QA --file T:\TEMP\DiceFree-Options\tools\validation\ThreatFoundationValidation.cs --entry ThreatFoundationValidation.Run --json
```

Build using `BuildThreatFoundation.Schedule` from the same directory, then run `Invoke-ThreatFoundationNetwork.ps1 -Executable <built DiceFree.exe> -OutputRoot <evidence directory>`. The network runner starts hidden local processes, captures authoritative and replicated reports, and stops only the exact executable processes it owns. It uses the existing development-lab profile rather than normal saved Echoes.

## Next migration gate

Gate G starts with authoritative resolved-outcome provenance: distinguish shield/Mana absorption from redirected damage, retain original healer/category attribution, and expose canonical CC before/after outcomes. Then derive approved generation amounts and route support without changing combat formulas. Wire the shared table into AI at Gate T and retire duplicate owners together.

Section 9's remaining policy choices still need review before their relevant gates, including cross-party support scope, genuinely stacking CC/partial displacement, geometry/reach details, summon splits, nested fixates, leash/recruit ordering and UI scope/cadence. No unspecified gameplay choices were silently finalized in this foundation.

No normal scenes, saved characters, live AI consumers or class coefficients were modified by this slice. No commit, push or merge was performed.
