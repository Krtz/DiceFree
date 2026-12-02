# Shared threat system redesign

**Status:** Design interview in progress; Rounds 1–2 approved 2026-12-02. Guardian design is paused at Round 25 until shared threat behavior is designed and repaired. This document governs new threat design; historical class-specific notes are preserved. No gameplay implementation authorized by this round.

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
