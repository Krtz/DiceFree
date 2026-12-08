# DiceFree — Guardian Tier III Design Interview

**Started:** 2026-11-27
**Branch:** `feat/verdant-wilds`
**Status:** Design complete through Round 40; implementation and playtesting pending. See ../GUARDIAN_IMPLEMENTATION_SPEC.md.
**Sources:** [Defender Tier II design](DEFENDER_TIER2_DESIGN.md), [One-per-Tier-II coverage roadmap](../TIER3_ONE_PER_TIER2_ROADMAP.md), [Class progression](../CLASS_PROGRESSION.md), [Tier II original concepts](../TIER2_CORE_CLASSES_DESIGN_V01.md).

## GUARDIAN-001 — User selected Defender -> Guardian as next Tier III design (2026-11-27)

User first corrected an erroneous proposal to design SECOND Thief Tier III (Duelist/Burglar) immediately after Assassin: the agreed priority is FIRST to develop **at least one Tier III per each existing eight Tier II classes**. Roadmap coverage status at this point: Psion -> Psionic Knight / Mirage Mage (implemented as reported), Ranger -> Marksman (implemented), Greatblade -> Berserker (implemented), Mage -> Fire Mage (implemented), Thief -> Assassin (DESIGN COMPLETE, not implemented), leaving **Defender, Priest and Acolyte** without first Tier III design. The user explicitly responds "**yeah, let's do guardian**" to doing Defender's first Tier III evolution.

**NOW APPROVED:** First Tier III option for Tier II **Defender is named GUARDIAN**, and this is the next design interview. Standard Tier III progression is new level1 Guardian manifestation from eligible TierII Defender level60+, retaining parent class. **Do not treat Guardian combat kit, specializations, mentor/quest, rank caps or implementation as already user approved.**

## Tier II Defender source baseline (not new Tier III user approvals)

- Sword+shield, STR/VIT frontline tank; solo viability important. Defender's resource Resolve 0..100, earned from eligible incoming PRE-MITIGATION enemy damage and expressly Resolve-generating abilities. No in-combat decay; outside combat decreases 1 Resolve per3sec. This is user-locked Tier II baseline; Guardian's inheritance/tuning still to choose.
- Existing Tier II abilities: Shield Bash (5m short-target dash, brief stun and interrupt, respects global out-of-range preference); Challenge (AoE genuine threat / taunt); Bulwark (spend Resolve for mitigation); Shield Sweep (frontal AoE, allied PDEF/MDEF buff `rank*min(5,distinctHitEnemies)` in same5m ally area for4sec, self included; same-caster replaces; different Defenders stack); Hold the Line (5m ally aura, +1 percentage point ALL elemental resistances/rank, same-identity strongest aura wins, personal resilience/Resolve emphasis); Iron Guard (2s unable to act, +500 Physical DEF AND +500 Magical DEF per TierII skill rank, spends20 Resolve, defense persists during CC, no stored damage at TierII).
- **Historical locked future Tier III mechanism** from `docs/classes/DEFENDER_TIER2_DESIGN.md` DEFENDER-016: upgraded Iron Guard-style stance for 2s stores ALL incoming PRE-MITIGATION damage while defensive buff runs and RELEASES accumulated stored damage afterward. This is reserved for future TierIII, **not yet explicitly assigned to Guardian by user**; designer recommends discussing whether to give Guardian this mechanic. Exact damage release single-target vs AoE, cost, cap, school and target selection OPEN.
- Previously floated Guardian = enhanced allied protection; Vanguard = eventual Defender DPS alternative; Templar/Paladin = magical martial alternative; Greatblade tank Juggernaut future. Guardian alone is NOW selected, but its exact ally-protection and active-skills are still open. Don't imply future alternatives deleted.
- TierII rank caps and gates are 80 totals 18/10/16/20/10/6; these **do not automatically transfer to TierIII**. Other TierIII typical rank pool 150 and one skillpoint/class level1..150, but class skills and rank caps must be separately designed.
- Global Mana values DO NOT automatically apply to Resolve classes; existing shared resource conventions should be respected. No unique new resource is user-approved.

## GUARDIAN Round1 questions (OPEN for next user reply)

1. **Main tank identity:** dedicated protective ally tank (designer recommendation) or more reactive retaliatory countertank, or a hybrid; unlike future Defender->Vanguard DPS.
2. **Iron Guard damage-storage mechanic:** make it signature Guardian evolution of Iron Guard (strongly recommended due to already reserved TierIII concept) or reserve for another Defender line; choose single-target or area release later.
3. **Offensive/defensive class skills:** retain and evolve most Defender tools vs replacing some with new ally-target shields, intercept or barriers. Class may have flexible skill count; do not assume six skills required.
4. **Weapon/resource:** default recommend sword+shield and evolved Resolve, but get user signoff, not auto-approved.
5. **Guardian advancement quest:** choose later once core kit, data formulas and progression locked; avoid adding multi-round complexity to straightforward class unlocks.

**No Unity changes, no model or art asset selection, no gameplay implementation, build/test or merge in this naming round.**


## GUARDIAN-002 — 2026-11-27 Round 1 USER APPROVED combat identity, stored-damage Iron Guard, mixed skill inheritance, sword/shield + Resolve

### Exact user selections

1. **Combat identity: Dedicated party protector.** Guardian is fundamentally a party-protection tank, built around shielding/intercepting damage and keeping nearby allies alive, while remaining able to do viable solo gameplay. Do NOT reinterpret primary Guardian role as reactive counterattack DPS, pure self-only durability, or the future Defender -> Vanguard damage evolution.
2. **Stored-damage Iron Guard evolution: GIVE STORED-DAMAGE RETALIATION TO GUARDIAN.** Guardian now explicitly owns the historically user-approved future TierIII Defender Iron Guard concept: the approximately two-second defensive action-lock stance with increased Physical + Magical Defense also **records incoming eligible PRE-MITIGATION hostile damage while active and RELEASES stored damage afterward**. The parent Defender TierII Iron Guard has NO damage-storage/release; it remains unchanged. Stored-damage source, attribution, outgoing damage multiplier, element, per-hit/stored-total caps, and whether release is targeted/AoE are NOT yet selected for Guardian. The earlier suggestion of a new class identity counterattack tank was NOT chosen; retaliation is a signature tool subordinate to party protection. The existing TierII approved details are +500 flat PDEF AND MDEF per original IronGuard skill rank, 2s unable to voluntarily act, cost20 Resolve, full DEF persists through CC; **Guardian's new per-rank DEF, Resolve cost, cooldown, target mode and release balance still need their own decisions, not automatic numeric copies**.
3. **Skill inheritance: RETAIN KEY DEFENDER SKILLS AND ADD NEW ALLY-PROTECTION SKILLS.** User did not choose "evolve most" nor "mostly new". Preserve the core shield-tank/taunt/Resolve-combat identity; select which of Shield Bash, Challenge, Bulwark, Shield Sweep, Hold the Line and Iron Guard survive or transform together in later interview. No complete skill roster, number of skills, individual new skills, rank caps or rank gates have been user approved yet; do not assume the count must be six.
4. **Equipment/resource: KEEP ONE-HANDED SWORD + SHIELD AND RESOLVE.** No two-handed shield fantasy, new Mana mechanic or new resource meter. The TierII Resolve parent model (0..100 cap, incoming pre-mitigation hit gain, tagged skill gains, no combat decay and 1/3seconds outside-combat decay) is the established baseline. User's selection means Guardian retains RESOLVE, not necessarily that all numeric resource generation and decay details are permanently fixed for TierIII. New class stats (STR/VIT distribution, level1 and growth), Mana exclusion, and available equipment categories will be studied later without inventing user approvals.

### Existing system references, constraints and open questions

Parent Defender TierII sword+shield skills: Shield Bash (5m targeted physical charge/stun/interrupt), Challenge (AoE real aggro), Bulwark (Resolve mitigation spender), Shield Sweep (AoE and ally 5m PDEF/MDEF per target struck), Hold the Line (5m all-elemental resist aura + personal defense), Iron Guard (2s +500 PDEF/MDEF/rank, action lock, no stored damage). See [Defender source baseline](DEFENDER_TIER2_DESIGN.md). There is no need to copy every parent TierII skill unchanged: selection intentionally hybridizes inherited key mechanics with NEW party-protection tools.

Potential NEW ally tools for discussion only:
- **Intercede/Intercept**: guard a selected ally or physically dash to ally to intercept next eligible hostile attack, with Resolve expenditure, new action/cooldown rules and clear per-packet targeting.
- **Guardian Ward**: apply an elemental or general shielding effect to a selected ally or small group, with existing shield-HP and elemental shield matching/nonnmatching rules; must not conflate equipment blocking and magical shield HP.
- **Reworked Challenge or Hold the Line**: retain real threat / ally buff, perhaps expand ally-protection aura distinct from existing TierII 5m elemental resistance aura.
- **Iron Guard's defensive stance may be strong personally**, but Guardian must also have abilities to prevent allies dying; more armor alone won't fulfill the user's primary identity. Whether stored-damage release is single-target, area, or chosen enemy not yet approved.
- Balance Guardian's ability to solo standard world content despite its party utility; ensure new shields/interception cannot create invulnerable infinite loops and scale sensibly alongside a standard tank in multiplayer.
- One TierIII advancement from DefenderLv60+ -> Guardian new classLv1 manifestation. Do not design quest/mentor or new art until the core kit is clarified. User's current one-TierIII-per-parent-first roadmap means Priest and Acolyte first evolutions follow Guardian before revisiting any second Thief/Defender branch.

### Round2 recommended questions, NOT approved

A. Which old skills are essential? E.g. KEEP Shield Bash and Challenge as core active threat control, KEEP Iron Guard upgraded, choose Bulwark vs Shield Sweep vs Hold the Line as other retained skills, then add new direct ally skills.
B. Direct ally-protection tool: **Intercede (redirect damage or leap to ally)** vs **Ward (shield/absorb)** vs BOTH. User can choose both, and no arbitrary six-slot limitation.
C. Iron Guard stored damage release: **single-target selected enemy vs short-range AoE**, particularly for tank gameplay. No release coefficients chosen.
D. Preserve 100 Resolve global cap and basic gain/decay or modify? If user asks fewer questions, defer resource numeric tuning.

**Round1 DESIGN DOCS ONLY, NO GAMEPLAY IMPLEMENTATION, UNITY CHANGES, TESTS, BUILDS OR MERGES.**


## GUARDIAN-003 — 2026-11-27 Round 2 USER APPROVES CHALLENGE / IRON GUARD / BULWARK / HOLD THE LINE / INTERCEDE, PHYSICAL CLASSIC SWORD-AND-BOARD IDENTITY, AOE STORED-DAMAGE RELEASE

### Authoritative user wording and decisions

User explicitly submits:
1. "**Retained Defender abilities: Challenge, Iron Guard, Bulwark, Hold the Line**".
2. "**New protective ability concepts: Intercede**".
3. "**Iron Guard damage release: AoE explosion centered on Guardian**".
4. "**i think defender should be a classic 'boring' swoard and board class. the main knight you think of when you hear the word tank.. then the paladin or whatever can have more of a tank with some magic shield or buffs or whatever.**"

Interpretation: The user uses "defender" to describe the baseline **nonmagical classic knight tank fantasy** as this Guardian lineage evolves: straightforward armored sword+shield tanking, aggro, guarding, interception and physical counterforce. **Do not give Guardian an invented holy/magical shield/buff spell identity**. Set aside magic-flavored protective Ward, magical barriers, and magical Sacrifice fantasy for a possible later **Paladin/Templar-style** Defender evolution, not approved as active classes yet. Respect inherited TierII Hold the Line elemental resist aura as an existing parent mechanic, NOT secretly delete or replace that confirmed parent rule; whether Guardian's own Hold the Line retains the precise +1pp-all-resistance per rank or shifts toward a purely physical protective expression is still an OPEN user choice.

### Exact first-pass Guardian SKILL CONCEPT ROSTER, FIVE USER SELECTED

1. **CHALLENGE**, retained/evolved TierII Defender area taunt and actual threat generation. Guardian should hold enemies and protect others from aggro. Exact new rank scaling, radius and effects for Guardian are OPEN.
2. **IRON GUARD**, retained/evolved signature defensive stance storing incoming PRE-MITIGATION hostile damage during the approx2second action lock, then releasing damage in an **AOE EXPLOSION CENTERED ON GUARDIAN** when the stance ends. **AoE is explicitly USER-APPROVED, not single-target and not damage splitting among enemies**. This is a martial/impact-based retaliation fantasy, NOT a magical explosion requirement. The exact AoE radius, damage formula/caps, damage type, per-enemy falloff, stored-damage edge behavior, Resolve cost, cooldown, defensive buff scaling, rank eligibility and item interactions all OPEN. Ensure Guardian still primarily protects allies rather than being designed as DPS/retaliation-centric.
3. **BULWARK**, retained/evolved Resolve-spending defensive mitigation. Existing parent uses Resolve, Guardian keeps same resource; exact Guardian additional ally functionality and coefficient progression OPEN.
4. **HOLD THE LINE**, retained/evolved passive defensive resilience and nearby ally support. TierII parent has a 5m all-elemental resist aura, strongest same-type copy; Guardian should remain classic grounded knight identity. Whether the evolution retains the exact elemental aura or morphs into armor/mitigation/Resolve/team protection to avoid magical flavor is OPEN. No magical particle spells by default just because parent has an elemental-resistance numeric effect.
5. **INTERCEDE**, NEW user-selected ally-protection ability. Identity: Guardian moves to/protects a threatened allied unit or redirects an incoming hit in a physically grounded, knightly fashion. **Exact implementation is NOT yet approved**: target vs area guard, dash to ally vs stationary interception, percent redirection vs complete hit interception, duration, cooldown, Resolve cost, eligibility of damage types, shield absorption, and whether self-target is supported are open. Intercede must be meaningful in a party and no-op handling in solo content should not make Guardian unplayable.

**NOT SELECTED** from Round2's explicit checklist: inherited **Shield Bash**, **Shield Sweep**; new **Guardian Ward** (magical/general ally shielding), **Protective Barrier**, **Sacrifice**. Do not quietly add these as Guardian class abilities or treat them as current slots. They remain existing TierII skills (where applicable) or future design ideas. Five selected concepts do not automatically fix final max count, do not invent a sixth skill merely to match other classes. Guardian must remain solo viable, so deliberate review of a basic Physical attack or later melee ability is sensible, but not yet signed off.

### Scope and progression untouched

- TierII Defender classLv60+ unlocks separate Guardian TierIII classLv1 under Echo progression, retains parent. Sword+shield, Resolve0..100 baseline (incoming premitigation, tagged skill gains, 1 per3s out-of-combat decay), STR/VIT frontline. No unique Mana/holy-magic resource.
- Prior approved TierII Defender Shield Bash, Shield Sweep, Challenge, Bulwark, Hold the Line, Iron Guard continue to exist in TierII; Guardian's omission of some TierII skills doesn't erase original parent gameplay. TierII Iron Guard does not store/release damage.
- Guardian designer should follow first-pass150 rank points precedent only after user agrees to rank totals and caps. No numerics approved in this round.

### Round3 questions appropriate to these decisions (NOT YET APPROVED)

1. **Intercede behavior:** (A) targeted physical rush to ally, intercept next eligible attack, (B) stationary ally guard/redirect percentage for short duration, (C) immediate targeted ally physical damage reduction / positioning bonus. A nonmagical tackle/physical block should match user preference. Determine whether single ally target and movement distance.
2. **Hold the Line tier evolution:** preserve tierII weak 5m elemental-resist aura mechanically without flashy magical effect vs replace Guardian version with purely physical party PDEF/MDEF bonus / blocking / Resolve aid; do not rewrite TierII underlying version.
3. **Iron Guard AoE release:** all stored premitigation damage distributed? User approved AoE CENTERED ON GUARDIAN, not whether every target receives full shared stored value, % scaling, per-target caps or radius. For a tank, a modest 3–5m physical shockwave on stance completion can be suggested only, not declared decided.
4. **Solo damage:** five selected Guardian concepts are mostly defensive; decide whether class BASIC attacks + Iron Guard AoE suffice, or add a sixth simple physical attack skill. Avoid inventing a magic skill or reintroducing omitted Shield Bash/Shield Sweep without user approval.

**DESIGN-ONLY, no Unity C# or art/scene changes, no code compilation/tests/builds/merges.**


## GUARDIAN-004 — 2026-11-27 Round 3 approved stationary ally redirection + Guardian DEF buff/self cast, Guardian PDEF/MDEF aura, Physical Iron Guard shockwave, offense undecided

### Exact user selections and clarifications

User responds:
1. "**Intercede: Stationary nearby ally damage redirection**"; note "**and give a defensive buff to the defender. and be able to use it on themselves so they can use it while solo play.**"
2. "**Hold the Line evolution: Guardian version replaces elemental aura with Physical and Magical Defense bonuses**".
3. "**Iron Guard AoE retaliation: Physical shockwave around Guardian**".
4. "**Offensive skill: No extra offensive skill for now**"; note "**maybe? what skills does it have currently?**"

**USER-APPROVED INTERCEDE:** NEW Guardian ability protects a nearby ally while GUARDIAN STAYS IN PLACE, **redirecting a portion of eligible incoming damage from selected ally to Guardian**, AND **granting a defensive buff to Guardian**. User explicitly requires **SELF-TARGET casting for SOLO PLAY**: casting Intercede on Guardian self grants the Guardian DEFENSIVE BUFF, with **NO self-to-self damage redirection loop**, no duplicated damage or resource generation. This is grounded MARTIAL tank behavior, NOT a magical barrier and not a rush/dash to ally. Whether protective buff increases Physical DEF, Magical DEF, flat block/damage reduction, or both and its exact numbers/rank scaling, redirect percent, duration, cooldown, range/line-of-sight, Resolve cost, incoming damage type eligibility, effect on shield absorption, interactions with Bulwark/Iron Guard, and whether redirection creates extra Resolve are OPEN. Avoid any chance that redirect duplicates incoming hit or Resolve on both ally and Guardian. The user typed "defender" referring to recipient Guardian/Defender-line character; preserve class protection concept without treating TierII parent Defender as changed. The redirect should maintain clear target/beneficiary bookkeeping: allied incoming packet eligible portion gets reattributed to Guardian and Guardian receives its own defense buff while active, with a self-cast buff-only branch.

**USER-APPROVED HOLD THE LINE GUARDIAN EVOLUTION:** Guardian's version **REPLACES its predecessor's all-element resistance AURA** with nearby ally **Physical Defense AND Magical Defense bonuses**. It is a physical/standard knightly protective aura rather than magical shields/holy effects. Parent **TierII Defender Hold the Line continues its existing +1 percentage point per rank to all elemental resistances in 5m range**, unchanged; Guardian is a new TierIII class with its own evolved skill. Exact Guardian aura radius (could reuse5m but not explicitly reconfirmed), flat DEF amount/rank scaling, personal self-bonus, overlap/stacking among multiple Guardians, class buff interactions and VFX are still OPEN. Maintain strongest-identical-aura global policy if applicable; no invented additive Guardian stacking.

**USER-APPROVED IRON GUARD PHYSICAL SHOCKWAVE:** After its historically reserved two-second defensive action lock which accumulates incoming pre-mitigation hostile damage, Guardian Iron Guard's previously chosen centered AoE release is specifically a **PHYSICAL shockwave around Guardian**. It is a martial retaliation effect, NOT magical/elemental shield explosion, not per-enemy separate reflect packet by source nor an obligatory forward shield-slam single facing arc. Exact radius, snapshot source, stored total multiplier and cap, each-target distribution, attack/crit/defense interactions, Resolve cost and cooldown remain OPEN. Store and release damaging amount via normal shared Physical DamageResolver, no magical school assumed.

**OFFENSIVE SKILL STATUS:** User selected "**No extra offensive skill for now**" but immediately adds "**maybe? what skills does it have currently?**" They have NOT made an irrevocable ruling that Guardian may never have a sixth skill. Be candid: approved five selected concepts are **Challenge (AoE taunt/threat), Iron Guard (defensive stance + reactive physical AoE stored-damage shockwave), Bulwark (Resolve mitigation), Hold the Line (PDEF/MDEF ally aura), Intercede (ally redirection + Guardian DEF buff or self-cast buff)**. **Normal Physical sword basic attacks** exist by shared class combat; **currently NO active attack-on-demand damage skill** because Defender's parent Shield Bash and Shield Sweep were NOT selected in Round2. Solo output presently ordinary sword basics plus Iron Guard reactive AoE; WITHOUT an attacker Iron Guard may accumulate nothing. Designer recommends discussing optional one simple physical sword or shield offensive attack later (e.g. Shield Strike, name/effect PROPOSAL ONLY), potentially generating Resolve if it connects, but **DO NOT silently add a new skill or count six as user-approved**. The user's explicit question about current skills should be answered with these five and basic attacks, highlighting lack of active damage skill.

### Remaining design decisions, useful for Round4

1. Does Guardian WANT a sixth always-available Physical strike skill after seeing the roster? Options: **yes new basic sword/shield attack**, **reuse evolved Shield Bash**, **retain current 5**, or a different idea. Guard against assuming number six.
2. Intercede redirect percentage and DEF buff type/duration: recommend designer offer modest first-test numerical options after user settles whether active cost/range should differ, with simple self-cast no-transfer behavior.
3. Guardian Hold the Line PDEF/MDEF bonus should scale with purchased ranks using global flat defense unit semantics; seek exact initial % vs flat first-test preference. Should Guardian itself benefit? expected but not expressly selected as precise rule yet.
4. Iron Guard stored premitigation hit damage -> physical AoE shockwave should have sensible target defense and cap model; ask in later design, no hidden mandatory extra subclass or resource.

### Continuity

TierIII Guardian is standard new Lv1 manifestation after DefenderLv60+, sword+shield, Resolve inherited baseline, dedicated party protector (not magical Paladin), not a damage-first Vanguard. Existing Defender TierII remains UNCHANGED and its six parent skills do not automatically become Guardian skill slots. No class stat numbers, rank caps/150 rank gates, new quests, skill mana, Resolve prices or implementation have been user-approved this round.

**DOCUMENTATION ONLY. No Unity gameplay, C#, files beyond three design docs, build/test, branch merge or deployment.**


## GUARDIAN-005 — 2026-11-27 Round 4 USER APPROVES NEW DIRECT SWORD DAMAGE + SINGLE-TARGET TAUNT

### Exact user decision

User selected **"Custom offensive concept"** rather than previous designer options Shield Strike / evolved Shield Bash / no skill, specifying: "**a straightforward attack with the sword that does damage and taunts the target.**"

**NEW APPROVED SIXTH GUARDIAN SKILL IDENTITY:** an **ON-DEMAND SINGLE-TARGET SWORD STRIKE** dealing DIRECT PHYSICAL damage and **TAUNTING THE SAME TARGET**. The Guardian remains a grounded nonmagical sword-and-shield knight. This is NOT a gap-closing Shield Bash (not selected), not an AoE cleave/Shield Sweep (not selected), and not a standalone taunt with no damage. It should be usable in solo combat and in parties to establish/control threat. The parent Defender TierII skills remain unchanged.

**Two taunt roles deliberately coexist:** Guardian's retained/evolved **Challenge** supplies area-wide taunt/real threat for several enemies; the NEW sword skill combines damage with **single-target threat/taunt** for focused enemy control. Honor underlying taunt susceptibility/immune boss behavior through shared threat rules: an immune boss may ignore forced focus but ordinary threat mechanics can still work under existing encounter system. Whether taunt follows a temporary forced-target effect in addition to a threat increase, how often it can be refreshed and how it scales by skill rank are NOT yet user-approved numeric rules.

**Name not user-selected:** e.g. *Provoking Strike*, *Taunting Slash*, *Knight's Challenge* are possible designer labels only. For now reference it neutrally as **Sword Strike (working label; user approved the mechanics, not its name)**. No weapon other than a **ONE-HANDED SWORD** is needed for the strike; the Guardian retains shield equipment as locked in Round1. Do not imply a spell element, extra resource, magical effect, guaranteed-hit, multiple targets, dash, stun or damage-over-time.

**Not yet locked:** raw Physical flat and STR/VIT coefficients, rank scaling, resource cost or Resolve gain on successful hit, cooldown, attack range, animation/timing, miss/taunt validity (recommend taunt applies on successful hit rather than misses but not signed off), threat amount, whether a shield-absorbed hit counts, target boss eligibility and specific class-rank unlock timetable. All future offensive coefficients should scale with purchased skill ranks consistent with existing project-wide skill scaling policy. Do not invent a starting numeric formula or impose unapproved one.

### Guardian current agreed concepts: SIX

1. **Challenge** — evolved parent area taunt and substantive threat.
2. **Iron Guard** — two-second fortified stance storing premitigation hostile incoming damage; releases Physical AoE shockwave centered Guardian on completion.
3. **Bulwark** — evolved Resolve-spending mitigation.
4. **Hold the Line** — Guardian version grants nearby ally PDEF and MDEF buffs instead of TierII Defender elemental-resistance aura; parent TierII unchanged.
5. **Intercede** — STATIONARY redirect some nearby ally damage to Guardian; Guardian receives defensive buff, self-cast gives buff only with no redirect.
6. **Sword Strike (temporary descriptor)** — **NEW user-approved targeted Physical one-handed sword damage attack which taunts the struck target**.

All six ability identities are now approved, but names/strengths/numeric scaling/rank caps and gates remain open. The sixth is NOT Shield Bash, Shield Sweep, magical protective Ward or some revived previously rejected alternative. Guardian retains normal Physical sword autoattacks in addition to this active. Guardian is a classic martial PARTY PROTECTOR tank with legitimate solo offense, using sword+shield and Resolve. Its TierIII promotion occurs Defender Lv60+ -> new Guardian Lv1 under standard class progression; TierII Defender unchanged.

### Appropriate concise next Round5 decisions (all open)

A. Final name for new single-target sword+taunt skill (e.g. Provoking Strike vs Taunting Slash vs Guardian's Mark; the user may propose one).
B. Does taunt require landed sword damage, and should shield-absorbed valid impacts count? Recommend only a **successful impact**, respecting boss taunt immunity; no taunt on miss.
C. On-hit Resolve: a small flat amount on a successful skill strike vs cost-only/none; ensure class can build Resolve during solo when attacks are weak.
D. Numerical defensive Intercede redirect and personal DEF buff baseline and duration, for a first-playtest proposal.
E. Six-skill TierIII total ~150 ranks, one per class level 1..150, standard precedent but explicit user signoff and exact distribution pending.

**Documentation/design only; no Unity gameplay code or class implementation, no asset editing, builds, tests or branch merge.**


## GUARDIAN-006 — 2026-11-27 Round 5 USER APPROVES PROVOKING STRIKE NAME, SUCCESSFUL-IMPACT TAUNT INCLUDING SHIELD ABSORPTION, RESOLVE GENERATION ON HIT

### User-approved choices

1. **Official skill name: PROVOKING STRIKE.** This REPLACES the Round4 temporary descriptive name "Sword Strike". The two other offered name choices (Taunting Slash and Sword Strike) are NOT selected. Its Round4 core is unchanged: a straightforward, single-target ONE-HANDED SWORD melee attack with a DIRECT PHYSICAL damage packet and single-target TAUNT. It is NOT a dash, shield charge, frontal cleave, magic spell, AoE attack or new class resource.
2. **Taunt application: ONLY ON A SUCCESSFUL HIT, INCLUDING WHEN AN ENEMY SHIELD ABSORBS THE DAMAGE.** Accuracy/target validity is checked by the normal shared attack/hit system; an actual successful impact counts for taunt even if subsequent shield absorption makes HP damage zero. A MISS, dodge, invalid target, interrupted/cancelled strike or no connecting impact grants NO TAUNT. The target is the struck enemy only; the separate skill **Challenge** remains the Guardian's AoE taunt. Reuse existing real threat + boss/forced-target immunity semantics from Defender/Challenge rather than inventing per-class overrides. User has not yet selected exact threat amount or taunt duration for Provoking Strike.
3. **Resolve interaction: GENERATE RESOLVE ON A SUCCESSFUL IMPACT.** The same successful sword hit that earns the taunt qualifies for a Resolve gain, EVEN IF the hit was fully absorbed by an enemy shield; it is still a connecting hit. Miss, invalid target and canceled hit produce zero Resolve. Generate one intended skill-tagged Resolve event PER activation/connected target, never one extra gain for each shield/HP processing stage, and do not create gain via mere activation without impact. The exact Resolve gain number and how it changes with purchased skill ranks remain OPEN, not assumed. Guardian retains its source Resolve0..100 pre-mitigation incoming-hit gain/standard out-of-combat decay unless separately approved; no automatic free resource on all ordinary sword basics.
4. **Damage eligibility:** direct single-target normal Physical sword skill packet; rank-scaled raw flat and attribute coefficients should be designed under global "all coefficients scale with purchased rank" principle when numbers are approved. Per-rank raw damage, skill cooldown, weapon reach, animation windup, gear contributions, natural critical eligibility, first rank unlock and all rank gates still pending. No provisional numbers are promoted to user-approved values.

### Updated locked six-concept Guardian ability roster

| Skill | Current approved identity | Still open |
| --- | --- | --- |
| **Provoking Strike** | New one-handed sword Physical SINGLE-TARGET attack, successful hit -> taunt AND Resolve, including shield-absorbed successful impacts | Damage/rank, Resolve amount/rank, cooldown, threat and taunt duration |
| **Challenge** | Evolved AoE taunt and substantial real enemy threat | New TierIII rank coefficients, radius, cooldown, Resolve interactions |
| **Iron Guard** | Two-second defensive stance with pre-mitigation incoming damage storage, releases PHYSICAL centered AoE shockwave | Damage distribution/rank, AoE radius, defense buff, Resolve cost/CD |
| **Bulwark** | Inherited Resolve-spending mitigation | Rank coefficients, protection scope, cost/CD |
| **Hold the Line** | Guardian-specific PDEF and MDEF ally defense aura (NOT parent TierII elemental-resistance aura) | Base bonus/rank, range/stacking and self coverage |
| **Intercede** | Stationary damage redirection from nearby ally to Guardian PLUS a Guardian DEF buff; self-cast grants self buff only without self-to-self redirection | Redirect fraction/rank, DEF buff amount/rank, duration, range, Resolve cost/CD |

Normal Physical sword basic attacks remain available and TierII Defender's original six abilities remain unchanged. Guardian continues to use sword+shield and Resolve, not magic shielding, retaining the dedicated party-protection classic knight role. Advancement DefenderLv60+ -> separate GuardianTierIII Lv1.

### Next Round6 recommended decisions (all proposals, NOT approved)

1. **Provoking Strike initial Resolve gain**: e.g. +5 per successful impact (recommended starting playtest), +8, or +10; alternatively rank-scaling gain. Limit once per successful activation, including absorbed hits. Decide its cooldown separately or combine with first-test options (e.g. 6sec, 8sec, 10sec). Avoid implying any number already approved.
2. **Single-target Provoking Strike taunt duration**: e.g. 2s normal forced-focus duration, or match TierII Challenge handling, with ordinary threat preserved against taunt-immune bosses. Do not conflate user-approved taunt ON HIT with an approved exact duration.
3. **Intercede mechanics**: pick redirected damage fraction/DEF buff type and whether buff applies to Guardian self while using ally-target; self-cast continues buff-only. Resolve gain from redirected damage must not double-count same source attack.
4. **150-rank budget**: confirm whether Guardian uses one point/class level1..150 and select skill cap distribution later; do not auto-copy 80-rank TierII Defender.

**DESIGN DOCUMENTATION ONLY; no Unity gameplay changes, no code tests/builds/merges.**


## GUARDIAN-007 — 2026-11-28 Round 6 USER APPROVES PROVOKING STRIKE MAX-RANK ENDPOINTS WITH IMPROVEMENT ON EVERY RANK

### Authoritative user decision and the crucial free-text override

User's submitted selections:
1. **"Provoking Strike Resolve gain: 10 Resolve per successful hit"**
2. **"Provoking Strike cooldown: 8 seconds"**
3. **"Successful-hit forced taunt duration against susceptible enemies: 4 seconds; preserve ordinary threat rules"**
4. Free-text correction **"But make it all scale into those final values. So every rank reduces cooldown untill we reach that number etc"**.

**Interpret the three chosen values as MAX-RANK / FINAL VALUES, NOT rank-one constants.** This user clarification OVERRIDES the initial form's otherwise ambiguous fixed-value presentation. Guardian's Provoking Strike is an improving purchased-rank ability. Skill rank purchases increase the Resolve generated on a landed hit and the duration of forced taunt, and REDUCE the cooldown **at every purchased rank** until the final cap is reached. Do not implement 10 Resolve / 8sec / 4sec at rank1 and leave them unchanged at higher rank; do not silently treat "8 second cooldown" as a fixed all-ranks cooldown.

**User-approved FINAL purchased-rank outcomes:**
- **Resolve generation on valid successful single-target hit = 10** at maximum Provoking Strike rank (still on shield-absorbed successful impacts; misses grant0).
- **Skill cooldown = 8.0 seconds** at maximum skill rank, with a strict cooldown decrease **on EACH rank purchase** between first and last eligible rank.
- **Successful-hit forced-target taunt = 4.0 seconds** at maximum rank against taunt-susceptible enemies, increasing across purchased ranks; regular threat remains real and uses existing boss-immunity handling.
- **Damage and threat contributions should scale with bought skill ranks**, consistent with global all-offensive-coefficients-scale-with-rank policy, without inventing a numeric Physical damage formula in this round.

### Scaling model for later approval (PARAMETERIZED, not yet numerical)

Let `R` = final maximum Provoking Strike rank, `r` = currently purchased skill rank (1..R), and interpolation `t=(r-1)/(R-1)`. **R has NOT been user selected yet**, nor have any rank-one numeric values, total Guardian150 skill-rank budget, per-rank purchase gates, cost, damage, cooldown start/refund or PvP boss exceptions. A straightforward linear first-playtest proposal, to be reviewed once cap and starts are chosen:

- `ResolveOnHit(r)=G1+(10-G1)*t`, where **`G1 < 10`** and `G1` is the undecided starting Resolve amount. Fractional-resource rounding/accumulation is NOT locked, and any integer rounding scheme should preserve meaningful bought-rank benefits; don't promise integer+1 Resolve at every rank unless a suitable cap/start distribution is explicitly chosen.
- `CooldownSeconds(r)=C1+(8-C1)*t`, where **`C1 > 8 seconds`**, with one real cooldown reduction at EVERY rank increment (avoid rounding displayed or backend cooldown to a constant 8s before max).
- `ForcedTauntSeconds(r)=T1+(4-T1)*t`, where **`0 < T1 < 4 seconds`**; every rank contributes to gradual improvement, with exact timing precision to choose.
- R must exceed1 for these expressions; if rank cap changes to1 (not proposed), model must be revisited rather than dividing by zero.
- These equations are ONLY candidate interpolation between user-approved endpoints, **NOT approval of the unknown starting values, total ranks or strict linearity**; exact damage and threat curves remain open.

### The approved valid hit rules still hold

Provoking Strike is ONE on-demand single-target normal **Physical one-handed sword attack** with normal shared accuracy. **Successful enemy impact triggers sword damage, single-target taunt and one Resolve-generation event, even if all damage is absorbed by target shield.** Miss, invalid target, dodge or cancelled swing grants NO forced taunt and NO Resolve. A boss immune to forced-target taunts can still gain standard ordinary threat unless boss rules specifically prevent it. Challenge remains separate area taunt. No magic, extra damage packet, charge, new resource, or Shield Bash movement added.

### Round 7 follow-up, all undecided

1. Choose **Provoking Strike max purchasable ranks R**, with appropriate Guardian six-skill progression budget; does Guardian follow **150 ranks across class levels1..150** as earlier TierIII designs? Needs explicit user acceptance.
2. Select **rank-one starting values** for gain `G1`, cooldown `C1` and taunt `T1`, or delegate a sensible first-playtest set, then audit every rank for strictly decreasing cooldown and improving resource/taunt.
3. Design rank-scaled **direct Physical sword damage** (both flat and STR/VIT coefficient portions where used), actual single-target threat added and boss immune handling without falsely treating these as approved.
4. Next after this, resolve Intercede redirect/self-defensive buff details, Hold the Line flat Physical/Magical DEF aura and Iron Guard's shockwave damage.

**Documentation and design only. No Unity code, scenes/assets, builds, test changes, quest implementation or merge.**


## GUARDIAN-008 — 2026-11-28 Round 7 USER APPROVES 150-TOTAL SKILL RANKS, PROVOKING STRIKE 30-RANK CAP AND FIRST-RANK NUMERIC VALUES

### Exact acceptance and applicable interpretation

The user responds **"Yes"** to the immediately preceding complete proposal:

- **Provoking Strike maximum purchased rank: 30.**
- **Provoking Strike rank 1: 5 Resolve per successful sword hit, 15-second cooldown, 1.5-second forced-target taunt duration on susceptible enemies.**
- **Provoking Strike rank 30: 10 Resolve per successful sword hit, 8-second cooldown, 4-second forced-target taunt duration on susceptible enemies.** These maximum-rank endpoints were already approved in Round 6.
- **Guardian total skill-rank budget: exactly 150 purchasable ranks** across its approved SIX skill concepts, earned at **one point for every Guardian class level from 1 through 150**. The other five abilities together must account for the REMAINING **120 ranks**; their separate caps, first-unlock class levels and full audited exact 150 per-rank class-level eligibility gates remain OPEN, and must NOT be imported from TierII Defender's 80-rank schedule or Assassin's 150 gate schedule.
- The proposed **gradual rank-by-rank interpolation** between chosen first and final values is accepted as initial design direction, subject to appropriate numerical representation of Resolve increments. The user specifically wanted cooldown to reduce with every rank in Round6 and did not revoke that requirement.

### Working straightforward progression, anchored to now-approved endpoints

Let `r` = purchased Provoking Strike rank (integer 1..30) and `t=(r-1)/29`:

- **CooldownSeconds(r) = `15 - 7*t`** = 15.0s at r1, **8.0s at r30**. This is a **continuous unrounded** cooldown reducing on EVERY rank purchase by `7/29`s (about 0.241379s/rank). Do not round at runtime to whole seconds and unintentionally create non-improving rank steps. UI may show precision consistent with other class tooltips; preserve actual numeric monotonicity.
- **ForcedTauntSeconds(r) = `1.5 + 2.5*t`** = 1.5s at r1, **4.0s at r30**; increases every rank until 4.0. Forced target behavior applies only to taunt-susceptible enemies on a successful impact; normal threat remains even for immune bosses per ordinary threat system.
- **ResolveRawOnHit(r) = `5 + 5*t`** =5 at r1, 10 at r30. **The endpoints and gradual progression are approved; exact integer-resource policy remains OPEN.** If Resolve can store fractional points, accumulate internally with no premature rounding and preserve exact endpoints. If Resolve storage is integer-only, agree a rounding/step scheme or another progressive reward with the user during implementation design; do NOT represent Resolve as +1 integer at EVERY rank (impossible with +5 total spread over29 upgrades) and do not claim such a user approval. The raw interpolation is a proposed first-playtest math representation, not a signed-off rounding method.
- The skill's **direct Physical sword damage flat and attribute coefficient(s)** MUST scale with rank under project-wide offensive skill policy, but **no absolute damage numbers, formulas or cooldown cost** are selected in this round. Threat increase amount and any scaling also remain numeric questions. All skill effects require a **SUCCESSFUL, valid, single-target sword IMPACT**, including fully shield-absorbed hits, and miss/cancel yields neither forced taunt nor Resolve. Passive ordinary sword basic hits do NOT automatically receive these special skill triggers.

### Six selected Guardian skills and progress remaining

1. **Provoking Strike 30 ranks (CONFIRMED)**: Physical single-target one-handed sword strike; rank1->30 gain5->10 Resolve, CD15->8s, taunt1.5->4s; landed hit incl fully shield absorbed required; Challenge stays separate area taunt.
2. **Challenge (cap OPEN)**: area taunt and real threat.
3. **Iron Guard (cap OPEN)**: fortified 2s defensive stance storing enemy PRE-MITIGATION incoming, then centered PHYSICAL area shockwave.
4. **Bulwark (cap OPEN)**: Resolve-driven mitigation.
5. **Hold the Line (cap OPEN)**: nearby Guardian-specific PDEF/MDEF ally aura, distinct from unchanged TierII Defender elemental resistance aura.
6. **Intercede (cap OPEN)**: stationary partial ally-to-Guardian incoming redirection and self-defense buff; self-target yields only buff without self-to-self redirect.

**Total 150 ranks APPROVED**; **120 not yet allocated** to last five skills. No extra seventh skill, no magic shield, no new resource.

### Next Guardian design interview (NOT YET USER APPROVED)

Move to **INTERCEDE**, as promised immediately after Round7: determine (a) redirection percent first/max rank, (b) what Guardian-specific defensive buff grants (flat PDEF+MDEF or percent mitigation) and how it scales, (c) duration, range, cooldown and whether it spends Resolve, plus eligibility of non-Physical damage and solo self-cast. Do not assume numerical choices from source Defender's Bulwark. Later distribute remaining120 skill ranks, then calculate rank-gated ability coefficients and quest/mentor.

**Documentation ONLY, not implementation. No Unity code, assets, scene edits, compilation, playtesting or branch merge.**

## GUARDIAN-009 — 2026-11-29 Round 8 INTERCEDE VALUES LIKED; RESOLVE ECONOMY AUDIT BEFORE ANY COST/GAIN DECISION

### User's latest instruction and sign-off scope

Immediately after the Round7 full Provoking Strike progression, user responds to the Round8 first-playtest Intercede values: **"I like the values. Whether to cost or generate or be neutral in resolve we have to analyze how the current resolve economy looks! What generates resolve, what costs resolve, what is neutral, what are the values?"**

Treat the following as **accepted first-playtest numeric direction, still subject to real playtests**: Intercede redirects **20% of a selected nearby ally's eligible incoming damage at rank1, increasing to 60% at its eventual maximum rank**, lasts **6s**, and has a **20s cooldown**. Casting on Guardian self grants the Guardian self-defense buff WITHOUT a self-to-self redirection loop, as already explicitly approved Round3. The protection remains stationary, with no dash and no supernatural shield spell. A **Physical and Magical Defense buff on Guardian** is consistent with the prior proposal and classic knight identity, but its precise flat DEF / coefficient, first/max rank, buff scaling, target radius and effect stacking are **NOT fixed** by this acceptance. Shielded/Physical/Magical redirected damage eligibility was proposed in prose; confirm detailed channel/packet rules separately rather than invent mechanics. Crucially user has **NOT approved Intercede's RESOLVE COST, GENERATION, OR NEUTRALITY**, nor an explicit free-spell rule. Do not silently assign any of these from other classes.

### Live GitHub source audit: existing implemented TIER II Defender (NOT automatic Guardian numbers)

Verified from actual committed source on `feat/verdant-wilds`:
- `Assets/_DiceFree/Scripts/Combat/DefenderSkillCaster.cs` [source](https://github.com/Krtz/DiceFree/blob/feat/verdant-wilds/Assets/_DiceFree/Scripts/Combat/DefenderSkillCaster.cs)
- `Assets/_DiceFree/Settings/Defender/Defender Resolve.asset` [resource profile](https://github.com/Krtz/DiceFree/blob/feat/verdant-wilds/Assets/_DiceFree/Settings/Defender/Defender%20Resolve.asset)
- `Assets/_DiceFree/Scripts/Combat/ActorResourceController.cs` [shared resource controller](https://github.com/Krtz/DiceFree/blob/feat/verdant-wilds/Assets/_DiceFree/Scripts/Combat/ActorResourceController.cs)
- Existing `docs/classes/DEFENDER_TIER2_DESIGN.md` [parent design](DEFENDER_TIER2_DESIGN.md).

**REAL implemented resource profile:** Resolve ID `resource.resolve`, maximum100, **zero passive regeneration per second**, initial Fraction0, no resource amount per INT/SPR; fractional float values supported in `ActorResourceController`. **OUT-OF-COMBAT DECAY 1 Resolve every 3 seconds**, NO in-combat decay, using Defender's combat state and combatUntil grace. Current Resolve amount is clamped to [0,100]. Source gain logic at each eligible REAL hostile raw incoming hit BEFORE mitigation and shield absorption is `min(rollingBudget, min(12, 2+0.03*packet.raw) * (1+0.035*HoldTheLineRank))`, with an additional **rolling budget starting at12 and replenishing at12 per second up to maximum12** for received-hit generation. A miss/invalid/unrelated/friendly action doesn't produce incoming Resolve; even a fully shield-absorbed connected attack can qualify. This is an IMPLEMENTATION FACT about TIERII DEFENDER; Guard's eventual calculation not yet authored.

**Actual TIERII Defender skill ledger from source (not stale earlier design candidates):**

| TierII skill | Type | Base Resolve before HoldTheLine multiplier | Real cooldown | Notes |
| --- | --- | --- | --- | --- |
| **Shield Bash** | Generator | **+8 on successful bash hit** | **8s** | Failure/miss grants0; one target, stun/interrupt |
| **Challenge** | Generator | **+10 once if >=1 enemy actually affected** | **15s** | Does not gain merely from empty activation; required target `TryChallenge` true |
| **Shield Sweep** | Generator | **+5 per enemy successfully hit, max+15** | **11s** | Source counts hits; 1/2/3+ => 5/10/15 |
| **Bulwark** | Spender | **-25 per use** | **22s** | 4s Physical and Magical damage reduction; `30% + .8 percentage points*(rank-1)` in implementation, no special hit gain lost |
| **Iron Guard** | Spender | **-20 per use** | **22s** | 2s +500 Physical AND Magical DEF per TierII skill rank, no voluntary actions, no stored-damage retaliation in TierII |
| **Hold the Line** | Passive modifier | **0 on its own** | Passive | Self DEF bonus, nearby elemental-resist aura; boosts BOTH incoming + skill-triggered Resolve gains by **3.5% per purchased HoldTheLine rank** (max TierII rank10 => +35%, unless input is capped) |
| **Normal sword basic attack** | Neutral | **0** | Basic interval | `BasicConnected` marks recent combat activity but does NOT restore Resolve |

**Be precise:** `Gain(amount)` used by Bash/Challenge/Sweep applies the Hold the Line multiplier and is separate from the incoming-hit rolling gain budget. The latter only throttles hostile incoming-hit gain, not explicit skill gains. TierII Challenge's success requirement on bosses may mean no Resolve if the target refuses `TryChallenge`; don't assume immune bosses always yield +10. Parent TierII skill values are actual code but **do not automatically lock them as Guardian TierIII inherited values**. User selected Guardian Challenge, Bulwark, Iron Guard and HoldTheLine identities but has NOT separately locked these skills' TierIII rank caps/costs/cooldowns/Resolve amounts/aura multiplier.

### What changes when Defender evolves into Guardian (confirmed vs open)

**Confirmed Guardian generator:** `Provoking Strike` on successful single-target sword impact (including fully enemy-shield absorbed), **+5 Resolve at purchased rank1**, rising to **+10 at rank30**; cooldown **15s->8s** with every purchased rank improving cooldown; taunt **1.5s->4s**. The source `ActorResourceController` internally supports fractional float Resolve, so interpolated `5+5*(r-1)/29` need NOT round away the upgrades. First-level and final values are USER-approved; exact point-display rounding still a UI issue. This skill **REPLACES** Guardian's access to the Defender Bash and Sweep as explicitly rejected inherited skills; no automatic +8 Bash / +5..15 Sweep income in TierIII Guardian. Damage and threat coefficient formulas still OPEN.

**Other Guardian effects not yet resource-priced:** retained Challenge may have generation similar to TII (+10 on affected enemies) but that numeric amount is NOT yet signed off for Guardian. `Bulwark` and `Iron Guard` are retained Resolve-SPENDERS in identity, but their TIERIII exact costs/cooldowns have NOT been locked. `Hold the Line` is a PDEF+MDEF ally aura in Guardian rather than the parent's elemental-resistance aura; whether it retains the parent +3.5%/rank Resolve-gain multiplier is OPEN (do not assume). Ordinary sword basic attacks currently no explicit Resolve gain. New `Intercede` resource effect is explicitly DEFERRED until economy review.

### Quantified economy sanity checks (DESIGN ANALYSIS, NOT locked Guardian prices)

- Parent TierII maximum cooldown-limited SKILL income, if EVERY relevant attack hits and Challenge affects an enemy, BEFORE passive modifier: Bash `8/8=1.00 Resolve/s`, Challenge `10/15=0.67/s`, Sweep `15/11=1.36/s` with 3+ targets (or `5/11=.45/s` for a single target). Combined **3.03/s multi-target** or **2.12/s single-target**, EXCLUDING hits received. Repeated full spending of Bulwark `25/22=1.14/s` and Iron Guard `20/22=.91/s` is **2.05/s**. This describes theoretical continuous scheduled casts, not guaranteed playtime.
- Guardian with a full-rank Provoking Strike `10/8=1.25/s`, and **IF** Guardian Challenge retains TierII-style +10/15s `=.67/s`, would earn about **1.92 Resolve/s from active skills before incoming hits**. **IF** Guardian Bulwark and Iron Guard also retained their TierII cost/CD `25/22+20/22=2.05/s`, then firing both spenders on cooldown would slightly OVERSPEND by **.13/s** with no enemy attacks. At rank1 Provoking Strike yields `5/15=.33/s` instead, further reducing early passive income. These assumptions have NOT been user-approved as TierIII skill numbers, but reveal a structural issue: losing two generator skills makes Intercede's price more sensitive.
- An unmodified incoming hostile attack of raw100 yields `2+.03*100=5` Resolve before any passive gain factor, subject to budget. One such attack **every3s** supplies about **1.67 Resolve/s** on average, easily changing the above deficit into surplus. At raw300, nominal +11 for a single eligible hit if the rolling budget is available. If Guardian itself isn't getting hit, that stream disappears.
- Pricing Intercede at e.g. **20 Resolve per20s cooldown** (a hypothetical, NOT APPROVED) adds up to **1.00 Resolve/s additional resource spending**, making fast emergency use or casting self-protection at zero Resolve harder; exactly when protecting a vulnerable ally matters, the tank may have less resource because enemies attacked the ally instead. It would consume resources that also power Bulwark and Iron Guard.
- Giving Intercede e.g. free +10 on activation (also hypothetical, NOT APPROVED) adds `0.50 Resolve/s` and invites solo self-cast Resolve farming on cooldown, in tension with the user's classic disciplined tank identity. **Zero direct cost and zero direct generation** is designer's initial recommendation, not a user approval.
- **Incoming redirected damage may itself be eligible for legitimate incoming-hit Resolve** when the redirected share actually strikes the Guardian. If allowed, account for the transferred share once, using qualifying pre-mitigation raw damage for Guardian and the shared incoming-hit budget; DO NOT duplicate a gain for the original ally hit, interception and Guardian mitigation, and DO NOT create gain from self-targeted Intercede alone. Exact damage transfer order (before/after ally mitigation and target shields), enemy hit ownership and Resolve eligibility need deliberate design/engine review. This potential indirect resource income distinguishes a directly *neutral skill activation* from its combat consequences.

### Recommendation, deliberately NOT a final decision

**Favor Intercede costing 0 Resolve and granting 0 Resolve DIRECTLY upon activation**, with any actual REDIRECTED hostile damage able to earn normal incoming-hit Resolve on Guardian under the normal single-source/budget safeguards. This maintains an emergency-accessible party-protection button and a useful self-cast 6s/20s defensive buff when Resolve is low, without free farming by activating alone. But **do not classify Intercede officially as neutral until user explicitly chooses it**. Alternatively if a cost is desired after playtesting, start with a small fixed cost (~5-10, not20-25), but still no automatic gain on activation.

Next questions: Should **Challenge** remain a Guardian Resolve generator at +10 as in TII? Should Guardian **Hold the Line** retain passive Resolve generation amplification? Both shape final net economy. And should Intercede redirect BOTH Physical and Magical channels (suggested previously) with normal premitigation single-count rules? Precise Intercede DEF buff coefficients, max ranks and damage redirection interaction remain for later rounds.

**No Unity implementation, class assets, tests, compilation, deployment or branch merge; documentation only.**

## GUARDIAN-010 — 2026-11-29 Round 9 USER APPROVES INTERCEDE'S DUAL RESOURCE BEHAVIOR AND RETAINING CHALLENGE RESOLVE GENERATION

### Authoritative exact user response

User states: **"I agree, no up front resolve cost. Redirected damage gives resolve. But I would also add that self casting intercede gives increased resolve generation from damage taken, scaling with rank. Make the increased resolve gain % match the redirected damage %. I think we should keep the challenge resolve generation."**

This is the **latest authoritative decision** and explicitly settles the previously open Intercede cost/direct-generation and Challenge generator choices raised in GUARDIAN-009, without approving unrelated skill numbers.

### Intercede resource model: USER APPROVED

- **Zero upfront Resolve activation cost** in BOTH ally-targeted and self-targeted modes. No startup spending check or requirement to have nonzero Resolve to save an ally.
- **Zero immediate Resolve grant from simply activating the skill**, in either mode. No free resource farming by self-casting at rest.
- **Ally-targeted Intercede:** Guardian remains stationary and redirects the user-approved **20% of selected nearby ally's eligible incoming hostile damage at first purchased Intercede rank, scaling to 60% at maximum Intercede rank** onto Guardian. Redirected damage **DOES GENERATE RESOLVE for Guardian as a genuine incoming hostile hit**, using the underlying pre-mitigation incoming-hit Resolve rules, actual eligible redirected raw portion, and existing budget/cap rules. Credit **one qualifying Guardian incoming hit per transferred damage packet**, not duplicate resource for the original ally hit, transferred packet, shield absorption and post-mitigation HP loss. A reflected/retransferred or self-damage packet must not recursively trigger Intercede again. Guardian also receives the previously approved defensive buff in ally-target mode.
- **Self-targeted Intercede:** No self-to-self transfer and no duplicated self-damage. Guardian gains the standard self-defense buff **PLUS an increased Resolve-generation percentage from actual qualifying damage received** for Intercede's 6-second duration. The **bonus percentage equals the ally-target damage-redirect percentage AT THE SAME PURCHASED INTERCEDE RANK**. Thus **+20% incoming-hit Resolve generation at Intercede rank1** and **+60% at Intercede maximum rank**, progressing using the same rank-scaling curve as damage redirection (not two independently adjustable curves).
- **Example before other bonuses and budget:** An incoming hostile packet otherwise awarding 5 Resolve would award 6 Resolve at rank1 self-cast (5*1.20), or 8 Resolve at Intercede maximum self-cast (5*1.60), subject to the same incoming-hit rolling budget, resource cap100, and eventual passive stacking policy. Nothing is generated when no hostile hit connects.
- **Only SELF-CAST mode grants the extra +20%-to-60% self incoming-gain modifier** under the user's explicit wording. Ally-cast mode generates Resolve through genuine redirected incoming hits but does not separately apply the self-cast Resolve-gain modifier to every hit unless separately approved. Both modes retain Guardian personal PDEF/MDEF defensive buff; numerical buff strength and rank scaling remain OPEN.
- **Intercede baseline values affirmed as accepted first-playtest targets** in Round8 and not changed by this response: duration **6 seconds**, cooldown **20 seconds**, single nearby ally targeting or self-target; damage redirection **20% rank1->60% maximum Intercede rank**. Neither new mobility/dash nor magical shields are involved. User has not selected the Intercede **maximum purchased rank**, exactly how intermediate ranks interpolate (smooth linear is reasonable pending cap), what range/line-of-sight to use, DEF buff magnitude, or redirected-damage interaction with all channel/shield layers.

### Challenge generator retained: USER APPROVED

- **Guardian Challenge remains a RESOLVE GENERATOR** rather than being made a free neutral taunt or a spender. In continuity with the source `DefenderSkillCaster.CastChallenge` and the user's "keep the challenge resolve generation" after the source-grounded economy audit, retain the **existing +10 Resolve ONCE per activation when at least ONE enemy is actually successfully affected**, not +10 per enemy; grant 0 on ineffective/no-target casts. This is a retained generator baseline, with any Guardian-specific rank-scaling changes needing explicit future design. The known source TierII Challenge cooldown **15 seconds** is an implemented predecessor reference, not a newly approved Guardian TierIII cooldown, and its duration/threat coefficients/ranks remain OPEN.
- Avoid classically broken cases: a boss that refuses forced-target taunt may still receive ordinary threat under normal threat semantics, but whether `TryChallenge` counts as a successful affected enemy for +10 is an existing resolver/AI edge case requiring implementation inspection or later specific rule; don't award +10 on a totally ineffective empty cast.

### Resolve economy and stacking safeguards still to decide

- Baseline Guardian Resolve **0..100**, starts0, OOC decay1 every3s, no passive per-second regen. Incoming valid hostile hit generation source currently used by TierII Defender is `min(12, 2+0.03*rawIncoming)` pre-mitigation, with shared rolling budget max12 replenished12/s; potential HoldTheLine passive incoming/skill multiplier is still to be determined for **Guardian**.
- Self-targeted Intercede's increased incoming-hit Resolve should be evaluated as a modifier of the **normal single incoming-gain event**, not a new separate grant that bypasses throttling. The order and combination with Guardian Hold the Line gain multiplier remain **OPEN**, as does the exact parent-style shared rolling budget interaction. The user approved the extra +20%..+60% and real redirected gain, not any cap bypass, unlimited tick farming or new infinite Resolve engine.
- The actual `ActorResourceController` stores float values, so fractional gains can be preserved internally, while tooltip representation/rounding are later UI decisions.
- **Do not add Intercede's gain modifier to Guardian's own Provoking Strike or Challenge active skill income** based only on this instruction. User specified "increased resolve generation from DAMAGE TAKEN", not all sources or free casts. For example, self-casting does NOT automatically change Provoking Strike's rank1->30 gain5->10 or Challenge's +10 skill-triggered generation.
- Both physical and magical redirect eligibility were suggested earlier but not expressly resolved here; source tracking and damage-transfer stage must avoid damage duplication. Redirection must be safe under armor, damage reduction, protective shields, and boss attacks before approving implementation.
- **Guardian Hold the Line generating additional Resolve as in TierII Defender remains an OPEN explicit decision.** It is not assumed that Guardian inherits +3.5% per purchased rank just because Challenge's +10 generator is now retained. Guardian Bulwark and Iron Guard are still spenders in identity, with numerical TIII costs/ranks/cooldowns not yet fixed. Other Guardian skill rank cap allocations (150 total, Provoking Strike30, remaining five sum120) remain OPEN.

### Next design focus

Review `Hold the Line` Guardian passive Resolve amplification (retain source-inspired scaling, replace with personal PDEF/MDEF only, or tune smaller), how its bonus stacks with self-cast Intercede on incoming-hit Resolve, plus Intercede rank cap, exact PDEF/MDEF buff at rank1/max, and redirect packet/mitigation order. **Do NOT assign new values without user approval.**

Documentation only; no gameplay/Unity changes, build, testing, branch merge or deployment.

## GUARDIAN-011 — 2026-11-30 Round 10 USER APPROVES RETAINING DEFENDER HOLD THE LINE RESOLVE-GENERATION SCALING, PLAYTEST FIRST

### Exact user decision and what it overrides

Asked whether Guardian Hold the Line should retain a passive Resolve-generation bonus from the implemented TierII Defender, versus focus entirely on Physical/Magical Defense, and whether to cap that bonus around +25%, user replies **"Retain it, it's fine! And if it's not we fix it later"**.

**USER APPROVES RETAINING THE EXISTING DEFENDER HOLD THE LINE RESOLVE GENERATION MODIFIER AT +3.5% PER PURCHASED HOLD THE LINE SKILL RANK** for the separate TierIII Guardian evolution, with first-playtest tuning allowed later. This expressly **rejects automatically reducing/capping it to the designer's proposed +25% maximum now**. Do not silently clamp to +25%, substitute a constant +3.5% total, or remove this income multiplier when changing Guardian's aura to PDEF/MDEF.

### Guardian Hold the Line approved behavior

- **Resolve-gain factor from Hold the Line at purchased rank rH:** `HoldTheLineResolveFactor(rH) = 1 + 0.035*rH` (where rH = Guardian's purchased Hold the Line rank). Rank0 has no passive factor. Applies to eligible Resolve gains in the same scope as the *implemented TierII* `DefenderSkillCaster.ResolveGainFactor`: both **qualified incoming PRE-MITIGATION hostile damage** generation (including legitimate redirected damage while ally-targeted Intercede is active) and **skill-tagged Resolve generation** such as successful Provoking Strike and effective Challenge. A shield-absorbed valid enemy impact still counts per existing hit rules. The multiplier acts on generation, **not** max Resolve100, spending costs, cooldowns or outgoing skill damage.
- Guardian version of **Hold the Line's party aura grants Physical Defense AND Magical Defense**, not original TierII Defender's elemental resistance aura, as separately approved Round3. The normal parent TII Defender implementation/elemental-resistance aura remain unchanged.
- **No final Guardian Hold the Line skill rank cap yet.** The scaling is per purchased rank, regardless of cap when selected. As **illustrations, not rank-cap approvals**, r1 -> +3.5%, r5 -> +17.5%, r10 -> +35%, r15 -> +52.5%, r20 -> +70%. Do not impose TII Defender cap10 automatically; Guardian has **150 total rank purchases**, Provoking Strike cap30, remaining five caps sum120 still unallocated.
- Preserve the **existing incoming-hit rolling gain budget** concept (TierII max12 budget restored12/s, resource overall0..100), no per-hit/DoT exploit. Preserve source amplification of **explicit skill gains** independently of incoming-hit throttle, not multiply the timer itself. Exact Guardian reuse of source numeric budget and status ordering still requires final Guardian combat balance/implementation review.
- **Intercede ally cast:** 0 activation Resolve, redirect actual eligible hostile damage (20% rank1 to60% at max Intercede rank, 6s duration/20s CD) to Guardian, and **that incoming damage earns Resolve** and qualifies for Hold the Line's generator multiplier, subject to normal budget/caps. No double credit.
- **Intercede SELF cast:** 0 activation Resolve, no self-to-self redirection, Guardian self-defense buff plus **extra incoming-hit Resolve-generation modifier +20% at Intercede rank1 to +60% at cap**, matching its damage-redirect percentage at the same rank for 6s. Both the Hold the Line factor and self-cast Intercede modifier are USER APPROVED, but their exact stacking/combination (multiplicative `(1+.035*rH)*(1+pI)` versus additive `1+.035*rH+pI`) is **NOT YET explicitly selected**, so do not claim one was voted upon. Neither choice should bypass the established rolling incoming-hit budget or resource cap. The Intercede self-mode modifier applies only to actual incoming damage, **not** Provoking Strike or Challenge tagged gains.
- **Challenge retains +10 Resolve ONCE on a truly affected hostile target** (source TII behavior; not +10 per enemy), and Provoking Strike retains user-approved +5..+10 on hit across30 ranks, before Hold the Line amplification. TierIII costs/ranks/cooldowns for other skills still require design. Passive does not grant Resolve when nothing eligible happens.

### Playtest stance and next design items

User explicitly prefers **retaining the known +3.5%/rank bonus now and rebalancing later only if empirical playtesting warrants it**, rather than spending another design round nerfing it preemptively. Keep the bonus visibly tunable through skill rank.

Continue with **INTERCEDE rank cap** and **Guardian's flat PDEF/MDEF buff at first and final rank** (self-target and ally-target behavior already approved), **range/damage transfer order**, and eventually finalize **Hold the Line / self-Intercede stacking order** and per-Guardian source burst-budget treatment. Do not silently approve any numbers not submitted.

**Documentation only: no Unity C#, skill assets, builds/tests, quests, class stats, merges or deployments.**

## GUARDIAN-012 — 2026-11-30 Round 11 USER APPROVES 20-RANK INTERCEDE AND DEFENSIVE VALUES AS FIRST-PLAYTEST TARGETS

### Exact user signoff

User responds **"Looks good for now, untill it's playtested"** to the explicit proposed Round11 Intercede table: 20 maximum purchased ranks, redirection20% at rank1 to60% at rank20, self-target incoming-damage Resolve generation bonus+20% to+60%, **+100 to+500 FLAT Physical Defense AND +100 to+500 FLAT Magical Defense** on Guardian, 6-second duration and 20-second cooldown at both first and maximum rank. The proposal stated that the personal defense bonus applies in BOTH ally-target and self-target modes and that scaling values improve with rank. Treat all of the above as **USER-APPROVED FIRST-PLAYTEST targets, explicitly changeable after empirical tests**, not irrevocable end-state balance.

### CURRENT USER-APPROVED INTERCEDE ABILITY (max20 ranks)

| Mechanic | Intercede rank1 | Intercede rank20 (cap) |
| --- | ---: | ---: |
| Redirect eligible damage from selected nearby ally toward Guardian when targeting ally | 20% | 60% |
| **Self-cast only:** increased incoming-hit Resolve-generation percentage from damage personally taken | +20% | +60% |
| **Personal Guardian FLAT Physical Defense** (+PDEF) while active, independent of selected ally | +100 | +500 |
| **Personal Guardian FLAT Magical Defense** (+MDEF) while active, independent of selected ally | +100 | +500 |
| Duration, regardless of targeting mode | 6 seconds | 6 seconds |
| Cooldown, regardless of targeting mode | 20 seconds | 20 seconds |
| Resolve upfront cast cost; direct grant on pressing button | 0 / 0 | 0 / 0 |

- Intercede is **stationary**; cast on ONE nearby qualifying friendly or self. **Ally mode** redirects a fraction of genuine hostile incoming damage to Guardian and gives Guardian the PDEF+MDEF buff. The transferred portion grants Guardian the normal eligible incoming-hit Resolve **ONCE**, based on actual qualified incoming premitigation damage and subject to normal rolling budget/resource cap, not by pressing the button.
- **Self-cast mode** grants Guardian the SAME PDEF+MDEF personal buff and temporarily boosts the Resolve produced by REAL incoming hostile damage by the matching rank-specific redirection percentage (20%..60%), **WITHOUT any self-to-self damage redirection**. This bonus does not increase tagged Provoking Strike / Challenge skill-triggered generation or give free Resolve merely for activation.
- **Approved same-percent linkage:** at every Intercede purchased rank the self-target incoming-hit Resolve bonus percentage is EQUAL to the ally-target damage-redirect percentage. Never independently change these two without user discussion.
- **First-playtest simple interpolation** for `r=1..20`, `t=(r-1)/19`: `redirectFraction(r)=0.20+0.40*t`; `selfCastIncomingResolveBonus(r)=redirectFraction(r)`; `personalFlatPDEF(r)=personalFlatMDEF(r)=100+400*t`. These straightforward continuous formulas preserve the agreed endpoints and provide rank-by-rank improvements. Float/fractional defense handling and tooltip rounding should follow shared engine standards; do not make a rank purchase a no-op due to premature integer rounding. **Duration=6s and cooldown=20s deliberately remain constant** because user approved same values at r1 and r20; do NOT invent a duration increase/CD decrease for Intercede.
- Guardian personal PDEF and MDEF bonuses are **FLAT DEF STATS** passed into existing Physical/Magical Defense mitigation, NOT +100% to+500% reduction, not a magical shield pool. Only Guardian receives this Intercede defense buff. The ally benefits via redirected share; no separately promised +PDEF/MDEF Intercede buff on the ally.
- Continued stacking/context: Guardian Hold the Line's **+3.5% Resolve generation PER purchased HoldTheLine rank**, affecting qualified incoming and tagged skill gains, remains USER APPROVED without arbitrary +25% cap. Self-Intercede's +20%..+60% applies **only to incoming-hit Resolve** and affects one legitimate incoming gain calculation; **multiplicative versus additive stacking with Hold the Line remains OPEN**. Budget/cap and no-double-credit safeguards persist.
- **Detailed packet transfer order still OPEN**: exact timing relative to original ally's DEF, Guardian's DEF, elemental resistance, damage shields, source attribution and reflect/transfer loops. Intercede applies to intended valid enemy damage, but exact eligible channels (Physical/Magical) and target-range/LoS/cancel mechanics still need technical design; no accidental duplication. The 6s duration and20s CD are FIRST PLAYTEST targets, not already implemented in Unity.

### Guardian rank-budget update: 150 total

- **Provoking Strike: 30 ranks user approved** (rank1->30 +5->10 Resolve on hit, CD15->8s, taunt1.5->4s; Physical sword damage coeffs pending).
- **Intercede: 20 ranks user approved this round** (confirmed full table above).
- **Exactly 100 rank purchases remain to allocate** among the other **FOUR** Guardian skills: **Challenge, Iron Guard, Bulwark, Hold the Line**. These four individual rank caps, first-unlock class levels and complete 150-class-level purchase eligibility schedule remain unapproved. Do not copy Assassin/Defender progression, invent a rank budget, or add arbitrary skill slots.

### Next design focus, NOT YET APPROVED

1. **Intercede range** (e.g. 5m vs 8m), line-of-sight requirements and whether target must stay in range for the entire 6s.
2. **Intercede redirect damage pipeline**: fraction of premitigation hostile damage vs mitigated damage, Guardian mitigation order; shield and boss interaction; avoid damage/resource duplication.
3. **Choose stacking** of Guardian HoldTheLine and self-Intercede Resolve gain modifiers as multiplicative or additive, respecting source rolling budget.
4. Allocate the remaining100 purchased skill ranks and balance **Challenge, Iron Guard, Bulwark, Hold the Line**, followed by direct Physical damage coefficients and exact class-level skill-gate schedule.

**Documentation/design only: NO Unity code, class implementation, assets, test runs, merges or deployment.**

## GUARDIAN-013 — 2026-11-30 Round 12 USER APPROVES INTERCEDE PRE-MITIGATION RAW DAMAGE SPLIT

### Precise user decision, following Round11

Asked whether Guardian Intercede should split damage **before or after the ally's mitigation**, with explicit example "against a 1,000-damage attack at 60% Intercede: 600 raw damage is redirected to Guardian, then reduced by Guardian's own defenses; 400 raw remains on ally, reduced by ally's own defenses; Guardian earns Resolve from redirected incoming hit, subject to normal limits", user responds: **"Sounds good with Pre-mitigation split"**. **PRE-MITIGATION SPLIT IS NOW USER-APPROVED.** Do not recast Intercede as moving the ally's already-mitigated HP damage or copy the final damage from the ally to Guardian.

### Canonical ally-target Intercede damage transfer

Let a single valid incoming hostile **raw damage packet** with magnitude `D >= 0` target a protected nearby ally while ally-target Intercede is in its active 6-second window. Let `p(r)=0.20+0.40*(r-1)/19` be the already accepted first-playtest ally-target redirect fraction with Intercede purchased rank `r=1..20`. Once the incoming attack has resolved its own eligibility/accuracy, **but BEFORE target Physical or Magical Defense, elemental resistance, damage reduction and barrier/shield HP absorption**, partition the packet's raw magnitude:

- **Ally raw share = `(1-p(r))*D`**, resolved for final damage through **ALLY's own** Physical/Magical Defense as determined by source packet channel, elemental resistance, own mitigation modifiers and barriers, as appropriate.
- **Guardian raw share = `p(r)*D`**, resolved for final damage through **GUARDIAN's own** matching-channel Physical/Magical Defense, elemental resistance, mitigation modifiers and barrier absorption. During Intercede, Guardian also holds the ability's independently approved **+100..+500 FLAT PDEF and MDEF personal buff** in either cast mode, so that buff can mitigate the Guardian's redirected raw share. The Guardian's armor, NOT the ally's armor, determines mitigation of redirected raw share.
- **Example rank20:** hostile raw1,000 with p=.60 => **600 raw to Guardian, 400 raw to ally** before EACH resolves personal mitigation. The result is **NOT necessarily600 lost Guardian HP /400 lost ally HP** since defenses, resistance and shields alter the actual HP losses separately. The split preserves raw allocation `600+400=1,000` without creating or destroying source raw damage, but post-defense combined HP damage may differ from unsplit damage; that is intentional.
- Carry over the incoming hostile packet's original **damage channel, elemental tag, source attribution and applicable action context** to both branches where compatible with the game's shared packet system. This is a **single original successful hostile attack** with split consequences, not two new attack rolls or two independent new critical hit rolls. Do not have the Guardian share inherit an ally's mitigated outcome or accidentally run its mitigation twice.
- **Resource credit:** Guardian's genuine redirected eligible incoming raw share qualifies for **the normal incoming-damage Resolve gain ONCE** as already explicitly user approved Round9. Resolve is calculated from the Guardian share before Guardian's mitigation/shields and under the same burst/time budget, Hold the Line passive +3.5%/rank gain multiplier and total Resolve cap100. Do not award extra Resolve for processing the ally share, original full packet, Guardian shield absorption or final HP loss. No Resolve is earned simply by casting Intercede or if no eligible hostile damage arrives. A fully shield-absorbed eligible Guardian share still qualifies as a connected incoming hit.
- **Self-cast unchanged:** Intercede on self redirects NOTHING, applies personal flat Physical/Magical DEF buff (+100..+500 across20 ranks), plus temporary increased incoming-damage Resolve gain +20%..+60% linked to Intercede rank; activation still costs0 and grants0. The buff lasts6s with20s cooldown in either mode.
- This pre-mitigation split follows the **user-approved high-level design**. Precise low-level ordering relative to e.g. critical action resolution, offensive penetration snapshots, damage-over-time tick ownership, hit-reactive statuses, defensive blocks/reflects, ally death, simultaneous overlapping transfers, or barriers with custom resource ratios must be reconciled with engine combat pipeline **WITHOUT silently adding double hits, double crits, recursively re-intercepted packets or double proc/Resolve events**. Special-case shield handling and whether all Physical/Magical/elemental/DoT packet kinds are eligible remain **OPEN** until specifically designed/tested. Intercede targeting radius/LoS and whether target must stay in range for the duration are also OPEN. Do not claim these are decided by "pre-mitigation" alone.

### Existing approved first-playtest Intercede values are unchanged

- **20 ranks**; p20% at rank1 to60% at rank20; linked self-cast Resolve bonus same percentage; Guardian personal flat PDEF+100->+500 and MDEF+100->+500; duration6s, CD20s; zero activation Resolve cost and direct grant.
- Guardian Hold the Line +3.5% per rank Resolve-generation modifier is retained without preemptive +25% cap, Challenge remains +10 Resolve once per truly effective AoE taunt, Provoking Strike30 ranks +5->+10 Resolve on landed Physical sword hit (including shield absorption).
- Guardian TierIII total150 rank purchases, **50 allocated** (ProvokingStrike30 + Intercede20); remaining **100 ranks** unallocated over Challenge, Iron Guard, Bulwark and Hold the Line.
- Exact additive/multiplicative stacking between Hold the Line and self-cast Intercede's incoming-hit Resolve-generation bonuses remains OPEN, as do the exact Guardian spender costs and rank caps.

### Next design round suggestions (NOT USER-APPROVED)

1. Decide **Intercede ally range** (e.g. same5m as Defender aura versus an independent8m reach), whether it requires line of sight, and whether out-of-range movement occurs under global settings or cast simply fails.
2. Decide whether protection **snapshots eligible target for full6s when cast** or only continues while Guardian/ally remain in range; ensure predictable combat feel.
3. Choose how **Hold the Line bonus and self-cast Intercede Resolve-gain increase stack**: multiplicative or additive, always respecting incoming 12-point rolling budget and total resource cap.
4. Proceed to remaining100 skill ranks across Challenge, Bulwark, Iron Guard, Hold the Line and damage/defensive numeric tuning.

**DOCUMENTATION ONLY. No Unity code, asset, class implementation, builds, tests, quest changes, merge or deployment.**

## GUARDIAN-014 — 2026-11-30 Round 13 USER APPROVES 12m DEFENDER + GUARDIAN AURAS AND 10m INTERCEDE CAST RANGE

### Exact user directive

User: **"I think both the defenders aura and guardian aura should be like 12m. And intercede should have like 10m cast range"**.

**NEW AUTHORITATIVE FIRST-PLAYTEST RANGES** (supersede prior 5m Defender Hold the Line shared-circle range and all previously open Guardian Hold the Line / Intercede cast-range questions):

1. **TierII Defender's Hold the Line ally aura is 12 meters radius centered on Defender**, rather than the historical 5 meters. This is the existing ELEMENTAL RESISTANCE aura (+1 percentage point per rank to every element), NOT a redesign of it into Guardian's PDEF/MDEF aura. Original stacking strongest overlapping same-identity Defender aura and allied-target eligibility remain unchanged.
2. **TierIII Guardian's Hold the Line ally aura is 12 meters radius centered on Guardian**, with the Guardian-specific previously approved **Physical Defense AND Magical Defense** support (NOT TierII elemental-resistance aura). Guardian self-inclusion, exact PDEF/MDEF per rank, other allied-target eligibility and overlap/stacking details remain to be finalized; do not copy Defender's elemental aura.
3. **Guardian Intercede CAST/INITIAL TARGET ACQUISITION range is 10 meters**, reaching one eligible nearby ally from Guardian's position at activation; self-cast remains explicitly legal and does not have a meaningful distance check. It remains stationary, no dash/gap closure specified; rank20/20%->60% premitigation damage split, personal +100->+500 PDEF/MDEF, selfcast incoming Resolve gain +20%->+60%, duration6s, cooldown20s and 0 Resolve upfront unchanged. **Only initial cast range is now locked**. Whether line of sight is required, global out-of-range Move Into Range vs Do Nothing applies, and whether the ally must REMAIN within10m for the full6s are NOT decided by this answer. Do not silently add an unapproved tether, cancellation, chase, LoS requirement or permanent effect-after-range rule.
4. **Preserve Defender's previously authored SHARED Hold the Line / Shield Sweep ALLIED RECIPIENT radius relationship.** Original TierII Defender design says Shield Sweep's PDEF/MDEF **ALLY BENEFICIARY CIRCLE is identical to Hold the Line aura's circle**, so under the newly approved12m aura baseline the TierII Shield Sweep protection should also reach allied recipients within12m, including self. This is the DIRECT consequence of the earlier user-approved same-radius relationship, **not an increase to Shield Sweep's ENEMY HIT CONE**. The Shield Sweep frontal hostile-damage radius/hit cone, duration4s, ranks, effect formula and max-five affected hostile counts stay unchanged.
5. **Do not increase Defender Challenge enemy-taunt radius to12m just because its historical Unity source shares a constant with the aura**, and do not alter its 5m Shield Bash charge reach. TierII Challenge currently targets enemies at `SelectHostiles(AllyRadius,false)` and the implemented `AllyRadius=5f`; the user's new request names **AURAS**, not Challenge. Keep Challenge AoE radius at its existing baseline unless user separately approves a change. Guardian Challenge radius is still a separate OPEN design value.

### Verified current Unity source, future implementation precaution

The current committed TierII Defender code in `Assets/_DiceFree/Scripts/Combat/DefenderSkillCaster.cs` defines `AllyRadius=5f`, and reuses it across `Protects(ally)` (elemental-resistance aura AND Shield Sweep recipients), `CastChallenge()` hostile target selection and `EarlySkillVfx` display. The source also has `BashRange=5f` and separate `SelectHostiles(3.3f,true)` for Shield Sweep enemy cone. **Do NOT blindly change `AllyRadius=5f` to `12f` in gameplay code**, because doing so also changes Challenge AoE targeting and radius unintentionally. At implementation, split independent constants/named configuration: e.g. `SupportAuraRadius=12f`, `ChallengeRadius=5f` (current source baseline), `BashRange=5f` unchanged, `ShieldSweepEnemyConeRadius=3.3f` unchanged, and `IntercedeCastRange=10f` in new Guardian code. Match Shield Sweep buff visuals and effective range to12m, keep Challenge enemy-target VFX at its own radius and ensure aura visualization scales correctly. **These are implementation instructions only; NO Unity source is changed by this documentation round.** The current playable Defender remains 5m until implemented. The source is not proof of the user-approved new effective runtime radius.

### Open questions for next design discussion

- Once ally-target Intercede is cast within10m, should its6s effect **persist if the protected ally moves out of range** (recommended for predictable protection), or **cease/tether if distance exceeds10m**? This has NOT been approved.
- Should Intercede require actual line of sight and/or obey the shared out-of-range auto-approach setting? Unapproved.
- Whether BOTH Physical and Magical packet types and DoTs trigger redirect, and how special shields/procs are resolved across the approved PRE-mitigation split.
- How Guardian Hold the Line's +3.5% Resolve generation per purchased rank STACKS with selfcast Intercede bonus on actual damage taken, plus exact Guardian Hold the Line PDEF/MDEF per rank and eventual skill-cap distribution (150 total, ProvokingStrike30, Intercede20, other four remaining100).

**Design-only change. TierII Defender parent gameplay implementation remains at5m until later development; no Unity code, builds/tests, merges or assets modified in this round.**

## GUARDIAN-015 — 2026-11-30 Round 14 USER APPROVES FULL SIX-SECOND INTERCEDE PROTECTION AFTER ALLY LEAVES 10m CAST RANGE

### Authoritative choice

After Guardian Round13 established **10m initial ally-target casting range**, user chooses **Option A** explicitly: **"Persist for the full six seconds regardless of subsequent distance"**.

**NOW CONFIRMED:** Ally-target Intercede performs the **10-meter valid-target distance check when initially casting**, then grants that selected ally the **full SIX-SECOND protection window** without requiring them to stay near Guardian. If the ally moves outside10m, even well beyond it, the existing Intercede link and redirection continue for the rest of the six seconds. **Do not end, pause, weaken, recheck, or otherwise cancel active ally protection based only on subsequent Guardian/ally distance.** This supersedes any earlier suggestion of a 10m continuous tether or pause-and-resume mechanic.

- At activation, the Guardian is stationary and must acquire ONE eligible ally within10m (or self, for which a distance check is inapplicable). The skill has an unchanged **20-second cooldown** and **zero Resolve upfront cost**. Do not silently add dashing, pursuit or a free beyond-range start.
- After valid ally-target cast, **snapshot the selected beneficiary identity** for the full6s. The redirect fraction is determined by the purchased Intercede rank: first-playtest **20% at rank1 ->60% at rank20**. Any eligible incoming hostile raw damage packet striking that beneficiary is split **BEFORE defenses** into ally raw `(1-p)*D` and Guardian raw `p*D`, regardless of how far apart the two have subsequently moved. Each character applies their own mitigation/shield layers to their raw share.
- Guardian earns legitimate incoming PRE-MITIGATION Resolve from redirected damage **once** under the normal rolling budget/100 cap and HoldTheLine generator factor. The Intercede personal **+100->+500 flat PDEF and MDEF** applies to Guardian for the6s whether cast on ally or self. **Do not tether the Guardian DEF buff to current ally distance either.**
- **Self-cast mode unchanged:** the personal flat DEF buff plus the rank-linked **+20%->+60% Resolve generation from actual incoming damage received** (not from skill-tagged gains), with **no** self-to-self redirection or direct on-cast Resolve.
- **Movement does not alter the already active six-second effect**. Generic global state transitions such as beneficiary death/disconnection, Guardian death, manifestation changes, map instance changes, status dispels, and whether an already active link survives major scene boundaries remain technical edge cases for implementation, not newly approved guarantees. The user authorized distance-independence, not bypassing every other combat effect termination rule.
- **Line of sight at INITIAL CAST, global out-of-range Move Into Range vs Do Nothing behavior, and whether line of sight matters AFTER activation remain UNDECIDED**. The chosen rule only explicitly waives **post-cast distance**, not all other targeting/visibility conditions; do not invent extra ongoing LoS cancellation or claim initial LoS approved.

### Locked ranges and unchanged role separation

- Defender TierII **Hold the Line aura 12m** (elemental resistance); its **Shield Sweep allied protection recipients 12m** per pre-existing linked range; independent Defender Challenge enemy taunt5m and Shield Bash dash5m current baseline remain unchanged.
- Guardian TierIII **Hold the Line 12m PDEF+MDEF ally aura**, distinct from Defender elemental aura.
- Guardian **Intercede 10m CAST RANGE, then fixed6s distance-independent effect**. The 12m Hold the Line aura is a separate proximity-based passive; **do not expand Intercede's cast acquisition radius to12m** or make the lasting Intercede effect extend the passive aura beyond its own12m radius.

### Progression and open points

Guardian still has **150 class-level-earned skill ranks**, with **Provoking Strike30 + Intercede20 confirmed** and **100 ranks** unallocated over Challenge/IronGuard/Bulwark/HoldTheLine. Intercede remains 20s CD, six seconds, linear first-test 20%..60% redirection and self-only incoming-Resolve bonus, +100..+500 FLAT Guardian PDEF/MDEF, no direct resource spending or cast generation. Challenge retains +10 Resolve when genuinely effective, HoldTheLine source +3.5% resource generation per rank remains retained.

Still unresolved: initial-cast line of sight and out-of-range movement rules; Physical/Magical/DoT packet eligibility; any transfer/reflect/shield/crit complex ordering; additive-vs-multiplicative stacking of HoldTheLine and self Intercede incoming-Resolve buffs; Guardian Challenge/Bulwark/IronGuard/HoldTheLine numeric progression; direct sword damage coefficients; full 150-class-level rank-gating.

**Design docs ONLY. No Unity gameplay code, class assets, tests, builds, merges, quests or deployment changed in this round.**

## GUARDIAN-016 — 2026-11-30 Round 15 USER APPROVES PHYSICAL + MAGICAL INTERCEDE REDIRECTION INCLUDING DIRECT HITS AND DOT TICKS

### Exact user directive

**"DiceFree Guardian Tier III Round 15: Intercede redirects both Physical and Magical damage. Damage eligibility: A. Include direct damage and damage-over-time ticks. Continue Guardian design and update, commit and push the three GitHub design documents."**

**AUTHORITATIVE DECISION:** Ally-targeted Guardian **Intercede redirects BOTH PHYSICAL AND MAGICAL eligible hostile incoming damage**, including **immediate/direct attacks or spells AND each individual qualifying DAMAGE-OVER-TIME (DoT) tick**. Elemental tags do not negate eligibility: for example, a Physical Nature poison tick and a Magical Fire burning tick are both eligible if their resolved damage CHANNEL is Physical or Magical respectively. The ability is not physical-only, magical-only, direct-damage-only, or DoT-immune. The previous packet-type eligibility question in Guardian Round12-14 is superseded by this Round15 choice.

### How to apply the already approved pre-mitigation split to direct hits AND DoT ticks

- For any qualifying valid hostile **direct damage packet or periodic DoT tick** originally intended for the selected protected ally while the full six-second Intercede effect remains active, first obtain that packet/tick's legitimate **raw amount `D` BEFORE defense/elemental resistance/reduction/shield absorption**. Let `r` be the purchased Intercede rank1..20 and `p(r)=0.20+0.40*(r-1)/19`.
- Split that **specific raw packet/tick**: **Guardian share = `p(r)*D`**, **ally share = `(1-p(r))*D`**. Preserve its original Physical or Magical damage CHANNEL and element as applicable for both shares. Apply **Guardian's own** PDEF or MDEF, element resistance, damage reduction and defensive shields to the Guardian share; apply **ally's own** equivalent defenses to the ally share. Intercede's **Guardian-only +100..+500 FLAT PDEF+MDEF** buff is active for both cast modes and can mitigate the redirected share.
- **Direct example (rank20):** incoming 1000 raw Physical damage -> Guardian600 raw Physical, ally400 raw Physical; each independently mitigated afterward. **DoT example (rank20):** each Fire Magical DoT tick of100 raw, if the tick occurs during active protection -> Guardian60 raw Magical Fire and ally40 raw Magical Fire, independently mitigated. Each tick is partitioned separately; a DoT applied earlier can have later eligible ticks protected if they occur during the current six-second effect. A tick outside the effect's active duration isn't redirected retroactively. The user did not approve redirection of a DoT's initial STATUS APPLICATION as an extra new damage event.
- This remains **one original hostile action/one original damage or tick event with two mitigation branches**, not a duplicate attack, an extra accuracy roll, a second forced crit roll, a second DoT status instance, or new DoT application on Guardian. Keep damage type/source/action provenance for existing downstream mechanics, and avoid effects proccing twice solely due to the split. Exact application/ownership of ancillary status effects, on-hit procs and other unusual packet side effects is STILL OPEN for engine-level review, not silently decided by selecting DoTs.
- **Redirected damage DOES GIVE Guardian legitimate incoming-hit Resolve ONCE for each qualifying transferred incoming packet/tick**, using the PRE-mitigation Guardian raw SHARE, subject to normal shared rolling incoming-hit budget/12-per-second refill and Resolve maximum100; source Guardian Hold the Line **+3.5% Resolve generation per purchased HoldTheLine rank** applies to eligible incoming gain. **DoT TICKS DO NOT BYPASS THE ANTI-SPAM BUDGET** or earn duplicate resource for the original full packet, the ally share, shield absorption, HP loss or child-effect processing. Do not invent extra flat Resolve grants for many tiny ticks or allow DoT-based infinite resource generation.
- **This permission applies to valid hostile damage actually received**, not friendly heals, regeneration, positive restoration, self-inflicted damage, reflected redirected packets, friendly fire or non-damage status effects. **Pure/true or special non-Physical/non-Magical damage channel eligibility was NOT requested/approved**, and its treatment remains open rather than assuming it is protected. Damage over time that uses a Physical or Magical channel is eligible independently of its elemental tag.
- **No new distance/target constraint:** Intercede initial cast range10m with stationary valid ally acquisition; selected ally protection persists full6s EVEN after ally moves beyond10m, subject only to unrelated ordinary effect termination rules. Guardian Hold the Line 12m aura is a separate continuously area-based aura. Initial-cast line-of-sight and out-of-range setting are still to be decided.
- **No change to self-target mode:** self-cast does not redirect and still boosts Resolve gained from real incoming eligible hostile damage by the rank-linked +20%..+60%, with personal +100..+500 PDEF/MDEF, zero upfront cost, no free activation grant,6s duration and20s CD. Self-mode's bonus does not increase Resolve from skill hits directly.
- First-playtest balance is intact; the 20-rank Intercede p20%->60% progression and continuous personal defense scaling were already user-approved. Guardian Challenge +10 once per genuinely affected cast and Provoking Strike30 ranks +5..+10 on hit remain unchanged. Guardian Hold the Line per-rank generation factor is preserved, but exact **Hold the Line + self-cast Intercede incoming-gain STACKING** (additive versus multiplicative) is still unapproved.

### Unresolved implementation details, not settled by Round15

1. **Self-cast incoming Resolve stacking formula:** decide additive versus multiplicative with Hold the Line, while respecting the rolling incoming-hit budget and cap100.
2. **Intercede original DoT/source provenance and ancillary proc semantics**, simultaneous multiple DoTs, snapshots vs dynamic raw tick amounts, periodic tick impact timing, reflection/immunity and multiple simultaneous party Intercede links: implement no recursive redirects or duplicate damage and ensure one resource event per qualifying transferred tick. These precise rules are still technical design questions.
3. **Initial cast line-of-sight and out-of-range behavior**, extraordinary cancellation (death/zone) and any pure/true damage.
4. **Guardian remaining skill caps** across Challenge, Bulwark, Iron Guard, Hold the Line totaling100 ranks; offensive coefficients and progression level gates.

**Documentation only: do not modify Unity code, class assets, scenes, tests, builds or merge branches.**

## GUARDIAN-017 — 2026-11-30 Round 16 USER APPROVES MULTIPLICATIVE HOLD THE LINE × SELF-CAST INTERCEDE INCOMING RESOLVE GAIN

### Exact user directive

**"DiceFree Guardian Tier III Round 16: Hold the Line and self-cast Intercede incoming-damage Resolve generation bonuses stack multiplicatively. Continue Guardian design and update, commit and push all three GitHub design documents."**

**AUTHORITATIVE DECISION: MULTIPLICATIVE STACKING.** Reject the alternative additive combination for these two bonuses. Applies ONLY to the single qualifying hostile **incoming-damage Resolve-generation event** on Guardian while **SELF-TARGETED** Intercede is active. The underlying effect remains limited by the existing rolling incoming-hit anti-spam budget, maximum100 Resolve, and all genuine-hostile-hit eligibility rules.

### Confirmed stacking math

Let `h` = Guardian's PURCHASED Hold the Line rank (its maximum rank still OPEN), `i` = purchased Intercede rank1..20, and `p(i)=0.20+0.40*(i-1)/19` (the same fraction used for ally-mode pre-mitigation redirection). While **SELF-CAST Intercede** is active for6 seconds, define:

- `HoldMultiplier(h)=1+0.035*h` (the UNNERFED already approved +3.5% Resolve generation per purchased Hold the Line rank).
- `SelfIntercedeMultiplier(i)=1+p(i)`, from **1.20 at Intercede rank1** to **1.60 at Intercede rank20**.
- **`IncomingResolveMultiplier(h,i) = HoldMultiplier(h) * SelfIntercedeMultiplier(i)`.** This is **multiplicative**, not `1+0.035*h+p(i)`.
- Thus a **rank10 Hold the Line** and **rank20 self-cast Intercede** yield `1.35 * 1.60 = 2.16×` eligible incoming Resolve, a **+116% bonus** (not additive +95%). For an otherwise eligible **base gain5** incoming hit, that gives **10.8 potential Resolve before normal rolling-budget and max100 capping**. If remaining incoming rolling budget is below10.8, the actual gain is limited to budget; if resource already near100, actual restored amount is smaller.
- A practical **first-playtest interpretation consistent with implemented TierII incoming gain architecture**, NOT separate new Guardian pre-mitigation coefficients: `eligibleIncomingGain = min(rollingIncomingBudget, min(12, 2+0.03*rawEligibleIncomingDamage) * (1+0.035*h) * (1+p(i)))`, then `Restore` subject to max100. This uses the shared premitigation damage amount and the source's 12-point rolling incoming budget refilling up to12 at12/s. **Whether Guardian reuses EXACT source incoming-hit coefficients/budget is a future implementation/playtest decision**; the USER-approved part here is the **multiplicative combined factors and still respecting the resource limits**, not a new unconditional promise of a specific amount on every hit.
- No second Restore/Resolve event is created for the self-cast modifier. Do NOT calculate regular incoming resource, restore it, then create an extra Intercede bonus grant that bypasses the common incoming-hit burst cap. Apply approved multipliers to ONE qualifying incoming-gain calculation before enforcing normal rolling budget/maximum.

### Keep the two Intercede cast modes and active skill income separate

- **Self-cast only:** no redirected damage; Guardian personal flat +100..+500 Physical DEF and Magical DEF for6s plus bonus incoming Resolve factor `1+p(i)` at purchased Intercede rank. Activation costs0 Resolve and gives0 direct Resolve. Damage taking is mandatory for bonus resource.
- **Ally-targeted cast:** 10m initial acquisition, then full6s selected-ally redirection **regardless of subsequent separation**. Physical and Magical direct packets and eligible DoT ticks split **pre-mitigation** into Guardian raw `p(i)*D` and ally raw `(1-p(i))*D`, followed by each recipient's own mitigation. Guardian qualifies for ordinary incoming-hit Resolve ONCE on transferred raw portion, with **HoldMultiplier(h)** and normal incoming-budget rules. **Do NOT add SelfIntercedeMultiplier to ally-mode redirected hits**: user specifically gave this bonus to *self-casting*. Guardian flat defensive buff still applies in ally mode.
- **Tagged skill-generated Resolve remains Hold the Line only:** successful Provoking Strike (purchased30-rank, +5..+10 on hit before Hold modifier) and genuinely effective Challenge (+10 once before Hold modifier) multiply by `1+0.035*h`, **NOT** by `1+p(i)`. Self-cast Intercede improves Resolve earned **from damage TAKEN**, not from attacks/taunts cast. No normal basic attack Resolve unless later separately approved.
- Qualifying incoming Physical/Magical **DoT tick** damage under these standard rules should not produce unlimited Resolve through numerous tiny ticks; keep the incoming budget and single-event provenance safeguards. Friendly/self-inflicted/invalid non-hostile events grant no qualifying gain. Self-casting at zero incoming damage grants none.
- Guardian Resolve retains maximum100, starts0, no passive in-combat regen, outside-combat1 per3s decay. The **Hold the Line max rank**, Guardian PDEF/MDEF aura numeric magnitude per rank (aura range12m), other Guardian spenders' costs and ranks, and whole class level-rank schedule are still OPEN. Exactly150 total points; ProvokingStrike30 + Intercede20 committed; remaining100 across Challenge/IronGuard/Bulwark/HoldTheLine.

### Next design round (not yet user approved)

Now that Intercede's income stacking, packet type, raw split and distance persistence are locked, proceed to distribute **remaining100 skill ranks** among **Challenge, Iron Guard, Bulwark, Hold the Line** and determine corresponding defensive coefficients and Resolve expenditures. Alternatively finalize initial cast line-of-sight and global out-of-range behavior. Avoid inventing costs, caps or formulas before user review.

**DESIGN DOCUMENTATION ONLY. No Unity gameplay code, class assets, scenes, tests, builds, quest content, branch merge, or deployment modified.**

## GUARDIAN-018 — 2026-11-30 Round 17 USER APPROVES ALL SIX GUARDIAN SKILL RANK CAPS, EXACTLY 150 TOTAL

### Explicit user acceptance

The previous Guardian design round proposed the following full 150-rank first-playtest budget and asked **"Would you approve this 150-rank distribution as our first-playtest setup?"** The user replies **"Sure"**. Therefore the following **ALL-SIX SKILL RANK CAPS ARE NOW USER APPROVED FOR FIRST PLAYTEST**, superseding every earlier statement claiming the four remaining caps or 100-rank distribution are OPEN:

| Guardian TierIII skill | Maximum purchased skill rank | Approval |
| --- | ---: | --- |
| **Provoking Strike** | **30** | Previously approved in GUARDIAN-008, unchanged |
| **Intercede** | **20** | Previously approved in GUARDIAN-012, unchanged |
| **Challenge** | **20** | **NEWLY approved in Round17** |
| **Iron Guard** | **25** | **NEWLY approved in Round17** |
| **Bulwark** | **30** | **NEWLY approved in Round17** |
| **Hold the Line** | **25** | **NEWLY approved in Round17** |
| **TOTAL** | **150** | **ALL RANKS ALLOCATED, 0 UNASSIGNED** |

Arithmetic validation: `30+20+20+25+30+25=150`. TierIII Guardian remains a **separate Level1-to150 class manifestation** unlocked from eligible TierII Defender Lv60+, with **one skill-rank point earned at each Guardian class level1..150**, exactly150 purchases total across the approved roster. These caps set the maximum investable ranks in each of the six abilities; the actual one-per-level purchase gate eligibility lists, first unlock levels, rank prerequisites, UI rank distribution layout and whether any skill starts at free rank1 are **NOT signed off in this answer**. Preserve standard one earned point per class level and do not invent extra ranks or cross-class prerequisites.

### User-approved high-rank Hold the Line implication

Guardian Hold the Line **retains +3.5 percentage points Resolve GENERATION per purchased Hold the Line skill rank** with no designer-imposed +25% cap, and user had explicitly said to test and rebalance later if needed. With this Round17 newly approved **Hold the Line cap25**, its **MAX-rank generation factor is `1+0.035*25=1.875×`, equivalent to +87.5% Resolve generation**, covering valid incoming hostile premitigation damage and skill-tagged Provoking Strike / Challenge gains under their existing qualification and burst rules. This numeric maximum follows mathematically from two previously approved values and is an expected first-playtest outcome, **NOT** a fresh new global Resolve formula or cap override. Guardian Hold the Line's 12m ally aura still grants **both PDEF and MDEF** rather than parent's elemental resistances. The flat PDEF/MDEF magnitude PER Hold the Line rank has NOT been determined yet.

With self-cast **Intercede rank20 (+60% damage-taken-only Resolve income)** concurrently active and **Hold the Line rank25**, their approved multiplicative combination is `(1+0.035*25)*(1+0.60) = 1.875*1.6 = 3.00×` eligible incoming-hit Resolve **before the ordinary rolling incoming budget and resource cap100**. This 3× value is a calculated high-rank peak, **not** unrestricted actual regeneration; no source packet duplication, no additional passive per-second regen and no extra resources if the incoming-event budget is exhausted. Ally-target Intercede does not receive the self-mode multiplier, only normal incoming Resolve credit on transferred raw damage and Hold the Line boost. Do not silently nerf to a smaller cap or bypass anti-DoT spam just because 3× looks high: user wants actual playtest first.

### All other previously approved mechanics stay intact

- Provoking Strike Physical direct single-target sword attack with on-successful-hit Resolve **5 at rank1 to10 at rank30**, cooldown **15s to8s** with every purchased rank lowering cooldown, and eligible target forced taunt **1.5s to4s**. Exact Physical sword damage coeffs and ordinary threat numbers remain OPEN.
- Intercede rank20: 20%..60% ally-target **Physical/Magical direct or DoT hostile RAW pre-mitigation damage redirection**, 10m initial cast range, effect persists6s regardless of later ally distance, 20s CD, +100..+500 FLAT Guardian PDEF and MDEF in both modes, self-target +20%..+60% incoming-damage-only Resolve bonus, no upfront Resolve or on-cast grant. Multiplicative self-Intercede × Hold-the-Line incoming gain approved Round16. Pure damage and ancillary on-hit/proc/reflect specifics still unresolved.
- Guardian Challenge retained true AoE taunt / ordinary threat and **+10 Resolve once when at least one enemy genuinely affected**, with Hold the Line generator factor; its new cap20 does **not** automatically approve a 20-rank Resolve gain increase, taunt radius/CD/threat or duration.
- Iron Guard retains user-selected 2s high-defense action-locked stance storing incoming PRE-MITIGATION raw hostile damage followed by PHYSICAL centered AoE shockwave; at new cap25, **exact damage storage/release coefficient, cap, personal defenses, Resolve price and cooldown are still OPEN**. Do not copy TierII fixed per-rank defense progression as TierIII balance without review.
- Bulwark remains Resolve-spending mitigation and now cap30, with **TierIII cost, reduction scaling, duration, cooldown OPEN**.
- Hold the Line now cap25 with Resolve bonus+3.5% per rank and 12m PDEF+MDEF ally aura; **exact ally flat defense coefficient per rank, recipient/overlap details OPEN**.
- Other defense mitigation, the original 0..100 Resolve maximum with no ambient regen and OOC decay, single-resource-generation-event rules and anti-spam budget are unchanged; numeric Guardian implementation tuning remains for later review.
- **No extra seventh skill, no new resource, no new active magical shield ability or inherited Guardian Shield Bash/Shield Sweep**.

### Next design round proposals, not approved by this "Sure"

Now that all six caps add to150, focus on first-playtest numeric design of **Challenge rank1->20** (AoE enemy taunt duration, cooldown/radius, real threat and whether +10 generator flat or rank-scaled), then price/scope **Bulwark rank1->30** and **Iron Guard rank1->25**, and define Hold the Line's flat ally PDEF/MDEF per rank. Finally draft/audit the exact Guardian Lv1..150 rank unlock and skill-point gate schedule. All numbers remain DRAFT until separately agreed.

**DOCUMENTATION ONLY. No Unity gameplay code, class assets/scenes, playtests/builds, branches merges, quests or deployment modified in this approval round.**

## GUARDIAN-019 — 2026-11-30 Round 18 USER APPROVES 20-RANK CHALLENGE FIRST-PLAYTEST PROGRESSION

### Exact user signoff

Designer offered the following **Guardian Challenge** rank1/rank20 table and asked "**Would you approve these values as our first-playtest Challenge progression?**" The user replied **"Yes"**. Therefore the following numeric endpoints and their stated per-rank improvements are now USER-APPROVED FIRST-PLAYTEST values, adjustable later only after discussion/playtesting. This replaces historical statements that Guardian Challenge cooldown/duration/radius were all open.

| Guardian Challenge mechanic | Purchased rank 1 | Purchased rank 20 (cap) |
| --- | ---: | ---: |
| **AoE enemy-taunt radius** | **5 meters** | **5 meters** |
| **Forced-target taunt duration** on an eligible susceptible enemy | **2.0 seconds** | **4.0 seconds** |
| **Cooldown** | **15 seconds** | **10 seconds** |
| **Resolve generated** when >=1 enemy genuinely affected | **+10 once** | **+10 once** |
| Genuine ordinary threat | **Substantial, including against enemies immune to forced targeting** | **Substantial, including against enemies immune to forced targeting** |

- **All 20 Challenge ranks are already allocated in the Guardian 150-point rank cap** approved Round17: ProvokingStrike30, Intercede20, Challenge20, IronGuard25, Bulwark30, HoldTheLine25.
- **Duration improves at EACH purchased rank; cooldown decreases at EACH purchased rank**, with suggested simple linear first-playtest interpolation preserving the approved endpoints: `t=(r-1)/19`, `TauntDuration(r)=2+2*t` seconds, `Cooldown(r)=15-5*t` seconds, for purchased Challenge rank `r=1..20`. Keep fractional seconds internally; don't prematurely round cooldown or duration so several rank buys do nothing. These formulas are faithful implementation directions for the user-approved smooth progression; exact display precision is a later presentation decision.
- **Taunt area remains a 5m enemy-radius at ALL Challenge ranks**, measured around Guardian, independent of the **12m Guardian Hold the Line PDEF/MDEF ally aura**, **10m Intercede ally-target cast reach** and **5m existing TierII Defender Challenge enemy taunt**. Increasing the Guardian support aura did not increase the taunt radius. Do NOT accidentally reuse the support-aura constant when implementing Challenge.
- **Resolve gain is a FLAT +10 PER EFFECTIVE CAST, not rank-scaling and not +10 per enemy**: one or more genuinely affected enemy targets is required. Empty/ineffective casts do NOT grant free Resolve. The already approved Guardian Hold the Line **+3.5% resource generation per purchased HoldTheLine rank** amplifies tagged successful Challenge +10 (up to factor1.875 at Hold rank25); **self-cast Intercede incoming-hit bonus does NOT amplify skill-generated Challenge Resolve**. Never award Resolve once per enemy hit.
- Challenge is a genuine **AoE enemy-focused forced-target taunt PLUS substantial ordinary threat**, including real threat against foes **immune to forced targeting**. For immune bosses, do not claim forced-target duration applies; immunity still suppresses forced taunt while appropriate ordinary threat can be applied. **Actual threat coefficient, target-selection logic, precise boss immunity success classification for the +10 resource condition, threat-per-rank curve, any enemy-CC edge cases, and whether Resolve is granted if ONLY ordinary threat succeeds on an immune enemy remain OPEN** pending explicit design or threat implementation audit. The user approved "substantial ordinary threat", not a fixed raw threat numerical value. Existing TierII `TryChallenge` success behavior remains reference, not a secretly changed boss rule.
- **No new damage, Resolve spend, sprint/dash, extra spell effect or expanded AoE radius** was approved. Keep Guardian's stationary classic knight combat identity and all earlier ally protection mechanics.
- No changes to other established rules: Intercede 20 ranks, six-second duration/20-second CD, zero activation cost, 10m initial cast then distance-independent ally protection, Physical+Magical direct/DoT raw pre-mitigation split 20%..60%, Guardian personal flat +100..+500 PDEF/MDEF, self-cast incoming-hit bonus+20%..+60%, and multiplicative factor with Hold the Line on eligible incoming damage only. Defender TierII existing skills unchanged except separately approved 12m aura+Shield Sweep support-radius pending code implementation.

### Next Guardian numeric design questions (NOT approved in this round)

Proceed to **Bulwark rank1..30**: choose Guardian Resolve spend (source TierII currently spends25 per cast), mitigation percentage at first/max rank, duration, cooldown and whether each rank improves the effect, with no silent copy of TierII values. Then **Iron Guard rank1..25** Resolve price/defense/stored-damage shockwave, followed by **Hold the Line rank1..25** flat PDEF/MDEF ally aura coefficients, and exact Guardian Lv1..150 skill rank purchase gates.

**Documentation only: no Unity source, assets, class implementation, builds, tests, branch merges, quests or deployment modified.**

## GUARDIAN-020 — 2026-11-30 Round 19 USER APPROVES 30-RANK GUARDIAN BULWARK FIRST-PLAYTEST VALUES

### Exact user sign-off

Following the designer's proposed table for **Guardian Bulwark** (rank1 Resolve cost25, Physical and Magical damage reduction30%, duration4s, cooldown22s; rank30 Resolve cost25, Physical and Magical damage reduction55%, duration4s, cooldown16s; damage reduction increases and cooldown decreases every purchased rank), user answers **"Sure"**. These endpoints and described progression are therefore **USER-APPROVED FIRST-PLAYTEST targets**, subject to later actual-playtest balancing. They replace older uncertainty about Guardian Bulwark's cost/duration/CD and mitigation coefficients.

| Guardian Bulwark mechanic | Purchased rank 1 | Purchased rank 30 (cap) |
| --- | ---: | ---: |
| Resolve cost per activation | **25** | **25** |
| Incoming PHYSICAL damage reduction | **30%** | **55%** |
| Incoming MAGICAL damage reduction | **30%** | **55%** |
| Defensive duration | **4 seconds** | **4 seconds** |
| Cooldown | **22 seconds** | **16 seconds** |

### Per-rank math and expected behavior

- Bulwark has **exactly 30 purchased ranks** as previously approved Round17, and costs **25 Resolve at EVERY purchased rank**. Resource cost does not decrease with purchases, and activating it is a spender, not a Resolve generator. Enforce adequate current Resolve and existing resource use/activation rules.
- For purchased skill rank `r=1..30`, first-playtest smooth interpolation: `t=(r-1)/29`; `PhysicalReduction(r)=MagicalReduction(r)=0.30+0.25*t`; `CooldownSeconds(r)=22-6*t`. The rank-linked reduction improves at **EVERY rank** and cooldown gets shorter at **EVERY rank**, with no integer truncation of fractional intermediate rank steps. `DurationSeconds(r)=4`, `ResolveCost(r)=25`, unchanged.
- The Physical/Magical values are **separate channel-specific reductions, not summed to 60%..110%**. Each qualifying incoming Physical or Magical packet receives the ONE matching channel's Bulwark percentage reduction for that four-second buff window. Example at r30: a 1000 raw Physical packet entering this reduction stage would be reduced 55% to 450 damage **at that stage**, before any further independently applicable defenses or shields according to the existing global pipeline. Do not equate this example with an unconditional final HP loss amount.
- Preserve the existing source Defender Resolve acquisition logic: eligible hostile received raw incoming damage earns premitigation Resolve despite Bulwark subsequently reducing HP damage; the Bulwark mitigation should not incorrectly reduce the premitigation **raw basis** for resource gain. The normal rolling incoming-hit budget and max100 Resource limit remain in force. This skill itself gives no direct Resolve on activation.
- Guardian Bulwark evolves the **same grounded nonmagical sword-and-shield dedicated defensive ability** as TierII Defender Bulwark, but the Guardian rank30 endpoints are newly chosen and **must not be silently substituted for the TierII parent values**. Existing Defender TierII Bulwark remains its own implementation, 25 Resolve cost,22s cooldown and4s duration per current source. No TierII gameplay change is authorized by this decision.
- For overlap with Intercede: guardian personal Intercede flat PDEF/MDEF and Bulwark percent mitigation apply under the shared combat pipeline, without double-processing same packet. Special cases, mitigation stacking order and damage immunity rules should follow global system, not be invented here. The approved **Physical+Magical direct/DoT** damage eligibility for ally-target Intercede remains independent of Bulwark's four-second protection.
- Do not extrapolate extra physical counterattack damage, reflected damage, taunt, ally-wide buff, cost refund, cooldown reset or animation locking into Guardian Bulwark merely from these numbers. **Bulwark is self-focused damage mitigation**; ally-protection is Intercede and Hold the Line.

### Guardian rank economy and remaining skill balance

All six caps remain locked at `ProvokingStrike30 + Intercede20 + Challenge20 + IronGuard25 + Bulwark30 + HoldTheLine25 = 150`. Challenge at r1->20 5m enemy AoE, forced taunt2->4s, cooldown15->10s and +10 Resolve once on effective cast (Hold the Line gain bonus applies). Guardian Hold the Line r1..25 retains +3.5% earned Resolve per rank, maximum+87.5%, 12m ally Physical+Magical DEF aura whose flat defense amount/rank is still OPEN. Intercede r1..20 retains 20%..60% RAW premitigation ally redirection including Physical and Magical direct and DoT, 10m initial cast, full6s effect regardless of later range, personal flat PDEF/MDEF+100..+500, self-target incoming-gain bonus+20%..+60%, multiplicative self bonus with Hold the Line and no upfront cost; ordinary resource throttling persists. Provoking Strike's damage coefficients and Challenge's exact threat formula OPEN.

**Next design focus NOT yet approved:** Guardian **Iron Guard** rank1..25: fixed2s action-locked defensive stance storing eligible PRE-MITIGATION incoming hostile damage, then PHYSICAL centered shockwave at expiry. Need decide exact Resolve cost, cooldown, physical/magical defensive buff scaling, captured raw-damage-to-shockwave coefficient by rank, maximum storage/shockwave cap (if any), and AoE radius. Later Hold the Line flat PDEF/MDEF aura rank scaling, precise first-unlock/150-level purchase gates and quest/mentor.

**Documentation only: NO Unity combat C#, assets, playtests, builds, branch merges, quests or deployment changed in this round.**

## GUARDIAN-021 — 2026-11-30 Round 20 USER OVERRIDES PROPOSED IRON GUARD COOLDOWN: 60s AT RANK1, MINUS EXACTLY 1s PER PURCHASED RANK

### Exact user directive and scope

In response to the first-playtest Iron Guard concept/table offering a 22s rank1 ->16s rank25 cooldown (plus other suggested Resolve, defensive, stored-raw-damage and AoE values), user replies: **"Longer cooldown! 60sec at rank 1, minus 1 second cooldown per rank"**.

**USER APPROVES THIS SPECIFIC COOLDOWN PROGRESSION and explicitly REJECTS the previously proposed 22s->16s Iron Guard cooldown.** Iron Guard's pre-approved **25 purchased rank maximum** means:

```text
IronGuardCooldownSeconds(r) = 60 - (r - 1) = 61 - r
r is purchased Iron Guard skill rank from 1 through 25.
Rank 1 = 60 sec
Rank 2 = 59 sec
Rank 5 = 56 sec
Rank 10 = 51 sec
Rank 15 = 46 sec
Rank 20 = 41 sec
Rank 25 = 36 sec
```

- **Every additional purchased Iron Guard rank decreases the cooldown by exactly ONE SECOND**, starting at60 seconds for the first purchased rank. This is NOT a cooldown multiplier, not minus1% per rank, not60 seconds at rank0, and not a 60-second minimum. At the maximum rank25, the cooldown is precisely36 seconds. Every one of24 rank increases from rank1 to rank25 reduces by1 second.
- Iron Guard remains the user-approved TierIII Guardian ability concept: **2-second grounded self-defensive stance locking voluntary actions**, storing eligible incoming **PRE-MITIGATION raw hostile damage** during stance, then releasing **PHYSICAL AoE shockwave around Guardian** on completion. The duration2s, nonmagical Physical AoE identity, defender-to-guardian progression and total six-skill budget150 were established previously and are unchanged by this reply.
- IMPORTANT APPROVAL BOUNDARY: The user **changed only cooldown in their reply**. Their response did NOT explicitly approve/reject the other new values from the previous proposal. Keep **Resolve cost20, +500->+5000 flat PDEF and MDEF, 25%->100% of stored raw damage shockwave, 5m shockwave radius, and unconditional storage100%** in the **PROPOSED/PENDING USER CONFIRMATION** category, NOT as locked TierIII numerical mechanics. The existence of premitigation damage storage and Physical AoE release is approved, but exact shockwave damage coefficients, cap, specific stored-packet eligibility, defense scaling/cost/radius remain open. No new damage/DEF numbers are authorized solely from the longer cooldown.
- The previous suggestion to have all scaling values increase every rank was a proposal; only **cooldown -1s per purchased rank** is now numerically approved. Do not silently decide a storage cap or change Bulwark/Challenge/Intercede cooldowns.
- TierII parent Defender Iron Guard (source-based 20 Resolve, 2s stance and its separate cooldown) must remain unchanged; this long cooldown is **Guardian TIERIII ONLY**.
- Guardian other approved caps remain ProvokingStrike30, Intercede20, Challenge20, IronGuard25, Bulwark30 and HoldTheLine25 = 150; one skill point earned at each Guardian class level1..150, precise purchase level gates still pending.

### Next design step, not yet approved

Review the remaining **Iron Guard** first-test proposals now against the newly approved **60s->36s** cooldown. Suggested discussion table, NOT locked: Resolve cost20 flat, +500 PDEF/MDEF at rank1 to+5000 at rank25, fixed2s duration, stores100% of eligible raw incoming packets during stance, Physical 5m AoE shockwave release25%->100% of stored raw damage. Determine whether these values and an unlimited vs limited stored damage cap are acceptable, including damage source/mitigation/proc safeguards, before treating them as finalized. Then decide HoldTheLine25 flat PDEF/MDEF party aura numerical progression and exact skill rank level-gate timetable.

**DOCUMENTATION ONLY. No Unity gameplay code, assets, builds, tests, branch merges, quests or deployment modified.**

## GUARDIAN-022 — 2026-11-30 Round 21 USER APPROVES REMAINING GUARDIAN IRON GUARD FIRST-PLAYTEST NUMBERS

### Latest explicit user approval

Immediately after Guardian Round20 locked Iron Guard's cooldown at **60 seconds at purchased rank1, minus exactly1 second per purchased rank, reaching36 seconds at rank25**, user was presented the full remaining Iron Guard numerical table (**Resolve cost20, flat PDEF+500->+5000, flat MDEF+500->+5000, fixed2-second stance, 25%->100% of stored raw damage as Physical AoE shockwave, 5m radius**, plus explicit **store100% of eligible raw incoming damage**), and was asked whether those remaining values were acceptable. User responds **"Sounds good for now"**. This explicitly accepts the full presented numerical package as **USER-APPROVED FIRST-PLAYTEST VALUES**, tune after real gameplay; no longer treat them as pending proposals. Does not approve a final stored-damage cap, a more complex multiplier, or any unrelated engine mechanics.

### Approved Guardian Iron Guard (25 purchased skill ranks)

| Mechanic | Purchased rank1 | Purchased rank25 (cap) |
| --- | ---: | ---: |
| Resolve cost per activation | **20** | **20** |
| Flat Guardian Physical Defense bonus for the stance | **+500 PDEF** | **+5,000 PDEF** |
| Flat Guardian Magical Defense bonus for the stance | **+500 MDEF** | **+5,000 MDEF** |
| Action-locked defensive stance duration | **2 seconds** | **2 seconds** |
| Raw hostile incoming damage tracked/stored during stance | **100% of eligible PRE-MITIGATION raw damage** | **100% of eligible PRE-MITIGATION raw damage** |
| Released shockwave coefficient | **25% of stored raw damage** | **100% of stored raw damage** |
| PHYSICAL AoE shockwave radius centered on Guardian | **5 meters** | **5 meters** |
| Cooldown | **60 seconds** | **36 seconds** |

**Rank-by-rank first-playtest interpolation**, with `r=1..25` and `t=(r-1)/24`:
- `IronGuardCooldownSeconds(r)=60-(r-1)=61-r` (EXACTLY **-1 second** per skill rank; r1=60, r25=36, as user specifically chose in Round20). Do NOT resurrect rejected22s->16s proposal.
- `IronGuardFlatPhysicalDefense(r)=IronGuardFlatMagicalDefense(r)=500+4500*t`. The increases are flat Defense STAT POINTS, NOT percentage damage reduction or shield HP. Each additional rank adds187.5 flat Defense before any UI rounding; don't prematurely quantize into no-op purchases.
- `IronGuardShockwaveFraction(r)=0.25+0.75*t`. The shockwave coefficient improves by **0.03125** (3.125 percentage points) per extra purchased rank; r25 reaches1.0x of stored total. Damage released on EACH qualifying hostile hit by the AoE is **storedRawTotal*IronGuardShockwaveFraction(r)**, dealt as **PHYSICAL damage** and then processed against EACH enemy's own applicable defenses. This is not a magical reflect, ally retaliation aura, or direct true damage.
- `Duration=2s`, `ResolveCost=20`, `ShockwaveRadius=5m` and `StoredEligibleRawFraction=1.0` at EVERY purchased rank (these fixed values are intentional, not rank-scaling). A successful activation requires20 Resolve under normal resource-spend checks. The stance restrains Guardian voluntary actions for its two seconds, while its defensive bonuses apply over that window.
- **Damage storage semantics:** store the raw eligible incoming hostile damage **pre-mitigation**, before own PDEF/MDEF/Bulwark, Intercede interactions, elemental resistance and barriers/shield absorption as appropriate to the final single-event combat pipeline. Tracking100% of the raw *does NOT itself absorb/prevent 100%* of the incoming damage; Guardian still takes appropriately mitigated damage during the stance. The +PDEF/+MDEF bonuses protect Guardian. Do not double-count the same attack or DoT tick in stored total.
- At stance completion, if any valid stored damage exists, release one **centered 5m Physical AoE shockwave** with total raw damage coefficient applied **per enemy** in range (normal AoE multi-target, not a damage pool divided among victims). Do NOT mistakenly use Guardian's own Defense to reduce enemy damage; victim defenses apply. If stored raw damage is zero, the shockwave has **zero stored-damage-based damage**; no designer-added flat base damage was approved.
- **Example, not a separate approval:** Guardian r25 stores1000 raw incoming damage during its2s stance and retaliates with a centered5m Physical AoE, **1000 raw Physical shockwave damage PER enemy** before each target's mitigation. At r1 same stored amount yields250 raw Physical PER enemy. The stance's own defenses mitigate incoming HP damage but do not lower the raw1000 stored reference.
- **No numerical cap on stored damage has been SELECTED by the user.** Do not quietly impose an arbitrary cap, but also do not state user explicitly signed off "unlimited" storage as a permanent balance promise; record cap as TBD for playtests / boss spike safeguards. Similarly whether every DoT tick qualifies for Iron Guard storage, reflected damage recursion, what happens on lethal hit/CC interrupt, and the precise packet ordering for ally-target Intercede plus stance remain ENGINE EDGE CASES for later review. The approved single-event/no-exploit resource and mitigation rules still apply. The stance does not create free Resolve beyond legitimate incoming-hostile-hit gains; **20 Resolve is SPENT upfront**.
- **Different parent class:** TierII Defender Iron Guard remains original 2s +500 PDEF/MDEF per TierII skill rank and its existing cooldown/cost; its ability DOES NOT acquire Guardian's storage/shockwave or 60-to36s cooldown. No original Defender Unity mechanics changed by this DESIGN-ONLY approval.

### Guardian overview and remaining work

Guardian **six skill rank caps total150**: ProvokingStrike30, Intercede20, Challenge20, IronGuard25, Bulwark30, HoldTheLine25. This round completes the main numeric first-pass Iron Guard role alongside previously approved Provoking Strike, Intercede, Challenge and Bulwark. The remaining major unselected skill scaling is **Hold the Line's 12m ally PDEF+MDEF AURA flat/rank formula**. Its self Resolve-generation multiplier is already approved +3.5% per purchased rank, cap25 =>+87.5% at full rank, and self Intercede incoming gain multiplies with it. Other open details include Provoking Strike physical damage coefficient, exact Challenge ordinary threat, Guardian Lv1..150 skill-rank purchase gates, class attributes, advancement quest/mentor, unique damage packet edge cases, and implementation.

### Next design proposal, NOT YET APPROVED

Agree Guardian Hold the Line's **25-rank flat Physical+Magical Defense bonus to nearby allies in12m aura** (including whether Guardian counts as beneficiary, overlap/stacking and how strong the rank25 aura should become). Keep it flat DEF, distinct from Defender TierII elemental-resistance aura. Only after user signoff on these amounts should a full-rank class balance pass be considered.

**DOCUMENTATION ONLY. No Unity C# gameplay, assets, scenes, unit tests, playtest/builds, branches merges, quests or deployment modified.**

## GUARDIAN-023 — 2026-12-02 Round 22 Hold the Line first-playtest defense progression and universal aura recipient rule

User responds to the proposed +25 flat PDEF/MDEF per rank: **"hmmm, maybe +20 per rank?"**, and explicitly confirms that **"Guardian themselves and nearby allies"** is the universal default rule for all auras, except hostile auras, with individual exceptions possible.

### Hold the Line: first-playtest balance

Use the user's revised **+20 flat Physical Defense AND +20 flat Magical Defense per purchased rank**, rather than the earlier +25 proposal. This is a provisional playtest balance choice, not a permanent guarantee against later tuning.

| Mechanic | Rank 1 | Rank 25 (cap) |
| --- | ---: | ---: |
| Flat Physical Defense to each eligible recipient | +20 | +500 |
| Flat Magical Defense to each eligible recipient | +20 | +500 |
| Radius centered on Guardian | 12m | 12m |
| Personal Resolve generation bonus | +3.5% | +87.5% |

For purchased rank `r=1..25`: aura PDEF bonus = aura MDEF bonus = `20*r` flat stat points; personal Resolve generation multiplier = `1+0.035*r`. Rank0 supplies no purchased-rank benefit. The aura benefits Guardian THEMSELVES and nearby eligible allies. The Resolve generation multiplier is personal to the Guardian who purchased the passive; it is not an allied resource-generation aura. No activation cost or new cooldown is introduced. Guardian retains its previously approved multiplicative self-cast Intercede incoming-damage Resolve interaction, reaching 3x potential incoming gain at both caps before ordinary resource limits.

Retain the existing global strongest-eligible-same-stacking-identity aura rule (see [Stats and Damage](../STATS_AND_DAMAGE.md)); overlapping copies of Guardian Hold the Line are not additive. This is application of the existing global stacking policy, not a newly independent user decision about stacking; the current reply explicitly confirms the recipient rule. Different authored aura identities and explicitly defined exceptions follow existing global rules.

### Global rule, explicitly user confirmed

**All friendly/supportive auras by default affect their caster AND nearby eligible allies. Hostile auras instead affect eligible enemies within their area.** A specifically authored skill may explicitly override the default recipient rule. Do not silently exclude the caster from a friendly aura just because a description says "allies"; do not make a hostile aura damage or debuff its own caster or allies by default. Existing range, target eligibility, stacking identity and documented skill-specific exceptions remain intact. This is a global targeting rule for current and future classes, not just Guardian. See [Stats and Damage: aura targeting](../STATS_AND_DAMAGE.md#aura-targeting-global-default).

Defender retains its distinct 12m all-element resistance aura; Guardian's revised +20 flat dual-defense/rank is not a change to Defender's effect. No existing game code is modified in this design round; implementation should audit existing aura recipient selection against the new explicit global rule while respecting authored exceptions.

### Remaining design

All six Guardian skill caps still total150 (Provoking Strike30, Intercede20, Challenge20, Iron Guard25, Bulwark30, Hold the Line25). Core numeric progressions now exist for all six; remaining work includes Provoking Strike damage coefficients, Challenge ordinary threat, exact level-rank gates, class attributes, advancement and technical edge cases (Iron Guard storage cap among others).

**Documentation only; no Unity code, builds, tests, assets or deployment changes.**

## GUARDIAN-024 — 2026-12-02 Round 23 Provoking Strike damage direction approved; increase flat rank scaling

After the designer proposed raw Physical damage `10+3*(r-1)+(1.5+0.05*(r-1))*STR`, guaranteed hit against valid targets, no critical hits and additional threat, the user replies **"Yes, but I think maybe increase the flat damage per rank"**.

### Approved direction

- Provoking Strike remains the existing **30-rank, single-target Physical sword attack** with on-successful-hit taunt and Resolve generation. Preserve existing cooldown (15s at rank1 to8s at rank30), taunt (1.5s to4s), and base successful-hit Resolve (+5 to+10) progression.
- Rank1 flat damage10 and STR coefficient1.50; each extra purchased rank increases the STR coefficient by0.05, reaching2.95 at rank30. Both flat and attribute damage coefficients must improve with purchased skill rank.
- **Guaranteed hit against a valid target**, i.e. bypass normal hit/evasion accuracy rolls, but do not bypass target validity/range, attack interruption, applicable immunity or other normal execution constraints. Successful shield-absorbed hits still count under the prior approved rule. No taunt or Resolve from an invalid/canceled strike.
- **Cannot critically hit**. Generate additional ordinary threat beyond the damage-derived threat, as well as the existing taunt against susceptible targets. Exact threat coefficient and its rank progression remain OPEN.
- User wants **greater flat damage growth than +3 per extra rank**. Do not retain +3 as final. User has not specified the replacement numeric coefficient yet.

### Revised designer proposal, pending confirmation

Suggest doubling flat growth to **+6 per additional purchased rank** without changing the rank1 damage or STR coefficient progression:

`RawPhysicalDamage(r)=10+6*(r-1)+(1.5+0.05*(r-1))*STR`, for purchased rank r=1..30.

| Rank | Proposed flat damage | Approved STR coefficient |
|---:|---:|---:|
|1|10|1.50|
|10|64|1.95|
|20|124|2.45|
|30|184|2.95|

Old proposed rank30 flat damage97 increases to184 (+87). The exact **+6 per rank is a designer proposal**, NOT user-approved yet. No double-counting weapon/base damage or implicit changes to normal basic attacks. Apply shared damage mitigation after the raw calculation.

All other Guardian mechanics and six skill rank caps totaling150 remain unchanged. Documentation only; no Unity code, builds, tests or deployment changes.

## GUARDIAN-025 — 2026-12-02 Round 24 Provoking Strike +15 flat damage per additional rank approved

User chooses **"i think +15 damage per rank"** in response to Round23's pending flat-growth proposal. This selects **+15 flat raw Physical damage per additional purchased skill rank** instead of the previous +6 designer proposal or original +3. Keep the approved rank1 flat10, STR coefficient1.50 and +0.05 STR coefficient per additional rank.

### Approved first-playtest raw damage formula

For purchased Provoking Strike rank `r=1..30`:

`RawPhysicalDamage(r)=10+15*(r-1)+(1.5+0.05*(r-1))*STR`

| Purchased rank | Flat raw damage | STR coefficient |
|---:|---:|---:|
|1|10|1.50|
|10|145|1.95|
|20|295|2.45|
|30|445|2.95|

Example at STR300, rank30: raw Physical damage = 445 + 2.95*300 = **1330**, before applicable enemy mitigation. This is a first-playtest calculation, not measured runtime DPS.

### Preserve previously approved mechanics

- Single-target Physical sword skill; guaranteed hit on a valid target, cannot crit, additional ordinary threat beyond damage-derived threat.
- Rank1->30 cooldown15s->8s, forced taunt1.5s->4s on susceptible targets, Resolve+5->+10 once on successful hit (including shield absorption). Hold the Line personal Resolve multiplier applies; self-target Intercede incoming-damage-only bonus does not.
- Both flat and attribute damage coefficients increase with each purchased rank. Follow the shared raw damage/mitigation pipeline and avoid double-counting weapon damage.
- Exact additional threat magnitude/progression and Challenge's ordinary threat coefficients remain open. No changes to basic attacks, other skill rank progressions, global aura rules, or all-six caps totaling150.

This supersedes the pending +6 flat-growth suggestion in GUARDIAN-024. User selected the replacement number; no extra approval required for this first-playtest formula. Later tuning through actual playtesting remains possible.

**Documentation only: no Unity source, assets, builds, tests, branch merges or deployment changed.**

## GUARDIAN-026 — 2026-12-02 Round 25 threat proposal and source audit before final approval

User responds **"i thiink yes... but how does threat work in our game?"** to proposed Guardian Provoking Strike damage-derived threat multiplier3x at r1 to6x at r30 and Challenge flat extra threat500 at r1 to2500 at r20. Treat this as favorable but tentative feedback and a request to examine current mechanics before finalizing numeric threat design. No Unity changes authorized.

### Verified committed source (snapshot c5be44320b0fda1086fa9d6e9d01d26252e3f606)

- `Assets/_DiceFree/Scripts/AI/AggroBehaviour.cs` lines24,59–103,110–173: ordinary enemies keep a Dictionary<CombatActor,float> per enemy. Sight/awareness autoacquisition seeds nearest eligible target with1 threat. OnDamaged adds result.applied (actual HP damage) to the attacker's entry, not raw damage. This is not a fully general highest-threat selector: outside the valid-challenger guard, OnDamaged orders the latest eligible attacker; Update retains a current target, and on reacquisition chooses strongest retained pursuit or eligible departed summon owner, otherwise nearest eligible target. A lower-threat attacker can therefore pull a mob simply by damaging it. Active forced challenge protects the challenger; after expiry the challenger can still suppress a new switch when its threat exceeds the incoming attacker's threat. Neither case amounts to continuously selecting the highest eligible threat across the entire table.
- `Assets/_DiceFree/Scripts/Combat/Health.cs` lines80–116: Health.Damaged only fires for applied HP damage >0, after shields/redirectors and actual current-HP clamp. Miss/fully shielded hit gives no normal damage threat through this path; overkill beyond remaining HP does not count. Heal/HealFrom calculate actual restored HP and emit Healed(applied) without healer identity. `PriestSkillCaster.cs` calls HealFrom(actor.Stats,amount). No ordinary healing threat hookup exists in the inspected AggroBehaviour/Health/Priest path. Do not equate this narrow audit with exhaustive proof no bespoke encounter can add healer/support threat.
- `docs/COMBAT.md` lines230–261 documents intended general action-specific threat coefficients, healing threat, optional detailed UI and encounter overrides. The implementation audited here is narrower than that design intent.
- `AggroBehaviour.TryChallenge` lines59–76 sets caster's entry to highest existing threat plus max(1,extraThreat); it does NOT simply add extraThreat to caster's prior entry. It also retains pursuit, passes the delta to an optional encounter-specific IChallengeThreatReceiver, and forces attack target for duration only if receiver permits or enemy is not boss-tagged by default. A valid immune boss challenge can return true and gain ordinary threat without forced targeting.
- `Assets/_DiceFree/Scripts/Combat/DefenderSkillCaster.cs` lines55,271–284: current parent Challenge invokes TryChallenge(actor, ChallengeDuration(rank),35+8*rank). Parent duration=2+.08*(rank-1). Parent Challenge grants10 base Resolve once if at least one target succeeds; the existing TryChallenge boolean includes valid boss targets even without forced targeting. This is current parent source, not a new Guardian boss Resolve signoff.
- `Assets/_DiceFree/Scripts/Application/BriarbackChieftainEncounter.cs` lines25–42,98–107,123–166,227–238: maintains a separate encounter-specific threat table, opts out of forced Challenge and accepts added challenge delta; damage increments by max(1,applied), axe selects highest threat outside melee, while main attack/overhead Smash use current BasicAttack target. Ordinary and encounter threat tables can diverge; audit consistency before assuming a common global boss target selector.
- `CombatActor.cs` lines128–135 and `ThiefSkillCaster.cs` line108: Conceal(.05f) fires ThreatReduced retention .05 and cancels enemy basic attacks targeting concealed actor. AggroBehaviour.ReduceThreat multiplies stored entry by retention; inspected boss receiver handles event too. No passive time-based decay found in AggroBehaviour; tables reset on restoration/return-to-home state clearing/disable, with invalid entries pruned during relevant reacquisition. Bosses may have bespoke lifecycle.

### Recommended design revision, awaiting user confirmation

1. Preserve proposed Provoking Strike total damage-derived threat factor3x->6x, i.e. total=applied HP damage * factor, not ordinary damage threat PLUS another full factor. For r1..30 suggest factor=3+3*(r-1)/29. A max-rank strike applying1000 HP damage generates6000 total damage-derived threat, including normal1000. Whether the forced-taunt portion also catches up to leader and what minimum threat applies to a fully absorbed valid hit remain separate questions; do not silently use TryChallenge and unintentionally double-count or snap the table.
2. Interpret Guardian Challenge's proposed500->2500 as the **lead ABOVE highest existing threat on each affected enemy**, preserving parent taunt catch-up identity, rather than ordinary additive-only flat threat. Suggested margin=500+2000*(r-1)/19, r1..20. Keep previously approved duration2->4, radius5m, cooldown15->10 and +10 base Resolve once on effective cast. Boss forced-target immunity remains; normal threat still applies. This leader-relative interpretation is a new recommendation not explicitly accepted yet.
3. Before Guardian runtime balance, finish a coherent shared threat implementation: all eligible ordinary targeting should obey highest stored threat outside active forced targeting, with encounter-specific overrides respected; healing attribution/coefficients, shield-only hits, support threat, switching thresholds and event order remain design questions. Do not assume the previous 3x/6x and 500/2500 proposal fixes the current target selection gap.

All approved Guardian skill formulas and ranks preserved. Documentation/source audit only. No gameplay changes, tests or balance validation performed.

## 2026-12-02 — Guardian interview paused

User explicitly pauses Guardian after Round 25 to redesign the shared threat system from scratch. Existing approved Guardian skill values are preserved; provisional threat coefficients remain provisional. Continue the [shared threat redesign](../THREAT_SYSTEM_DESIGN.md) before resuming Guardian. No Unity changes.

## 2026-12-07 — Shared threat redesign Round 46 handover

Shared threat design interview consolidated. Use [current implementation specification](../THREAT_SYSTEM_IMPLEMENTATION_SPEC.md) and [acceptance test matrix](../THREAT_SYSTEM_ACCEPTANCE_TESTS.md) for shared rules; [interview history](../THREAT_SYSTEM_DESIGN.md) preserves provenance. Preserve approved class balance, flag missing coefficients, do not change Mana, use phased gates and independent provisional decay toggle. Guardian design may resume at Round25. Documentation only; runtime implementation and validation pending.

## 2026-12-08 — Guardian design resumes at Round25

User explicitly resumes Guardian design following approval of shared threat specification and Codex review. Preserve all prior approved skill numbers and six caps totaling150. Shared rules supersede historical HP-only damage threat and recent-attacker aggro descriptions. Pending discussion (NOT approved): Provoking Strike total damage threat multiplier3x->6x on eligible resolved HP loss plus absorbed damage; numerical taunt catch-up to highest with F=0 and P=0; Challenge numerical taunt flat bonus500->2500 above highest, P=0; valid numerical-only Challenge against a taunt-immune enemy qualifies for the existing +10 Resolve once per cast. Both skills independently generate successful taunt suppression CC threat under shared default0.6 with actual post-Tenacity extension-only accounting. All proposed class coefficients/Resolve immunity qualification remain pending user confirmation; no new balance decisions or Unity changes in this resumption note. Follow shared threat spec and acceptance tests; implementation/validation separate.

## GUARDIAN-027 — 2026-12-08 Round 25 resumed: threat coefficients, Hold the Line revision and taunt cooldown review

**USER APPROVED** Provoking Strike damage threat multiplier1x at every rank (reject earlier3x->6x proposal); numerical taunt matches highest stored threat with F=0 and P=0; Challenge flat numerical bonus500 at rank1 to2500 at rank20, P=0; Challenge generates its existing +10 base Resolve once if numerical threat succeeds against a forced-taunt-immune enemy; both skills follow global taunt suppression CC rules. User requests substantially longer maximum-rank cooldowns for both taunts and revises Hold the Line personal Resolve generation to +50% at rank25, adding personal threat generation scaling to +50% at rank25. British English is the global player-facing spelling standard.

### Threat and resource mechanics
- Provoking Strike retains approved raw damage, guaranteed valid-target hit, noncritical attack, Resolve5->10 on successful hit (including absorption) and base taunt duration1.5->4s. Ordinary damage-derived threat multiplier is1, applied to actual HP loss plus eligible conventional shield/Mana-barrier absorbed damage. Use shared numerical catch-up first (highest stored threat, no flat or percentage bonus), then independent damage and successful suppression CC, atomically. No hidden extra damage threat multiplier.
- Challenge remains non-damaging,5m radius, base taunt2->4s, +10 base Resolve once per effective cast (not per enemy). First-playtest flat numerical catch-up bonus F(r)=500+2000*(r-1)/19 for purchased ranks1..20; P=0. Apply per enemy including valid forced-taunt-immune targets. A successful positive numerical taunt contribution against at least one immune enemy qualifies for existing +10 base Resolve; empty/ineffective casts do not. Preserve Hold the Line personal resource multiplier.
- Both use shared suppression CC weight0.6, actual post-Tenacity duration, cross-caster extension-only accounting, and global forced-taunt replacement/catch-up rules. No special Guardian anti-chain or global diminishing returns rules. See ../THREAT_SYSTEM_IMPLEMENTATION_SPEC.md.

### Hold the Line rank25 revision
- First-playtest interpretation of the user-selected +50% maximums: each purchased rank r=1..25 adds2 percentage points personal Resolve generation and2 percentage points personal generated threat. Both multipliers = 1+0.02*r, rank0=1, rank25=1.5. This supersedes historical +3.5%/rank and +87.5% maximum Resolve bonus. Preserve +20 PDEF and +20 MDEF per rank, 12m friendly aura affecting self and nearby eligible allies, strongest same-identity aura rule.
- Both generation bonuses are personal to Guardian, not ally aura benefits. Resolve applies to existing eligible incoming and tagged skill-generated Resolve; preserve incoming budget/resource cap. Self-Intercede incoming multiplier at max1.6 combines multiplicatively with Hold rank25 1.5 =2.4x incoming gain before caps; previously calculated3x peak is superseded. No direct bonus on resource spend.
- Threat bonus applies to ordinary newly generated qualifying threat categories under shared modifier rules, including damage and successful taunt suppression CC; does NOT multiply numerical taunt catch-up/flat bonus, stored threat, transfers or zero-default protection into nonzero contributions. Passive aura itself does not automatically generate threat. No individual additional defensive-skill threat overrides approved yet.

### Cooldown revision required (exact values pending)
User explicitly requests much longer cooldowns at maximum rank for both taunt skills, concerned about near-continuous suppression of zero-Tenacity bosses. Historical Provoking Strike15->8s and Challenge15->10s endpoints are no longer final tuning for implementation; replace after next user decision. Preserve approved base durations and shared Tenacity. The old max-rank simple long-run upper bound with both skills is4/8+4/10=90% (not guaranteed permanent suppression; finite burst windows and other sources may differ). No global taunt/CC chaining change requested. Proposed next-round values ONLY: Provoking Strike30->20s and Challenge40->30s, smooth decreasing interpolation each purchased rank; exact endpoints await user approval. Rank caps unchanged.

### Global language standard
User explicitly requires **British English (en-GB)** spelling throughout DiceFree's player-facing English text. See root README language convention. Apply to new/revised UI, tooltips, dialogue, quest text, item/skill descriptions and localised English strings; legacy text audit/migration is separate. Preserve proper names and technical identifiers unless explicitly authorised to rename.

**Next:** decide taunt cooldown endpoints, then defensive threat overrides, Iron Guard edge cases, level gates, attributes and advancement. Design documentation only; no Unity code, builds, tests, Mana changes or localisation implementation.

## GUARDIAN-028 — 2026-12-08 Round 26: taunt cooldowns and defensive threat finalised

**USER APPROVED** Provoking Strike cooldown30s at purchased rank1 to20s at rank30; Challenge cooldown40s at purchased rank1 to30s at rank20; preserve both previously approved taunt duration curves. Intercede generates no additional redirection threat, Bulwark generates no additional mitigation threat, Iron Guard shockwave uses normal1x damage threat modified by Hold the Line.

- Provoking Strike cooldown(r)=30-10*(r-1)/29 seconds for purchased rank1..30; base taunt duration(r)=1.5+2.5*(r-1)/29 seconds. Challenge cooldown(r)=40-10*(r-1)/19 seconds for purchased rank1..20; base taunt duration(r)=2+2*(r-1)/19 seconds. Smooth linear interpolation follows the presented proposal and approved endpoints; retain fractional internal values. These cooldowns supersede15->8s and15->10s respectively in all historical Guardian entries; TierII Defender remains unchanged.
- At both maximum ranks and zero Tenacity, the simple sustained suppression upper bound from these two abilities alone is4/20+4/30=1/3 (33.33%). This is a theoretical bound assuming successful, nonoverlapping applications, not measured uptime. No change to global Tenacity, taunt suppression, replacement, numerical catch-up, CC or diminishing returns.
- Intercede and Bulwark retain zero automatic protection-side threat, including redirected damage, prevention, activation or duration; no extra authored threat override. Preserve their existing Resolve and mitigation mechanics.
- Iron Guard shockwave: ordinary eligible resolved damage threat (actual HP loss + eligible conventional shield and Mana-barrier absorbed damage) at skill multiplier1, per affected enemy; Hold the Line personal generated-threat multiplier1+0.02*HoldRank applies as usual. Rank25 Hold yields1.5x total in absence of other modifiers. No additional stance, incoming-damage storage or defence-buff threat; no implicit reflect or taunt. Hold the Line aura itself has zero automatic threat.
- Preserve GUARDIAN-027 numerical taunt parameters, Resolve rules, revised personal Hold the Line +2 percentage points per rank for both Resolve and threat (max50% each), and all six rank caps totalling150. No change to Mana or British English standard.

**Next interview:** Iron Guard storage cap, direct/DoT/redirected damage eligibility, reflected damage safeguards, hostile CC and lethal interruption, then level gates, attributes and advancement. No additional Iron Guard edge-case policy approved by this round. Documentation only; no Unity code, builds, tests or balance validation.


## GUARDIAN-029 — 2026-12-08 Round 27: Iron Guard storage and release edge cases approved

**USER APPROVED:** No stored-damage cap; hostile direct damage and hostile damage-over-time ticks (including pre-existing DoTs) during the stance contribute eligible pre-mitigation raw damage; include the portion redirected to Guardian by Intercede exactly once, not the original ally packet again; exclude reflected damage. Successful hard CC ends the stance and immediately releases the accumulated Physical AoE shockwave. Lethal damage/death during the stance also releases the accumulated shockwave instead of discarding it. Normal expiry still releases after two seconds. No new CC immunity. Preserve rank1..25, cost20 Resolve, +500..+5000 each PDEF/MDEF, 25%..100% release ratio, radius5m, cooldown60..36s, action lock, normal1x outgoing damage threat modified by Hold the Line where eligible, and zero extra protection-side threat. All six Guardian caps still total150; TierII Defender and shared threat/Mana rules unchanged.

**Implementation recommendations, not additional user-approved balance rules:** include the eligible triggering damage packet before terminal release; guard each activation against duplicate release when hard CC, death and expiry coincide; use authoritative causal packet identities and exclude reflection recursively. Resolve exact hard-CC classification using shared status rules. Death-triggered damage must not restore dead actor threat or override shared death/lifecycle eligibility; verify damage attribution and ordering with regression cases. Test uncapped storage under large boss hits, redirected DoT, full mitigation, hard CC, death and coincident terminal events. No gameplay validation claimed. Next: Guardian skill first-unlock levels and exact per-rank gates, starting attributes/growth, advancement mentor/trial. Documentation only.


## GUARDIAN-030 — 2026-12-08 Round 28: first unlocks approved, early-specialisation rank gates designed and audited

**USER APPROVED:** first unlocks Provoking Strike1, Hold the Line2, Challenge3, Bulwark6, Intercede10, Iron Guard12; early-specialisation distribution; one earned skill point at every Guardian class level1..150, no free starting ranks. User requests exact 150 individual gates and mathematical audit. **DESIGNER PROPOSAL produced under that instruction (exact gate integers await explicit sign-off):** maximum eligibility levels65/85/95/110/120/125 respectively. Each rank r uses gate a+floor((r-1)*(b-a)/(N-1)), with a first level, b final level and N cap. Sequential purchase, normal available-point constraint; eligibility never grants free ranks.

| Skill | Cap | First | Last | Exact eligibility levels in rank order |
|---|---:|---:|---:|---|
| Provoking Strike | 30 | 1 | 65 | 1, 3, 5, 7, 9, 12, 14, 16, 18, 20, 23, 25, 27, 29, 31, 34, 36, 38, 40, 42, 45, 47, 49, 51, 53, 56, 58, 60, 62, 65 |
| Hold the Line | 25 | 2 | 85 | 2, 5, 8, 12, 15, 19, 22, 26, 29, 33, 36, 40, 43, 46, 50, 53, 57, 60, 64, 67, 71, 74, 78, 81, 85 |
| Challenge | 20 | 3 | 95 | 3, 7, 12, 17, 22, 27, 32, 36, 41, 46, 51, 56, 61, 65, 70, 75, 80, 85, 90, 95 |
| Bulwark | 30 | 6 | 110 | 6, 9, 13, 16, 20, 23, 27, 31, 34, 38, 41, 45, 49, 52, 56, 59, 63, 66, 70, 74, 77, 81, 84, 88, 92, 95, 99, 102, 106, 110 |
| Intercede | 20 | 10 | 120 | 10, 15, 21, 27, 33, 38, 44, 50, 56, 62, 67, 73, 79, 85, 91, 96, 102, 108, 114, 120 |
| Iron Guard | 25 | 12 | 125 | 12, 16, 21, 26, 30, 35, 40, 44, 49, 54, 59, 63, 68, 73, 77, 82, 87, 92, 96, 101, 106, 110, 115, 120, 125 |

**Mathematical audit PASSED:** 150 entries; all requested first gates match; each skill strictly increases; all gates in1..150; for every integer L=1..150 total eligible rank count >= L, so no forced unspent point on an eligible sequential purchase path. Eligible counts at levels1/10/25/50/65/75/100/125/150 = 1/13/36/78/102/114/137/150/150. All eligible by125, all points only by150. Earlier specialisation trades off other ranks, not extra points. No gameplay validation. Preserve GUARDIAN-029 Iron Guard and prior skill balance. Next: exact schedule sign-off, Guardian attributes/HP and growth, mentor/trial. No Unity changes.


## GUARDIAN-031 — 2026-12-08 Round 29: exact rank gates, attribute emphasis and global resource scaling approved

**USER APPROVED:** all 150 exact individual rank gates in GUARDIAN-030; VIT primary, STR secondary dedicated tank. User explicitly states HP scaling should be global for all classes, as should Mana, Mana regeneration and HP regeneration, with possible deliberately designed exceptions rather than routine per-class coefficients. Shared current baseline: MaxHP=class baseHP+15*VIT, HPRegen/sec=0.1*VIT (always active, including combat), before applicable modifiers; shared implemented Mana baseline documented in MARKSMAN_IMPLEMENTATION_2026-11-25.md: MaxMana=class baseMana+5*INT, ManaRegen/sec=4+0.1*SPR. Preserve class base pools and ordinary gear/passive/buff modifiers; no new exceptions approved; non-Mana resources retain their own mechanics. Audit legacy class HP overrides and authoring paths before any coordinated runtime migration. This supersedes older casual per-class coefficient tuning guidance; do not silently rebalance existing classes. No runtime edits.

**Verified committed actor assets:** Assets/_DiceFree/Settings/Defender/Defender class.asset: VIT/STR/AGI/INT/SPR bases23/17/7/6/8 (sum61), growth3.2/2.15/0.7/0.58/0.85 (sum7.48), baseHP10, basePDEF9/MDEF6, movement5, HP override flags off. Berserker class.asset bases25/34/10/5/7 (sum81), growth3/6/1.2/0.5/0.8 (sum11.5), baseHP10, PDEF/MDEF0, override flags on but coefficients15/.1 match shared baseline. Marksman approved bases19/10/34/9/11 sum83, growth2/.9/6/1/1.2 sum11.1. **DESIGNER PROPOSAL, not approved:** Guardian bases35/25/9/8/10 (sum87), growth5.5/3.5/0.85/0.65/1.0 (sum11.5), baseHP10, inherited basePDEF9/MDEF6, shared HP coefficients, baseline movement5. At L150 before gear/passives VIT854.5 STR546.5 AGI135.65 INT104.85 SPR159, HP12827.5, HPRegen85.45/s; L1 HP535, regen3.5/s. No unique HP multiplier or Mana pool. Exact stats/baseHP/defences await sign-off. Next: approve numeric attributes and design mentor/trial. No Unity changes or tests.


## GUARDIAN-032 — 2026-12-08 Round 30: final Guardian attributes approved

**USER APPROVED first-playtest numeric attributes:** VIT/STR/AGI/INT/SPR at class level1 = 35/25/8/6/9 (total83); per additional class level growth = 6/3/0.80/0.7/1 (total11.5). BaseHP100, basePDEF10, baseMDEF7. Use shared global HP and regeneration formulas (GUARDIAN-031), no Guardian-specific coefficients. Preserve baseline movement5m/s, Resolve rules and all six approved skills and 150 exact rank gates. This supersedes GUARDIAN-031 proposed numeric attributes and base pools/defences, not the global resource policy. New level1 manifestation, no accumulated parent stats added. For class level L, attributes=base+(L-1)*growth before modifiers. L1 bare HP625, HP regen3.5/s; L150 VIT929 STR472 AGI127.2 INT110.3 SPR158 (total1796.5), HP14035, HP regen92.9/s. These are arithmetic projections before gear/passives/buffs, not measured gameplay. No new exception to global HP/Mana rules. Remaining design: mentor, location, advancement quest/trial and associated presentation; implementation and tests pending. No Unity changes.


## GUARDIAN-033 — 2026-12-08 Round 31: advancement concept approved

**USER APPROVED:** The Unbroken Shield (option C), a powerful single boss encounter alongside friendly NPCs that periodically threatens allies and tests tanking/positioning/taunts/defensive cooldown management; mentor named exactly Frederik Shineshield in Anvilreach, World 2; group assistance permitted (not solo-only); at least one protected NPC must survive; friendly damage dealers AND healer support the Defender. Preserve existing Defender level60+ eligibility, parent manifestation and separate level1 Guardian advancement with one earned point and zero purchased ranks. Trial uses existing Defender abilities, not future Guardian abilities. Solo with provided NPCs remains intended; no requirement to recruit another player. Existing world-access and advancement transaction rules remain intact. Exact mentor position, boss identity and mechanics, NPC count/stats/AI, player group size/scaling, quest credit, death/retry/extraction and occupancy handling remain open; do not infer new global rules or implement yet. Preserve GUARDIAN-032 final attributes and all approved skill/rank/threat rules. Documentation only; no Unity changes, builds or tests.


## GUARDIAN-034 — 2026-12-08 Round 32: encounter decisions and interception mechanic

**USER APPROVED:** Boss identity must fit the biome where trial takes place; exact identity not selected. Three friendly NPCs: ranged Physical DPS, ranged Magical DPS, healer (supersedes proposed melee DPS composition). Retain Crushing Sweep, Execution Protocol and Earthshatter concepts; Armour Breaker remains optional/undecided. Add a boss attack selecting the furthest-away target and attacking towards that target; Defender must physically stand between boss and target to intercept. Exact targeting eligibility, telegraph, projectile/line collision, interception eligibility and damage consequences remain open. No automatic requirement for Armour Breaker. Fixed encounter difficulty regardless of assisting player count; bringing friends intentionally helps. Defender death does not itself fail trial: remaining players/NPCs may finish; credit requires candidate to have dealt damage to boss and/or generated threat against it. All participating eligible Defenders with active quest receive credit subject to this contribution condition and successful encounter (at least one friendly NPC survives). No arbitrary target duration; design encounter first, tune through actual playtesting. Preserve Frederik Shineshield, Anvilreach, Defender60+, parent preservation and new Guardian Lv1. Exact encounter numbers, boss model, reset/occupancy and implementation pending.

**Biome reference:** docs/ANVILREACH_AND_BIOMES_2026-11-25.md describes Coppervein Highlands around Anvilreach, oxidised soil, mineral seams, quarry stone and ore workings. Designer suggestion for later discussion: local mineral-armoured creature rather than generic construct, not user-approved.

**Design workflow:** user requests an optional free-text thoughts/comments field at the end of every design questionnaire, included in submitted response. Apply across future DiceFree design rounds.

**Resource correction to investigate:** 2026-12-08 resource discrepancy: user recalls shared ManaRegen/sec changed to 0.4+0.1*SPR. Verified committed ClassResourceProfile.cs at a6603c33a3e1e63e226105f4001adb2d2b1ccb85 still declares ManaBaseRegeneration=4, ManaRegenerationPerSpirit=.1f, ManaPerIntelligence=5; ActorResourceController composes profile regeneration with flat modifiers and strongest aura. User recollection not yet verified in local workspace/other branches; flag for reconciliation, do not claim 0.4 already implemented or silently modify runtime.

Documentation only. No Unity changes or gameplay tests.


## GUARDIAN-035 — 2026-12-08 Round 33: interception mechanics and boss roster approved

**USER APPROVED:** Coppervein Elemental is a suggested working boss concept ONLY, expressly contingent on what suitable assets Codex finds in the existing library. Final creature identity/model must fit the local biome; do not mandate this name, model, or a new asset purchase. Preserve the approved Anvilreach mentor Frederik Shineshield and The Unbroken Shield quest. Interception attack is an instantaneous line, not a physical charge or travelling projectile: select furthest living eligible player or friendly NPC regardless of role (including primary aggro if furthest); track that selected target until release, then resolve the line against the first eligible intersecting combatant only. Any eligible player or friendly NPC can intercept, no Defender/Guardian-only restriction. Explicitly uninterruptible and taunt-ignoring encounter mechanic. Remove Armour Breaker; roster is Crushing Sweep, Execution Protocol, Earthshatter, and interception line attack (final name pending). No forced charge movement. Preserve fixed difficulty, group assistance, three NPC roles, survival and candidate contribution/credit rules from GUARDIAN-034. Exact line width, range, telegraph time, damage, cooldown, obstruction/invalid-target handling and other boss ability values remain unapproved. No arbitrary target fight duration. Asset selection deferred to implementation. Continue detailed mechanics and encounter lifecycle. Include optional free-text comments at the end of each questionnaire. Documentation only; no Unity changes or gameplay tests.


## GUARDIAN-036 — 2026-12-08 Round 34: trial attack values approved

**USER APPROVED first-playtest values:** boss basic attack interval2s, raw damage reference1x. Crushing Sweep: frontal Physical cone90 degrees, reach5m, telegraph1s, cooldown10s, raw2x basic. Execution Protocol: targeted interruptible attack against vulnerable NPC, cast3s, cooldown25s, raw6x basic; retain previously proposed interrupt and successful ordinary taunt suppression interaction. Earthshatter: boss-centred Physical AoE radius6m, telegraph2s, cooldown18s, raw3x basic. Piercing Strike: instantaneous interception line total width2m, telegraph3s, cooldown25s, raw5x basic; preserve GUARDIAN-035 furthest eligible player/NPC selection, tracking until release, first eligible intersecting combatant only, any eligible player/NPC may intercept, explicitly uninterruptible and taunt-ignoring. Boss Tenacity50%; apply shared rules without special global changes. Friendly NPCs attempt to avoid ordinary telegraphed AoEs but rely on players for Execution Protocol/Piercing Strike protection. No Armour Breaker. Boss identity remains contingent on suitable existing assets and biome. Preserve fixed difficulty, group assistance, candidate contribution and survival requirements. No arbitrary encounter duration. Actual boss HP/basic damage/defences, NPC stats, attack damage schools where not established, scheduling, lifecycle and exact targeting edge cases remain open. No Unity changes or gameplay tests.


## GUARDIAN-037 — 2026-12-08 Round 35: trial actor statistics and combat behaviour approved

**USER APPROVED first-playtest tuning:** boss level60, HP50000, basic raw damage350, PDEF150, MDEF150, movement4m/s; preserve Tenacity50%, basic attack interval2s, fixed difficulty regardless of party size, no imposed encounter duration. Derived raw attack reference values: basic350, Crushing Sweep700, Execution Protocol2100, Earthshatter1050, Piercing Strike1750. Preserve GUARDIAN-036 exact geometry, telegraphs, cooldowns and approved interception rules.

| Friendly NPC role | Max HP | PDEF | MDEF | Raw damage/healing per action | Interval seconds |
|---|---:|---:|---:|---:|---:|
| Ranged Physical DPS | 3000 | 60 | 30 | 150 damage | 2 |
| Ranged Magical DPS | 2500 | 30 | 60 | 200 damage | 2 |
| Healer | 2500 | 45 | 45 | 500 healing | 4 |

Healer selects living ally with lowest HP percentage. NPC resources unlimited for this encounter only; no global resource change. Execution Protocol selects a random living friendly NPC, superseding vulnerable/lowest HP preference. Piercing Strike damage school to be decided according to actual chosen creature and suitable assets/animations; do not lock Physical or Magical Metal now. Independent boss ability cooldowns, only one special cast at a time; no simultaneous special cast overlaps or mandatory repeating rotation. Preserve ordinary AoE avoidance for NPCs and their reliance on players for Execution Protocol and Piercing Strike. Theoretical combined uninterrupted NPC raw DPS175, healing125/sec; not measured throughput. Do not silently add an arbitrary duration, new damage coefficients or global mana exceptions. Previously proposed zero passive boss HP regen was not separately confirmed by this submission; clarify if needed, retaining shared reset rules. Remaining design: entry/instance occupancy, player death/retry/extraction, quest credit persistence, invalid-target/obstruction and scheduling edge cases, equipment/presentation/asset selection. All previous approved Guardian class mechanics, stats and rank gates unchanged. Documentation only; no Unity changes or gameplay tests.


## GUARDIAN-038 — 2026-12-08 Round 36: normal dungeon advancement lifecycle approved

**USER APPROVED:** use a normal dungeon, not a bespoke trial instance. Physical quarry entrance near Anvilreach in Coppervein Highlands. User selected manual start but explicitly clarified question2 as normal dungeon waiting room; therefore reuse existing staging/start flow, not a new interact-to-start controller. User selected victory portal but explicitly clarified question6 as normal dungeon reward room and teleport out; use shared private reward choice and standard extraction. No late entry after run begins. All players dead is failure even if NPCs survive; all friendly NPCs dead is failure; individual Defender death does not itself fail while other players can finish. Unlimited retries, no entry cost; full reset on failure. Boss no passive HP regeneration in combat; preserve ordinary full reset. Ordinary boss XP and loot via normal dungeon rules, not separate guaranteed equipment drops. Preserve fixed difficulty, 3 NPCs, at least one NPC surviving at victory, and all eligible active-quest Defender participants with damage and/or threat contribution receive credit, including dead qualifying participants when remaining players win. No arbitrary duration.

**Existing framework reference:** docs/DUNGEONS_AND_DEATH.md defines one live occupancy per stable dungeon ID per hosted session, 60-second staging countdown with test dummy, automatic start at expiry, roster and equipment lock, no late join or class swap, normal reconnect and reset behaviour, private reward choice then exit. docs/WOLF_DUNGEON_REWARDS.md documents shared reward flow: 5% sole rare override, otherwise 75% one normal/25% two distinct normal offers, choose one item or XP/gold alternative. Reuse rather than duplicate. Exact dungeon name, entry eligibility separate from quest eligibility, loot catalog and payouts, death/self-respawn return policy, starter equipment and art remain to decide. No new framework exceptions inferred. Preserve Frederik Shineshield and separate Guardian level1 manifestation; durable successful quest credit before extraction recommended, standard turn-in to mentor. No Unity changes or gameplay tests.


## GUARDIAN-039 — 2026-12-08 Round 37: Forsaken Quarry identity, access and loot catalogue approved

**USER APPROVED:** dungeon name The Forsaken Quarry; accessible to all classes independently of Guardian advancement quest; recommended level60, no enforced minimum level; existing world access rules still apply. All six authored reward items are item level60: Coppervein Bulwark (shield), Quarryforged Blade (one-handed sword), Deepvein Cuirass (chest), Copperheart Pendant (amulet/necklace), Quarrywalkers (feet), Heart of the Highlands (rare ring, sole rare override under normal shared 5% reward flow). Exact stat packages, rarity labels for ordinary offers, equipment eligibility, XP/gold fallback and ordinary boss XP remain open. No player-level scaling. Voluntary self-respawn during combat returns to registered world resurrection point and cannot rejoin the active dungeon; ordinary in-run healer resurrection before self-respawn remains available under shared rules. Individual quest credit for qualifying dead participants who remain in the run preserved; credit/reward treatment for participants voluntarily leaving via self-respawn requires explicit clarification, do not infer new global rules. Guardian quest remains Defender60+ with active quest, contribution and successful clear with >=1 NPC alive; independent dungeon access does not relax class advancement conditions. Preserve all prior approved normal dungeon lifecycle, fixed difficulty, boss/NPC tuning, and asset-dependent boss identity. Existing LOOT_AND_EQUIPMENT.md states exact stat-budget formulas remain open; do not pretend a globally approved level60 budget exists. Next: authored item stats, starter equipment and final handover. Documentation only; no Unity changes or gameplay tests.


## GUARDIAN-040 — 2026-12-08 Round 38: Forsaken Quarry final reward values approved

**USER APPROVED:** all items item level60. Five normal offers Uncommon; Heart of the Highlands Rare and sole 5% reward override. Standard weapon-family compatibility for sword/shield; chest, amulet, feet and ring unrestricted by class.

| Item | Slot | Rarity | Approved bonuses |
|---|---|---|---|
| Coppervein Bulwark | Shield | Uncommon | VIT25, PDEF60, MDEF30 |
| Quarryforged Blade | One-handed sword | Uncommon | STR15, VIT30, basic attack damage35 |
| Deepvein Cuirass | Chest | Uncommon | VIT30, STR10, PDEF40, MDEF15 |
| Copperheart Pendant | Amulet | Uncommon | INT25, SPR25, MDEF30 |
| Quarrywalkers | Feet | Uncommon | AGI20, VIT15, movement speed+5% |
| Heart of the Highlands | Ring | Rare | All five primary attributes15 each, PDEF30, MDEF30, +3% Fire and Metal damage/heal/shield |

User's explicit free-text correction supersedes the earlier ring field: REMOVE flat +3 HP/sec; add +3% increased Metal and Fire damage/heal/shield. **Designer interpretation pending confirmation:** outgoing matching elemental damage, healing and created shield capacity each +3%, no penetration, resistance, incoming healing, element conversion or shield absorption-efficiency change. Follow shared stacking/ordering; verify actual runtime support rather than assert it exists; implement reusable modifier channels if needed once authorised. Boss XP3300; reward-room alternative 3000 XP AND 1000 gold instead of an item; preserve shared normal reward distribution and private reward room. No guaranteed separate equipment drop. Voluntary self-respawn/departure forfeits quest completion and reward room access even if others later win; dead qualifying participants who remain retain eligibility. No changes to earned ordinary boss XP rules. All previous Guardian class and dungeon approvals remain intact. Next starter equipment, class presentation and consolidated implementation handover. No Unity changes or gameplay tests.


## GUARDIAN-041 — 2026-12-08 Round 39: equipment compatibility, presentation and elemental ring interpretation approved

**USER APPROVED:** Codex selects a suitable existing knight model from available assets; retain classic nonmagical sword-and-board Guardian identity. Main-hand one-handed swords only; all ordinary shield families compatible. Inherit Defender's basic attack configuration including shared 1x STR coefficient and ordinary Physical damage, not a bespoke new attack. Heart of the Highlands +3% outgoing matching Fire and Metal damage, healing and created shield capacity interpretation approved; no change to penetration, resistance, incoming healing, element conversion or absorption efficiency. Verify existing shared modifier support and implement reusable channels if needed during authorised implementation, not separate ring-only combat logic.

**Starter equipment decision remains open:** user entered Guardian's Training Sword +20 basic attack damage and Guardian's Training Shield +10 PDEF/+10 MDEF, then explicitly questions whether any starter items are needed because Defender and Guardian share equipment. These values are conditional candidates, not an unconditional grant instruction. Existing CLASS_PROGRESSION.md sections Equipment permission inheritance and Gear reconciliation during advancement require compatible equipment retained, incompatible gear safely reconciled into child inventory/shared bank, atomic failure if necessary, parent snapshot unchanged. Designer recommends no new starter items, preserve compatible equipped gear and ordinary empty-slot behaviour; user confirmation pending. Do not duplicate items beyond existing manifestation ownership semantics or silently introduce universal advancement policy changes. Runtime equipment transaction and compatibility must be validated during implementation; documentation review does not prove current runtime behaviour. Preserve all prior Guardian/Forsaken Quarry decisions. Next: resolve starter grant policy and consolidate final implementation specification with exact approved values and remaining delegated asset/edge-case decisions. Documentation only; no Unity changes or gameplay tests.


## GUARDIAN-042 — 2026-12-08 Round 40: final design sign-off

**USER APPROVED:** no new Guardian starter equipment; retain compatible Defender equipment under existing atomic manifestation reconciliation; cancel proposed training sword/shield and grants. General advancement design principle: grant starter weapons only when advancement introduces incompatible weapon requirements; do not retroactively revoke previously awarded items or change existing classes without separate authorisation. Next Tier III design: Priest first evolution. Guardian design complete for implementation planning, not implemented or playtested. Authoritative consolidated first-playtest specification: docs/GUARDIAN_IMPLEMENTATION_SPEC.md; acceptance checklist: docs/GUARDIAN_ACCEPTANCE_TESTS.md. Remaining asset selection, technical edge cases and actual playtest tuning are explicitly delegated or identified therein. No Unity changes. Continue Priest interview with no presupposed evolution name or mechanics.
