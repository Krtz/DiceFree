# Stats, Damage and Resistance

**Implementation checkpoint — 2026-11-26:** Nine requested basic attacks now use **1× their selected main attribute**: Novice, both advanced Novices, Greatblade, Defender, Thief, Mage, Priest and Acolyte. [Current formulas and all 14 level-1 damage ranges](validation/basic-attacks-2026-11-26/README.md). Ranger and Marksman already use 1× AGI. Marksman and the shared Mana formulas were also implemented in the preceding checkpoint; [implementation details](MARKSMAN_IMPLEMENTATION_2026-11-25.md) supersede older pending/design-only statements below.

**2026-11-25 LATEST USER-DIRECTED OFFENSIVE SCALING AND MANA STANDARDIZATION:** The user says **"I want all coefficients to scale with rank in the skill"**, establishing an authored requirement that **damaging skill RAW flat and attribute coefficients evolve with that SKILL'S purchased rank** (for rankable skills) rather than leaving stat coefficient fixed. Example first-test Marksman formula `flat0+flatGain×(r−1) + [AGIcoefficient0+AGIcoefficientGain×(r−1)]×AGI`. This DOES NOT imply basic autoattack stat coefficients scale with skill ranks; basic attack is NOT a ranked skill. **RANGER basic bow RAW should be authored base +1.0×AGI** according to user's new correction (current Unity `Ranger bow basic.asset` is base5+1.05×AGI; required asset change NOT performed here). Marksman proposed BASIC `8+1.0×AGI` is a candidate pending user numeric signoff. Latest Aimed, Power, Arrow Rain proposed explicit dual rank-scaling raw formulas, already-locked effects/crit/defense, approved exact150 skill rank gates and Class Lv1 VIT19/STR10/AGI34/INT9/SPR11 + growth2/.9/6/1/1.2 are in [Marksman Round7](classes/MARKSMAN_TIER3_DESIGN.md). **GLOBAL Mana policy supersedes earlier class-specific proposed Mana PER-INT and regeneration-per-INT/SPR multipliers**, including old standalone Marksman values and (for future harmonization) previously approved Psionic Knight/Mirage Mage resource coefficients: All Mana users must calculate maximum Mana and Mana regeneration under ONE set of common numeric coefficients/formula; class differentiation by **starting/base Mana, INT base, INT growth and item stats** rather than class-specific coefficients. Current Unity shared code `ClassResourceProfile.Maximum/Regeneration` uses common method but PER-CLASS `maximumPerIntelligence`, `maximumPerSpirit`, `baseRegenPerSecond`, `regenPerIntelligence`, `regenPerSpirit` fields with different Ranger/Psion asset values; therefore full global numeric-unification is a **new coordinated implementation/refactor task**, not already true simply because the code path is shared. Exact common Mana coefficients and regeneration constants are NOT supplied by this user message; verify intended standard or propose one explicitly. Do not invent a 'global 5Mana/INT' fact from a single class's withdrawn test proposal. **Marksman skill Mana COSTS remain approved provisionally**, as distinct from max Mana and regeneration: Aimed `18+12r`, Rain `20+15r`, Power `18+13r`, Strafe `10+9r` once per activation; first-test CDs7/22/12/18s. Retain base HP20/+15HP per VIT as Marksman first-test values. Class Mana max/regen old derived Lv150 value1539.4 and regen30.585/s must NOT be quoted as valid after abandoning bespoke profile. Documentation-only, no current Unity change yet.

**2026-11-25 MARKSMAN TIER III ROUND6 LATEST USER-APPROVED ATTRIBUTES (RANGER UNCHANGED):** New Tier III **Marksman Lv1 stats VIT19 STR10 AGI34 INT9 SPR11**, per level **VIT+2.00 STR+0.90 AGI+6.00 INT+1.00 SPR+1.20** (level1 total83, growth total11.10) are user-approved. Actual parent Tier II Ranger actor has Lv1 VIT13/STR8/AGI18/INT7/SPR9 (sum55), per-level +1.5/+0.7/+3.1/+0.8/+1.15 (sum7.25). At Marksman class Lv150 base AGI=928 before Bow Mastery; Bow Mastery20 grants +60AGI, so effective AGI=988 before gear. No carried additive attributes from Ranger Lv60; new Marksman class creates its own Lv1 preserved-parent manifestation. **Approved Marksman unique attack rules:** Bow Mastery +1.5pp crit chance/rank for eligible ranged BASIC and Aimed, 1.6× crit raw multiplier; Aimed guaranteed hit and 1.5s windup, ignores `10%×AimedRank/30` of target PDEF only on that attack; Power Shot cannot crit but guaranteed hits valid geometry-intersected enemies before first wall, 1.5m width, 12–16m range, progressive 80% RAW each later enemy before that target's own mitigation; Arrow Rain six waves over two seconds after 1.5s stationary channel, no skill crit; permanent ranged-damage aura gives +1% BASIC-only ranged attack raw/rank to eligible allies/self, strongest same-name only, radius11–15m following normal bow attack range; Strafe +2%AS/−2%MS per rank for `ceil(1+r/5)` sec, cooldown18s and one Mana payment on activation. **FIRST TEST NUMERIC FORMULAS BELOW ARE ONLY DESIGNER PROPOSALS**, not approved: Marksman bow basic `B=8+1.2AGI` before item modifiers, Aimed RAW `[1.9+.075(r−1)]B+[.25+.016(r−1)]AGI`, Power first RAW `[1.15+.05(r−1)]B+[.1+.008(r−1)]AGI`, Arrow Rain each of six waves `[.4+.022(r−1)]B`, new Mana max `180+5INT+3SPR`, regen/s `4.5+.075INT+.075SPR`, baseHP20 with +15HP per VIT; precise skill Mana/CD test candidates in [Marksman Tier III Round6](classes/MARKSMAN_TIER3_DESIGN.md). **No global Physical attack/crit/resource rule, old Ranger stat or Unity asset modified**. User approves stat direction and authoring/auditing 150 rank gates, not yet the raw formulas or exact gates.

**2026-11-24 Psion Tier III Round22, LATEST EXPLICIT USER APPROVAL (SUPERSEDES older draft statuses):** User approved every value and edge-case proposal in Round21 as **first-playtest implementation targets**. **Knight starting VIT22 STR8 AGI30 INT22 SPR11; growth +2.50/+1.00/+5.00/+2.70/+1.00** (total +12.20); **Mage starting VIT19 STR8 AGI22 INT32 SPR11; growth +2.00/+1.00/+2.70/+5.00/+1.00** (total +11.70). Both Tier III new manifestations begin at Lv1 with their own base/growth, no parent accumulation. HP: Knight base30, Mage base20, both +15 per VIT and +0.1 HP regen per VIT; base move speed5 and base PDEF/MDEF0. Knight Mana max `140+4INT+1.5SPR`, regen/sec `3.5+0.045INT+0.035SPR`; Mage Mana max `160+5.5INT+2SPR`, regen/sec `4+0.070INT+0.055SPR`. **Use Knight's single rank-dependent Magical Void extra RAW packet** `30+17r+[0.4+0.016(r-1)]AGI+[0.1+0.004(r-1)]INT` (old fixed stat coefficients formula only the historical rank1 anchor); ordinary Physical basic is separate and may crit, Magical Void bonus **cannot crit** for initial tests. Basic misses/evasion spend NO empowerment charge/Mana; valid landed shield-absorbed hit spends both; insufficient Mana gives ordinary basic with no bonus, charge remains. Image copied empowerment has independent finite charges and 10–50% effect strength at image rank without draining owner resource or charges. Oldest-active shared pools for mirrored Metal shields; Knight illusion-end haste strongest-only, no posthumous buff; Mage primary echo snapshot at cast, delay0.4s, valid-target retarget and cancellations, secondary clone rules retained. All of these mechanics are **user-approved test values**, NOT final performance-verified balance. [Full Round22 mechanics](classes/PSION_TIER3_EVOLUTIONS_DESIGN.md). Historical text below saying these numeric decisions need sign-off is superseded. No Unity code/assets changed in this docs-only round.

**2026-11-24 LATEST Psion Tier III Round21 base/growth correction and provisional resources:** User expressly changes Tier III per-level growth to **Psionic Knight VIT+2.50 STR+1.00 AGI+5.00 INT+2.70 SPR+1.00** (total **12.20**), and **Mirage Mage VIT+2.00 STR+1.00 AGI+2.70 INT+5.00 SPR+1.00** (total **11.70**). Tier II Psion actual growth is 8.35 total. Earlier Round20 +0.20 STR/SPR, +1.70 Knight INT / Mage AGI and +2.30 Knight VIT are **superseded**, despite the prior prose calling STR/SPR "very low". Starting attributes are still the previous **working candidates**, not separately confirmed: Knight Lv1 **22/8/30/22/11**, Mage **19/8/22/32/11** (VIT/STR/AGI/INT/SPR). New Tier III manifestations use their OWN base/growth from class level1; parent Psion's accumulated stats do not add on top. Approved Knight normal basic `0.6AGI+0.4INT`, Mage `0.6INT+0.4AGI`, future Tier IV specialty coefficients, opt-in Blades Mastery crit and distinct Knight Magical Void bonus channel are unchanged. Designer-proposed **test HP resources**: Knight `baseHp=30`, Mage `baseHp=20`, both `hpPerVitality=15`, `regenPerVitality=0.1`. Designer-proposed **test Mana profiles**: Knight `max=140+4INT+1.5SPR`, `regen/s=3.5+0.045INT+0.035SPR`; Mage `max=160+5.5INT+2SPR`, `regen/s=4+0.070INT+0.055SPR`. Level150 no-gear Mana Knight **2077.2**, Mage **4753.5**, with expensive Round16 rank-dependent spells. These are **NOT user-finalized formulas**; verify live class resource and regen behavior under real gear. 

**Temporary damage formula resolution for a first-playtest Codex implementation:** User earlier approved fixed Knight Magical Void raw `30+17r+0.4AGI+0.1INT`, then explicitly requested that spell DAMAGE ATTRIBUTE COEFFICIENTS scale with purchased rank. The newest designer-provisional candidate is **`30+17r+[0.4+0.016(r−1)]AGI+[0.1+0.004(r−1)]INT`**, exactly matching older formula at rank1, preserving AGI:INT **4:1**, and adding rank scaling. Choose it as the **single current PROVISIONAL implementation target** if testing, NOT stacked with the earlier packet. It is still Magical Void mitigated by Magical Defense with the Knight's separate normally Physical basic attack. No automatic crit on this secondary Magical packet in the current proposed test rule; opt-in physical basic crit remains separate. See [Tier III Round21](classes/PSION_TIER3_EVOLUTIONS_DESIGN.md) for detailed proposed miss, insufficient Mana, clone charge-copy and mirror snapshot behavior, none separately user-finalized. NO Unity or global combat mechanics altered.

**2026-11-24 Psion Tier III stat foundations, latest Round20 (NUMERICAL PROPOSAL AWAITING USER APPROVAL):** Actual Tier II Psion actor asset `Assets/_DiceFree/Settings/Psion/Psion class.asset` has Lv1 primary attributes **VIT12 STR7 AGI14 INT18 SPR10** (sum61); level growth **1.55/0.65/2.10/2.95/1.10** (sum8.35). The user requires BOTH Tier III Psion descendants to have **higher starting stats and higher TOTAL per-level growth** than Psion but **very low STR and SPR growth**, diverging into **AGI-heavy Knight with secondary INT** and **INT-heavy Mage with secondary AGI**. Designer proposes (not yet approved) **Knight Lv1 VIT22 STR8 AGI30 INT22 SPR11; level gains VIT+2.30 STR+0.20 AGI+5.00 INT+1.70 SPR+0.20; 9.40 total growth**. **Mage Lv1 VIT19 STR8 AGI22 INT32 SPR11; level gains VIT+2.00 STR+0.20 AGI+1.70 INT+5.00 SPR+0.20; 9.10 total growth**. Every proposed Lv1 attribute is strictly greater than parent Psion; the primary attributes dominate growth, while STR/SPR intentionally grow less than parent's. Apply class actor standard `base + (classLevel−1)×growth`, not cumulative parent stats, when creating a new Tier III Lv1 manifestation. No change to previously approved **Knight normal basic `0.6AGI+0.4INT`** or **Mage normal basic `0.6INT+0.4AGI`**, and do not silently change unrelated classes' stat system. Tier III max Mana/regeneration formulas remain to design and verify against provisional increased skill-rank Mana costs. Read the exact proposed tables in [Tier III Round20](classes/PSION_TIER3_EVOLUTIONS_DESIGN.md); do not claim numeric approval or edit Unity actor definitions in this design round.

**2026-11-23 Tier III Psionic Knight and Mirage Mage special-case updates (design only):** The Knight's regular basic hit is **Physical**, including its previously approved stat term `0.6AGI+0.4INT` and its Mastery flat Physical Defense bypass. Its *separate* empowered attack add-on is **MAGICAL Void**, mitigated by **Magical Defense** and applicable Void-element resistance rules, and does **not** automatically inherit the physical hit's flat PDEF bypass. Earlier approved raw bonus was `30+17r+0.4AGI+0.1INT`. The user subsequently requested **rank-dependent attribute coefficients** for Tier III damaging skills; a NEW designer-provisional empowerment candidate `30+17r+[0.4+0.016(r-1)]AGI+[0.1+0.004(r-1)]INT` preserves the old raw formula at rank1 while growing stat contributions with purchased skill rank and retaining a 4:1 AGI:INT weight. This is a balance **proposal**, NOT silent replacement of the earlier exact approved raw bonus. Mage's Bolt/Storm/Image-explosion and both Tier III shield pool formulas likewise have **designer-provisional rank-dependent stat coefficients**. See [Psion Tier III Round 16](classes/PSION_TIER3_EVOLUTIONS_DESIGN.md) for current numbers. Their regular class basic stat terms and future Tier IV directions remain unchanged. Original and mirrored **independent Metal shared shield pools use OLDEST ACTIVE eligible pool first** when protecting the same ally. No general crit, physical/magical, armor, defense, resistance or shield system rule has been modified.

## Core attributes

DiceFree uses five primary attributes:

- **Vitality**
- **Strength**
- **Agility**
- **Intelligence**
- **Spirit**

Every class defines its own level-1 base values and per-level growth.

Players do not manually allocate attributes.

Classes may use one or more attributes as attack-scaling primary attributes. Multi-primary formulas are defined per class rather than by a global rule.

Examples can include:
- STR only;
- STR + INT with custom weights;
- highest of STR or AGI;
- highest single primary attribute;
- total of all five attributes for an exceptional class.

## Attribute secondary effects

### Vitality

Primary secondary effects:
- maximum HP;
- **flat HP regeneration**.

Default baseline:

```
Max HP = class base HP + (Vitality × 15 HP) + modifiers
Base HP regeneration = Vitality × 0.1 HP/sec
```

These are **default coefficients**, not immutable universal constants.

Classes may explicitly override their Vitality-to-HP and Vitality-to-regeneration coefficients as part of class identity.

Items, passives, buffs and other effects may also modify the effective coefficients or add independent flat/percentage HP and regeneration.

If no override is authored, use:
- **+15 maximum HP per Vitality**;
- **+0.1 HP/sec per Vitality**.

### Strength

Default secondary effect:
- **1 Strength = +0.2 Physical Defense**.

This is a default coefficient rather than an immutable universal constant.

Classes/items/passives/effects may explicitly modify the Strength-to-Physical-Defense relationship.

Strength should remain a secondary contributor and should not replace class base defense, equipment or defensive passives.

### Agility

Default secondary effects:
- **1 Agility = +0.025% Attack Speed**;
- **1 Agility = +0.01% Movement Speed**.

The Attack Speed coefficient is intentionally tiny so high-Agility classes do not automatically become absurd machineguns.

The coefficient is a default rather than an immutable universal constant. Classes/items/passives/effects may explicitly modify the Agility-to-Attack-Speed relationship.

The Movement Speed coefficient is intentionally tiny so Agility does not automatically let classes permanently outrun encounter design.

### Movement Speed display scale and physical speed

DiceFree uses real-world metric distance conventions:
- **1 Unity world unit = 1 meter**;
- physical locomotion speed is resolved in **meters per second**.

The player-facing **Move Speed** number uses a simple 10:1 presentation scale:
- **10 Move Speed = 1 m/s**;
- **50 Move Speed = 5 m/s**.

Implementation may keep the motor's resolved physical speed internally in m/s while exposing/storing a player-facing Move Speed rating through the 10:1 conversion. Do not confuse a displayed Move Speed of 50 with 50 Unity units/second.

Percentage Movement Speed modifiers apply to the resolved movement speed/rating consistently. For example, +1% Movement Speed increases a 50 Move Speed / 5 m/s baseline to 50.5 displayed Move Speed / 5.05 m/s.

All numeric secondary-stat coefficients in this section are current balance defaults. They are expected to be tunable through playtesting and may change without altering the underlying stat architecture.

Meaningful Attack Speed/Movement Speed increases should primarily come from:
- gear;
- abilities;
- passives;
- temporary effects;
- class identity.

Generic Evasion is not currently committed. **Skill-specific exception (Ranger Tier II design, 2026-10-19; NOT IMPLEMENTED):** Ranger **Evasive Step** explicitly grants **+1 percentage point evasion per purchased Evasive Step rank**, lasting for **3 seconds after a 3–4m cursor-directed leap**, and it applies **ONLY to incoming enemy basic/autoattack hit checks**, not spells/abilities/ground effects, even if those effects use the Physical damage channel. This does NOT imply universal AGI-derived evasion or ordinary baseline dodge for all classes. Ranger Bow Mastery's separate **1.4× crit, 1pp chance/rank on Ranger basic attacks and Aimed Shot only** uses the authored opt-in crit rules later in this document. See [Ranger Tier II design](classes/RANGER_TIER2_DESIGN.md).

### Intelligence

Default secondary effect:
- **1 Intelligence = +0.2 Magical Defense**.

This mirrors Strength -> Physical Defense.

The coefficient is a default rather than an immutable universal constant. Classes/items/passives/effects may explicitly modify the Intelligence-to-Magical-Defense relationship.

Intelligence can additionally interact with class resources where appropriate, but it does **not** universally mean Mana, resource regeneration or maximum resource.

It must still provide useful value to non-Mana classes.

### Spirit

Default secondary effects currently settled:
- **1 Spirit = +0.15% Healing Done**;
- **1 Spirit = +0.075% Healing Received**.

These intentionally use different coefficients.

Both coefficients are balance defaults, not immutable canon. Classes/items/passives/effects may explicitly modify or override them.

Spirit is the default/expected healer attribute, but not every healer must use Spirit as its primary attack attribute and not every tank/damage class must ignore Spirit.

## Class identity beats attribute stereotypes

Attributes provide a common language, not rigid class boxes.

Examples:
- a normal physical tank may favor STR;
- a mage tank may favor INT and use a Mana-shield mechanic;
- a healer may favor SPI;
- another healer may be STR/SPI or INT/SPI;
- secret/hybrid classes can use unusual combinations.

## Skill scaling

Every ability defines its own scaling.

Abilities may scale from:
- one attribute;
- multiple weighted attributes;
- the highest of a set of attributes;
- the highest attribute overall;
- total attributes;
- HP/resource values;
- other class-specific values.

The class's primary attribute is a default identity, not a rule that every skill must use exactly that stat.

An ability may add an explicit flat amount per purchased rank on top of its attribute-scaled contribution. This is authored per skill and is not a universal damage formula; healing abilities may use their own rank-scaled flat healing term. Current prototype values are summarized in the class-specific design pages and remain subject to playtesting.

For attacks, the attribute-scaled contribution is 1% lower at the minimum end than at the maximum end: minimum damage receives 99% of that contribution, while maximum damage receives 100%. Authored min/max spread remains on the attack's base-damage term.

## Tooltip presentation

Normal tooltips should prioritize readability, League-of-Legends style:

```
Deals 245 damage
Costs 40 Mana
Cooldown: 8s
```

Holding a modifier key such as **Shift** should expand the tooltip to show the underlying calculation, coefficients and relevant damage-instance breakdown.

Exact modifier/control remains to be finalized.

## Damage instances

Every damage packet is a separate damage instance.

Each instance independently carries:
- raw amount;
- Physical or Magical channel;
- one element or no element;
- crit eligibility/rules;
- penetration/resistance modifiers;
- trigger/on-hit context.

Mixed attacks therefore resolve as multiple instances.

Example:

```
Flaming sword hit:
- 80 Physical Fire
- 20 Magical Fire
```

A multi-element attack likewise splits into separate instances:

```
- 50 Physical Coffee
- 50 Physical Fire
```

This rule exists for predictable calculations, triggers, debugging and combat logging.

## Physical and Magical Defense

DiceFree has:
- **Physical Defense**
- **Magical Defense**

Both use diminishing-return formulas.

Primary sources:
- class base values;
- equipment;
- abilities/passives;
- temporary effects.

STR/INT can contribute modest amounts but are secondary sources.

Each class defines its own starting Physical Defense and Magical Defense as part of its base stat package.

Physical and Magical Defense use the **same diminishing-return formula family**.

Current balance-default formula:

```
q = (abs(Defense) / 300)^0.7
```

For nonnegative Defense:

```
DamageTakenMultiplier = 1 / (1 + q)
Mitigation = q / (1 + q)
```

For negative Defense, use the same curve symmetrically as vulnerability:

```
DamageTakenMultiplier = 1 + q / (1 + q)
```

Examples:
- +10 Defense -> ~91.5% damage taken (~8.5% mitigation)
- +100 Defense -> ~68.3% damage taken (~31.7% mitigation)
- +300 Defense -> 50% damage taken
- +1000 Defense -> ~30.1% damage taken (~69.9% mitigation)
- -10 Defense -> ~108.5% damage taken
- -100 Defense -> ~131.7% damage taken
- -300 Defense -> 150% damage taken
- extremely negative Defense approaches, but does not exceed, 200% damage taken from Defense alone.

The constants `300` and exponent `0.7` are current balance defaults and may change through playtesting without changing the underlying Defense architecture.

## Elemental resistances

DiceFree retains the element system from DiceBound.

An element is independent from Physical/Magical channel.

Examples:
- Physical Fire;
- Magical Fire;
- Physical Coffee;
- Magical Coffee.

Characters and enemies can have separate resistance values for each element.

### Negative baseline

The current direction is that characters and enemies begin with **negative elemental resistance by default**, rather than neutral 0%.

Default elemental resistance starts at **-10%** for players and enemies unless content/class design explicitly overrides it.

This creates room for:
- resistance-building as meaningful defense;
- resistance auras;
- temporary resistance buffs;
- resistance debuffs;
- monster-specific weaknesses;
- monster-specific strengths;
- elemental party synergies.

### Resistance buffs/debuffs

Examples the system should support:
- +5% all elemental resistance aura to allies;
- +15% Fire resistance to allies;
- -10% Fire resistance to enemies;
- +35% all resistance for 10 seconds;
- boss has high Tech resistance but Coffee weakness.

### Damage calculation

Physical/Magical mitigation and elemental resistance multiply.

Example:

```
100 Physical Coffee damage
50% Physical mitigation
50% Coffee resistance

100 × 0.50 × 0.50 = 25 final damage
```

Negative resistance increases elemental damage.

### Resistance representation

Working preference: elemental resistance is expressed to players as an actual **percentage**, with:
- a normal maximum resistance cap;
- negative values allowed;
- exceptional classes/items/effects capable of raising the normal cap.

Default normal maximum elemental resistance is **75%**.

Elemental resistance is represented directly as a percentage rather than as a hidden rating conversion.

Rules:
- baseline: -10%;
- normal cap: 75%;
- negative resistance is allowed;
- exceptional classes/items/effects may raise the 75% cap;
- there is currently **no hard negative resistance floor**;
- exceptional classes/items/effects may raise the 75% cap;
- if uncapped negative resistance becomes a balance problem later, a floor can be introduced.

## Elemental healing

Healing is simply **Healing**; it does not use Physical/Magical channels.

Healing may optionally have an element.

Elemental healing uses the target's matching elemental resistance in the **opposite gameplay direction from elemental damage**:

- positive resistance reduces matching elemental damage;
- positive resistance increases matching elemental healing;
- negative resistance increases matching elemental damage;
- negative resistance reduces matching elemental healing.

Conceptually:

```
Final elemental heal = Base heal × (1 + target elemental resistance)
```

Examples:
- +50% Fire resistance -> Fire healing × 1.50;
- -20% Fire resistance -> Fire healing × 0.80;
- -100% Fire resistance -> Fire healing × 0;
- below -100% Fire resistance -> matching Fire "healing" becomes damage instead.

This creates support interactions where resistance buffs can simultaneously protect and improve matching healing.

Whether a heal is elemental or non-elemental is defined case by case by that heal/ability.

Non-elemental healing ignores elemental resistance.

Elemental healing uses the full matching resistance value unless a specific ability explicitly says otherwise.

There is intentionally **no clamp at zero**. Extremely negative matching resistance can invert elemental healing into damage.

This is considered valid/cursed design space rather than an error.

## Penetration and resistance modification

The framework must support, case by case:
- **flat Physical Defense penetration**;
- **percentage Physical Defense penetration**;
- **flat Magical Defense penetration**;
- **percentage Magical Defense penetration**;
- flat/percentage elemental resistance penetration where appropriate;
- resistance reduction;
- temporary vulnerability;
- resistance-cap modification.

Different classes/advancements may use different penetration models. An early class might use flat penetration while a later advancement upgrades into percentage penetration.

### Penetration and elemental healing

Exact penetration/healing interaction is intentionally open.

Current design intuition: if an attacker/healer has +10% Fire penetration, a Fire heal might treat the target as having **10 percentage points more Fire resistance** for that heal, effectively making penetration beneficial to matching elemental healing.

This is not yet locked and must be validated for consistency/exploit risk.

Do not assume every class has access to these.

**Thief Tier II BASIC-ONLY critical and Stealth opening exception (2026-10-22; USER-APPROVED DESIGN, NOT IMPLEMENTED):** Thief crit passive grants +1pp normal BASIC critical chance and +1 AGI/rank, eligible critical BASIC attacks use 1.5× RAW damage. Timed self-buff (rank1 1s→rank10 4s, 18s CD,16Mana) guarantees 100% critical chance for eligible **NORMAL BASIC ATTACKS ONLY**, not Envenom, Fan, Poison ticks or Smoke. **Activating the buff does NOT break Stealth**: class-specific concealment-compatible preparation. **Stealth's 1.1×→2× rank-based opening damage multiplier applies when a BASIC attack OR ENVENOM dagger skill stab breaks invisibility**, per newer user correction; this does NOT make Envenom a basic attack for critical permission. Exact Envenom bonus scope (direct skill stab packet only vs follow-on Poison DoT) remains OPEN, with direct-only recommended; do not automatically propagate basic crit to the physical Nature Poison DoT. Fan single non-elemental Physical RAW hit per enemy within4m is `(8+0.45×AGI)×(1+0.06×(FanRank−1))`; NOT a basic hit, no Thief buff crit. See [Thief latest](classes/THIEF_TIER2_DESIGN.md).

**THIEF ROUND 8 FINAL CRIT/STEALTH INTERACTION (2026-10-22; USER-APPROVED, DESIGN ONLY):** Thief guaranteed-basic-crit self-buff can be activated during Stealth **WITHOUT REVEALING**, and its normal 1→4-second duration continues to elapse in real time while hidden; no pausing/extension. It still grants **BASIC NORMAL AUTOATTACK critical hits ONLY (1.5× RAW)**, NOT Envenom or Poison crits. A revealing NORMAL BASIC attempt gets both eligible basic critical behavior (if buff active) and Stealth opening multiplier, but **consumes opener whether attack misses or is fully shield absorbed**. **ENVENOM breaking Stealth gets the opener multiplier only on DIRECT normal-Physical STAB, NOT subsequent Poison-tag PHYSICAL NATURE ticks**; it remains a skill without basic crit permission. At Stealth rank16, raw opener Envenom is4×normalBasicRaw direct pre-mitigation. Non-offensive potion/UI use preserves stealth, while world interaction/looting/NPC talk reveals. These rules supersede earlier direct-only-as-proposal or 'crits reveal' statements. Thief gameplay design complete; NOT implemented. [Thief final spec](classes/THIEF_TIER2_DESIGN.md).

## Critical hits

Crit is not universal by default.

Classes/items/abilities can opt into crit mechanics.

Different effect types can define separate crit eligibility:
- basic attacks;
- abilities;
- DoTs;
- healing;
- summons.

Exact crit formulas remain open.

## Damage-over-time effects

Each DoT tick is its own damage instance.

A tick uses the target's **current** defenses, elemental resistance, penetration/debuff state and other relevant mitigation at the moment that tick resolves.

This means defensive buffs applied after a DoT is already active can reduce later ticks.

## Adaptive-scaling UI

If an ability uses adaptive scaling such as "highest of STR/AGI" or "highest attribute", the expanded tooltip must show which attribute is currently being used and the resulting coefficient/calculation.

## Stat transparency

Character-sheet/stat tooltips should expose what each attribute currently contributes.

Examples:
- current HP gained from Vitality;
- current Physical Defense contribution from Strength;
- current Attack/Move Speed contribution from Agility;
- current Magical Defense contribution from Intelligence;
- current healing bonuses from Spirit.

The normal UI can remain clean, but the underlying numbers should be inspectable.

## Combat telemetry

Build combat resolution so every damage/healing instance can expose debug information such as:
- source;
- target;
- raw value;
- attribute scaling;
- channel;
- element;
- defense mitigation;
- elemental resistance;
- penetration;
- crit/modifiers;
- final value.

A developer combat log/damage-meter framework should exist even if detailed player-facing meters/logs are never shipped.

## Floating combat text

Damage and healing numbers should be visible in combat, with user options to reduce or disable them.

The framework should support aggregation/grouping later if rapid multi-instance attacks become visually noisy, but aggregation behaviour is not yet defined.


## Resolution buckets and ordering

Damage/healing calculations should use explicit resolution stages ("buckets") rather than ad-hoc modifier order.

The exact order is not fully locked yet, but the framework must distinguish at least:

1. **Source construction**
   - base value;
   - skill coefficients;
   - class/resource modifiers;
   - additive/multiplicative source bonuses.
2. **Instance definition**
   - Physical/Magical channel;
   - element;
   - crit eligibility;
   - penetration/reduction tags;
   - special flags.
3. **Target mitigation**
   - Physical/Magical Defense;
   - elemental resistance;
   - shields/absorbs;
   - immunity/invulnerability rules.
4. **Final modifiers**
   - encounter-specific reductions/amplifications;
   - vulnerability windows;
   - minimum/maximum rules if any.
5. **Post-resolution triggers**
   - lifesteal;
   - on-hit;
   - thorns/reflection;
   - proc generation;
   - combat telemetry.

The precise mathematical ordering inside these buckets will be finalized during combat prototyping and must be deterministic/documented.

## Regeneration

### HP regeneration

Vitality provides flat HP regeneration.

Default: **0.1 HP/sec per Vitality** unless class/content explicitly overrides the coefficient.

HP regeneration is **always active**, including in combat.

Classes/items/effects may add:
- increased out-of-combat regeneration;
- delayed regeneration bonuses;
- combat-only regeneration;
- conditional regeneration.

### Resource regeneration

Resource regeneration is entirely resource/class-specific.

A resource may:
- regenerate constantly;
- regenerate only out of combat;
- build through attacks/abilities;
- decay over time;
- refill through class mechanics;
- use no passive regeneration at all.

## Shields and absorbs

The combat framework must support generic and filtered shields.

A shield definition can specify:
- total absorb amount;
- eligible damage channels;
- eligible elements;
- per-channel/per-element efficiency;
- priority/order;
- expiration;
- whether overflow passes through.

Examples:
- 500 generic damage absorb;
- 500 Fire damage absorb;
- 250 absorb against non-Fire damage;
- absorb Magical damage only;
- Mana shield that spends resource instead of HP;
- shield that converts prevented damage into another effect.

Shield behaviour is designed case by case using one common framework.

### Elemental shield absorption efficiency — latest global rule (updated 2026-10-19; Defender Round 1)

**CONFIRMED latest user decision:** an elemental shield can absorb *all ordinary eligible incoming damage*, with better efficiency against its own element. The cost is expressed as **SHIELD HP CONSUMED per 1 point of prevented, post-mitigation damage** (not damage prevented per 1 shield HP):

| Incoming damage element | Shield HP consumed per 1 damage prevented | Damage prevented per 1 shield HP |
| --- | ---: | ---: |
| **Same element as shield** | **0.8** | **1.25** |
| **Different element or untyped ordinary damage** | **1.2** | **0.833333…** |

This **supersedes** the brief 2026-10-19 global rule of 1 shield HP preventing **1.5 matching** / **0.5 nonmatching** damage, which had been recorded before the Defender design interview. It also supersedes even earlier Ice Aegis-only consumption of 0.5 shield HP per matching damage and 1.5 per nonmatching damage. In an implementation, use **0.8/1.2 shield-HP consumption** as the authoritative current global elemental-shield rule, unless a future specifically agreed skill exception applies.

For **100 nominal shield HP**, this shields **125 matching damage** or approximately **83.33 other/untyped damage** (after mitigation). For a mixed-element hit, calculate each eligible packet using its own efficiency and subtract its corresponding shield-HP cost. Never permit fractional rounding to create extra damage prevented, double-charge, or overflow absorption.

**Shield capacity is not the same as damage prevented.** For an eligible hit with post-mitigation damage `D`, matching cost coefficient `c` (0.8 or 1.2) and remaining capacity `C`, `blockedDamage = min(D, C/c)`, `consumedShieldHP = blockedDamage × c`; damage not prevented passes through to HP. Preserve deterministic fractional/rounding behavior.

**Current implementation checkpoint (2026-10-21):** `Health` now applies this 0.8/1.2 consumption rule to elemental temporary shields and keeps generic shields at 1:1. Greatblade's rank-7 mastery shield uses `element.metal`, `100 + 5% maximum HP` capacity and a five-second duration; same-source reapplication replaces/refreshes it. Matching/nonmatching tests are authored in the existing Greatblade Editor harness but remain unrun until Unity is responsive. Pure-damage eligibility has not been given a special exception; the current general behavior treats damage without a matching element as nonmatching.

- **Greatblade Metal finisher shield:** capacity **100 + 5% of Greatblade max HP**, maximum duration **5 seconds**; absorb all eligible ordinary incoming damage under the 0.8/1.2 costs. Recasting via successful Overhead Breaker **replaces/refills** the prior same-effect shield rather than stacking capacities. The Metal label supplies matching-element advantage, not Metal-only filtering.
- **Priest Ice Aegis:** self/ally Ice-element shield using these same current global 0.8/1.2 costs. Grace's Ice damage aura and its shield duration/capacity are separate spell rules.
- **Non-elemental/generic shield:** retains ordinary **1 shield HP : 1 prevented damage** unless explicitly designed otherwise. An item's visual theme is not enough to infer a shield element.
- **Pure Damage:** special-case shield eligibility remains explicitly specified for the individual effect; this global elemental ratio does **not** automatically make every shield block Pure damage. Also respect incoming Defense/resistance mitigation, special-priority shields and overflow from other parts of this document.

**Status: design only.** Not implemented or tested in Unity yet; preserve historical change rationale, not outdated numerical values.

## Overhealing

Default behaviour:
- healing above maximum HP is lost.

Framework hooks should allow classes/items/passives to convert overhealing into:
- shields;
- resources;
- buffs;
- damage;
- other effects.

## Lifesteal and damage-to-healing

Lifesteal / spell-vamp / damage-to-healing effects are framework-level mechanics.

They must support:
- percentage of damage dealt;
- eligible damage types/abilities;
- self-only or ally healing;
- caps;
- reduced coefficients for DoTs/AoE where needed;
- element tags if relevant.

Avoid implementing these as one-off class hacks.

## Reflection / thorns

Reflection/thorns is framework-level.

Reflected damage must carry a special tag/context so it does **not recursively trigger further reflection** unless a specific mechanic intentionally allows it.

Framework should support:
- flat reflected damage;
- percentage reflected damage;
- channel/element restrictions;
- melee-only/ranged-only conditions;
- attacker/defender scaling.

## Immunity and targeting flags

Combat entities need framework-level flags/status support for cases such as:
- Invulnerable;
- Untargetable;
- Physical Immune;
- Magical Immune;
- Element Immune;
- Damage Immune but targetable;
- CC Immune;
- Knockback Immune;
- Root Immune;
- Stun Immune;
- Slow Immune.

These should be data/status driven rather than hard-coded boss exceptions.

## Crowd-control resistance and diminishing returns

The framework must support:
- resistance to individual CC categories;
- class/passive/item bonuses to CC resistance;
- boss-specific CC resistance/immunity;
- diminishing returns for repeated CC chains.

Goal: four stun-heavy classes should not permanently lock a boss simply by alternating stuns.

Exact DR system is not yet decided, but should be able to track categories such as:
- stun;
- root;
- silence;
- slow;
- knockback/knockup;
- fear/charm/confuse;
- other future hard/soft CC types.

Possible future models include:
- duration reduction after repeated applications;
- escalating temporary immunity;
- per-category DR;
- boss break-bars/stagger systems.

These values do not necessarily need to be prominent on the default player stat sheet, but they must exist in the underlying stat/effect framework and be inspectable where relevant.


## Pure damage

The combat framework supports a rare **Pure Damage** channel for exceptional mechanics.

Pure Damage:
- ignores Physical Defense;
- ignores Magical Defense;
- ignores elemental resistance;
- ignores ordinary penetration calculations because there is nothing to penetrate;
- deals its stated amount unless an effect explicitly says it can block/modify Pure Damage.

Example:

```
500 Pure Damage = 500 damage
```

Pure Damage is reserved for special cases and should not become a normal class damage channel.

Whether shields/immunities can absorb Pure Damage is defined explicitly by those shields/statuses.

## Shield resolution order

Shield consumption follows these defaults:

1. explicit shield priority overrides;
2. matching/specific shields before generic shields;
3. among equally eligible generic shields, **oldest applied is consumed first**.

Example:
- a Fire-only shield is consumed before a generic shield against Fire damage;
- a generic shield with an explicit high-priority "explode when broken" rule can override normal ordering;
- two ordinary generic shields resolve first-applied, first-consumed.

Incoming damage is normally mitigated by Defense/resistance **before** shield absorption.

Individual shield mechanics may explicitly override normal behavior.

## Mana/resource shields

Default resource-shield behavior:
- resolve normal damage mitigation first;
- then convert/absorb the remaining eligible damage through the shield's resource rule.

Classes may define exceptions case by case.

## Healing inversion damage

When elemental healing becomes negative because matching resistance is below -100%, the negative result becomes **damage with no Physical/Magical channel**.

It is not automatically Magical or Physical.

This inverted-healing damage uses the original healing element/context and is intended to integrate with the special/pure-like damage framework without pretending it was an ordinary attack.

Exact interaction with shields, immunity flags and Pure Damage rules should be explicit per effect.

## Healing crits

Healing does not crit by default.

If a class, passive, item or effect enables healing crits, eligible elemental and non-elemental heals may crit under that effect's rules.

## Lifesteal resolution

Default lifesteal/damage-to-healing uses:
- **final damage actually dealt after mitigation**;
- capped by **actual HP damage inflicted**, not theoretical overkill.

Example:
- target has 10 HP;
- attack resolves for 10,000 final damage;
- default lifesteal calculation sees 10 actual HP damage.

Effects may explicitly override these defaults.

## Reflection trigger defaults

Reflected/thorns damage does not trigger ordinary lifesteal, on-hit, reflection or attack-proc chains unless an effect explicitly opts in.

This prevents recursive/proc-loop nonsense while preserving room for intentionally stupid builds later.

## Aura targeting (global default)

**2026-12-02 — explicitly user-confirmed universal rule (Guardian Round22):** Friendly/supportive auras affect **the caster themselves AND nearby eligible allies** by default. Hostile auras instead affect **eligible enemies** within their area. A specifically authored skill can explicitly override this default; existing documented exceptions remain valid. A friendly aura description saying "allies" alone does not exclude its caster. Do not default hostile auras to affecting their own caster or allies.

This rule applies across all existing and future classes, not only Guardian. It determines recipients, not aura magnitude, radius, party eligibility, stacking identity, resource gain, or whether distinct effects stack; those retain their authored/global rules. Example: Guardian Hold the Line grants its caster and eligible allies in its 12m aura +20 flat PDEF and +20 flat MDEF per purchased rank (up to +500 each at rank25, provisional first-playtest balance). Its separate Resolve multiplier remains personal. Defender Hold the Line retains its own elemental-resistance effect. Audit recipient selection in implementation without overwriting explicit exceptions. This is a documentation approval, not a claim that every existing runtime aura has already been audited or changed. See [Guardian Round22](classes/GUARDIAN_TIER3_DESIGN.md).

## Aura stacking

Auras/effects with the same stacking identity do **not** normally stack by multiplying copies from several players.

Default:
- strongest eligible aura of the same identity applies.

Individual effects can define different rules if desired.

**Confirmed skill-specific exception in Defender design (2026-10-19; NOT IMPLEMENTED):** multiple Defender **Shield Sweep temporary ally Physical/Magical Defense buffs from DIFFERENT Defenders STACK additively**, while a repeat Shield Sweep from the SAME Defender replaces that Defender's old four-second buff. In contrast, the continuously present **Hold the Line +elemental-resistance aura** continues to use the **strongest same-identity aura, not additive stacking**. Do not conflate different-caster Sweep buff stacking with Hold the Line aura stacking. See [Defender Tier II design](classes/DEFENDER_TIER2_DESIGN.md).

## Dispel strength

Every dispellable effect defines its own dispel interaction.

Framework levels:
- **Weak Dispel**
- **Strong Dispel**
- **Undispellable**

An effect can specify which dispel strength can remove it.

Do not hard-code broad "all poison/all magic" removal categories unless a particular skill deliberately references such a tag.

## Death prevention

Framework must support case-by-case death-prevention effects such as:
- cannot fall below 1 HP for X seconds;
- consume a buff/shield/resource instead of dying;
- self-revive;
- delayed death;
- revive with defined HP/resource;
- conditional death immunity.

These are reusable effect definitions rather than bespoke class code.

## Summon stat behavior

Summon framework must support both:
- **snapshot stats** when summoned;
- **dynamic inheritance** that updates from owner stats while active.

Each summon defines its own model.

Summons have independent threat entries unless explicitly designed otherwise.

## Combat-state membership

Primary combat-state rule:
- an entity is considered **in combat while it has active threat-list membership / is actively engaged or aggroed**.

Combat can propagate through support actions when those actions add threat or link the supporter to an active encounter.

Exact encounter cleanup/grace timing remains an implementation detail.

## Target dummies

Training/test dummies should exist as both dev tools and world objects.

Direction:
- early/start-town dummies have low/simple defenses;
- later towns/areas can offer tougher dummies with higher HP/Defense/resistances or specialized configurations.

Exact player-facing configuration UI is deferred.

## Combat-number presentation

Floating-number color indicates broad result/channel:
- Physical
- Magical
- Pure
- Healing

Elements are communicated primarily with **element icons**, not by assigning a unique floating-text color to every element.

This keeps Coffee/Donut/Math/etc. readable without creating an unusable rainbow.


### Percentage reduction and penetration basis

Percentage Defense reduction and percentage Defense penetration are both calculated from the target's **original positive Defense value for that resolution**, not from the already-reduced remainder.

Multiple percentage reductions are therefore additive against that original value.

Example:

```
Original Defense: 100
50% Defense reduction -> subtract 50
60% Defense reduction -> subtract another 60
Result after percentage reduction: -10 Defense
```

If the target's original Defense is already negative, percentage Defense reduction and percentage Defense penetration do not apply. Negative base Defense is considered an unusual/content-authoring edge case rather than an intended baseline state.

Percentage penetration uses the same original positive Defense basis.

Example:

```
Original Defense: 100
50% reduction -> -50
20% penetration -> -20
10 flat penetration -> -10
Final effective Defense = 20
```

Flat reduction and flat penetration may both push effective Defense below zero.

Within each layer, percentage effects resolve before flat effects, but percentage values always reference the original positive Defense rather than the intermediate Defense remainder.


### Penetration below zero

Defense penetration may push effective Defense below zero.

Example:

```
Target Defense: 5
Flat penetration: 10
Effective Defense: -5
```

Negative effective Defense then uses the normal negative-Defense vulnerability curve.

Penetration is therefore not clamped at zero.


### Defense reduction vs penetration order

Defense reduction resolves before penetration.

Default conceptual order:
1. establish the target's original Defense for this resolution;
2. subtract all percentage Defense reduction, each calculated from original positive Defense;
3. subtract flat Defense reduction;
4. subtract percentage Defense penetration, calculated from original positive Defense;
5. subtract flat Defense penetration;
6. evaluate the resulting positive/negative Defense through the normal mitigation/vulnerability curve.

Flat reduction and penetration may push Defense below zero.

Reduction changes the target state for relevant attackers; penetration remains attacker-specific.


### Internal Defense-reduction order

When an effect has both percentage and flat Physical/Magical Defense reduction, **percentage Defense reduction is applied before flat Defense reduction**.

Percentage reductions do not compound on the intermediate remainder; each references original positive Defense.

The complete default Defense ordering is therefore:

1. establish original Defense;
2. percentage Defense reduction(s), additive from original positive Defense;
3. flat Defense reduction;
4. percentage Defense penetration, from original positive Defense;
5. flat Defense penetration;
6. evaluate final positive/negative Defense through the mitigation/vulnerability curve.


### Underlying Defense reference for percentage reduction/penetration

The percentage-reference Defense used by percentage Defense reduction and percentage Defense penetration is the target's **underlying Defense before temporary positive Defense buffs**.

Example:

```
Underlying Defense: 100
Temporary +50 Defense buff -> current Defense 150
Enemy 20% Defense reduction -> subtract 20, not 30
```

Thus positive Defense buffs improve actual Defense without increasing the amount removed by enemy percentage reduction/penetration.

### Positive Defense buff ordering

When both percentage and flat positive Defense buffs apply, resolve:
1. percentage positive Defense buffs;
2. flat positive Defense buffs.

Example:

```
Underlying Defense: 100
+20% Defense -> 120
+50 flat Defense -> 170 current Defense
```

### Percentage values above 100%

Percentage Defense reduction and percentage Defense penetration are not capped at 100%.

They may exceed 100% and push effective Defense below zero.

Example:

```
Underlying Defense: 100
120% penetration -> subtract 120
Effective Defense before flat modifiers: -20
```


### Percentage Defense buff stacking

Multiple positive percentage Defense buffs stack **additively** against the underlying Defense value.

Example:

```
Underlying Defense: 100
+20% Defense
+30% Defense
= +50% total
= 150 Defense before flat positive Defense buffs
```

### Percentage Defense reduction stacking

Multiple percentage Defense reductions stack **additively** against the underlying positive Defense reference.

Example:

```
Underlying Defense: 100
50% reduction + 60% reduction = 110% total reduction
Subtract 110 Defense
```

Percentage Defense reduction is not capped at 100%.

### Percentage Defense penetration stacking

Multiple percentage Defense penetration sources on the attacker stack **additively** against the same underlying positive Defense reference.

Example:

```
20% penetration + 15% penetration = 35% total penetration
```

Percentage Defense penetration is not capped at 100%.


### Defense reference stability

Temporary negative Defense effects do not rewrite the underlying Defense reference used for percentage calculations.

They modify current/effective Defense only.

Example: if the current underlying reference is 100 Defense, applying a temporary reduction does not cause later percentage effects to calculate from the reduced remainder.

Equipped gear Defense participates in underlying Defense alongside class base and attribute-derived Defense. Membership of other future permanent/passive sources remains open.

### Defense precision

Defense calculations retain fractional values internally.

Example:

```
137 underlying Defense
17% reduction = 23.29 Defense removed
```

Do not round intermediate Defense math for gameplay resolution.

UI may round or format Defense values for readability.


## Critical-hit authorization

Critical hits are **opt-in mechanics**, not a universal baseline stat.

Default rules:
- baseline crit chance is **0%**;
- there is **no universal default crit-damage multiplier**;
- an action/effect can crit only when an explicit source grants crit permission;
- the source granting crit permission also defines the relevant crit chance and crit multiplier/behavior;
- direct damage, periodic damage, healing and other effect categories do **not** gain crit permission merely because of their category;
- DoTs, healing or any other normally non-critting effect may crit when an explicit skill/passive/item/effect grants permission.

Examples of valid authored crit rules include:
- 50% chance to deal 2x damage;
- 12.5% chance to deal 8x damage.

There is currently no assumption that distinct crit-granting sources combine into one global Crit Chance/Crit Damage pair. Exact interaction between multiple simultaneous crit rules remains a separate design question.


### Multiple crit rules

An action may have multiple applicable explicit crit rules.

Default resolution:
1. collect all applicable crit rules;
2. sort them by **crit multiplier from highest to lowest**;
3. roll the highest-multiplier rule first;
4. if it succeeds, use that crit result and stop;
5. if it fails, roll the next rule;
6. continue until one succeeds or all fail.

Example:
- 12.5% chance for 8x;
- 50% chance for 2x.

The 8x rule rolls first. If it succeeds, the 2x rule is not rolled. If it fails, the 2x rule may then roll.

Crit rules are therefore not merged into one combined global crit chance.

Rare authored exceptions may explicitly state that they stack with or multiply another crit result. Such behavior is not default and must be stated by the source.

### Crit-rule modifiers

A gameplay source may explicitly modify another eligible crit rule instead of creating a separate roll.

Examples:
- add percentage points to an existing crit rule's chance;
- modify that rule's multiplier;
- permit a normally ineligible effect category to use a specific crit rule.

These interactions are opt-in and source-specific. No generic crit modifier is assumed unless the source explicitly defines what it modifies.


### Crit modifier ordering and chance cap

Explicit crit-rule modifiers resolve **before** crit rules are ordered for rolling.

After all applicable explicit modifiers are applied:
1. determine each rule's final crit chance;
2. determine each rule's final crit multiplier/behavior;
3. sort ordinary crit rules by final multiplier, highest first;
4. roll in that order until the first success.

Example:
- Rule A: 12.5% at 8x;
- Rule B: 50% at 2x;
- explicit modifier changes Rule B to 10x;
- Rule B now rolls before Rule A.

Ordinary crit chance is clamped to **0-100%** after modifiers.

Chance above 100% has no implicit extra meaning. Any overflow conversion, bonus roll, super-crit behavior or other >100% mechanic must be explicitly authored.

### Crit placement in damage resolution

By default, a successful crit modifies the **raw damage packet before Defense and elemental resistance**.

Example:

```
100 raw damage
2x crit
= 200 raw critical damage
then Defense mitigation
then elemental resistance
```

Rare mechanics may explicitly override this placement, but such behavior must be stated by the source.


### Equal-multiplier crit ordering

Crit rules are primarily ordered by final modified multiplier, highest first.

If multiple ordinary crit rules have the same final multiplier:
1. an explicitly authored crit-rule priority may decide the order;
2. otherwise use a **stable deterministic source-ID order**.

This tie-break does not change the damage multiplier. It exists so provenance/on-crit ownership is deterministic when equal-multiplier rules compete for the first-success result.

### Multi-packet actions

By default, crit resolution is **action-wide**, not packet-by-packet.

For an action containing multiple raw damage packets, resolve the action's applicable crit rule once. If it crits, apply that crit behavior to all eligible raw packets before their separate Defense/resistance resolution.

A mechanic may explicitly opt into per-packet crit resolution instead.

### Critical-hit event scope

By default, a critical action emits **one critical-hit event per action**, not one event per damage packet.

Explicit per-packet crit mechanics may define per-packet critical events when authored to do so.


### Crit modifier restraint and explicit math

Crit-rule modifiers are supported by the design, but they should be used sparingly.

When a source modifies crit chance or crit multiplier, the operation must be explicit rather than relying on ambiguous wording.

Examples of distinct chance operations:
- **+10 percentage points**: 25% -> 35%;
- **+20% of existing chance**: 25% -> 30%.

Examples of distinct multiplier operations:
- **+0.5x multiplier**: 2x -> 2.5x;
- **+50% of existing multiplier**: 2x -> 3x.

There is no assumption that DiceFree needs to use all of these modifier forms in ordinary content. Prefer simple authored crit rules unless a modifier adds meaningful design value.

### Crit provenance

A critical action preserves both:
- the **action/source context** that produced the resolved effect;
- the **winning crit rule/source** that caused the critical result.

Example:
- action: Fireball;
- winning crit source: Ridiculous Hat of Explosions.

These identities remain separate so future systems can distinguish "when this action crits" from "when this item/passive causes a crit".


### Hit resolution before crit

If an action can miss, hit/miss resolution occurs **before** crit resolution.

A missed action:
- does not roll crit rules;
- does not consume crit RNG;
- cannot produce a critical-hit result unless an explicit mechanic says otherwise.

### Critical action vs critical damage dealt

A successful crit roll and actual HP damage are separate facts.

An action may count as having critically hit even if the resulting damage is fully prevented by:
- immunity;
- shields/absorbs;
- another prevention layer.

For trigger purposes, distinguish at least:
- **critical action / critical hit occurred**;
- **critical HP damage dealt**.

Mechanics must state which fact they care about.

### Crit inheritance

Secondary effects/procs do **not** inherit the parent action's critical result by default.

A proc, explosion, DoT application, secondary strike or other child effect resolves its own crit eligibility/rules.

A source may explicitly state that a child effect inherits or copies the parent's crit result; this is an exception, not the default.


### Elemental penetration and healing

Elemental penetration may apply to elemental healing when the authored effect says it does.

For elemental healing, matching elemental penetration acts in the **opposite direction** from damage penetration: it increases the effective matching resistance used by the heal.

Example:

```
Base Fire heal: 100
Target Fire resistance: +50%
Healer Fire penetration affecting healing: +10 percentage points
Effective healing resistance: +60%
Final heal: 160
```

This is contextual behavior, not an excuse for ambiguous wording. An authored effect must make clear whether its penetration affects:
- damage;
- healing;
- both;
- or another explicitly defined context.

A real resistance debuff changes the target's resistance itself and therefore affects both matching elemental damage and matching elemental healing according to their normal formulas.

Negative elemental resistance remains uncapped. Matching elemental healing uses:

```
Healing = Base Healing × (1 + effective matching resistance)
```

Therefore:
- -50% resistance => 50% of base healing;
- -100% resistance => 0 healing;
- below -100% resistance => the result becomes damage.

Example:

```
100 Fire heal against -150% effective Fire resistance
= -50
= 50 Fire-context healing-inversion damage
```


### Resistance overcap and modifier ordering

Elemental resistance keeps its **raw uncapped value** internally.

The normal resistance cap limits the **effective value used for resolution**, not the stored/raw resistance itself.

Example:

```
Raw Fire resistance: 110%
Normal cap: 75%
Effective Fire resistance: 75%
```

If a -20 percentage-point Fire resistance debuff is applied:

```
110% raw - 20% = 90% raw
Effective after 75% cap = 75%
```

Therefore overcapping resistance is meaningful: debuffs and penetration must first remove the excess before effective resistance drops below the cap.

Default resistance resolution:
1. establish raw resistance;
2. apply ordinary resistance bonuses/debuffs additively;
3. apply applicable resistance penetration/reduction to the uncapped raw value;
4. apply the current resistance cap to obtain effective positive resistance;
5. use that effective resistance in damage/healing resolution.

Negative elemental resistance remains uncapped.

### Resistance modifier stacking

Ordinary elemental resistance bonuses and debuffs stack **additively** by default.

Example:

```
+30% Fire resistance
+20% Fire resistance
-15% Fire resistance
= +35% raw Fire resistance
```

Special multiplicative or otherwise unusual stacking requires an explicitly authored mechanic.


### Elemental resistance percentage semantics

Elemental resistance and elemental resistance penetration are percentage-based mechanics.

All authored/player-facing values must therefore be written with an explicit `%` sign.

Examples:
- `+30% Fire Resistance`;
- `-20% Fire Resistance`;
- `15% Fire Resistance Penetration`.

For elemental resistance penetration, the numeric value represents **percentage points removed from matching resistance**, not a multiplicative percentage of the current resistance.

Example:

```
Target Fire Resistance: 50%
Attacker Fire Resistance Penetration: 20%

50% - 20 percentage points = 30%
```

Do not author ambiguous text such as bare "20 Fire penetration" when the mechanic means 20%.

Multiple matching penetration sources stack additively by default.

Example:

```
15% + 10% + 5% Fire Resistance Penetration
= 30% total Fire Resistance Penetration
```

### Resistance-cap increases and resistance above 100%

The normal positive resistance cap is 75%, but explicit mechanics may raise the cap.

Cap increases are percentage-point increases.

Example:

```
Normal Fire Resistance cap: 75%
+10% Fire Resistance Cap
= 85% Fire Resistance cap
```

The framework must permit an explicitly raised elemental resistance cap to exceed 100%, even though normal content should not generally be designed around reaching that state.

When effective matching elemental resistance exceeds 100%, matching elemental damage changes sign and becomes healing.

Default elemental damage resistance factor:

```
ResultMultiplier = 1 - EffectiveResistance
```

Examples:

```
75% resistance  -> 25% of otherwise-resolved matching damage
100% resistance -> 0
105% resistance -> -5%, therefore healing equal to 5% of the matching damage that would have resolved at 0% resistance
```

This is an emergent/highly unusual interaction, not a baseline progression target.

Negative resistance remains uncapped in the opposite direction.


### Damage-inversion healing semantics

When effective elemental resistance above 100% inverts matching elemental damage into HP restoration, that restoration is a distinct **resistance-inversion** result.

Default rules:
- it is **not** multiplied by Healing Received;
- it still counts as the entity being hit by the originating elemental action;
- it does **not** count as taking damage;
- it restores HP;
- it is not automatically treated as an ordinary heal for generic "received a heal" triggers unless an effect explicitly includes resistance-inversion healing;
- ordinary damage shields do not consume capacity because the post-resistance result is not positive damage.

Example:

```
Damage entering resistance step: 100 Fire
Effective Fire resistance: 105%
Result: -5 damage
=> restore 5 HP
```

The 5 HP restoration is not modified by Healing Received.

This preserves the originating action/element context while keeping ordinary damage, healing and resistance-inversion restoration distinct for future trigger logic.


### Mixed elemental packet outcomes

Damage packets resolve independently.

A single action may therefore produce both HP damage and resistance-inversion HP restoration when different packets interact differently with the target's defenses/resistances.

Example:

```
Packet A: Fire, effective Fire resistance 105% -> HP restoration
Packet B: Ice, effective Ice resistance 20% -> HP damage
```

Both outcomes remain part of the same action, but they are recorded separately.

Do not collapse mixed packet outcomes into one net "damage" value for trigger/telemetry purposes.

Track at least:
- actual HP damage dealt;
- actual HP restored by resistance inversion;
- net HP delta may be derived separately for presentation if useful.

If any packet deals actual HP damage, the target counts as having taken damage from the action even if another packet restores HP.

### Resistance-inversion overheal

Resistance-inversion HP restoration is capped by missing HP.

Example:

```
Missing HP: 3
Resistance-inversion restoration: 20
Actual HP restored: 3
Excess: 17 lost
```

Excess resistance-inversion restoration is discarded by default unless an explicit future mechanic converts or uses it.


### Element-per-packet rule and resistance-cap modifiers

A single damage packet has at most **one element**.

If an action deals multiple elemental portions, author them as separate packets.

Example:

```
50 Fire damage
50 Ice damage
```

is represented as:
- one Fire packet;
- one Ice packet.

Do not model this as one packet carrying both Fire and Ice tags.

This keeps resistance, inversion, element-specific triggers and mitigation independently resolvable per packet.

### Resistance-cap modifiers

Resistance-cap modifiers may be:
- global to all elemental resistances;
- specific to one element.

They stack additively in percentage points by default.

Example:

```
Base elemental resistance cap: 75%
+5% All Elemental Resistance Cap
+10% Fire Resistance Cap
= 90% Fire Resistance Cap
= 80% Ice Resistance Cap
```

Explicit effects may also **reduce** resistance cap.

Resistance-cap reduction changes the maximum effective resistance but does not alter raw resistance.

Example:

```
Raw Fire Resistance: 110%
Base Fire Resistance Cap: 75%
-20% Fire Resistance Cap
Final Fire Resistance Cap: 55%
Effective Fire Resistance: 55%
```

Thus these are separate mechanics:
- raw resistance modification;
- resistance penetration;
- resistance-cap modification.

All remain percentage-based and must be written with an explicit `%`.


### Resistance-cap floor and elemental healing cap

The effective elemental Resistance Cap has a default floor of **0%**.

Cap reductions may remove the benefit of positive resistance, but they do not by themselves create elemental vulnerability.

Example:

```
Base Fire Resistance Cap: 75%
-100% Fire Resistance Cap
=> final Fire Resistance Cap: 0%
```

If content wants the target to become vulnerable, it must reduce the target's raw resistance or otherwise explicitly create negative effective resistance.

Elemental healing uses the **same effective resistance cap** as elemental damage.

Example:

```
Raw Fire Resistance: 110%
Fire Resistance Cap: 75%
Effective Fire Resistance for Fire healing: 75%
100 Fire healing -> 175 healing before other healing-specific modifiers
```

If the cap is explicitly raised to 105%, the same raw resistance may resolve at 105% for elemental healing.

Healing penetration still modifies the raw-for-resolution resistance first, then the effective cap is applied.

### Resistance-inversion restoration and death

HP restoration created by >100% elemental resistance cannot resurrect a dead target by default.

A dead target receiving an otherwise healing-producing elemental hit remains dead.

Only an explicitly authored resurrection/death-prevention mechanic may restore a dead target to life.


### Default hit and explicit miss chance

Actions **hit by default** unless an explicit mechanic introduces miss chance.

There is no universal hidden 95% hit chance or baseline accuracy tax.

Assuming targeting, range, line-of-sight and other action-validity requirements succeed, an action with no miss mechanic connects.

### Action-wide miss resolution

Miss resolution is action-wide by default.

For an action containing multiple packets:
- roll miss once for the action;
- if the action misses, all packets miss;
- a missed action does not proceed to crit resolution and consumes no crit RNG.

An explicitly authored mechanic may opt into per-projectile/per-packet hit rolls.

### Miss chance modifier semantics

Explicit miss chance is percentage-based and must be written with an explicit `%`.

Ordinary miss-chance modifiers use additive percentage points by default.

Example:

```
Base miss chance: 25%
+15% miss chance
= 40% miss chance
```

Final ordinary miss chance is clamped to 0-100%.

Example:

```
25% miss chance
-50% miss chance
=> 0%
```

No negative miss chance, overflow conversion or special >100% behavior exists by default. Any exception must be explicitly authored.


## Class form and movement speed

Movement Speed is class-authored/stat-derived gameplay data.

Do not automatically infer movement speed from body shape, species, leg count, renderer dimensions or animation stride.

A Centaur-like form can be fast if its class definition says so; a small form is not automatically faster or slower.

Body footprint/hitbox and movement speed are separate authored properties.


## Spatial hit volume and AoE

Ordinary spatial AoE checks use the actor's authored gameplay hit volume.

If any qualifying portion of that hit volume overlaps the AoE volume, the actor is hit/inside unless that specific effect explicitly defines a different rule.

Do not reduce ordinary AoE eligibility to a center-point-only test, because different class forms may have meaningfully different physical footprints.


## 2026-10-26 — Universal baseline movement speed (newer global decision)

**USER-CONFIRMED OVERRIDE:** All playable classes have **the same unmodified baseline Movement Speed**. Use the documented **50 displayed Move Speed = 5 m/s** default; do not assign class-specific base movement speed advantages/disadvantages. This supersedes older passages suggesting class-authored differences in *baseline* locomotion speed. Class data may still author skill/passive effects, gear permissions and other **modifiers**; AGI-derived bonuses and temporary buffs still affect the final resolved movement speed. Do not infer any speed from character appearance, size or body shape.

**Psion Metal Shield (design only):** the existing elemental shield system applies unchanged: consumes 0.8 shield capacity per post-mitigation Metal damage prevented and 1.2 capacity per other ordinary eligible damage prevented, with standard shield-piercing exceptions. Its distinctive feature is a shared pool among the recipients of a single caster's shield; no custom absorption multiplier. Detailed design: [Psion Tier II](classes/PSION_TIER2_DESIGN.md).

## Psion lineage Tier III/Tier IV class-specific basic-attack scaling (design approved 2026-11-23; NOT implemented)

These **class-specific** basic/autoattack attribute weights do **not** change generic damage rules, any class' base unmodified movement speed, or ability/spell damage formulas. Tier II Psion baseline is `0.45×AGI + 0.45×INT`. For **Tier III Psionic Knight** normal basic hits the approved stat term is **`0.6×AGI + 0.4×INT`**; for **Tier III Mirage Mage**, **`0.6×INT + 0.4×AGI`**. The user's **future Tier IV directions only** are Knight-lineage basics **`0.9×AGI + 0.2×INT`** and Mirage-Mage-lineage basics **`0.9×INT + 0.2×AGI`**. They are not a Tier IV class implementation or permission to alter a Tier III spell's INT scaling.

**Knight Tier III Psionic Blades Mastery:** opt-in basic attack crit chance **+1 percentage point per purchased rank**, rank cap **30**, hence **30% mastery-sourced chance** at max from ordinary 0% baseline before other authored modifications; basic attack crit damage **160% baseline +1 percentage point per rank**, hence **190% at rank30**; **+1 flat Physical Defense penetration/rank** up to **30**. This is a class-specific crit rule, not generic autoattack critical chance. The additional empowered basic-attack bonus is a **separate Void-element RAW damage packet `30+17×EmpowermentRank+0.4AGI+0.1INT`**; whether this packet is Physical or Magical and whether it separately crits remain OPEN. See [approved classes' caps and proposed eligibility gates](classes/PSION_TIER3_EVOLUTIONS_DESIGN.md), Round13. **Design only, not implemented;** don't reuse earlier tentative +0.5pp/rank or +2.5pp/rank crit coefficients for Tier III Knight.

## 2026-11-25 — Marksman Round 8 approved first-playtest damage and unified Mana direction

User approved the **rank-scaled RAW damage formulas** for Marksman Aimed Shot, Power Shot and Arrow Rain exactly as proposed in [Marksman Tier III Design](classes/MARKSMAN_TIER3_DESIGN.md), plus Marksman basic RAW `8+1.0×AGI` before item modifiers. Both **flat and AGI coefficients grow with purchased damaging skill rank**. Power Shot applies compound ×0.8 RAW falloff per subsequent target; Arrow Rain has six waves over2s; Aimed Shot follows eligible normal crit and per-rank PDEF ignore. Numbers are approved **for initial playtesting**, not asserted as final balance or implemented.

User also states **at least +5 maximum Mana per INT** under **one shared Mana formula across all Mana-using classes**, with shared base regen and global regeneration coefficients to be selected/tested. Class-specific starting/base Mana, stats, growth and gear may differ; class-specific Mana/INT and Mana regen coefficients are to be removed in the **same coordinated implementation as Marksman**, with future playtest tuning allowed. Do not claim exact global base regen/SPR numbers are approved when they have not been chosen. Ranger TierII regular basic attack must use `base+1.0×AGI` as previously directed.

## 2026-11-25 — Round 9 Mana finalization for first playtest

**User-approved global formulas** for **ALL Mana-using classes**: `MaxMana = ClassBaseMana + 5×INT`, `ManaRegenPerSecond = 4 + 0.1×SPR`. These replace prior proposals with unspecified global regeneration parameters or class-specific Mana attribute coefficients. Other class-defined starting/base Mana, attribute profiles and item stats still differentiate classes; global values may change after testing. Do not assume the current class assets have already been migrated. Implement/test together with Marksman and Ranger basic-attack coefficient correction, ensuring existing Mana classes remain viable. See [shared combat rules](COMBAT.md) and [Marksman Round 9](classes/MARKSMAN_TIER3_DESIGN.md).


## 2026-11-26 — Global +15 MaxHP per VIT: USER APPROVED across all playable classes

**Authoritative universal player-class progression rule: each point of VIT contributes exactly +15 MAX HP for every playable class.** This is a SHARED HP-per-VIT coefficient, **not per-class configurable balance**. Apply to base VIT, growth-derived VIT and eligible VIT bonuses according to shared stat-resolution rules; class base HP, item-granted flat HP, temporary effects and special summoned-unit mechanics are separate. Unity `CombatTuning.hpPerVitality` and `ActorDefinition.hpPerVitality` default to 15, but `overrideVitalityHp` and `VitalityModifier.hpPerVitalityAdd` allow deviations: **audit playable class assets and modifiers in the implementation round** rather than claiming all live class paths already meet the new policy. The user explicitly adopted this during Berserker Round11; see [Berserker Tier III design](classes/BERSERKER_TIER3_DESIGN.md).

**Berserker TierIII APPROVED Lv1:** VIT25 STR34 AGI10 INT5 SPR7; **growth/level:** +3/+6/+1.2/+0.5/+0.8. Lv1 VIT contributes 375 MaxHP plus separate base components, and Lv150 VIT472 contributes 7,080 MaxHP plus separate components, before equipment. Exact Berserker-specific baseHP remains OPEN. This is a design decision, NOT a gameplay implementation confirmation.


## 2026-11-26 — Berserker Round 12 damage scaling clarification

Berserker follows the **global Physical basic-attack rule: weapon/base term +1×STR**, with no new alternate Berserker basic coefficient. **Rage Breaker is guaranteed hit** on valid targets (range/geometry/target-lifetime validation still apply); fully shield-absorbed successful hits still trigger its established post-use haste. Per user rule, **every purchased offensive skill rank grows BOTH the flat raw-damage term and STR damage coefficient**. The Anger Management missing-HP bonus applies to **all damaging Berserker skills and basic attacks** once through the damage calculation, up to previously agreed +40% at 1% current HP with max rank25.

**NOT YET APPROVED, designer first-playtest skill formula proposals:** Wide Arc `12+4(r−1)+[1.8+0.10(r−1)]STR`, Spin Dash `8+3(r−1)+[1.2+0.08(r−1)]STR`, Rage Breaker `25+8(r−1)+[2.5+0.16(r−1)]STR`. These are pre-mitigation Physical raw formulas for their respective cap ranks 35/30/30, not confirmed Unity gameplay. Preserve global 15 MaxHP per VIT for all playable classes. [Berserker Round12](classes/BERSERKER_TIER3_DESIGN.md).


## 2026-11-26 — Berserker Round 13 APPROVED rank-scaling damage and crit exceptions

Authoritative Berserker first-playtest RAW Physical damage: Wide Arc rank `r≤35`: `12+4(r−1)+[1.8+0.10(r−1)]STR`; Spin Dash `r≤30`: `8+3(r−1)+[1.2+0.08(r−1)]STR`; Rage Breaker `r≤30`: `25+8(r−1)+[2.5+0.16(r−1)]STR`. Each purchased skill rank increases FLAT and STR coefficients. Berserker basic attack is Physical weapon/base damage +1×STR under global basic rules. **Rage Breaker GUARANTEED HITS valid targets and CAN CRIT according to global crit chance/multiplier.** **Wide Arc and Spin Dash CANNOT CRIT** even if crit-enhancing gear/stats are equipped. Skills use shared equipment/item effects without adding weapon base twice. Anger Management low-HP bonus applies once to basic and offensive skill raw damage. This is approved INITIAL TEST design, not confirmed Unity gameplay. [Berserker Round13](classes/BERSERKER_TIER3_DESIGN.md).

## 2026-12-02 — Shared threat redesign Round 2: damage basis approved

User selects actual HP loss PLUS actual post-mitigation damage prevented by eligible shields, with baseline 1:1 threat and ability-specific multipliers: `T=(actualHpLoss+shieldPreventedDamage)*abilityThreatMultiplier`, default multiplier1. Shield-prevented damage is damage absorbed, NOT shield capacity consumed; count once, including fully absorbed valid hits. Ordinary mitigation, misses, invalid/canceled hits and overkill do not count. This supersedes historical HP-loss-only ordinary threat for the planned system; separate CC, taunt, healing and support threat rules remain undecided. Runtime must expose resolved shield absorption even without positive HP loss. See [THREAT-002](THREAT_SYSTEM_DESIGN.md#threat-002--round-2-shield-inclusive-ordinary-damage-threat-2026-12-02). Guardian paused; documentation only, no Mana or Unity changes.

## 2026-12-02 — Shared threat redesign Round 3: hybrid CC scaling direction

User selects hybrid CC threat scaling: enemy maximum HP as the basis, with a caster-level-dependent cap to prevent disproportionate boss threat. Exact HP coefficient, cap function, duration/cap ordering, category weights and immunity/refresh rules remain pending. See [THREAT-003](THREAT_SYSTEM_DESIGN.md). Round 2 damage threat unchanged; Guardian paused. Documentation only.

## 2026-12-02 — Shared threat redesign Round 4: CC scaling coefficients approved

User approves `CCThreat = min(0.0075 * enemyMaxHP, 15 * casterCurrentClassLevel) * effectiveDurationSeconds * ccCategoryWeight`. Free-text revision to **15** supersedes the form's 20; apply cap per second before duration and category weight. At level150 the unweighted ceiling is2250/sec. Category weights, immunity/tenacity, grant timing and overlap remain open. See [THREAT-004](THREAT_SYSTEM_DESIGN.md). Round 2 damage threat unchanged; Guardian paused. Documentation only.

## 2026-12-02 — Shared threat redesign Round 5: CC categories and skill overrides

User approves default CC threat weights: hard CC1.0 (stun/freeze/fear/sleep), action restriction0.6 (silence/disarm), movement restriction0.4 (root/immobilize), soft CC0.2 (slow/blind/attack-speed reduction). **Individual skills must support explicit replacement of the default category weight**, higher or lower; unset inherits default. No individual override value approved yet. Apply resolved weight after the THREAT-004 per-second cap and duration; ordinary damage threat remains separate. Immunity, tenacity, refresh/overlap and grant timing remain open. See [THREAT-005](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 6: CC immunity and actual duration

User approves actual effective CC duration only: duration reductions from Tenacity reduce CC threat proportionally; fully immune/resisted, missed, invalid and cancelled CC gives zero additional CC threat. No minimum floor or immunity coefficient. Preserve `min(0.0075 * enemyMaxHP, 15 * casterCurrentClassLevel) * effectiveDurationSeconds * resolvedCCWeight`, category defaults and explicit skill overrides. Ordinary damage threat remains independent, and taunt-immune boss threat follows separate taunt rules. Grant timing, refresh/overlap and early-removal behavior remain open. See [THREAT-006](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 7: instant CC threat

User approves instant CC threat on successful application using resolved post-Tenacity duration. Credit the eligible contribution immediately, rather than continuously or in a hybrid split; later early removal does not retroactively revoke it. Preserve THREAT-004 through THREAT-006 coefficients, skill overrides and zero CC threat on failed/immune applications. Refresh/extension deduplication and overlapping/multiple-source control remain open. See [THREAT-007](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 8: extension-only CC refresh threat

User approves additional-duration-only CC threat on identical nonstacking effect refreshes **across all casters**. Credit `max(0, effectiveRemainingAfter - effectiveRemainingBefore)` seconds, using actual post-Tenacity status outcome and the applying caster's level/skill weight, immediately to that caster. No duplicate credit for already covered duration; fresh application before=0. This does not change CC stacking mechanics or resolve distinct overlapping effects/strength replacements. See [THREAT-008](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 9: distinct overlapping CC and strength replacements

User approves independent threat for genuinely distinct successfully applied CC effects, even with overlapping duration or the same category. Stronger/weaker magnitudes of the same nonstacking effect share a canonical cross-caster deduplication identity: award only actual additional duration under THREAT-008, with no strength-upgrade bonus. Preserve skill-specific weights, post-Tenacity resolution and separate damage threat. Actual status stacking rules unchanged; instantaneous control and same-effect stacking remain open. See [THREAT-009](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 10: instantaneous CC threat

User approves a uniform 0.5s equivalent threat duration for successful interrupts, knockups, pulls, knockbacks and other forced displacement. Individual skills may replace their default equivalent duration. Formula: `min(0.0075 * enemyMaxHP, 15 * casterCurrentClassLevel) * resolvedEquivalentSeconds`. Equivalent seconds are not actual CC duration. Failed/immune effects earn zero instantaneous threat; ordinary damage threat is independent. Combined effects and causal deduplication remain open. See [THREAT-010](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 11: interrupts yield zero additional threat

User revises THREAT-010: interrupting a cast generates no additional threat by default, whether explicit or incidental. Interrupt equivalent duration0.0s; other approved instantaneous displacement defaults remain0.5s. No exceptional interrupt-specific override is approved; retain general skill override architecture. Ordinary damage and qualifying CC/displacement remain independent of interrupt credit. Combined timed/displacement causal rules remain open. See [THREAT-011](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 12: combined timed CC and displacement

User approves independent threat for genuinely distinct successful timed CC and displacement effects in one action, without duplicate counting. Each resolved effect is credited once; shared movement callbacks/aliases are not extra effects. Interrupts generate zero additional threat. Preserve existing timed CC, displacement equivalents, skill overrides and independent damage threat. Example: 500 damage +450 knockback +1800 stun +0 interrupt =2750 total under the documented level60/150000 HP scenario. See [THREAT-012](THREAT_SYSTEM_DESIGN.md). Next interview: healing threat. Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 13: effective healing threat

User approves `healingThreatTotal = actualHPRestored * 0.5 * resolvedSkillHealingThreatMultiplier`, default multiplier1 with individual skill-specific overrides; overheal generates zero. Divide total evenly among N eligible engaged enemies (N>0), crediting the healer on each table; do not duplicate full threat per enemy. Exact eligibility, AoE/HoT routing and recovery-source exceptions remain open. See [THREAT-013](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 14: range-restricted party-wide healing threat

User approves party-wide engaged enemy eligibility, explicitly restricted by range. Healing can add the healer to an eligible enemy's existing threat table but does not automatically aggro unengaged enemies. Deduplicate and filter the eligible enemy set before evenly dividing the THREAT-013 threat budget. Exact range, reference position, spatial/encounter boundaries and solo/cross-party semantics remain open. See [THREAT-014](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 15: support threat radius and visibility

User approves a global 30m support threat radius measured from either healer or healed recipient, mandatory line of sight, active party engagement, same world and instance, living enemies, excluding resetting enemies. Filter and deduplicate before evenly splitting healing threat. Exact LOS reference/raycast and distance metric remain pending; proposed interpretation is one qualifying endpoint satisfying both distance and LOS. Do not pull idle enemies or change effect/cast/leash ranges. See [THREAT-015](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 16: HP recovery coefficients

User approves effective-HP-restoration threat coefficients: direct/HoT/AoE healing and active self-healing0.50; life steal/life drain0; healing potions0.20; passive HP regeneration and natural out-of-combat recovery0. Individual skill-specific overrides remain supported; coefficients are absolute, not multiplied by another global0.5. Overheal yields zero; apply existing eligible-enemy filters and even distribution. Associated life-drain damage still generates ordinary damage threat independently. AoE routing and HoT attribution remain open. See [THREAT-016](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 17: AoE and HoT routing

User approves independent per-recipient AoE healing threat calculation and distribution, not pooling. Recompute effective healing and eligible enemies (including range and line of sight) on every HoT tick; attribute threat to the original caster. Overlapping eligible enemy sets receive the sum of independently calculated shares. Preserve THREAT-013–016 coefficients and filters; caster death/disconnection/instance-transfer lifecycle remains open. See [THREAT-017](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-02 — Shared threat redesign Round 18: shield application threat

User approves shield threat on successful initial capacity application at coefficient0.25, original caster ownership, individual skill overrides, and zero default threat for self-only shields unless explicitly authored otherwise. No additional application threat on subsequent absorption; unused capacity is included by design. Enemy routing, refresh/replacement, shared pools and self portions of ally-capable shields remain open. Other protection mechanics are not resolved here. See [THREAT-018](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 19: shield routing and self-only ability exemption

User approves reuse of healing support threat distribution for shields: party-wide active engagement, 30m from caster or recipient, mandatory LOS, same world/instance, living and non-resetting enemies, even split per independently shielded recipient, original caster ownership. Evaluate on successful application. Only exclusively self-targeted shield abilities default to zero; an ally-capable shield on its caster (including group shields) uses ordinary25% capacity threat. Individual skill overrides remain supported. Refresh/replacement and shared pool accounting remain open. See [THREAT-019](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 20: shield refreshes and shared pools

User approves additional-capacity-only application threat for identical nonstacking shields across all casters: `max(0, actualRemainingCapacityAfter - actualRemainingCapacityBefore)` times resolved coefficient/multiplier. Distinct successfully applied independently stacking shields earn independent threat. Shared pools generate a single contribution from actual added pool capacity, evenly split among the deduplicated union of eligible enemies across protected recipients; never duplicate capacity per member. Preserve THREAT-018/019 ownership, support routing, self-only exemption and overrides. No changes to shield mechanics. See [THREAT-020](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 21: other protection defaults

User approves zero default protector-side threat for Mana-based absorption, active damage reduction, active defense/resistance increases, damage redirection, invulnerability/immunity and passive mitigation. Explicit skill-specific nonzero overrides must remain supported, with individual triggers, bases and routing defined when designed. Conventional shield threat and ordinary attacker damage threat remain separate and unchanged. No specific skill override approved. See [THREAT-021](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 22: ordinary utility and authored threat

User approves zero automatic threat for ordinary buffs, debuffs, auras, cleanses and dispels, with explicit skill-authored threat contributions independent of damage, healing, shielding and CC. Preserve all previously approved qualifying effects (including CC delivered through debuffs/auras), category overrides and separate taunt/transfer behavior. Explicit additional threat defaults to zero; its trigger, basis and routing must be authored. No individual override value approved. See [THREAT-022](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 23: numerical taunt catch-up

User approves hybrid numerical taunts: let B=max(caster existing threat, highest existing threat on the enemy, including caster); final=max(caster existing threat, B+flatBonus+percentageFraction*B). Both independently authored bonuses apply even while leading. Numerical delta is credited once per valid taunt per enemy, including forced-taunt-immune enemies. Never reduce existing threat. Forced targeting is separate; repeated percentage bonuses can compound. No individual bonus values or forced-target overlap/expiration rules approved. See [THREAT-023](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 24: forced taunt behavior

User approves latest successful forced taunt replacing prior state entirely, ordinary Tenacity reducing duration, no separate taunt Tenacity or global diminishing returns, and normal110%/130% threat evaluation upon expiration using the current taunted target as valid reference. During successful boss taunt, restrict normal offensive behavior to auto attacks on taunter, suppressing ordinary skill use except explicitly taunt-ignoring/hard-scripted mechanics. Preserve independent full numerical taunt contribution against forced-taunt-immune enemies. Existing cast handling, timer behavior, non-boss suppression scope and extra CC threat remain open. See [THREAT-024](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 25: taunt CC behavior

User approves interruption of ordinary ongoing enemy casts unless explicitly uninterruptible or taunt-ignoring, normal cooldown progression, skill suppression for all susceptible enemies, and extra timed action-restriction CC threat at weight0.6. Preserve scripted/taunt-ignoring exceptions. Apply existing post-Tenacity duration and cross-caster nonstacking extension-only CC accounting; valid immune taunts retain numerical catch-up but earn no unsuccessful suppression threat. Interrupt itself still generates zero extra threat. Composite-event ordering remains open. See [THREAT-025](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 26: class threat modifiers

User approves explicit class passives with no hidden inherent class multiplier, multiplicative stacking of independently applicable modifiers, and individually configurable threat categories. Apply to newly generated eligible threat only; do not scale accumulated threat, numerical taunt catch-up or transfers using ordinary multipliers. Preserve category defaults, overrides, deduplication and routing. No individual passive or modifier values approved. See [THREAT-026](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 27: composite resolution

User approves numerical taunt catch-up from the pre-action threat table first, then all independently generated threat contributions. Commit same-action contributions atomically before ordinary targeting reevaluation; delayed effects and periodic ticks resolve independently at actual resolution time. Preserve forced-taunt immunity, CC deduplication and ordinary multiplier separation. See [THREAT-027](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 28: summon ownership

User approves independent threat entries for targetable summons, owner attribution for non-targetable proxies, and individually configurable summon threat multipliers and owner/summon distribution overrides. Owner personal modifiers affect independent summon threat only when explicitly authored. Preserve shared category rules, deduplication and separate existing-threat transfers. Summon disappearance and Psion decoy transfer details remain open. See [THREAT-028](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 29: summon disappearance

User approves removal of accumulated summon threat by default on death, expiration, dismissal and replacement, with individually configurable exceptions. Resolve immediate terminal abilities and their threat before any authored transfer and cleanup. If the current summon target disappears, immediately select the highest-threat valid remaining target subject to encounter-specific mechanics; do not apply challenger thresholds to an invalid target. Preserve independent ownership and separate transfer rules. Decoy-specific return behavior and delayed-source attribution remain open. See [THREAT-029](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 30: decoy transfers

User approves skill-specific rank-scalable transfer fractions, default30m image-centered range and mandatory LOS with skill-specific overrides. Transfer existing caster threat atomically per eligible enemy to the new image, using current remaining caster threat only; never duplicate or redistribute earlier images. Remove all decoy threat upon disappearance after immediate terminal effects; no return to caster. Normal numerical reevaluation, no forced taunt. Specific transfer percentages remain unassigned. See [THREAT-030](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 31: threat reduction and concealment

User approves permanent existing-threat reduction by default: `max(0, T_before*(1-P)-F)`, percentage first then flat; default all enemy tables holding caster threat without range/LOS filters, skill overrides supported. Temporary suppression and concealment eligibility are separate; undetected concealed actors are temporarily invalid targets, not automatically erased from threat tables. Thief's historical95% reduction remains unchanged pending class rebalance; user considers it potentially excessive. See [THREAT-031](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 32: ordinary target selection

User approves collision-boundary melee reach,2m fallback for enemies without melee attacks, strict110%/130% challenger thresholds, highest numerical threat among qualifying challengers, equal-threat ties by closest then stable entity ID, and no threshold protection for invalid targets. Interpret auto-attack-range suggestion as effective melee basic attack reach for melee enemies; ranged-only auto-attack range versus approved2m fallback remains open for clarification. See [THREAT-032](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 33: attack reach and reevaluation

User approves effective enemy auto-attack reach for all enemies, including ranged attacks, measured between collision boundaries; strict110% within and130% outside;2m fallback only when no auto-attack range exists. Supersedes earlier melee-only classification. Hybrid immediate reevaluation after relevant resolved events and staggered500ms periodic spatial/validity checks for active enemies. Preserve atomic resolution, ordinary candidate ranking and invalid-target rules. See [THREAT-033](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 34: targeting priority

User approves absolute validity > hard-scripted overrides > conditional validity > forced taunts > ordinary fixates > numerical threat. Individual ability targets do not themselves alter primary aggro. Taunt timers continue through higher-priority scripted overrides; resume only if still active and valid. Invalid taunt source immediately terminates forced taunt; subsequent range/LOS alone do not, subject to validity and leash rules. Preserve numerical threat accounting and explicit scripted exceptions. See [THREAT-034](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 35: threat lifecycle

User approves complete threat removal on player death (resurrection starts at zero), preservation during temporary invalidity except explicit reduction, removal on instance departure/permanent despawn, and full threat/targeting override cleanup on genuine enemy encounter reset. No universal continuous decay; user requests consideration of deliberate disengagement/inactivity-based decay after roughly15s, with exact conditions and rate still OPEN. See [THREAT-035](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 36: Threat Disengagement (provisional)

User approves first-playtest conditional inactivity decay:15s per-actor/per-enemy grace,3% of remaining threat per second thereafter, no distance/LOS requirement, current aggro target eligible, timer resets on positive generated threat credited to that actor against that enemy only. Movement/incoming damage do not reset; common defaults with explicit class modifiers supported. **Playtest review required:** no-distance option is provisional; consider outside attack range, outside range or LOS, broader redesign, retuning or removal if the mechanic proves unnecessary or harmful. See [THREAT-036](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 37: initial engagement

User approves1 initial proximity threat to closest valid detected actor only (stable entity ID tie-break), valid hostile initiation outside detection radius, separate party engagement and individual numerical threat, and retention of zero-threat entries while participating. Friendly healing/shielding/buffs cannot pull unrelated idle enemies. Preserve existing category and atomic accounting rules. Zero-only targeting, social aggro and leashing remain open. See [THREAT-037](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 38: leash and no-target grace

User approves entirely enemy-specific leash definitions, valid in-boundary alternative target selection before reset when current target escapes,15s no-valid-target grace while potentially eligible participants remain (all dead/permanently departed permits immediate reset), and valid zero-threat candidates when no valid positive-threat candidates remain. Preserve existing genuine-reset threat cleanup. Bundled evade immunity, HP restoration and return-to-idle behavior explicitly NOT approved; decide separately. See [THREAT-038](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 39: reset profiles

User approves reusable configurable profiles with individual overrides. Ordinary enemies receive damage and CC during reset, regenerate1% maximum HP per second gradually, and may be reengaged by any valid hostile action. Instanced bosses default to full damage/CC immunity, no new threat, immediate full HP restoration and no reengagement until reset completes. Preserve genuine-reset threat cleanup and enemy-specific leash constraints; fresh engagement does not restore cleared threat. Exact reengagement boundary and stale delayed-effect handling remain open. See [THREAT-039](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 40: social aggro

User approves independent aggro by default, configurable linked groups and active recruitment abilities. Newly recruited idle enemies start fresh with1 threat on the recruiting enemy's current valid target; no inherited threat totals or automatic recursive recruitment. Recruits may subsequently use their own recruitment abilities. Linked enemies retain independent threat tables unless explicitly overridden. Recruitment radius/types/cap/LOS configurable; preserve Wolf Howl25m/up to2/35s/hard-CC interrupt. See [THREAT-040](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 41: delayed-effect attribution

User approves existing applied effects continuing after death by default with skill-specific overrides, discarding dead/departed-source threat, and fresh threat from subsequent valid surviving-effect resolutions after resurrection. Summon survival is skill-specific; surviving targetable summons retain independent threat. Ordinary reset profiles allow valid delayed effects to freshly engage; instanced boss resets invalidate old encounter effects. No banking/restoration of cleared threat. See [THREAT-041](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 42: universal threat UI

User approves independently toggleable integrated nameplate threat color/state indicators, warning80%/danger95% of applicable switching threshold, separate actual aggro and forced-taunt states, one universal display mode (no tank-specific mode), selected enemy frame showing current aggro target/personal pressure, movable/resizable/hideable detailed meter hidden by default, exact threat available to all players, and Threat Disengagement status only in detailed meter. See [THREAT-042](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 43: spatial support and live modifiers

User approves support eligibility through source OR recipient, with both distance and LOS satisfied by the same endpoint, collision-boundary distance, dedicated world-geometry LOS mask (actors/decorations do not block by default), live threat modifiers at each delayed-effect resolution, and recipient-based routing when original caster is distant but eligible. Preserve30m radius, deduplication, per-recipient splitting, source attribution and existing combat snapshot rules. See [THREAT-043](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 44: deterministic accounting

User approves deterministic authoritative server resolution sequence,64-bit double threat precision with display-only rounding, decay-only zero cutoff strictly below0.01, existing transfer participant timers preserved/new recipient timer initialized fresh, and explicit aggro/taunt/untargetable/unstable/scripted/resetting UI states. Preserve atomic same-action resolution, zero-entry retention, strict thresholds and provisional decay review. See [THREAT-044](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 45: engagement and barrier edge cases

User approves1 engagement threat on valid zero-contribution hostile attempts against idle enemies (miss/evade/immunity), no-entry engaged party fallback after valid positive/zero entries with1 seed, recruitment fallback highest valid threat then closest valid participant or no engagement, restoration of valid pre-scripted-fixate ordinary reference, and actual Mana-barrier absorbed damage included in attacker threat. Preserve existing Mana formulas and zero automatic protection-caster threat. See [THREAT-045](THREAT_SYSTEM_DESIGN.md). Guardian paused; documentation only.

## 2026-12-07 — Shared threat redesign Round 46 handover

Shared threat design interview consolidated. Use [current implementation specification](THREAT_SYSTEM_IMPLEMENTATION_SPEC.md) and [acceptance test matrix](THREAT_SYSTEM_ACCEPTANCE_TESTS.md) for shared rules; [interview history](THREAT_SYSTEM_DESIGN.md) preserves provenance. Preserve approved class balance, flag missing coefficients, do not change Mana, use phased gates and independent provisional decay toggle. Guardian design may resume at Round25. Documentation only; runtime implementation and validation pending.


## 2026-12-08 — Global HP and regeneration standard (Guardian Round29)

all 150 exact individual rank gates in GUARDIAN-030; VIT primary, STR secondary dedicated tank. User explicitly states HP scaling should be global for all classes, as should Mana, Mana regeneration and HP regeneration, with possible deliberately designed exceptions rather than routine per-class coefficients. Shared current baseline: MaxHP=class baseHP+15*VIT, HPRegen/sec=0.1*VIT (always active, including combat), before applicable modifiers; shared implemented Mana baseline documented in MARKSMAN_IMPLEMENTATION_2026-11-25.md: MaxMana=class baseMana+5*INT, ManaRegen/sec=4+0.1*SPR. Preserve class base pools and ordinary gear/passive/buff modifiers; no new exceptions approved; non-Mana resources retain their own mechanics. Audit legacy class HP overrides and authoring paths before any coordinated runtime migration. This supersedes older casual per-class coefficient tuning guidance; do not silently rebalance existing classes. No runtime edits. See [Guardian Round29](classes/GUARDIAN_TIER3_DESIGN.md).


## 2026-12-08 resource discrepancy: user recalls shared ManaRegen/sec changed to 0.4+0.1*SPR. Verified committed ClassResourceProfile.cs at a6603c33a3e1e63e226105f4001adb2d2b1ccb85 still declares ManaBaseRegeneration=4, ManaRegenerationPerSpirit=.1f, ManaPerIntelligence=5; ActorResourceController composes profile regeneration with flat modifiers and strongest aura. User recollection not yet verified in local workspace/other branches; flag for reconciliation, do not claim 0.4 already implemented or silently modify runtime.
