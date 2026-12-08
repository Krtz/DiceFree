# Guardian Tier III and The Forsaken Quarry — consolidated implementation specification
2026-12-08 | Approved through Round 40 | Design complete; runtime work not performed.
Source: [full decision history](classes/GUARDIAN_TIER3_DESIGN.md). This consolidation supersedes stale intermediate proposals, not shared combat rules. Use [threat specification](THREAT_SYSTEM_IMPLEMENTATION_SPEC.md), [threat tests](THREAT_SYSTEM_ACCEPTANCE_TESTS.md), [stats](STATS_AND_DAMAGE.md), [dungeon lifecycle](DUNGEONS_AND_DEATH.md), [loot](LOOT_AND_EQUIPMENT.md). British English player-facing text.

## Class and advancement
Defender Lv60+ with active The Unbroken Shield quest from Frederik Shineshield, Anvilreach, World 2. Clear The Forsaken Quarry, with qualifying contribution, then return to mentor. Create separate Guardian Lv1 manifestation with one earned point and zero purchased ranks. Preserve parent and compatible gear, no new starter items (cancel training sword/shield). One-handed swords only, all normal shields; inherit Defender basic configuration with 1x STR Physical non-elemental damage. No Mana. Choose suitable existing nonmagical knight model, not fixed asset. Register catalogue, preview, portrait, dev room, skill provider, persistence, quest/atlas discovery, and item compatibility. No class-specific bypass of World 2 access. Use existing atomic advancement and gear reconciliation; no duplicated grant or item loss.
Attributes VIT/STR/AGI/INT/SPR: 35/25/8/6/9; growth per additional level 6/3/.8/.7/1. Base HP100, PDEF10, MDEF7, movement5m/s. Global HP=100+15VIT, HPRegen=.1VIT/s. L1 HP625, L150 VIT929 STR472 AGI127.2 INT110.3 SPR158, HP14035, regen92.9/s. Do not change global Mana in Guardian work. Current committed ManaBaseRegeneration=4; user recalls .4; reconcile separately.

## Resolve and six skills
Resolve 0..100, initial zero, no passive regen or combat decay, out of combat -1/3s; use existing incoming raw hostile hit gain basis min(12,2+.03*raw), rolling incoming budget capacity12 replenishes12/s, apply personal multipliers before budget/resource cap. Fractional storage, skill grants separate from incoming budget. Basic attacks do not generate Resolve directly. No Bash/Sweep on Guardian. For each skill r is its own purchased rank and t=(r-1)/(cap-1); rank0 disabled. 
- Provoking Strike (30): valid single-target sword Physical guaranteed hit, noncritical, raw 10+15(r-1)+(1.5+.05(r-1))*STR; cooldown 30-10t seconds; forced taunt 1.5+2.5t seconds before Tenacity; gain 5+5t Resolve once on valid landed hit including full shield absorption. Numerical taunt F=P=0 matches highest; independent ordinary damage threat1x and suppression CC in atomic transaction. No miss/invalid/cancel gains. 
- Challenge (20): non-damaging hostile 5m AoE; CD40-10t; forced taunt2+2t before Tenacity; numerical F=500+2000t, P=0 per enemy. +10 Resolve once if effective, including positive numerical catchup on forced-taunt-immune enemy; empty/ineffective no gain. Both taunts use shared suppression CC weight .6, post-Tenacity actual extension only. No bespoke taunt chaining changes.
- Hold the Line (25): 12m friendly aura self+eligible allies, +20r PDEF AND MDEF, strongest same identity. Personal generated Resolve and generated threat multipliers each 1+.02r; max1.5. Does not scale numerical taunt catchup, stored threat/transfers or zero-default protection. Aura itself no threat. Historical +3.5%/rank superseded.
- Bulwark (30): self only, cost25 Resolve, duration4s, matching Physical OR Magical reduction .30+.25t (not sum), CD22-6t. Incoming raw Resolve basis unchanged; zero mitigation/activation threat.
- Intercede (20): stationary single ally or self, initial range10m, 6s persists regardless subsequent distance, CD20s, cost0 immediate grant0. Both modes personal +100+400t each PDEF/MDEF. Ally mode split eligible hostile direct and DoT Physical/Magical raw before recipient mitigation: p=.20+.40t redirected, 1-p remains; preserve original source/channel/element, no duplicate hit/crit/transfer/Resolve. Each recipient own mitigation. Guardian raw share earns incoming Resolve once, no extra redirection threat. Self mode no redirect, incoming Resolve multiplier 1+p, multiplicative with Hold (max2.4 before caps), not applied to explicit skill gains.
- Iron Guard (25): cost20, CD61-r, 2s voluntary action lock, +500+4500t each PDEF/MDEF; store 100% eligible incoming hostile raw (no cap), direct, DoT including pre-existing, Intercede redirected share once, exclude reflection. Release once at expiry, hard CC or lethal death: 5m centred Physical AoE, each hostile raw stored*(.25+.75t), zero stored means zero damage. Normal 1x damage threat with Hold where eligible; no storage/stance/mitigation threat. Include triggering eligible packet before terminal release recommended; guard coincident events, do not restore dead threat. No new CC immunity.
Shared threat: implement against approved global spec, not older latest-attacker or parent challenge logic. If runtime not ready, sequence prerequisite integration and validate real multiplayer; no parallel Guardian-only threat implementation. Taunts ordinary skills suppression and numerical catchup use shared semantics, no multiplier on catchup. Preserve parent kit except separately authorised global changes (12m friendly aura rule previously approved; audit parent range decoupling from hostile Challenge/Shield Bash; see history GUARDIAN-014).

## Exact approved rank gates
One point/class level1..150; sequential purchases, no free ranks. Use literal arrays below, not regenerated alternative gates.
| Skill | Cap | First | Last | Exact eligibility levels in rank order |
|---|---:|---:|---:|---|
| Provoking Strike | 30 | 1 | 65 | 1, 3, 5, 7, 9, 12, 14, 16, 18, 20, 23, 25, 27, 29, 31, 34, 36, 38, 40, 42, 45, 47, 49, 51, 53, 56, 58, 60, 62, 65 |
| Hold the Line | 25 | 2 | 85 | 2, 5, 8, 12, 15, 19, 22, 26, 29, 33, 36, 40, 43, 46, 50, 53, 57, 60, 64, 67, 71, 74, 78, 81, 85 |
| Challenge | 20 | 3 | 95 | 3, 7, 12, 17, 22, 27, 32, 36, 41, 46, 51, 56, 61, 65, 70, 75, 80, 85, 90, 95 |
| Bulwark | 30 | 6 | 110 | 6, 9, 13, 16, 20, 23, 27, 31, 34, 38, 41, 45, 49, 52, 56, 59, 63, 66, 70, 74, 77, 81, 84, 88, 92, 95, 99, 102, 106, 110 |
| Intercede | 20 | 10 | 120 | 10, 15, 21, 27, 33, 38, 44, 50, 56, 62, 67, 73, 79, 85, 91, 96, 102, 108, 114, 120 |
| Iron Guard | 25 | 12 | 125 | 12, 16, 21, 26, 30, 35, 40, 44, 49, 54, 59, 63, 68, 73, 77, 82, 87, 92, 96, 101, 106, 110, 115, 120, 125 |

Audit: 150 gates, strictly increasing per skill, all 1..125, eligible count >= level for every 1..150; all ranks purchasable by level150, earliest eligibility all by125. 

## Dungeon
The Forsaken Quarry, physical entrance in Coppervein Highlands near Anvilreach. All classes, no minimum level, recommended60, fixed difficulty, 1–4 players, independent of quest. Standard one occupancy per dungeon ID per hosted session, 60s staging with dummy, roster/equipment lock, no late join or class swap, shared reconnect, reset, private rewards and standard extraction. Unlimited free retries. Self-respawn to registered world resurrection point forfeits credit and reward eligibility, no re-entry. Standard healer resurrection before voluntary departure. All players dead OR all 3 friendly NPCs dead => failure; reset. Boss defeated with >=1 NPC alive and >=1 player surviving => victory. Individual dead qualifying Defender remaining in run may earn credit. All active quest eligible Defender60+ participants with damage and/or positive threat contribution against boss qualify; no credit merely present. Save credit durably before extraction recommended; standard mentor turn-in. No arbitrary fight duration or automatic scaling/down-sync.
Boss working concept Coppervein Elemental; Codex choose suitable local-biome creature/asset and matching attack presentation. Level60 HP50000 PDEF/MDEF150 movement4m/s Tenacity50%, no passive combat HP regen. Basic raw350 every2s. Independent cooldowns, one special cast at a time.
| Ability | Raw | Telegraph/cast | CD | Geometry/target |
|---|---:|---:|---:|---|
| Crushing Sweep |700|1s|10s|Physical, 90° frontal cone 5m towards primary aggro|
| Execution Protocol |2100|3s|25s|Random living friendly NPC; interruptible, ordinary taunt suppression applies|
| Earthshatter |1050|2s|18s|Physical boss-centred 6m radius|
| Piercing Strike |1750|3s|25s|Instantaneous 2m total width line, furthest living eligible player or NPC incl primary; track selected target until release, first eligible intersecting combatant only; any player/NPC may intercept; uninterruptible and ignores taunt suppression|
No Armour Breaker. Piercing Strike damage school delegated to chosen asset/creature; no charge movement. 
NPCs unlimited resources for encounter only; attempt ordinary telegraphed AoE avoidance, rely on players for Execution/Piercing protection. Ranged Physical HP3000 PDEF60 MDEF30 raw150/2s; ranged Magical HP2500 PDEF30 MDEF60 raw200/2s; healer HP2500 PDEF45 MDEF45 heal500/4s lowest living ally HP percentage. NPCs participate in ordinary threat, not separate scripted aggro except authored mechanics. 
## Rewards
Boss XP3300 under ordinary eligibility. Private reward choices use shared 5% sole rare override, otherwise 75% one normal or 25% two distinct normal offers. Choose one or 3000 XP +1000 gold alternative. No ordinary equipment drop before completion. All ilvl60, five Uncommon items, one Rare ring. Normal family compatibility, armour/accessories all classes.
| Item | Slot | Bonuses |
|---|---|---|
| Coppervein Bulwark |Shield|25 VIT,60 PDEF,30 MDEF|
| Quarryforged Blade |1H sword|15 STR,30 VIT,35 basic damage|
| Deepvein Cuirass |Chest|30 VIT,10 STR,40 PDEF,15 MDEF|
| Copperheart Pendant |Amulet|25 INT,25 SPR,30 MDEF|
| Quarrywalkers |Feet|20 AGI,15 VIT,5% movement speed|
| Heart of the Highlands |Rare ring|15 each primary attribute,30 PDEF,30 MDEF,+3% outgoing Fire and Metal damage/heal/created shield capacity|
No flat HP regen on ring. No penetration, resistance, incoming heal or absorption efficiency change; no element conversion. Verify reusable elemental outgoing modifier support; respect shared stacking and packet snapshots. 
## Implementation sequence and open technical decisions
1. Inspect current branch/runtime, existing assets, shared threat readiness, parent compatibility and save/advancement APIs; do not assume documented systems are implemented.
2. Build data and class provider, authoritative resource/packet integration, shared threat integration, exact gates, persistence, presentation.
3. Reuse normal dungeon infrastructure, NPC AI and reward framework; add quest and quarry with correct lifecycle. Choose existing assets and document final creature, names/presentation and Piercing damage school. Execution damage school, NPC magic element/ranges, boss basic reach, line maximum reach/obstruction/target invalidation, deterministic equal-distance ties, first cast timing/cooldown scheduling and transfer overlap/death handling are not explicitly numeric-approved. Use shared engine conventions, document reasonable implementation choices, escalate material balance or conflicting global policy rather than silently inventing exceptions. Recommend line blocked by solid geometry, stable deterministic ties, cancel invalid targets safely, no recursive interception, no simultaneous special casts. These recommendations are not additional user approvals.
4. Implement loot with reusable modifiers, normal save/catalogue registration; run acceptance checks and actual solo/group playtests. Report observed duration without target padding; request balance signoff for changes.
5. Commit implementation/evidence separately when authorised. This design commit contains no Unity implementation, tests executed or build result.
