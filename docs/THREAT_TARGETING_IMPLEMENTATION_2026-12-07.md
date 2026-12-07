# Shared enemy targeting — 2026-12-07

Normal enemy AI now consumes the shared threat store. Generic aggro, Ironpine wildlife and the Briarback Chieftain no longer maintain competing numerical threat or recent-attacker selection. This is the live local/host AI migration; detailed threat HUD, provisional decay and the remaining class/manipulation/lifecycle gates are not declared complete.

Branch `feat/verdant-wilds`, local base `3c041005`. Existing unrelated WIP was preserved. Before editing, relevant source was reread and backed up under `T:/TEMP/DiceFree-Threat/2026-12-07-targeting/Before`; later added migration points have corresponding backups. Main and QA source hashes are included with the validation evidence.

## Runtime ownership and targeting

- `WorldThreatSimulation` owns the local/host session and assigns stable session-local actor IDs. Combat actors register on enable and unregister on disable/despawn. Remote lab clients do not create or mutate the world authority. Gameplay has no dependency on Netcode or UI; Application configures the lab authority role and restores offline authority when leaving the lab.
- `ThreatAgent` holds engagement, primary target and target overrides separately from the numerical store. Targetable summons keep independent entries. Their living owner/party can participate as fallback targets; image disappearance removes its own threat rather than copying that total to the owner.
- `ThreatTargeting` applies strict 110% switching inside the enemy's effective auto-attack reach and 130% outside. Actual `BasicAttack.Reach` includes its authored override/bonuses; a missing attack definition uses the approved 2m fallback. Highest qualifying threat wins, then closest combat boundary, then stable actor identity. No epsilon is added to gameplay thresholds.
- Invalid references have no threshold protection: positive entries precede zero entries, followed by eligible engaged participants without entries. A selected no-entry fallback receives only the approved one-point seed. Party engagement itself does not seed everyone.
- Relevant commits, death, reduction and concealment/reveal cause immediate reevaluation. Spatial checks run every 500ms with actor-ID-derived staggering. BasicAttack cancellation during a cast or stun does not erase the stored ordinary reference.
- Forced taunt precedes an ordinary fixate; an explicit hard-scripted fixate can take precedence while respecting absolute validity. Expired ordinary fixates restore the valid pre-fixate reference before normal thresholds. Nested fixates are rejected until their policy is authored. No existing attack's temporary ability target was converted into a primary-aggro override.

Geometry uses the existing combat contract: 3D center distance minus world-space combat radii, inclusive reach, and the existing 0.8m LOS origins against world layer 9. `ThreatSpaces` registers the baked navigation source bounds of loaded maps, so an actor moved into an additive map is classified by position rather than its persistent owning GameObject scene. Waiting rooms register their smaller independent regions. Current maps have separate authored extents and one active instance per map; overlapping future worlds/instances will need explicit region configuration.

## Encounter and action integration

The generic `AggroBehaviour` float dictionary, latest-attacker override and summon-to-owner threat substitution were removed. The Chieftain's separate float dictionary was also removed. Its axe ranking reads the shared store; forced-taunt immunity, locked smash target and scripted wind-up remain intact. Guard recruitment enters ordinary engagement without overwriting an active primary.

Ironpine wildlife keeps its custom animations, habitat/territory, investigation, encounter positioning, lunge/pounce and Howl behavior. Its ordinary target comes from the same shared selector, including healer/CC/shield threat. Howl retains the authored recruitment radius/cap/cooldowns and interrupts; recruitment does not copy another enemy's table. The quillboar guard's existing protection movement remains, with initial engagement routed through the shared owner.

Challenge preserves the existing positive authored margin as a flat catch-up bonus with zero percentage; it does not invent a new rank curve. Numerical catch-up and successful suppression credit resolve together. Immune bosses still receive numerical catch-up, without forced targeting or suppression credit. Existing immunity policy is retained. Susceptible casts are interrupted through their existing interrupt interface, and known wildlife, quillboar, frontier and ritual skill-start gates respect forced taunt while cooldowns continue.

Nested `BeginResolvedAction` scopes group immediate skill casts, basic impacts and child hit effects, targeted projectile callbacks, Shield Bash, priest bursts, Quicksand pulses, and relevant authored enemy impacts. Damage and CC from one scoped action commit before selection. Zero-outcome hostile attempts are included in normalization: an idle enemy seeds the initiating actor only when that complete action has no positive contribution for that actor. This avoids an extra one-point seed when a zero-damage hit still applies successful CC.

Commit normalization also discards staged portions whose source died/departed or whose enemy encounter was reset during that same action. A fully discarded batch is a safe no-op. Thus a lethal scoped hit cannot throw on its cleared encounter handle, and source death cannot reintroduce personal threat already removed by death cleanup.

Ordinary returns clear the encounter and heal gradually, without an instant full refill on arrival. A valid in-boundary hostile outcome can freshly reengage an ordinary return. Existing boss-tagged dungeon/lair/crucible contexts use full-HP, protected returns; owned reset immunity is released on completion. These current-content adapters do not replace the remaining authored lifecycle review or delayed-effect encounter stamping.

Deaths and object removal clear personal entries without a generic return of summon threat to an owner. Resurrection restores no old threat. Concealment reduction is applied once to the shared table, preserving the existing float-authored retention. Temporarily concealed actors retain their remaining stored values while being ineligible for ordinary targeting.

## Validation

QA Unity 6000.6.3f1: `T:/TEMP/DiceFree-Roadwarden-QA`. Source is mirrored from `T:/TEMP/DiceFree-Options`. Final evidence is under [validation/threat-targeting-2026-12-07](validation/threat-targeting-2026-12-07/).

- **57 targeting and normal-AI assertions passed.** Coverage includes exact/nearest-representable threshold boundaries, effective reach, highest-qualified selection, stable ties, invalid-reference priority, actual Health support generation, latest-attacker removal, taunt/immunity, concealment, resurrection, fixate restoration, spatial reevaluation, ordinary and boss returns, atomic zero-damage-plus-CC opening, lethal scoped hits, source death during a composite, independent image/owner fallback and map-context separation.
- **100 generation assertions and 48 foundation assertions passed** again against the migrated source, with zero new console errors and warnings in the isolated regression run.
- **15 authored Cornberg smoke assertions passed** using a temporary profile. The loaded scene contained 124 combat actors, 123 shared agents and 22 wildlife controllers. Actual normal enemies and wildlife retained the primary below threshold and switched above it; the Chieftain remained immune to forced taunt, received one numerical catch-up, ranked axes from shared threat and kept its locked smash target. The later reset/summon refinements were separately covered by the final isolated regressions.
- The Windows development build and final host/client proof are recorded in the evidence directory. The transport runner's `-Generation -Targeting` mode exercises actual generic AI, checks host-only world authority, preserves aggro at 1099 against a 1000 reference and switches at 1101, replicates the exact observed result, and rejects fixture replay. This is a bounded transport fixture, not a full co-op encounter playthrough.

Final Windows build: `T:/TEMP/DiceFree-Roadwarden-QA/Builds/ThreatTargeting-20261207-174330/DiceFree.exe`, succeeded with zero build errors and zero build-report warnings. All **12 host/client checks passed**, with no error/exception/warning matches in the final player logs. Both owned test processes were stopped. QA was left at StartMenu in Edit Mode with zero combat actors. All 27 changed/new runtime source files matched the main checkout by SHA-256.

An early Cornberg inspection was issued while the scene was still loading and timed out in Unity Pipeline's 5-second main-thread gate. Its recorded error was a tool request timeout, not an AI exception. The scene subsequently loaded and passed its smoke test. Integral test expectations were also corrected to use the exact legacy float retention and actual resolved control durations; no gameplay rounding was introduced. Final regression assertions have individual pass/fail evidence.

Reproduce the isolated suites through `unity command run_script` with `ThreatTargetingValidation.Run`, `ThreatGenerationValidation.Run` and `ThreatFoundationValidation.Run` while QA is in StartMenu Play Mode. `ThreatTargetingWorldSmoke.Run` requires Cornberg Play Mode and an explicit temporary Echo save root; it modifies only that play session. `BuildThreatTargeting.Schedule` builds the Windows player. Use `Invoke-ThreatFoundationNetwork.ps1 -Executable <built exe> -OutputRoot <output> -Generation -Targeting` for the process-separated proof. The runner stops only its owned executable processes.

## Remaining gates

The world adapter currently has identity generation multipliers; no class multiplier or new class tuning was invented. Explicit summon transfer fractions/splits, genuinely stacking class-managed controls, the custom priest/acolyte control adapters, full delayed-packet encounter provenance, provisional disengagement/decay, detailed replicated HUD and broader co-op dungeon/class regression remain later work. Particularly, stale launched effects after a completed boss reset still need the lifecycle gate's launch/impact encounter stamping; this migration does not claim that protection is complete.

Other specially scripted dungeon controllers still need their integration gate's targeting/override audit. The validated live migration here covers generic AggroBehaviour, Ironpine wildlife and the Chieftain, rather than declaring every authored dungeon mechanic migrated.

Persistent GameObjects moving between worlds are correctly excluded from targeting through position-based context, but their old entries in other still-engaged tables need explicit departure cleanup in the lifecycle gate.

Mana, skill costs, class damage coefficients, loot/quest credit and saved-character formats were not changed. No scene files were edited. No commit, push or merge was performed.
