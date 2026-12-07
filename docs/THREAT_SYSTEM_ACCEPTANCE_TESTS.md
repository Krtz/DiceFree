# Shared threat system — acceptance test matrix
**Status:** planned, not executed. Baseline [implementation specification](THREAT_SYSTEM_IMPLEMENTATION_SPEC.md), [Rounds1–46](THREAT_SYSTEM_DESIGN.md). All numbers are fixtures, not class tuning. F/G/T/M/L/D/U/I refer to phase gates. A=automated formula/unit, E=Unity integration (EditMode/PlayMode as appropriate), P=multiplayer gameplay. Run applicable tests at each phase, rerun regression at integration. Compare doubles with test-only tolerance for arithmetic (e.g. relative1e-10), not a gameplay threshold epsilon; test exact equality and nearest representable values separately. Record expected/actual, pass/fail/blocked, branch SHA, environment, logs and reproduction. No results claimed.
| ID | Gate / type | Scenario and expected result |
|---|---|---|
| F01 | F A/E/P | Server owns entries; clients cannot submit arbitrary threat; same authoritative state on clients. |
| F02 | F A | Independent same-tick action order: H20000 C10000 F2500 P.10 then enemy challenger +10000 differs from reverse; reproduce given event sequence. |
| F03 | F A/E | Composite taunt H20000 C10000 F2500 P.10 +4000 damage +1080 CC =>29580; one ordinary reevaluation after commit. |
| F04 | F A/E | Duplicate callbacks for same resolved packet/effect credit once; delayed ticks separate. |
| F05 | F A | 500/3 each, total approximately500; no integer rounding; reject nonfinite/negative invalid data without corrupting table. |
| G01 | G A/E | Raw1000 mitigated to400, shield250 HP150 =>400; full shield1000=>1000. |
| G02 | G A/E | Postmitigation1000 shield100 remainingHP50=>150; miss/immune zero damage threat. |
| G03 | G A/E | Mana barrier actually absorbs600, HP400=>1000 regardless Mana consumed; insufficient Mana uses actual amount; protector0. |
| G04 | G A/E | Multiple shields/redirected packets do not double count; armor prevention excluded; verify damage/Mana unchanged. |
| G05 | G A | L60 enemy150000 HP: basis900;3s hard2700, action1620, movement1080, soft540; L60 enemy100000 basis750. |
| G06 | G A/E | Tenacity reduces3s to1.5s=>1350 hard; immune/resist zero; early removal no refund. |
| G07 | G A/E | Same nonstacking slow across casters: remaining3s replaced5s=>360; strength-only upgrade0; distinct root5s and stun3s=>4500. |
| G08 | G A/E | L60 enemy150000:500 damage +450 successful knockback +1800 2s stun +0 interrupt=>2750; fully blocked displacement0. |
| G09 | G A | Explicit CC weight replaces default; independent skill4x/passive2x on1000=>8000, unrelated category unchanged. |
| G10 | G A/E | Effective heal1000=>500 total; overheal0; potion1000=>200; drain/passive0, associated damage independent. |
| G11 | G A/E | Heal4000 split across4 eligible=>500 each; exclude idle/dead/reset/other instance; no eligible =>0/no banking. |
| G12 | G A/E | Recipient A4000 heal eligible E1/E2, B2000 eligible E2/E3 => E1=1000 E2=1500 E3=500; no redistribution of ineligible recipient. |
| G13 | G E | 30m inclusive boundary; source in range blocked, recipient visible out of range =>not eligible; recipient in range visible with caster50m away =>eligible; dedup both. |
| G14 | G E | Wall/closed door blocks; actor/summon/decorations do not; large collider boundary vs center; no cast LOS changes. |
| G15 | G A/E | Ten1000 base ticks: first5 with1.5x then1x=>12500; HoT recalculates eligibility every tick. |
| G16 | G A/E | Ally-capable shield5000=>1250 including self; exclusively self-only0; replacement3000 to5000=>500; equal or duration refresh0. |
| G17 | G A/E | Shared5000 pool four recipients, union5 enemies=>250 each; four independent5000 shields total5000 before routing; consumption/expiry0. |
| G18 | G A/E | Ordinary buffs, cleanse, aura, mitigation, resource restoration zero; authored extra contribution once; independent qualifying CC/damage retained. |
| G19 | G A/E | Advancement correctness: sufficiently healthy enemy, hard CC3s at current class L60=>2700; after advancement to L1=>45 before modifiers. User accepts this reset as expected behavior; no advancement balance review required. |
| T01 | T A/E | Current10000: in reach11000 and outside13000 exactly no switch; just above applicable threshold qualifies. |
| T02 | T A/E | Melee12000 and ranged13500 both qualify=>13500; ranged12900 fails, melee11500 wins; ties closest then stable ID. |
| T03 | T E | Ranged enemy reach15m uses110% within inclusive boundary; no reach fallback2m; move across boundary without new threat switches by next500ms check. |
| T04 | T E/P | Relevant events immediate after atomic commit; periodic checks staggered, no frame-wide synchronous burst; clients converge. |
| T05 | T A/E | Invalid reference no threshold; positive > zero > no-entry valid party fallback, seed1 only selected. |
| T06 | T E | Concealed undetected temporarily invalid but stored threat remains; detection exception; invulnerability alone not untargetability. |
| T07 | T E | Absolute validity > hard scripts > conditional > taunt > ordinary fixate > ordinary; ability target independent. |
| T08 | T E | Scripted fixate expires, restore valid original reference then thresholds; invalid original highest valid; active taunt takes precedence. |
| M01 | M A/E | Taunt H20000 C10000 F2500 P.10 =>24500, delta14500; already leading50000=>57500 then65750. |
| M02 | M E | Immune forced taunt receives full numerical catch-up, zero suppression CC, no forced switch; ordinary multipliers do not scale catch-up. |
| M03 | M A/E | L60 enemy150000 fresh effective2s suppression=>1080; remaining3s replaced4s=>540; replaced2s=>0. |
| M04 | M E | Latest successful taunt replaces, failed does not; superseded never resumes; Tenacity duration, no global DR. |
| M05 | M E | All susceptible enemies only auto-attack taunter; ordinary cast interrupted, uninterruptible may finish, exempt script allowed, cooldown continues. |
| M06 | M E | Taunt6s, scripted t2–5 =>resumes1s; invalid source terminates; later range/LOS loss alone does not; expiry reference taunter. |
| M07 | M A/E | Transfer75% of20000=>15000/5000, second=>3750/1250; total conserved; scope image30m+LOS, no forced switch. |
| M08 | M E | Targetable summon own threat; proxy owner; authored split not duplicated; terminal damage before removal; decoy disappearance no return. |
| M09 | M A/E | Reduction40000 P.5 F1000=>19000, clamp0; no distance/LOS default; no restoration; Thief legacy95% preserved pending review. |
| M10 | M E/P | Two or more tanks chain valid taunts against susceptible boss; latest wins, normal skills suppressed, cooldowns continue, exempt mechanics remain functional, immune boss receives numerical catch-up only. Record suppression uptime and missed skill opportunities as observations only; chaining itself is approved, no automatic DR. Balance via Tenacity and other authored tuning. |
| M11 | M E/P | Repeated image creation and expiry with controlled authored transfer fixtures: conserved transfer then permanent deletion; measure shedding versus cooldown, flag unapproved class tuning. |
| L01 | L E | Initial proximity closest valid seed1; others no entry; hostile success uses normal contribution; miss/evade/immune seed1 only idle; cancelled/invalid none. |
| L02 | L E | Party combat does not assign all entries; healing idle enemy no pull; valid no-entry fallback after zero entries. |
| L03 | L E/P | Death clears actor only, resurrection zero; later surviving DoT/HoT credits new threat only; dead ticks discarded. |
| L04 | L E | Skill-specific summon survival; surviving independent summon retains own threat; dead owner portion discarded; permanent departure removes, present disconnected actor normal. |
| L05 | L E | Enemy-specific leash: escaping current target retargets valid inside alternative; non-current escape no reset. |
| L06 | L E | No valid targets with potential participants:15s grace, valid return cancels, all dead/departed permits immediate reset. |
| L07 | L E | Genuine reset clears table and all overrides; ordinary max10000 HP2500 +8s=>3300; damage/CC allowed, valid hostile reengagement fresh table and stops reset regen. |
| L08 | L E | Instanced boss reset immediate full HP, damage/CC/threat blocked, no reengagement; stale previous-attempt projectile/tick cannot affect next attempt. |
| L09 | L E | Ordinary still-valid delayed effect may freshly engage; no old threat restoration; departed-source credit discarded. |
| L10 | L E | Independent proximity default; configured linked groups/recruitment; original table unchanged, each recruit seed1 current valid target; fallback highest valid then closest or no engagement. |
| L11 | L E | No automatic chain propagation; own subsequent successful Howl allowed; existing25m/up to2/35s/hard CC interruption preserved. |
| D01 | D A/E | Enabled: no decay before15s, after15s eligible decay100000 * .97^15 ≈63325 after30s total; current target eligible, no distance restriction. |
| D02 | D A/E | Positive contribution resets only corresponding actor/enemy timer; movement, damage received, zero threat do not; independent summon does not reset owner. |
| D03 | D A | Existing transfer donor/receiver timers preserved, newly created recipient fresh15s; reduction does not reset. |
| D04 | D A | Decay result below0.01 clamps0, exactly0.01 retained; non-decay tiny positive contribution retained. |
| D05 | D E/P | Disabled configuration no decay; other threat mechanics unaffected; compare A/B playtest, tank penalties and actual usefulness before final tuning. |
| D06 | D A/E | Positive numerical taunt catch-up delta resets only credited actor/enemy timer even without ordinary generated threat or successful force; zero delta and no other positive contribution do not reset. Independent positive suppression CC resets normally. |
| D07 | D E/P | Matched decay on/off encounters: tank defensive interval and scripted downtime while healer continues effective healing; capture threat/aggro timelines, useful recovery, tank penalties and relevance. Record observations, no preapproved change. |
| U01 | U E/P | Universal toggleable nameplate state separate HP, warning80/danger95 inclusive, actual aggro distinct from numerical>100%. |
| U02 | U E | No current or zero denominator no invalid numeric display; explicit aggro/taunt/untargetable/unstable/scripted/resetting states; concealed stored value visible where applicable. |
| U03 | U E/P | Selected enemy frame authoritative primary target; detailed meter hidden default, move/resize/hide, exact values all roles, independent summon rows; decay status only meter. |
| I01 | I E/P | Defender/Guardian approved design values preserved, Thief95% pending rebalance, Psion fraction not invented, Priest/Mage support/barrier integration; no Mana formula change. |
| I02 | I P | Host and at least one remote client: tank/DPS/healer gameplay, proximity pull, threshold switch, taunt immune/normal, death/revive, concealment, summon, linked pack, reset; authoritative agreement and no stale events. |
| I03 | I E/P | Repeat under latency/reordering/disconnect, scene/instance transitions, many enemies and periodic ticks; no duplicate contributions or runaway scans; profile performance and report observed results. |
| I04 | I E | Unity regression and target-platform build; report actual errors/warnings and evidence, no unrelated regressions; no claim of playtest completion from build alone. |
| I05 | I E/P | Early playable tank/healer/DPS small-pack milestone using integrated mechanics or controlled fixtures: diagnostic server trace explains each switch with sequence, attribution/category, base/modifiers, per-enemy delta and before/after, override, threshold/eligibility and reason. Extend to images, stealth, immune bosses and resets as gates allow. |

## Sign-off and deferred cases
All mandatory applicable rows pass or have explicit user-approved deferral; unresolved material gameplay decisions in specification section9 require review before relevant phase is signed off. Add targeted acceptance cases for those resolutions; do not invent expected values. Record Threat Disengagement A/B findings (usage, aggro recovery, tank penalty, exploits, relevance), decide keep/retune/remove separately. Class coefficient review remains outside shared implementation. Final validation must include actual multiplayer gameplay; if unavailable mark blocked, not passed. No test execution or Unity modification in Round46.

Post-Round46 Codex review adds targeted progression, chained-taunt, decay and diagnostic milestone tests; no balance changes or execution claims. See specification review section.

## User approval of Codex review (2026-12-07)

**USER APPROVED** the review and the consolidated threat design. The current-class-level CC threat cap decreasing on advancement to a level-one manifestation is intentional/acceptable, not a balance concern or implementation blocker. Keep the approved formula unchanged; do not introduce cumulative levels, minimum tier floors or advancement compensation. CC chaining (including chained taunt suppression) is not considered a problem requiring a new shared-system restriction. Handle encounter/class balance through Tenacity and other individually authored balancing as needed; no global diminishing returns or new anti-chain rules. No requirement to reopen design or obtain additional approval on these two already-settled points. Existing test cases may verify correct behavior and report observations, but the approved level reset and chaining behavior alone are not failures or reasons to delay implementation. All other Codex feedback and agreed phased validation approach are approved, including the numerical taunt inactivity clarification, provisional configurable disengagement review, diagnostic trace and early playable milestone. Preserve existing class values and remaining explicit review boundaries. No new coefficients, Mana changes or Unity implementation in this documentation update.
