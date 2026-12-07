# Shared threat system redesign

**Status:** Design interview in progress; Rounds 1–38 approved through 2026-12-07 (Threat Disengagement provisional pending playtest); reset-state behavior, social aggro, source attribution, spatial implementation details and remaining threat rules pending. Guardian design is paused at Round 25 until shared threat behavior is designed and repaired. This document governs new threat design; historical class-specific notes are preserved. No gameplay implementation authorized by this round.

## THREAT-001 — Round 1: Hybrid threat architecture

User chooses C, WoW-style distance thresholds, and explicitly requests a hybrid of numerical threat, melee priority, crowd control threat, decoys and forced taunts.

### Approved direction

- Each enemy has its own accumulated numerical threat table. Ordinary target selection must use threat rather than automatically targeting the most recent attacker. Distinguish stored threat, current aggro, forced taunt and encounter-specific fixate.
- Adopt WoW-style challenger-distance thresholds: a challenger in melee range must exceed 110% of current target threat; a challenger outside melee range must exceed 130%. These are the selected first-playtest defaults from option C, not a permanent tuning guarantee. Melee priority comes from the lower switching threshold; no additional melee damage-threat multiplier has been approved. Exact geometric definition of melee range, tie handling, zero-threat cases, reevaluation timing and target validity remain open.
- Psion-lineage image abilities should act as genuine decoys by receiving existing threat from their caster and reducing the caster's corresponding threat on each affected enemy. Applies directionally to Tier II Psion Mental Image and Tier III Psion-lineage image variants; preserve their distinct existing movement/attack/explosion behavior. Transfer fraction, affected enemy scope, handling multiple images, threat on image expiry/death and threat attribution for subsequent attacks remain open. Do not silently duplicate the caster's full threat or choose a percentage yet.
- Stuns and similar crowd-control effects should generate more threat than ordinary damage. This is a qualitative priority, not an approved numerical formula; eligible CC categories, duration scaling, resisted/immune CC, refreshes and additive versus multiplicative treatment remain open.
- Taunt forces susceptible enemies to attack the taunt source for the effect duration. Taunt-immune bosses still receive substantial numerical threat from valid taunts, while immunity prevents forced retargeting. The exact catch-up margin, additive threat, overlapping taunts and expiration rules remain open.
- Retain encounter-specific targeting behavior as a separate layer rather than corrupting the ordinary threat table. Existing Thief threat reduction and distinct class mechanics must be preserved during migration unless explicitly revised.

### Existing source and migration boundary

Round 25 Guardian audit at f90f745 records the current AggroBehaviour recent-attacker override, existing per-enemy tables and leader-relative TryChallenge, missing ordinary healing attribution and separate Briarback encounter threat. Replace the flawed shared architecture coherently rather than patching Guardian alone. Audit all enemy targeting, summons, stealth, damage/healing/shields, CC, taunt immunity, encounter-specific tables and multiplayer authority before implementation. Do not change Mana regeneration: user states it was revised with Codex, and the historical documented formula is not reliable as current runtime truth.

### Next decisions (not yet approved)

1. Ordinary damage threat basis resolved in THREAT-002 below.
2. Define melee distance/eligibility and retarget timing, then healing and support threat, CC coefficients, image transfer rules, taunt behavior, lifecycle/reset and UI.
3. Build a consolidated implementation specification and regression plan before runtime changes.

Documentation only; no Unity changes, builds, tests or balance validation.

## THREAT-002 — Round 2: shield-inclusive ordinary damage threat (2026-12-02)

**USER APPROVED option B**, with baseline 1:1 damage-to-threat and ability-specific threat multipliers.

For each eligible resolved damage packet against an enemy, ordinary damage threat generated on that enemy's table is:

`T = (actualHpLoss + damagePreventedByEligibleShields) * abilityThreatMultiplier`

- Baseline multiplier = 1. Ability-specific authored multipliers can override it; no particular nonbaseline multiplier is approved in this round.
- Use actual HP loss (clamped to remaining HP) and actual post-mitigation incoming damage absorbed by eligible shields, NOT shield capacity consumed. Element-specific shield efficiency therefore does not artificially inflate or shrink threat. Count each prevented damage amount once even with multiple shields.
- Misses, canceled/invalid attacks, overkill, ordinary armor/resistance mitigation and damage that does not reach HP or an eligible shield generate no ordinary damage threat. A completely shield-absorbed valid hit can generate positive threat. Separate authored flat threat, taunt and CC contributions are not ruled out.
- Examples: 1000 raw reduced to 400, with 250 absorbed and 150 HP loss => 400 threat at 1x; 1000 fully absorbed => 1000 threat; 1000 post-mitigation with 100 shield absorption and only 50 remaining HP => 150 threat, not 1000; 400 eligible damage at 2x => 800 threat.
- Runtime must expose shield-prevented damage in the resolved damage event, including zero-HP-loss hits; do not rely solely on the existing positive-HP-loss Health.Damaged callback. Audit provenance/attribution, redirected packets, summons, immunity/inversion and multiplayer authority during implementation. Do not count the same damage twice through multiple callbacks.
- This replaces the existing HP-loss-only ordinary threat baseline for the future shared system. It does NOT approve Guardian's pending skill-specific threat multipliers, healing coefficient, CC formula, or any changes to damage mitigation itself.

**Next interview:** crowd-control threat. User already approved qualitatively elevated threat for stuns and similar CC in Round 1. Exact scaling, qualifying effects, immunity, duration, refresh and overlap remain open. No Unity source changes, tests or balance validation. Guardian remains paused; Mana regeneration untouched.

## THREAT-003 — Round 3: hybrid crowd-control threat scaling (2026-12-02)

**USER SELECTS E (hybrid)** and proposes combining C (enemy maximum HP) with a cap derived from D (caster level): "what if we do C but with a cap of D? or something like that?" Record the selected hybrid direction, not a finalized numerical cap.

- Crowd-control threat should scale with the controlled enemy's maximum HP, subject to a caster-level-dependent ceiling, to prevent high-HP bosses from producing disproportionate threat.
- CC threat is intended as a separate additional contribution to ordinary damage threat, including for non-damaging CC. This is the presented design direction, not a signed-off exact implementation formula.
- **Proposed first-playtest structure for next discussion:** `CCThreat = min(enemyMaxHP * hpCoefficientPerSecond, casterLevelCapPerSecond) * effectiveDuration * ccWeight`. Apply the cap to the per-second basis before duration and category weight so longer and stronger control remain meaningful; this specific cap ordering is a designer proposal, not explicitly approved yet.
- **Numerical values remain OPEN:** enemy HP coefficient, caster-level cap function (linear or otherwise), class level vs other progression metric, CC category weights, any ability-specific modifiers. Do not treat the previous illustrative 1% coefficient or category weights as approved.
- Eligibility, effective duration, immunity/tenacity, partial resist, refresh/overlap, early removal, and grant timing remain undecided. Do not grant threat for unsuccessful CC by default until the immunity round is resolved. No change to taunt-immune boss threat direction from THREAT-001.
- Existing Round 1 distance thresholds, forced taunt direction, Psion image transfer direction and Round 2 shield-inclusive ordinary damage basis remain unchanged.

**Next interview:** choose caster-level ceiling and enemy-HP coefficient, then resolve CC categories and unsuccessful/shortened control. Guardian remains paused. Documentation only; no Unity changes, builds, tests, Mana changes or measured balance results.

## THREAT-004 — Round 4: CC HP coefficient and revised caster-level ceiling (2026-12-02)

**USER APPROVED** 0.75% enemy maximum HP per second, with the cap applied BEFORE effective duration and CC category weight. The user's free-text correction "i think maybe 15 max cc threat per caster level per second?" overrides the form's prefilled 20. Use **15**, not 20, as the first-playtest ceiling coefficient.

`CCThreat = min(0.0075 * enemyMaxHP, 15 * casterCurrentClassLevel) * effectiveDurationSeconds * ccCategoryWeight`

- Cap the unweighted per-second basis, not the total cast contribution. Caster current class level, not account level or skill rank, determines this ceiling.
- With category weight 1 (illustrative, category weights not yet approved), the ceiling is 150/sec at level10, 450/sec at level30, 900/sec at level60, 1500/sec at level100 and 2250/sec at level150. A three-second control at level150 has a maximum 6750 CC threat before any separately authorized modifiers.
- The cap becomes binding above enemyMaxHP = 2000 * casterCurrentClassLevel. Example: level60 caster, enemy500000 HP, three-second control, weight1 => min(3750,900)*3 = 2700 additional CC threat. Level60 versus 100000 HP => 2250. Ordinary damage threat is a separate contribution; preserve THREAT-002.
- These are first-playtest parameters, not measured balance results. Previous 1% and 20-per-level illustrative values are superseded. No category weights, grant timing, CC immunity or resisted-control handling, refresh/overlap, early removal, stacking or ability-specific CC threat overrides are approved by this numerical decision.

**Next interview:** relative CC category weights, including how to distinguish full incapacitation from movement/attack/cast restrictions and partial hindrance. Then resolve immunity, tenacity and grant timing. Guardian remains paused. No Unity source, builds, tests or Mana changes.

## THREAT-005 — Round 5: CC category weights and explicit skill overrides (2026-12-02)

**USER APPROVED** the four proposed default CC category weights, explicitly emphasizing that individual skills must be able to override their default category weight.

| Category | Default weight | Examples |
| --- | ---: | --- |
| Hard CC | 1.00 | Stun, freeze, fear, sleep |
| Action restriction | 0.60 | Silence, disarm |
| Movement restriction | 0.40 | Root, immobilize |
| Soft CC | 0.20 | Slow, blind, attack-speed reduction |

Preserve THREAT-004: `CCThreat = min(0.0075 * enemyMaxHP, 15 * casterCurrentClassLevel) * effectiveDurationSeconds * resolvedCCWeight`. Category weight is a global default, not a mandatory constant or hard upper limit. Each individually authored skill must be able to explicitly replace its default CC weight, including lower or higher values. Resolve the override once, before calculating the contribution; do not multiply default and replacement weight together. An unset override inherits the category default. No particular class-specific override value is approved yet; implementation must support the feature rather than hardcoding skill/class exceptions. Rank-dependent overrides remain available for future explicit design, not an approved change to any existing skill.

Class examples from the discussion are illustrative; classify based on actual resolved effects rather than ability names. Taunts, instantaneous interrupts, knockbacks, pulls and ordinary stat debuffs remain separate design topics; do not automatically assign a duration-based category to them. Ordinary damage threat remains an independent contribution under THREAT-002. The proposed category weights do not resolve multiple simultaneous CC effects, repeated applications, refreshes, immunity, tenacity, early removal, or whether threat is credited upfront or over time.

Example (level60, enemy150000 HP, three-second control): unweighted basis2700; hard CC2700, action restriction1620, movement restriction1080, soft CC540. A hypothetical explicit skill weight of 2.0 produces5400 rather than multiplying the category default; this is illustrative only, not a class balance approval.

**Next interview:** CC immunity and tenacity, including whether valid but immune control attempts earn any separate threat. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-006 — Round 6: actual CC duration only; no immunity threat (2026-12-02)

**USER APPROVED option A:** actual CC duration only, no CC threat against immune enemies. Missed, invalid and cancelled abilities generate zero CC threat.

Retain the approved THREAT-004 and THREAT-005 formula:
`CCThreat = min(0.0075 * enemyMaxHP, 15 * casterCurrentClassLevel) * effectiveDurationSeconds * resolvedCCWeight`.

- Full successful control uses its full effective duration. Tenacity or other duration reductions decrease the duration used by the CC threat calculation. Do not use intended pre-tenacity duration when the effect is shortened.
- Fully immune or completely resisted CC has zero effective duration and contributes **zero additional CC threat**. No minimum threat floor, separate immunity retention coefficient, or full intended-duration fallback is authorized.
- Missed, invalid, cancelled or otherwise unsuccessful CC generates zero CC threat. Independent damage threat still follows THREAT-002 for any separately successful damage packet; an immune stun attached to a damaging attack does not erase its valid ordinary damage threat.
- Taunts are separate: preserve THREAT-001, where valid taunt attempts against taunt-immune bosses can generate substantial numerical threat despite failure of forced targeting. Do not generalize the CC immunity rule to taunts.
- Preserve the four approved category weights and explicit skill-specific weight overrides. This round does not establish a universal Tenacity formula; consume the actual resolved duration from the shared status system.
- Example: level60 caster, enemy250000 HP, intended3s hard CC, weight1.0 => base900 threat/sec. Full3s =2700; reduced to1.5s =1350; fully immune =0. No damage contribution included in these examples.

**Next interview:** grant timing, refreshes, extensions, overlaps, early removal and source attribution. Actual duration is the approved basis, but whether it is measured upfront as resolved duration or continuously as realized uptime, and how repeated applications are deduplicated, still requires a design decision. Do not treat either timing implementation as approved yet. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-007 — Round 7: instant CC threat on successful application (2026-12-02)

**USER APPROVED option A:** instant CC threat based on successfully applied post-Tenacity duration.

- Credit the entire eligible CC threat contribution immediately upon successful status application, using the resolved post-Tenacity duration, not intended pre-resolution duration or continuously realized uptime.
- Retain the approved formula `CCThreat = min(0.0075 * enemyMaxHP, 15 * casterCurrentClassLevel) * effectiveDurationSeconds * resolvedCCWeight`, category defaults and explicit skill weight overrides. This is separate from ordinary damage threat.
- Fully immune/resisted, missed, invalid and cancelled CC applications yield zero CC threat; taunts retain their separate rules.
- As presented in option A, subsequent early removal of an initially successful effect does not retroactively revoke its awarded threat. No continuous accrual or hybrid grant is selected.
- Example: level60 caster, enemy150000 HP, successfully applied3s hard CC, weight1.0 => 2700 additional threat at application, not 900/sec over three seconds. If Tenacity reduces duration to1.5s, immediately award1350. If fully immune, award0.
- Refresh/extension deduplication remains OPEN. The previous recommendation to credit only extra duration beyond existing remaining duration was a proposal, not explicitly approved by the selection of instant timing. Multiple sources, overlapping categories, strength upgrades, replacement, reapplication and credit ownership still require design. Do not blindly award full duration on every refresh.

**Next interview:** refresh and extension threat, then overlapping control and multiple casters. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-008 — Round 8: extension-only threat for identical nonstacking CC, across casters (2026-12-02)

**USER APPROVED option B**, additional duration only on refresh, with deduplication scope **identical nonstacking CC effects across all casters**.

- On successful application/refresh of an identical nonstacking CC effect on an enemy, credit only the actual new duration added beyond its existing effective remaining duration, irrespective of who originally applied it.
- `creditedSeconds = max(0, effectiveRemainingAfterApplication - effectiveRemainingBeforeApplication)`. For an ordinary duration-reset refresh this is `max(0, resolvedNewDuration - existingRemainingDuration)`. Use actual post-Tenacity status-system outcomes; rejected or ineffective applications generate zero CC threat. This also handles additive extensions by reading the actual new expiry.
- `CCThreat = min(0.0075 * enemyMaxHP, 15 * applyingCasterCurrentClassLevel) * creditedSeconds * resolvedApplyingSkillCCWeight`. Award immediately to the applying caster on that enemy's table. A fresh application with no matching active effect uses before=0. Previously credited threat is not moved, refunded or reassigned.
- Track identical nonstacking effect identity on the target globally, NOT separately by caster or skill instance. The shared status system must provide canonical identity and before/after effective expiry; different skills producing the same identical nonstacking effect cannot bypass deduplication. Do not equate every effect in a broad CC category with an identical effect.
- Example: Mage A applies a five-second slow; two seconds later Mage B refreshes the same identical nonstacking slow to five seconds. A earned five seconds' worth at application, B earns only two seconds' worth using B's own threat basis and weight. A refresh to three seconds or less when three seconds remain earns zero. Two Psions applying identical three-second stuns one second apart earn three seconds and one second respectively, assuming status refresh extends expiry as described.
- This is a threat-accounting rule, not a change to the existing CC stacking/refresh mechanics. Preserve independent damage threat, skill weight overrides, zero CC threat on failed/immune applications and no retroactive refund after early removal.
- Different categories, different effect identities, stronger/weaker replacement, genuinely stacking effects, simultaneous attribution, instantaneous interrupts/displacement and ordinary stat debuffs remain open. No blanket full-credit or suppression rule for distinct overlapping effects is approved here.

**Next interview:** overlapping distinct CC effects and stronger/weaker replacements, then instantaneous control. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-009 — Round 9: independent distinct CC and extension-only strength replacements (2026-12-02)

**USER APPROVED** option A for distinct overlapping CC (independent threat for genuinely distinct successfully applied effects) and option B for stronger versions of the same nonstacking effect (additional duration only).

- Genuinely distinct CC effects each independently generate their eligible instant threat under THREAT-004 through THREAT-008, even when their durations overlap or they belong to the same broad category. A root and stun, or silence and disarm, are distinct effects. Do not subtract overlapping category weights or suppress threat merely because another distinct control is active. Each effect must actually apply successfully.
- Stronger/weaker magnitudes of the same nonstacking effect share the same canonical threat deduplication identity across all casters. A 20% movement slow and a 50% movement slow are not independent threat effects solely because their strengths differ.
- For a successful replacement or refresh within that identity, credit only `max(0, effectiveRemainingAfterApplication - effectiveRemainingBeforeApplication)` seconds, using the applying caster's level and resolved skill-specific weight. A strength upgrade alone earns no new CC threat; no strength-difference bonus or full replacement credit. A rejected weaker effect earns zero; a successfully extended expiry earns credit for only its extension.
- Example: level60 caster, enemy150000 HP, root5s and distinct stun3s both successfully applied at default weights: root earns1800, stun earns2700, independently. Same enemy and caster, existing slow20% with3s remaining replaced by slow50% lasting5s: new caster earns360 CC threat at default soft weight0.2 (2s extension); equal expiry earns0 regardless of strength upgrade.
- Preserve actual post-Tenacity duration, immediate award, no retroactive refund, zero CC threat on failed/immune applications, and ordinary damage threat independence. Do not alter the actual status stacking, suppression, magnitude or replacement rules; use their resolved outcomes. Skill-specific category-weight overrides remain supported, but do not bypass same-effect deduplication.
- Genuinely stacking instances of the same effect, precise simultaneous event ordering, instantaneous interrupts/displacement and ordinary stat debuffs remain open. No new CC classification or stacking behavior is authorized.

**Next interview:** instantaneous control (successful interrupts, knockbacks, pulls and other displacement) and how to express their threat without an actual duration. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-010 — Round 10: instantaneous CC equivalent duration (2026-12-02)

**HISTORICAL ROUND 10 APPROVAL (interrupt default superseded by THREAT-011):** equivalent threat durations of **0.5 seconds each** for interrupt, knockup, pull, knockback and other forced displacement. These replace all previously proposed illustrative values. Individual skills must be able to override these defaults. Only successfully executed effects generate instantaneous CC threat.

`instantCCThreat = min(0.0075 * enemyMaxHP, 15 * applyingCasterCurrentClassLevel) * resolvedEquivalentSeconds`

| Instantaneous effect | Default equivalent seconds |
| --- | ---: |
| Successful interrupt | 0.5 (historical; now 0.0 per THREAT-011) |
| Successful knockup | 0.5 |
| Successful pull | 0.5 |
| Successful knockback | 0.5 |
| Other successful forced displacement | 0.5 |

- Equivalent duration is a threat coefficient expressed in seconds of unweighted CC threat, not actual status duration; do not impose an extra 0.5s of control, or multiply by a duration-based category weight by default.
- Skill-authored equivalent-duration overrides replace the default value; an unset override inherits it. No specific override approved in this round.
- Award only on a successful resolved effect: an interrupt must actually stop an active interruptible cast/channel; displacement must actually execute. An immune, resisted, missed, invalid, cancelled or fully terrain-blocked effect earns zero instantaneous CC threat. Partial displacement scaling and minimum meaningful displacement threshold remain open.
- Level60 caster versus enemy150000 HP: unweighted basis900/sec, default successful instantaneous effect450 threat. Level150 caster versus enemy1000000 HP: basis2250/sec, default1125 threat. Ordinary damage threat is independent.
- Preserve THREAT-001 through THREAT-009; do not change actual CC duration, movement, stacking or interrupt behavior.
- Whether one causal action that interrupts via displacement, or applies timed CC via an instantaneous effect, earns both contributions remains OPEN. Do not assume all callbacks are separate successes or that all distinct authored effects should be collapsed. Resolve causal deduplication and combined timed/instantaneous effects in Round 11 before implementation.

Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-011 — Round 11: interrupts do not generate additional threat by default (2026-12-02)

**USER REVISION:** "interrupting a cast should not generate extra threat". This supersedes THREAT-010's 0.5-second default for successful interrupts.

- Interrupting an active cast/channel generates **zero additional threat by default**, whether an explicitly authored interrupt or an incidental consequence of stun, knockback, pull, knockup or another effect.
- The default interrupt equivalent duration is now **0.0 seconds**. Successful knockup, pull, knockback and other forced displacement retain their 0.5-second defaults. The underlying interrupt mechanics are unchanged.
- Preserve the previously approved ability-specific override architecture, but no interrupt-specific nonzero override is approved by this round; do not assign any such override merely because a skill explicitly interrupts. Any future exceptional interrupt threat would require explicit skill-design approval. This is the interpretation of the new default alongside the existing override requirement, not a separately approved exception.
- Ordinary damage threat, eligible duration-based CC threat, and eligible displacement threat remain independent. Example: a default successful knockback interrupting a cast earns 0.5 equivalent seconds for displacement and 0 for interruption; a successful two-second stun interrupting a cast earns its eligible stun threat, with no additional interrupt contribution.
- Do not award extra threat for duplicate callbacks describing the same resolved effect. Whether genuinely distinct timed and instantaneous effects within a single action both earn threat, or only explicitly authored effects count, remains OPEN; the user has not selected an overall Round 11 option. Preserve THREAT-009 independent distinct CC and deduplication rules.
- Next interview: resolve combined timed and displacement effects, then move to healing threat.

Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-012 — Round 12: independent timed CC and displacement, no duplicate counting (2026-12-02)

**USER APPROVED option A:** independent threat for genuinely distinct successful timed CC and displacement effects, without duplicate counting. Interrupts generate zero additional threat.

- A successfully applied timed CC effect and a genuinely distinct successfully executed displacement effect may each generate their own threat contribution against the same enemy, even when produced by one skill resolution. Ordinary damage threat is independent of both.
- Preserve THREAT-004 through THREAT-009 for timed CC: post-Tenacity duration, instant credit, category weights or skill overrides, cross-caster extension-only accounting for the same nonstacking effect, and independent genuinely distinct effects.
- Preserve THREAT-010 displacement equivalents (0.5s default for knockup, pull, knockback and other forced displacement) and skill-specific replacement support. Failed or immune displacement gives no displacement threat.
- Interrupting a cast/channel adds zero threat, whether explicit or incidental. Do not assign a nonzero interrupt contribution; any hypothetical future exception would require a separate explicit user-approved design revision. This reaffirms THREAT-011 and supersedes the original THREAT-010 interrupt default.
- Count each resolved effect once, not once per internal callback, alias, status notification or movement implementation. A single knockup must not also earn a knockback/other displacement contribution merely because it uses shared forced-movement code. A distinct timed stun applied by the same attack can earn its own eligible threat.
- Implementation must retain causal action/effect identity and target/source attribution to distinguish genuinely distinct successful effects from multiple reports of one effect. Do not change actual status/displacement behavior or invent additional successful effects for threat accounting.
- Example: level60 caster, enemy150000 HP, 500 eligible damage at multiplier1, successful default knockback and successful fresh 2s hard stun at weight1, plus interrupted cast: damage500 + displacement450 + stun1800 + interrupt0 = 2750 total threat.
- Partial displacement thresholds/scaling, genuinely stacking same-effect instances and simultaneous event ordering remain unresolved implementation/design details. Do not silently change approved defaults to resolve them.

**Next interview:** healing threat, starting with the baseline effective-healing coefficient and enemy distribution. No healing coefficient, distribution, encounter eligibility, overheal rule or self-healing exception is approved in this round. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-013 — Round 13: effective healing threat and even enemy distribution (2026-12-02)

**USER APPROVED** 50% effective healing threat, zero threat from overhealing, individual skill-specific healing threat multipliers, and equal distribution across eligible engaged enemies.

- For each eligible resolved healing contribution: `healingThreatTotal = actualHPRestored * 0.5 * resolvedSkillHealingThreatMultiplier`. Actual HP restored is the final applied amount, clamped to missing HP; attempted healing, excess/overheal, full-health targets and zero restoration contribute zero healing threat. Failed/cancelled/invalid heals with no restoration likewise yield zero.
- Default healing threat multiplier is 1. Skills must be able to specify their own healing threat multiplier, independently of damage and CC threat modifiers. No specific skill override is approved yet.
- For N eligible engaged enemies (N > 0), credit `healingThreatTotal / N` to the healer's entry on each eligible enemy's independent threat table. Do not copy the full amount to every enemy. When no eligible enemy exists there is no table to credit; do not bank unassigned threat for future encounters. Preserve fractional precision pending global numerical policy.
- Example: 4000 effective HP restored at multiplier1 => 2000 total threat; four eligible enemies receive500 each. A nominal4000 heal restoring only3000 HP => 1500 total; four eligible enemies receive375 each. A multiplier2 on the same effective3000 would produce3000 total, illustratively only.
- Eligibility of the enemy set, multi-recipient AoE aggregation versus per-recipient routing, HoT source/lifecycle, self-heals, life steal, passive regeneration, healing outside combat, shield prevention, attribution when source disappears and special encounter handling are OPEN. Direct healing and actual resolved HP restoration are the approved basis, not authorization to apply the coefficient indiscriminately to every form of recovery.
- Runtime migration must provide healer/source attribution on resolved healing, deduplicate callbacks and route eligible events through the shared per-enemy tables. Existing source audit found Health.Healed lacks healer attribution; do not assume a working healing-threat hook already exists. No current source re-audit or implementation performed in this round.

**Next interview:** define eligible engaged enemies (healed recipient's engagement, healer/recipient union, party/encounter-wide, or other scope), including whether supporting an ally can add the healer to an existing enemy table. Then resolve recovery sources, AoE/HoT routing and shields. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-014 — Round 14: party-wide healing threat eligibility with range restriction (2026-12-02)

**USER APPROVED option C:** party-wide engaged enemy eligibility. Healing can add the healer to an eligible enemy's threat table, but does not automatically aggro unengaged enemies. User adds "but also restricted by range and stuff".

- Start with enemies actively engaged with any member of the relevant party, rather than only the healed recipient or the healer/recipient union. Party membership alone does not engage idle enemies.
- Eligibility MUST also be constrained by range. Party-wide does NOT mean world-wide or unlimited-distance threat generation. The exact radius, distance origin (healer, recipient, relevant party member, or another defined location), distance metric, line-of-sight requirements, zone/instance/encounter boundaries and treatment of solo or cross-party healing remain OPEN. Do not silently select a radius or require line of sight without the follow-up decision.
- Determine the eligible set before dividing the THREAT-013 healing threat budget. Exclude ineligible/unengaged enemies, deduplicate enemies engaged with multiple party members, and split the total evenly across the final eligible set. If none qualifies, no enemy receives healing threat.
- A healer need not already be on an eligible enemy's threat table: a qualifying healing contribution can introduce the healer into that existing active combat. Do not engage an otherwise unengaged enemy through healing threat alone.
- Preserve effective-healing coefficient0.5, zero overheal threat, and individual healing skill multipliers. Example (assuming all four enemies satisfy the pending range and other eligibility constraints): 4000 effective healing at multiplier1 => 2000 total =>500 per enemy; if only two qualify,1000 each. These examples do not approve any particular range.
- Exact active engagement/participant validity, grouping semantics for solo/cross-party heals, HoT and AoE routing, recovery sources, and prevention/shield threat remain unresolved. Do not change actual healing behavior, party mechanics, enemy awareness or combat leash mechanics by this documentation round.

**Next interview:** define range radius, reference position and spatial eligibility for party-wide healing threat; then resolve healing source categories and AoE/HoT behavior. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-015 — Round 15: global support threat radius and line of sight (2026-12-02)

**USER APPROVED** global support threat radius **30m**, origin C (within range of either healer or healed recipient), **line of sight required**, active party engagement, same world and instance, living enemies only, excluding resetting enemies.

- For healing threat, begin with the deduplicated party-wide engaged enemy set from THREAT-014. A living enemy must be actively engaged with the relevant party, in the same world and instance, not evading/resetting, and within 30m of either healer or healed recipient. Both endpoints need not be within 30m.
- Enemy line of sight is mandatory, not optional. Proposed coherent interpretation for implementation discussion: at least one of the two allowed reference characters must satisfy both range and line of sight to that enemy. Do not mix range from one endpoint with visibility from a different out-of-range endpoint. The exact raycast endpoint, obstacle mask, distance metric, and whether the user intends visibility specifically to the healer rather than either reference remain unconfirmed; settle before implementation if materially different. No line-of-sight exemption for HoT ticks is approved.
- Filter and deduplicate before splitting the approved THREAT-013 healing threat amount; each eligible enemy receives an equal share. Healing may insert the healer into an eligible enemy's existing threat table but does not automatically engage idle enemies. No eligible enemies means no credited threat.
- The 30m support threat radius is a global shared design parameter, distinct from skill casting radius, aura radius, initial aggro radius and leash distance. Reuse for other support sources only after their threat behavior and reference entities have been defined; this round does not approve any shield/buff threat coefficient or change their actual effect ranges.
- Example: 4000 effective healing at multiplier1 yields2000 threat. If three party-engaged enemies qualify after all filters, each receives2000/3; an enemy beyond both 30m ranges, lacking required visibility, dead, idle or resetting receives none.
- Solo/cross-party semantics, exact engagement validity, source attribution and AoE/HoT routing remain open.

**Next interview:** which HP recovery sources generate healing threat (self-healing, life steal, consumables, passive regeneration and authored recovery effects). Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-016 — Round 16: HP recovery source coefficients (2026-12-02)

**USER APPROVED** the following default effective-HP-restoration threat coefficients, replacing all earlier illustrative recovery-source values:

| Recovery source | Default threat coefficient |
| --- | ---: |
| Direct healing | 0.50 |
| Healing over time | 0.50 |
| AoE healing | 0.50 |
| Active self-healing | 0.50 |
| Life steal / life drain | 0.00 |
| Healing potions | 0.20 |
| Passive HP regeneration | 0.00 |
| Natural out-of-combat recovery | 0.00 |

- These are absolute threat coefficients per actual HP restored, not multipliers on top of the original 0.5 healing coefficient. Resolve the recovery category once; do not multiply multiple category coefficients together for overlapping descriptions such as an active self-healing HoT.
- Preserve individual skill-specific overrides. For nonzero defaults retain the THREAT-013 multiplier (default1). The override architecture must also allow explicitly authored replacement coefficients for zero-default sources if approved in future skill design, since multiplying zero cannot produce nonzero threat. Exact configuration schema remains an implementation proposal; no individual override values approved here.
- Compute effective restoration excluding overheal, then apply the resolved recovery coefficient and applicable skill multiplier. Split generated threat evenly among the eligible party-engaged enemies after THREAT-014 and THREAT-015 filtering (30m, line of sight, same world/instance, living and not resetting); no eligible enemy means no credited threat.
- Life steal and life drain generate zero recovery threat by default, but any actual associated damage still independently generates THREAT-002 damage threat. Passive regeneration and natural out-of-combat recovery generate no threat by default. Do not alter HP recovery mechanics themselves.
- Example: 2000 effective HP restored with multiplier1 generates1000 total threat for direct/HoT/AoE or active self-healing,400 for a potion,0 for life steal/drain or passive regeneration. With four eligible enemies, the respective shares are250,100,0. A life-drain attack dealing2000 eligible damage and healing800 HP at defaults produces2000 damage threat and zero recovery threat.
- Per-recipient versus aggregated AoE routing, per-tick HoT eligibility and source attribution/lifecycle, solo/cross-party semantics, and shield/prevention threat remain open. No Unity source changes, builds, tests, balance validation or Mana changes.

**Next interview:** AoE healing distribution when recipients have different eligible enemy sets, and HoT event-time eligibility/source attribution. Guardian remains paused.

## THREAT-017 — Round 17: per-recipient AoE healing and dynamic HoT routing (2026-12-02)

**USER APPROVED** AoE option A (calculate and distribute threat independently per recipient) and HoT option A (dynamically evaluate effective healing, range, line of sight and enemy eligibility on every tick). Healing threat belongs to the original caster.

- Resolve each recipient's actual HP restoration independently, excluding overhealing, using the approved recovery coefficient and skill-specific multiplier/override. Build that recipient's eligible enemy set under THREAT-014 and THREAT-015, deduplicate it and split that recipient's threat evenly over that set. Add contributions where the same enemy qualifies for multiple recipients. Do not pool all recipients' healing and divide over the union of their enemies.
- A recipient with no eligible enemy contributes no credited threat; do not redistribute their unused budget to other recipients' enemy sets. Party-wide engagement, 30m range from either source or recipient, mandatory line of sight, same world/instance, living and non-resetting enemy filters remain in force. Exact LOS geometry and solo/cross-party semantics remain open as previously documented.
- For each HoT tick, use actual effective HP restored and recalculate enemy eligibility, engagement, range, line of sight and recipient/source spatial context at tick resolution. Do not snapshot the original enemy set at effect application. Zero effective healing or zero eligible enemies yields no credited threat. AoE HoT ticks use the same per-recipient processing.
- Attribute healing threat to the original caster of the healing effect, not the healed recipient or a transient status-effect object. Preserve source identity through delayed ticks. The handling of original caster death, disconnection, despawn or instance transfer remains open and must align with effect lifecycle and valid threat-source rules; this round does not change whether such effects persist or allow cross-instance threat.
- Example: 4000 effective healing to one recipient with eligible enemies W1/W2/W3 and 2000 to another with eligible W4/W5, at coefficient0.5 and multiplier1, credits 2000/3 to each of W1/W2/W3 and500 to each of W4/W5. If eligible sets overlap, sum only the shares independently calculated for each recipient.
- Preserve THREAT-013 through THREAT-016, including zero overheal threat, category coefficients, skill overrides and the rule that healing cannot pull idle enemies. No change to actual healing mechanics.

**Next interview:** shield and damage prevention threat, beginning with conventional shield absorption and Mana-based absorption; distinguish actual prevented damage from unused capacity, damage reduction and damage redirection. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-018 — Round 18: shield capacity threat on application (2026-12-02)

**USER APPROVED option A:** shield threat based on initial capacity at application, with a 25% baseline coefficient. Threat belongs to the original caster. Individual skill-specific overrides remain supported. Self-only shields generate no threat by default, unless explicitly authored to do so (e.g. a tank self-shield).

- For a successfully applied eligible conventional absorption shield, calculate baseline threat as `initialAppliedShieldCapacity * 0.25`, with default skill multiplier1 and explicitly authored skill-specific overrides. Credit on application, not on damage absorption or expiry. Use the actual initial capacity successfully applied, not an unsuccessful attempted cast.
- Unused capacity can generate threat because application itself is the chosen trigger. Do not generate additional shield-application threat merely because capacity is subsequently consumed; elemental absorption efficiency does not enter this initial-capacity calculation.
- Self-only shield abilities default to coefficient0. An explicit skill override may enable threat (including for tank abilities); the configuration must support nonzero replacement of a zero default. No particular tank skill override is approved yet.
- The user's wording is specifically self-only shields. Whether the caster's own portion of an ally-capable/group shield is excluded, and how an ally-capable shield cast on oneself is treated, remain open. Do not silently equate these with self-only abilities.
- Example: successfully applying a conventional 5000-capacity ally shield generates1250 baseline threat at multiplier1; a self-only shield of the same capacity generates0 by default. These are total contributions before enemy routing, which is not yet approved.
- Shield threat ownership is original caster, not protected recipient. Failed/invalid/cancelled applications that create no shield give no application threat. Refresh, replacement, stacking, shared capacity, multi-recipient routing, eligible enemy distribution and source lifecycle remain open. Do not assume full fresh-capacity credit for every refresh or duplicate one shared pool per recipient.
- Preserve THREAT-002 attacker damage threat for actual shield-absorbed damage; that is separate from the shield caster's application threat. No change to elemental shield efficiency, actual shield mechanics, Mana-based absorption, damage reduction or redirection is authorized. Those protection categories require separate decisions.

**Next interview:** route application-based shield threat among eligible enemies, including whether to reuse the existing party-wide 30m/LOS support filters and per-recipient distribution. Then resolve refresh/replacement accounting and self portions of ally-capable shields, shared pools and other protection mechanics. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-019 — Round 19: shield support routing and ability-based self-only exemption (2026-12-07)

**USER APPROVED** distribution option A (reuse healing threat distribution, including party-wide eligibility, 30m radius, mandatory line of sight and independent per-recipient calculation) and self-shield option A (ability-based exemption, only exclusively self-targeted shield abilities default to zero threat). Individual skill-specific overrides remain supported.

- For each successfully applied independent shield on a recipient, calculate its application threat under THREAT-018: actual initial applied shield capacity times the resolved coefficient (default0.25 for ally-capable abilities, default0 for exclusively self-targeted abilities) and applicable skill-specific multiplier/override. Credit the original shield caster.
- Reuse the THREAT-013 through THREAT-017 support routing architecture: deduplicated enemies actively engaged with the relevant party, within the global30m support threat radius of either shield caster or protected recipient, mandatory line of sight, same world and instance, living and not evading/resetting. The exact LOS endpoint/distance metric and solo/cross-party semantics remain open as in THREAT-015. Split each recipient's contribution evenly among its eligible enemies; add independent contributions where sets overlap. With no eligible enemy, credit nothing and do not bank threat for later. Shielding may add the caster to an eligible active enemy table but cannot pull idle enemies.
- Evaluate eligibility when the shield is successfully applied, since application is the approved trigger. No subsequent threat merely from consumption or expiration. Attacker damage threat for actual absorbed damage remains independent under THREAT-002.
- The self-only exemption is an ability property, NOT a recipient filter. An ally-capable shield cast on its own caster generates the ordinary default25% capacity threat; the caster's portion of an ally-capable group shield likewise generates ordinary threat. An exclusively self-targeted shield generates zero by default, even on a tank, unless an explicitly authored override enables it. Support explicit nonzero overrides for zero-default abilities and other skill-specific coefficients/multipliers; no individual override values are approved here.
- Example: an ally-capable group shield grants four independent2000-capacity shields, including the caster. Each generates500 baseline threat, for2000 total potential threat before recipient-specific eligibility filtering. An exclusively self-targeted2000-capacity shield generates0 by default.
- Shared capacity pools are not four independent shields merely because four recipients benefit. Their application budget and routing remain open; do not duplicate shared capacity. Shield refreshes/replacements, stacking and capacity top-ups also remain open, as do Mana-based absorption, damage reduction and damage redirection. This decision does not change underlying shield mechanics.

**Next interview:** shield refresh/replacement accounting and shared-pool threat distribution. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-020 — Round 20: additional shield capacity and shared pool routing (2026-12-07)

**USER APPROVED** additional-capacity-only threat for shield refreshes and replacements, deduplication of identical nonstacking shields across all casters, a single contribution for a shared shield pool split among the deduplicated union of eligible enemies, and independent threat for distinct successfully applied independently stacking shields.

- For an identical nonstacking shield successfully refreshed or replaced, use `creditedCapacity = max(0, actualRemainingCapacityAfter - actualRemainingCapacityBefore)`. A fresh shield with no matching existing capacity uses before=0. Calculate threat as credited capacity times the resolved THREAT-018/019 coefficient and applicable skill-specific multiplier/override. Credit the applying caster immediately at successful application; do not reassign or refund prior threat. A duration-only refresh, unchanged capacity, rejected application or capacity reduction generates zero additional shield threat.
- Use actual resolved capacity, not nominal attempted capacity or damage absorbed. Track canonical nonstacking shield identity on the protected target across all casters; different casters or skill instances cannot bypass deduplication. Distinct successfully applied independently stacking shields generate separate contributions for their actual newly applied capacity. This is threat accounting, not a change to the underlying status/shield stacking or replacement mechanics.
- For independent recipient shields, retain THREAT-019 per-recipient routing, even distribution across deduplicated eligible enemies, party-wide engagement, 30m radius, required LOS, same world/instance, living and non-resetting enemies. Preserve original/applying caster ownership and the ability-based self-only default0 exemption, ordinary ally-capable default0.25, and explicit skill overrides.
- A genuinely shared shield pool has only one actual capacity budget. Compute its application threat once from the actual new pool capacity (or increase in remaining pool capacity on a successful identical nonstacking refresh/replacement), not once per linked recipient. Build the union of eligible enemy sets from all protected recipients under THREAT-019; deduplicate and divide the single threat contribution evenly among that union. If no eligible enemy exists, credit nothing; no stored future threat. Membership/link changes alone do not add capacity or automatically award new shield threat. Exact shared-pool identity and lifecycle are implementation details to align with actual shield mechanics.
- Examples at default0.25: fresh5000 shield =>1250 threat; replacing remaining3000 with5000 =>500; replacing5000 with5000 =>0; a distinct independently stacking5000 shield =>1250. Four independent5000 shields =>5000 potential total; a single5000 pool shared by four =>1250 potential total, regardless of member count. Five eligible enemies in that shared union receive250 each.
- No threat on consumption/expiry under THREAT-018. Attacker damage threat from actual absorbed damage remains independent under THREAT-002. Do not treat capacity spent as damage prevented. No change to elemental efficiency, actual shield mechanics, or any particular class shield model is approved.

**Next interview:** other damage prevention and redirection (Mana-based absorption, active percentage reduction, defense/resistance buffs, invulnerability and Intercede-type damage redirection). Their default threat coefficients and triggers remain open. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-021 — Round 21: zero default threat for other protection mechanics (2026-12-07)

**USER APPROVED** zero default threat coefficients for Mana-based absorption, active damage reduction, active defense and resistance increases, damage redirection, invulnerability/damage immunity, and passive mitigation from stats and equipment. User explicitly emphasizes giving individual skills threat generation only where appropriate.

| Protection category | Default threat coefficient |
| --- | ---: |
| Mana-based absorption | 0 |
| Active damage reduction | 0 |
| Active defense and resistance increases | 0 |
| Damage redirection | 0 |
| Invulnerability and damage immunity | 0 |
| Passive mitigation from stats and equipment | 0 |

- These mechanics do not automatically generate protector-side threat on activation, incoming hits, prevented damage, redirected damage, resource consumption, duration ticks or expiration. Conventional shield application remains governed by THREAT-018–020, not this zero-default rule.
- Individual skills must support explicit nonzero threat overrides even for zero-default categories; multiplying a zero default is insufficient. Define the trigger, basis, coefficient or flat value, source ownership, enemy routing and deduplication for each such authored exception. No specific override or nonzero coefficient is approved in this round.
- Do not infer threat from damage merely received by a tank, armor/resistance mitigation, Mana consumed by Math Barrier, Guardian Intercede redirection or Bulwark reduction. Redirection is not automatically equivalent to prevention. Preserve actual damage resolution, shield efficiency, resource costs and existing class mechanics.
- This is protector-side threat only. Preserve THREAT-002 ordinary attacker damage threat, and independently eligible damage, healing, shields, CC and taunt contributions from the same skill. Whether Mana-based absorption counts as eligible shield-prevented damage for the attacker's THREAT-002 basis remains an explicit unresolved classification, not a change to the approved damage formula.
- Guardian abilities may later receive individually approved threat generation when its design resumes. Do not assign new values to Intercede, Iron Guard, Bulwark or Hold the Line now.

**Next interview:** ordinary non-CC buffs, debuffs and auras; consider zero defaults with explicit skill-authored threat, separately from previously approved healing, shielding and CC. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-022 — Round 22: zero default utility threat and explicit authored contributions (2026-12-07)

**USER APPROVED option A:** zero automatic threat for ordinary buffs, debuffs, auras, cleanses and dispels. Support explicit skill-authored threat contributions independent of damage, healing, shielding and CC.

- Ordinary non-CC buffs/debuffs, friendly and hostile auras, cleanses and dispels do not automatically generate threat merely through application, refresh, periodic maintenance, removal or expiration. This includes ordinary damage/attack-speed/movement-speed/attribute/critical buffs, Mana and class-resource restoration, non-CC defense/resistance reductions, damage-taken amplifiers and enemy damage reduction. Previously approved CC categories (including hostile slows and attack-speed reduction), healing, conventional shields and other independently qualifying effects retain their own rules; do not zero these contributions merely because their delivery is described as a buff, debuff or aura.
- Explicit skill-authored numerical threat contributions independent of damage, healing, shields and CC must be supported. A skill may generate such threat even with no positive contribution in those categories. The generic default is zero; only an explicitly authored contribution generates this extra threat. Existing coefficient and multiplier overrides remain supported, including nonzero overrides for zero-default categories.
- For each authored exception, define the successful trigger, numerical value/formula, skill-rank/stat scaling if applicable, source ownership, eligible enemy routing and event deduplication. Support both directly targeted and support-style routed threat where explicitly defined. Do not prescribe a universal flat value, scaling curve, distribution mode, failed-application behavior, or automatic pull policy for all custom contributions; these are skill/implementation decisions still pending. No new individual skill threat values are approved.
- Explicit threat contributions are separate from forced targeting/taunts, threat transfers and threat reduction. Preserve all prior independently qualifying damage, CC, healing, shield and protection rules; count each authored resolved contribution only once and do not infer an extra contribution from duplicate callbacks.
- Illustrative class consequences: ordinary Battle Cry buffs, Hunter's Mark's mark alone, Elemental Weaving resistance aura and Hold the Line's ordinary aura do not automatically generate threat; Half-Life damage ticks, Shield Sweep damage and Wild Growth's qualifying damage/healing/CC retain prior approved threat behavior. These are applications of the global default, not changes to skill effects or approvals of new individual overrides.

**Next interview:** taunt numerical catch-up, threat margins and forced targeting, including valid taunts against taunt-immune bosses. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-023 — Round 23: hybrid numerical taunt catch-up (2026-12-07)

**USER APPROVED option D:** match highest threat plus independently configurable flat and percentage bonuses. Apply all configured bonuses even when the caster already has highest threat. Taunts never reduce existing threat. Valid taunts retain their numerical contribution against enemies immune to forced targeting.

- For each valid taunt against an enemy, let H be the highest existing numerical threat on that enemy's table, including the caster's own existing threat (zero for an empty table), and C the caster's existing threat (zero if absent). Let F and P be the independently authored nonnegative flat bonus and percentage fraction. Compute `B = max(C,H)`, `T_after = max(C, B + F + P*B)`. Credit the numerical delta `T_after - C` to the caster on this enemy's table, not the entire resulting total as an additive contribution.
- Flat and percentage bonuses may independently be zero. Their exact values and scaling are skill-specific; no global positive default or new individual class value is approved. A valid taunt can establish a new caster entry. The precise eligible reference entries, validity/engagement requirements and ordering relative to other effects in a composite skill remain open.
- Apply both configured bonuses when the caster is already leading, including tied for highest threat. Percentage scales from the pre-taunt highest existing threat, including the caster, not from the flat-bonus-inclusive result. This intentionally permits compounded growth across repeated taunts; do not silently suppress leading-caster percentage bonuses. Tune individual skill bonuses and cooldowns with that consequence in mind.
- Example only: highest20000, caster10000, F2500, P0.10 => final24500, gain14500. Already leading at50000 with same bonuses =>57500, then65750 on the next valid taunt with no intervening changes. These values illustrate the formula and are not approved skill-specific tuning.
- Numerical catch-up and forced targeting are separate outcomes. Valid taunts against taunt-immune enemies still apply the full numerical formula; immunity prevents forced targeting, not the numerical contribution. Ordinary threat-based target selection remains subject to THREAT-001 thresholds and encounter-specific behavior; a numerical lead does not itself guarantee immediate retargeting. No extra generic CC threat from taunt is introduced.
- Keep prior independent damage, CC and explicit authored contributions separate; deduplicate each resolved taunt per enemy. Exact composite-effect ordering, overlapping forced taunts, expiration, duration modifiers, immunity and target validity require further design. Historical Defender/Guardian taunt values are preserved as historical or provisional; no class balance changes authorized.

**Next interview:** forced-targeting duration and priority, overlapping taunts, repeated taunts and expiration behavior. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-024 — Round 24: forced taunts, ordinary Tenacity and skill suppression (2026-12-07)

**USER APPROVED** latest successful taunt wins and entirely replaces previous forced targeting; ordinary Tenacity affects taunt duration; expiration resumes normal threat thresholds using the current taunted target as reference; no global diminishing returns. User additionally specifies that a taunted boss should only auto attack its taunter for the duration, suppressing other skills unless a mechanic explicitly ignores taunt or is hard scripted.

- A successfully applied forced taunt replaces the enemy's previous forced-taunt state in its entirety, regardless of previous remaining duration or source. Superseded taunts do not resume after the replacement expires. Failed or immune forced-taunt applications do not replace a successful active state merely by attempting application.
- Use ordinary Tenacity for forced-taunt duration, consistent with the shared duration resolution system. No separate taunt Tenacity stat and no global repeated-taunt diminishing returns are approved. Preserve authored base skill durations and explicit immunity/encounter exceptions. Exact duration pipeline and rounding must be reconciled with existing runtime before implementation.
- While a boss is successfully forced-taunted, its normal offensive behavior is restricted to auto attacks against the taunt source; it must not select or initiate ordinary non-auto-attack skills during the effective taunt interval. Taunt therefore provides action restriction as well as forced targeting. Explicit taunt-ignoring or hard-scripted mechanics may continue as authored; do not globally suppress phase transitions or indiscriminately cancel encounter scripts. Whether already-started casts/channels are canceled, paused or allowed to finish, and how suppressed skills' cooldowns/timers behave, remains OPEN. Whether every non-boss enemy follows identical skill suppression is also OPEN (user explicitly specifies bosses).
- On forced-taunt expiration, immediately resume ordinary target selection with the current taunted target as the reference if still valid. Apply the THREAT-001 strict challenger-distance thresholds (exceed110% in melee or130% outside melee), rather than automatically selecting the highest numerical threat. Invalid reference/source and competing encounter fixates require their remaining lifecycle/priority decisions.
- Preserve THREAT-023 numerical catch-up in full, independently of forced-target success, ordinary Tenacity and forced-target immunity. A boss immune to forced taunts retains numerical taunt threat but does not enter the forced auto-attack-only state by default. No global diminishing returns for numerical or forced-taunt contributions. No automatic additional CC threat for taunt is approved by this round; THREAT-023's rule remains in place pending explicit consideration of the newly specified action suppression.
- Example: A applies a successful effective6s taunt at t0, B applies a successful effective2s taunt at t3. B immediately replaces A until t5, then ordinary evaluation resumes; A's superseded state does not return. Durations are illustrative, not skill tuning.

**Next interview:** resolve the newly introduced skill-suppression boundaries (in-progress casts, ordinary enemies, and whether suppression itself earns extra CC threat), then tank threat multipliers and remaining taunt validity/priority details. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-025 — Round 25: universal taunt suppression and additional CC threat (2026-12-07)

**USER APPROVED** interrupt ordinary ongoing casts unless explicitly uninterruptible or taunt-ignoring; enemy skill cooldowns continue normally; suppression applies to all susceptible enemies; additional taunt CC threat uses normal action-restriction weight0.6. Explicit taunt-ignoring and hard-scripted mechanics retain their exceptions.

- Successful forced taunt restricts all susceptible enemies (ordinary enemies and bosses) to ordinary auto attacks against the taunter for the effective post-Tenacity duration. Prevent ordinary skill initiation, cancel ongoing ordinary casts/channels unless explicitly uninterruptible or taunt-ignoring, and preserve explicitly exempt scripted mechanics. Uninterruptibility alone permits an existing cast to finish; it does not automatically authorize new skill starts during taunt. This distinction is an interpretation to preserve both approved rules, not a new encounter-specific exemption.
- Ordinary skill cooldowns continue normally during taunt. Do not pause or extend them just because skill selection is suppressed; on expiration ordinary AI can select ready skills. Cooldown consumption/refund on interruption follows existing cast lifecycle rules; no new refund rule is approved.
- Supersede THREAT-023/024's earlier no-extra-CC-threat provision: successful taunt suppression generates ordinary timed action-restriction CC threat at default weight0.6, independently of numerical taunt catch-up. Use the existing THREAT-003–009 formula and deduplication: `min(0.0075*enemyMaxHP,15*casterCurrentClassLevel)*creditedEffectiveSeconds*0.6` (or explicitly authored replacement weight). Credit on successful application, using post-Tenacity duration. Identical nonstacking taunt suppression across all casters credits only positive extension of remaining effective duration; replacing a forced target does not by itself create a second distinct CC effect. Compare actual remaining durations before/after replacement. No retroactive refund.
- A valid taunt against a forced-taunt-immune enemy retains full THREAT-023 numerical catch-up but earns zero taunt CC threat if suppression does not successfully apply. A successful ordinary cast interruption itself still contributes zero extra interrupt threat under THREAT-011/012. Distinct independently qualifying damage or other CC retains its own threat.
- Example: level60 caster, enemy150000 maxHP, fresh successful effective2s taunt => min(1125,900)*2*0.6=1080 additional CC threat, independent of configured numerical catch-up. Replacing a remaining3s taunt with effective4s gives credit for1s =>540; replacing with effective2s gives0 extra CC threat. Numerical catch-up still applies to each valid taunt. Composite-event ordering relative to catch-up remains open; examples specify CC contribution, not final combined total.
- Preserve latest-successful forced-taunt replacement, ordinary Tenacity, no global diminishing returns and ordinary threshold evaluation at expiration. No class-specific bonuses or base durations are changed.

**Next interview:** global/class-wide tank threat multipliers versus explicit skill/passive modifiers; then resolve remaining taunt event ordering and targeting/lifecycle rules. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-026 — Round 26: explicit class passives and multiplicative threat modifiers (2026-12-07)

**USER APPROVED** class model C (explicit class passives, no hidden inherent class multiplier), multiplicative independent modifier stacking, and individually configurable threat categories. Taunt catch-up, existing accumulated threat and threat transfers remain separate from ordinary threat multipliers.

- All classes use the same baseline threat rules with no hidden role/class-wide multiplier. Individually authored, player-visible class passives may modify generated threat; innate, investable or conditional passive design is decided per class. No specific passive, coefficient or class balance change is approved here.
- Independently applicable threat multipliers stack multiplicatively: `generatedThreat = resolvedBaseContribution * skillMultiplier * product(applicableIndependentModifiers)`. Defaults are1 for absent multipliers. E.g. 1000 eligible damage, skill4x, independent passive2x =>8000 threat, not5000. Values illustrative only.
- Modifiers may explicitly select categories: auto-attack damage, skill damage, CC (including eligible taunt suppression), healing, conventional shield application, and authored additional threat. Do not apply a modifier to a category it does not select. Category weights, recovery/shield coefficients and their explicit replacement overrides remain distinct from independent multipliers; do not apply a skill modifier twice if already included in the resolved contribution. Zero-default categories require an explicit nonzero authored contribution/override, not multiplication of zero.
- Apply modifiers only to newly generated eligible threat, never retroactively to stored threat. Ordinary multipliers do not scale numerical taunt catch-up, its authored flat/percentage bonuses, or threat transfer amounts. These may have their own explicitly designed parameters. Preserve the THREAT-023 formula and THREAT-025 separate CC contribution.
- Existing deduplication, source ownership and per-enemy/support distribution remain unchanged. Actual effect stacking rules determine which independent modifiers are active; this decision does not make otherwise nonstacking buffs stack. Exact modifier identity, snapshot versus event-time resolution and numeric precision remain implementation/design details.
- No changes to class stats, skills, existing threat values or underlying damage/healing/Mana mechanics.

**Next interview:** composite skill numerical taunt ordering relative to independently generated damage, CC and authored threat, then summons/decoys. Guardian remains paused. Documentation only; no Unity code, builds, tests or balance validation.

## THREAT-027 — Round 27: pre-action numerical taunt and atomic threat resolution (2026-12-07)

**USER APPROVED** option A: numerical taunt first, based on the pre-action threat table, followed by independently generated threat. Process same-action threat contributions atomically before ordinary target reevaluation. Delayed effects and periodic ticks resolve independently at their actual resolution time.

- Resolve actual action outcomes and eligibility before crediting threat. For each enemy affected by a valid composite taunt action, calculate THREAT-023 numerical catch-up against its pre-action numerical threat table, then add all independently eligible damage, timed/instantaneous CC (including THREAT-025 taunt suppression), support and explicitly authored contributions from that same resolved action. Do not absorb these contributions into catch-up or multiply them by the taunt percentage bonus.
- Numerical catch-up remains separate from ordinary threat multipliers under THREAT-026. Forced-taunt immunity still permits the full valid numerical contribution but not unsuccessful suppression CC threat. A cast interruption itself still contributes zero extra threat. Failed effects earn no contribution where the prior category rules require success.
- Commit same-action threat contributions together before ordinary target reevaluation; do not expose intermediate numerical totals to ordinary aggro selection between callbacks. Resolve forced-targeting state according to THREAT-024/025, preserving scripted exceptions. Atomicity here governs threat accounting and ordinary reevaluation, not a change to the actual skill effect execution order.
- Delayed impacts, independently resolving projectiles, DoT/HoT ticks and other later effects use their own actual resolution events and current relevant threat/eligibility state, rather than holding an entire cast open until every future effect completes. Preserve source attribution and event deduplication.
- Example: caster10000, highest20000, flat2500, percentage0.10, independently generated damage threat4000 and CC threat1080 => numerical catch-up result24500, final29580. If caster already leads at100000, highest100000, flat10000, percentage0.50, damage threat20000 and CC threat10000 =>160000 after numerical catch-up,190000 final. These are illustrative values, not class tuning.
- Exact server-authoritative ordering for simultaneous distinct actions, transaction identity across multiple recipients/enemies, and any genuinely multiple independent taunts within one action remain implementation details requiring deterministic resolution. Preserve previous numerical precision, eligibility, stacking and lifecycle decisions.

**Next interview:** summon threat ownership, distinguishing ordinary combat summons, tanking summons and genuine decoys, then explicit image threat transfers and despawn/death behavior. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-028 — Round 28: independent summon threat ownership (2026-12-07)

**USER APPROVED** independent threat for targetable summons, attribution of non-targetable proxy threat to the owner, inheritance of owner personal threat modifiers for independent summon threat only when explicitly designed, and individually configurable summon threat multipliers and owner/summon distribution overrides.

- Targetable combat summons, tanking summons and targetable decoys default to their own distinct source entries on each affected enemy's threat table. Their independently eligible resolved actions generate threat under the applicable shared category rules; no automatic duplicate credit to the owner. Summons may become ordinary enemy targets subject to the same target validity and selection rules and explicitly authored encounter exceptions.
- Non-targetable proxies attribute their otherwise eligible generated threat to their owner rather than creating an attackable threat entry for the proxy. This does not make the proxy targetable or grant it independent aggro. Preserve original causal action identity for deduplication.
- Summons can have individually authored threat modifiers for applicable categories, using THREAT-026 multiplicative stacking and ordinary generation rules. The owner's personal threat modifiers do not automatically affect independently generated summon threat; they apply only if explicitly authored to affect summons. No particular summon multiplier or owner passive value approved.
- Support explicit per-summon or per-skill ownership/distribution overrides, including allocating generated threat to the owner, the summon, or a defined split. A split allocates a single resolved threat contribution, not duplicate full threat for both actors. Exact modifier evaluation when a contribution is redirected or split, and proxy-specific source level/stat basis, remain open. No particular override fraction approved.
- Example: owner deals2000 eligible damage, summon A3000 and summon B1000 at multiplier1; default entries are owner2000, A3000, B1000 on that enemy. If all three effects were owner-attributed, the owner would receive6000 instead. Preserve ordinary damage, CC, healing, shield and authored-threat rules and atomic event handling.
- This decision concerns newly generated threat ownership, not transfer of already accumulated threat. Preserve THREAT-001's approved direction for genuine Psion image transfers; exact transfer fractions, scope, multiple images and return behavior remain open. No change to actual summon targeting, damage, HP, movement, ability behavior or class design is authorized.
- Summon death, expiry, dismissal, owner loss, delayed effects after disappearance and threat-source validity remain unresolved; do not assume automatic owner transfer or removal yet.

**Next interview:** accumulated summon threat on death, expiry and dismissal, followed by genuine decoy transfer mechanics. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-029 — Round 29: summon disappearance and terminal effects (2026-12-07)

**USER APPROVED** removal of all accumulated summon threat by default; same default for death, expiration, dismissal and replacement, with individually configurable exceptions; immediate selection of highest-threat valid remaining target if the current summon target disappears, subject to encounter-specific mechanics; resolve immediate death/expiration abilities and their threat before final threat transfer and cleanup.

- When a targetable summon permanently disappears through death, natural expiration, dismissal or replacement, remove its accumulated threat entries from every affected enemy table by default. Do not automatically transfer them to the owner, another summon or a replacement instance. Owner and other actors' existing entries remain unchanged by cleanup.
- Explicit summon-specific overrides may transfer a configured amount or fraction of existing summon threat to a valid recipient before removal; overrides may distinguish disappearance reasons. No positive default transfer fraction or individual summon exception is approved. Transfers are separate from newly generated threat and ordinary generation multipliers; do not duplicate transferred threat.
- Resolve immediate death/expiration effects first, including their eligible threat under THREAT-028 ownership/distribution and applicable category rules. Then apply any explicitly authored terminal threat transfer and remove remaining summon entries. Finish cleanup before ordinary target reevaluation, consistent with THREAT-027 atomic accounting. Do not change actual death-effect damage, trigger conditions or summon lifetime. Delayed effects that resolve after disappearance retain their separate event-time semantics; their source attribution remains OPEN.
- If an enemy's current target is the disappearing summon, immediately choose the highest-threat valid remaining target, subject to encounter-specific mechanics and valid forced targeting. The ordinary 110%/130% challenger thresholds do not preserve an invalid target. If a non-current summon disappears, continue ordinary targeting evaluation. Tie handling, no-valid-target fallback, forced-target/fixate priority and exact target validity remain open.
- Example: summon A12000, owner8000, summon B6000; A dies with no terminal contribution or override. Remove A12000, retain owner8000 and B6000. If A was the ordinary current target, owner becomes target when valid. If an explicitly authored immediate explosion instead credits threat to the owner, that eligible contribution remains after cleanup; if credited independently to A, it is included in A's terminal balance before removal/any configured transfer.
- Preserve THREAT-001's approved direction for genuine Psion decoys transferring existing caster threat. Whether borrowed threat is removed or returned on image disappearance is a specific pending decoy-design decision; no automatic special return rule is approved here. Owner loss, disconnection/instance-transfer behavior and delayed-source attribution remain unresolved. No class-specific shield, summon or decoy ability tuning changed.

**Next interview:** genuine decoy transfer fraction, affected enemy scope, multiple images and terminal return/removal semantics. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-030 — Round 30: genuine decoy threat transfers (2026-12-07)

**USER APPROVED** skill-specific transfer percentage supporting skill-rank scaling; enemy eligibility within30m of image with line of sight, configurable per skill; multiple decoys transfer from caster's current remaining threat only; remove all accumulated decoy threat on disappearance; normal numerical target reevaluation, no forced taunt.

- On successful creation of a valid targetable decoy, for each eligible enemy holding positive caster threat, transfer `amount = casterCurrentThreat * resolvedSkillTransferFraction` from caster entry to the new decoy entry on that same enemy table. Fraction is skill-specific, may scale with rank, and is bounded0–1 to conserve existing threat. No universal transfer fraction or particular rank curve is approved. Subtract and credit atomically, without applying ordinary generation multipliers or duplicating threat.
- Default enemy scope is within30m of the image, with enemy-image line of sight at transfer resolution. Skill-specific eligibility overrides are supported. Require valid participating enemy and image in the same world/instance; do not create threat on idle enemies with no caster threat. Exact distance/LOS geometry remains an implementation detail. Transfer is an application event, not continuous siphoning; independently authored future transfer triggers would need explicit design.
- Each successive decoy uses the caster's current remaining threat on each enemy, not the original pre-first-image balance. Do not redistribute earlier images' accumulated threat. Example only: starting20000, illustrative75% transfers to sequential images yield15000,3750,937.5, leaving caster312.5, absent other events. Total conserved.
- Decoys independently generate new threat from their own qualifying actions under THREAT-028 unless an explicit skill-specific ownership override applies. Upon death, expiry, dismissal or replacement, remove all remaining decoy threat including transferred and independently generated amounts; no automatic return to caster. Resolve immediate terminal abilities and their threat before cleanup under THREAT-029. Any independently owner-attributed terminal contribution remains on the owner.
- Transfer does not apply forced taunt, skill suppression or taunt CC threat. Reevaluate ordinary targeting after atomic transfer using THREAT-001 thresholds and valid existing forced/encounter targeting; no guaranteed switch to image. If an image current target disappears, use THREAT-029 invalid-target selection.
- Apply this approved shared design to Tier II Psion Mental Image and Tier III Psion-lineage image variants, preserving each existing distinct combat behavior. Specific rank values, cooldown tuning and any unique exceptions remain class-design decisions. No underlying summon/ability mechanics changed.

**Next interview:** numerical threat reduction and concealment, including existing Thief concealment retention of5%, permanent versus temporary reductions, and ordinary target eligibility. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-031 — Round 31: permanent threat reduction and concealment eligibility (2026-12-07)

**USER APPROVED** permanent numerical threat reduction by default, separate temporary threat suppression, all enemies holding caster threat without default range or LOS restrictions (skill-specific overrides supported), separate concealment target eligibility and numerical reduction, and percentage-first then flat reduction clamped to zero. Thief concealment's current 95% reduction is deferred for rebalancing during Thief class design; user considers it potentially excessive.

- For each eligible enemy table, apply `T_after = max(0, T_before * (1 - P) - F)`, where P is the authored percentage reduction fraction (0–1) and F the nonnegative flat reduction. Either may be zero; a complete reset can use P=1. Reduce existing threat permanently by default; do not restore the removed amount when an effect expires or concealment ends. Ordinary generation multipliers do not scale this removal.
- Default scope is every active enemy table holding the caster's threat, with no global distance or LOS filter. Explicit skill-specific scope restrictions are supported. This does not create entries on idle enemies, revive cleared encounter tables or authorize cross-instance threat persistence. Exact encounter/source lifecycle remains subject to later design.
- Temporary suppression of stored threat is a separate explicitly authored mechanic; temporary modifiers to newly generated threat are also separate under THREAT-026. No general temporary suppression restoration formula or duration is approved here. Existing-threat transfer remains separate under THREAT-030.
- Concealment and numerical reduction are independently authored. A concealed actor that an enemy cannot detect is temporarily invalid as a target for that enemy, irrespective of numerical threat. Concealment alone does not erase stored threat. Detection-capable enemies may still target the concealed actor subject to ordinary rules; separately authored numerical reduction is not automatically negated by detection. Preserve stored reduced threat during temporary ineligibility and use ordinary valid-target reevaluation when eligibility returns. Exact detection geometry, forced-target/fixate priority and no-valid-target fallback remain open.
- Example: 40000 existing threat, illustrative95% reduction, F=0 =>2000 remaining; ending concealment does not restore38000; a later independently eligible5000 contribution gives7000. Example is arithmetic, not approval of a future Thief coefficient.
- Existing Thief concealment retains the historical 95% reduction (5% retained) pending its class rebalance. User explicitly questions whether95% is excessive; mark it provisional for future tuning, not a finalized balance value and not authorization to change current runtime. No replacement coefficient selected.

**Next interview:** ordinary enemy target selection, challenger melee-range geometry, deterministic candidate ranking and tie handling, then reevaluation cadence, forced/scripted priority and lifecycle. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-032 — Round 32: ordinary target selection and melee geometry (2026-12-07)

**USER APPROVED** enemy melee reach measured between collision boundaries, 2m fallback for enemies without melee attacks, highest numerical threat among qualifying challengers, closest candidate then stable entity ID for equal threat, strict110%/130% thresholds, and no threshold protection for invalid current targets. User additionally suggests that melee distance should be the enemy's auto-attack range.

- For enemies with melee basic attacks, use the enemy's effective melee auto-attack reach as the threat melee classification distance, measured between enemy and challenger collision boundaries, not center-to-center. Use actual challenger position, not player class, weapon, current target position or special ability range. A boundary gap equal to the reach qualifies as melee. This interprets the user's auto-attack-range suggestion together with the selected melee geometry and explicit fallback.
- For enemies without melee attacks, retain the approved default2m boundary-gap classification reach. Whether the user's auto-attack suggestion is intended to extend the110% threshold to the entire ranged auto-attack reach of ranged-only enemies remains OPEN; do not silently discard the approved2m fallback. Exact collider geometry, vertical distance, and mapping existing auto-attack range conventions to boundary gap must be reconciled with runtime before implementation; avoid adding collider radii twice.
- With a valid ordinary current target of threat C, evaluate valid challengers independently against that same reference: challenger threat must strictly exceed1.10*C when within melee classification reach, or1.30*C otherwise. Equality does not qualify. If none qualifies, preserve current target. If multiple qualify, choose highest numerical threat, not greatest normalized threshold excess or an extra melee preference.
- Among equal-threat qualifying candidates, prefer closest candidate, then deterministic stable server-side entity ID. Apply the same ranking when no valid current target exists, without challenger threshold protection. Exact distance metric for the tie-break and stable-ID ordering should be deterministic; zero-threat candidate participation and no-valid-target fallback remain open.
- Example: current10000, melee challenger12000, ranged challenger13500: both qualify; ranged challenger wins. Melee11000 or ranged13000 exactly do not qualify. When current target invalid, choose highest valid remaining candidate without applying thresholds.
- Preserve successful forced taunts, concealment validity and encounter-specific mechanics as separate layers; priority and reevaluation timing remain pending. No changes to actual attack range, collision, movement, leash or skill tuning are authorized.

**Next interview:** clarify ranged-only enemy auto-attack reach versus fallback2m, ordinary reevaluation cadence, then scripted/forced targeting priority and lifecycle. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-033 — Round 33: universal auto-attack reach and hybrid reevaluation (2026-12-07)

**USER APPROVED** use enemy auto-attack range for all enemies, strict110% within and130% outside, with2m fallback only if no auto-attack range exists. Hybrid immediate event-driven reevaluation and periodic spatial/validity checks at500ms, staggered across active enemies.

- Supersede THREAT-032's melee-only reach and ranged-only fallback: classify each challenger by the enemy's effective auto-attack reach, whether melee or ranged. Preserve collision-boundary distance measurement and inclusive reach boundary. Only enemies without a defined auto-attack range use the default2m boundary-gap reach. Rename threat classifications to within/outside auto-attack range rather than melee/ranged; no actual attack ranges are changed. This is a geometric classification, not an automatic check of cast readiness, LOS or attack cooldown; exact geometry and multiple attack-mode selection remain implementation/design details.
- With a valid ordinary current target of threat C, a valid challenger must strictly exceed1.10*C within reach or1.30*C outside. Preserve THREAT-032's highest numerical threat among qualifying candidates, closest then stable entity ID ties, and no threshold protection for invalid current targets.
- Use hybrid reevaluation: immediately reevaluate after relevant resolved threat changes (including damage, support, transfers and reductions), successful forced taunt application/expiration and known target validity transitions (including death, concealment/reveal and summon disappearance). Respect THREAT-027 atomic same-action resolution and THREAT-029 terminal cleanup; do not evaluate intermediate callbacks. Forced/scripted targeting priority remains separately defined.
- Additionally evaluate spatial and validity changes every500ms (2 checks/second per active enemy), staggered across active enemies rather than synchronized across all enemies. This allows positional threshold changes to alter aggro even without new threat. Idle enemies need not continuously scan threat tables under this rule; existing aggro acquisition behavior is separate. Exact scheduling, event coalescing and server tick quantization remain implementation details.
- Example: current threat10000, challenger12000, enemy effective auto-attack reach15m. At boundary gap16m, challenger does not exceed13000; at gap15m, challenger exceeds11000 and can acquire ordinary aggro on reevaluation, without dealing more damage. Numbers are illustrative, not enemy tuning.

**Next interview:** priority between target validity, encounter-specific targeting/fixates and forced taunts; resume behavior when overrides end; then threat lifecycle and remaining implementation details. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-034 — Round 34: targeting hierarchy and override lifecycle (2026-12-07)

**USER APPROVED** priority A: absolute validity, hard-scripted overrides, conditional validity, forced taunts, ordinary fixates, numerical threat. Individual ability targets are separate from primary aggro. Taunt timers continue during higher-priority scripted overrides; invalid taunt source immediately terminates forced taunt; post-application range and LOS do not terminate taunt, subject to validity and leash rules.

- Absolute validity is mandatory: dead, permanently despawned or different-instance entities are not valid ordinary combat targets. Explicit hard-scripted encounter mechanics may override ordinary targeting, taunts and conditional validity as authored, but do not implicitly bypass absolute validity. Conditional validity includes concealment/detection and temporary untargetability. Ordinary forced taunts and fixates may only select valid targets. Ordinary fixates yield to successful forced taunts; numerical threat is the lowest-priority ordinary target selection layer.
- Keep primary aggro and individual skill target selection separate. A skill directed at another actor does not by itself change the primary aggro target, threat reference or stored threat. Explicitly authored sustained targeting overrides remain supported; ordinary skill suppression and taunt-ignoring/scripted exceptions under THREAT-024/025 remain in force.
- During a higher-priority scripted override, an existing forced-taunt timer continues in real elapsed game time, without pause or extension. When the override ends, resume the still-active valid taunt for its remaining duration, if any; otherwise reevaluate the next applicable targeting layer. Explicitly authored cancellation remains possible. Example: effective6s taunt at t0, scripted override t2–t5: taunt resumes for1s, expires at t6. No retroactive restoration of expired or superseded taunts.
- Immediately terminate forced taunt when its source becomes invalid, including death, despawn, instance departure, disconnection when it invalidates the source, or undetected concealment. Do not suspend and later restore that taunt. Numerical catch-up and already credited CC threat are not refunded solely because the forced effect terminates early. Apply ordinary invalid-target selection where no higher valid override remains.
- After valid taunt application, subsequent distance or LOS changes alone do not terminate forced taunt. Preserve ordinary movement, encounter leash and reset rules; taunt does not grant pursuit beyond those rules. Initial application range/LOS use authored skill validity; this round does not set a new global cast range or LOS requirement.
- Preserve THREAT-027 atomic accounting, THREAT-033 hybrid reevaluation and normal threshold evaluation at taunt expiration using the current valid taunted target as reference. Exact reference behavior when a sustained scripted fixate ends without a remaining taunt, ordinary fixate timer/replacement semantics, and zero-valid-target fallback remain open. No new encounter-specific exceptions or skill tuning approved.

**Next interview:** threat persistence, passive decay, player death/resurrection, temporary ineligibility and combat reset/leashing; then remaining source attribution, spatial and implementation details. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-035 — Round 35: threat persistence and encounter lifecycle (2026-12-07)

**USER APPROVED** complete threat loss on player death, resurrection starts from zero, preserve stored threat during temporary target invalidity unless explicitly reduced, remove actor entries on instance departure or permanent despawn, and clear all threat/targeting overrides on genuine enemy encounter reset. User selected no passive decay but immediately proposed inactivity-based decay after roughly15s of disengagement; unconditional no-decay is therefore not final.

- No universal continuous passive decay is approved. Preserve accumulated threat during ordinary active combat. Inactivity-based decay is an OPEN design refinement requested by the user, intended to allow an excessive-threat actor to deliberately stop contributing and retreat so threat can fall. Approximately15s is a suggestion, not a locked threshold. Rate, spatial requirements, current-target eligibility, qualifying activity, floors and timing remain pending; do not implement a decay formula from this round.
- On player death remove that actor's accumulated entries from affected enemy tables; resurrection does not restore prior threat and starts at zero. Other actors' entries remain intact. Immediately terminate invalid forced-taunt targeting and reevaluate according to THREAT-032–034. Posthumous delayed effects and resurrection-generated threat attribution remain separately unresolved.
- Temporary invalidity (including undetected concealment and temporary untargetability) preserves stored numerical threat except explicit authored reduction. Invulnerability alone is not automatically untargetability. Ordinary movement out of attack range or LOS loss does not itself delete stored threat. This does not prevent genuine enemy encounter reset or future explicitly approved inactivity decay.
- Instance departure or permanent actor despawn removes actor entries; disconnect cleanup occurs when the actor is permanently despawned or leaves the instance, rather than assuming a transient network interruption necessarily despawns the actor. Preserve previously approved summon terminal-effect and cleanup rules. No automatic restoration of removed entries on return.
- On genuine enemy encounter reset, clear the enemy's entire threat table, current aggro target, forced taunt state, ordinary fixates, pending encounter-specific targeting overrides and engagement state. Do not equate loss of one valid target with encounter reset. Exact leashing, no-valid-target fallback, reset timing and stale delayed-event handling remain open. No new encounter healing or respawn behavior approved.

**Next interview:** conditional inactivity-based threat decay, then enemy leashing, initial engagement and zero-threat candidates, source attribution and remaining implementation details. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-036 — Round 36: conditional inactivity-based Threat Disengagement (2026-12-07)

**USER APPROVED FIRST-PLAYTEST DESIGN** enable inactivity-based Threat Disengagement, with15s grace period,3% decay of remaining threat per second, no distance requirement, current aggro target eligible, timer reset by positive threat generation against that specific enemy, same defaults for all classes with explicit class-specific modifiers, and no timer reset from movement or incoming damage. User explicitly requests a playtest review of the entire mechanic's usefulness and tuning, including possible distance requirements or removal.

- Replace THREAT-035's open inactivity-decay question with this provisional first-playtest specification; retain no unconditional passive decay during continuous qualifying threat generation. Track inactivity independently per actor per active enemy threat table. After15s without a positive newly credited threat contribution on that table, reduce accumulated threat multiplicatively at3% of its remaining value per second. Example: `T = T_start * 0.97^elapsedEligibleSeconds`; after30s total uninterrupted inactivity (15s grace plus15s decay),100000 becomes approximately63325. No negative values or positive minimum floor; exact zero cleanup/precision and server scheduling remain implementation details. Do not start a new grace period from the decay itself.
- No default distance or LOS requirement. All eligible actors, including current ordinary or forced aggro targets, can decay; decay changes numerical threat, not forced-target state. Preserve the existing targeting hierarchy, strict switching thresholds, atomic accounting and hybrid reevaluation. Movement and receiving damage alone do not reset inactivity.
- Reset that actor/enemy inactivity timer on a positive newly generated threat contribution actually credited to that actor on that enemy table, including eligible damage, CC, healing, shields, taunt numerical increases, and explicit authored contributions. Periodic ticks use their actual resolution time. Zero-threat actions, misses without another positive contribution, ordinary movement, incoming damage, and another actor's independently generated threat do not reset it. Independent summon contributions reset the summon's timer, not the owner's, unless attributed to the owner. Existing-threat transfers and temporary stored-threat suppression are distinct from generation; exact timer initialization for a newly transferred entry and transfer-receiver timer policy remain open, not a new approved generation rule.
- All classes share the same default parameters; explicitly authored class modifiers to grace duration or decay rate may be supported, without hidden tank exemptions. No particular modifier values approved.
- **MANDATORY PLAYTEST REVIEW / PROVISIONAL:** User questions whether threat dropping is useful or relevant at all given numerical taunt catch-up and other threat tools. Test whether deliberate inactivity produces meaningful aggro recovery, whether players can exploit it or are unnecessarily penalized, and whether it is worth keeping. Current no-distance option A is provisional; consider option B (require outside enemy auto-attack reach), option C (outside reach OR without LOS), different grace/rate/timer semantics, substantial redesign, or removal if playtesting shows the system is redundant or harmful. These alternatives are not approved implementation defaults. Record findings before locking balance.
- Preserve THREAT-035 death, resurrection, temporary invalidity and encounter-reset rules; inactivity decay is an explicitly approved exception to unchanged stored threat over time, not an automatic deletion on concealment or LOS loss.

**Next interview:** initial aggro acquisition and enemy engagement, zero-threat entries, leashing and no-valid-target encounter behavior, then remaining source attribution and implementation details. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-037 — Round 37: initial aggro acquisition and engagement (2026-12-07)

**USER APPROVED** initial proximity threat1, valid hostile actions can initiate combat outside detection radius, only selected initial target receives proximity threat (closest valid detected actor, then stable entity ID), separate party engagement from individual numerical threat, retain zero-threat entries while participating, and no unrelated idle pulls from healing, friendly shielding or ordinary friendly buffs.

- On initial proximity detection by an eligible aggressive enemy, select the closest valid detected actor, breaking equal distance by stable server-side entity ID. Establish engagement and initial primary target, and credit exactly1 initial numerical threat to that actor only. Do not repeatedly award proximity threat on subsequent scans or automatically credit all nearby actors. Preserve enemy-specific detection and encounter rules.
- Valid hostile actions can initiate engagement outside ordinary detection radius, subject to authored action validity and encounter constraints. Successful damaging attacks, hostile CC, valid taunts and explicitly authored hostile initiation effects may engage idle enemies. Resolve their numerical contributions using existing category rules and THREAT-027 atomic resolution. This does not bypass cast ranges, immunity, leash or reset rules. Failed hostile attempts, zero-threat hostile actions and the exact initial target reference when a hostile action generates zero threat remain edge cases for explicit resolution; do not infer a global extra proximity seed for hostile initiation.
- Track party combat engagement separately from individual per-enemy numerical threat entries. Party engagement does not automatically award numerical threat to every member or put each member on the enemy's threat table. Preserve previously approved active-party support eligibility, range/LOS filters and per-recipient splitting. Healing, friendly shielding and ordinary friendly buffs cannot pull unrelated idle enemies. Decoy transfers require existing caster threat.
- Retain zero-threat entries while their actors remain encounter participants. A valid positive-threat candidate ranks above zero-threat candidates when selecting a target without a valid reference. Zero entries are not negative threat and do not receive artificial positive seeds just for retention. Selection when only zero-threat candidates remain, no-valid-target fallback and participation boundaries remain open. Preserve death, permanent departure and genuine encounter-reset cleanup.
- Example: Guardian proximity-pulls an idle wolf with1 threat; Mage, Priest and Ranger may share party engagement but have no automatic numerical entries. A valid subsequent Mage hit generating100 threat establishes its own entry and ordinary targeting follows existing thresholds. No change to actual enemy detection radius, attack range, party rules, or enemy tuning.

**Next interview:** social aggro and enemy-specific leashes, zero-only/no-valid-target fallback, and genuine encounter reset behavior. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.

## THREAT-038 — Round 38: enemy-specific leashes and no-valid-target grace (2026-12-07)

**USER APPROVED** entirely enemy-specific leash definitions; select a valid alternative inside the leash boundary before resetting when the current target escapes;15s no-valid-target grace when potentially eligible participants remain; all participants dead or permanently departed permits immediate reset; valid zero-threat candidates remain eligible if no valid positive-threat candidates exist. User explicitly did NOT approve the bundled evade/damage/CC immunity/full-HP restoration/return-to-idle proposal.

- Leash reference, shape, distance and any encounter-specific boundaries are authored per enemy or encounter. No mandatory global home-centered or engagement-centered reference is approved. Preserve existing individual leash distances and authored encounter configurations; this round does not retune them.
- When the current target escapes the applicable leash boundary, check for a valid alternative within that boundary before resetting. If one exists, retarget using the previously approved targeting hierarchy and highest-valid-threat selection without threshold protection for the escaped target in this context. A non-current participant outside the boundary does not by itself trigger a whole encounter reset. Preserve existing threat entries unless a separate approved removal/reset rule applies. Exact pursuit boundary enforcement and reentry behavior remain implementation details.
- If no valid target remains but potentially eligible participants remain, allow15s no-valid-target grace before resetting. If a valid target becomes available during grace, cancel the pending no-target reset and resume targeting with preserved threat. All participants dead or permanently departed permits immediate reset without waiting15s. The interaction between an explicitly authored hard leash/reset trigger and this grace, the precise definition of potentially eligible participants, and enemy movement/search/attack behavior during grace remain open. No automatic healing during grace is approved.
- Valid zero-threat encounter participants remain eligible when no valid positive-threat candidates exist. Use closest candidate then stable entity ID to break equal zero-threat ties, consistent with THREAT-032. A zero-threat entry alone does not force an encounter reset or create positive threat. Exact eligibility of party participants without a threat entry remains open.
- Preserve THREAT-035 cleanup of all threat and targeting overrides when a genuine reset occurs. The proposed bundled return-home immunity to damage/CC/threat, full HP restoration at home and transition to idle was explicitly not approved in Round38. Those reset-state mechanics must be decided separately; do not infer acceptance or rejection of each component individually. Existing runtime behavior remains unchanged.

**Next interview:** separately resolve enemy reset/evade damage and CC handling, HP restoration, return position and reengagement; then social aggro and remaining source attribution details. Guardian remains paused. Documentation only; no Unity code, builds, tests, balance validation or Mana changes.
