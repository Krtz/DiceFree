# Shared threat generation — 2026-12-07

The generation layer now consumes real Health, shield and shared-status outcomes and commits generated threat through the shared authority. An isolated Windows host/client fixture exercises that path over the real transport. Normal world AI still uses its legacy threat logic: automatic world installation and retirement of duplicate AI tables belong to the next migration step. This report does not sign off the entire threat system or every class integration.

Branch `feat/verdant-wilds`, local base `3c041005`, existing WIP preserved. Before editing, the current source was rechecked and 20 relevant source files were backed up with hashes; later network changes have separate backups. The remote specification remained blob `bb108c63ed5d79aea50eaa9112ed3a4b68b2987a`. The detailed design, blob `1d949d878770bdda909b1a5d4a5ce825211a4d62`, confirms that slow/blind/attack-rate reduction are soft CC (0.2), while root/immobilization is movement restriction (0.4).

## Approved scope decision

The user approved recipient-party support scope during this implementation: a solo actor is its own party; cross-party healing/shields affect eligible enemies engaged with the recipient's party. Being engaged with only the caster's unrelated party does not qualify an enemy. Idle enemies remain excluded. This decision is appended to the implementation specification and covered by Unity tests.

## Changes

- `Gameplay/Threat/ThreatGeneration.cs` contains finite, nonnegative double calculations for damage, effective healing, shield capacity additions, control-duration extensions, displacement, independent multipliers and deduplicated support splitting. Skill control weights and recovery/shield coefficients can explicitly replace defaults; multipliers cannot turn a zero default into nonzero threat.
- `Combat/Health.cs` and `DamageResolver.cs` retain resolved packet identity and separately report conventional absorption, Mana absorption and redirection. Threat counts actual HP loss plus conventional/Mana absorption; overkill, mitigation and redirected amounts are excluded from the original target's contribution. Legacy `absorbed` semantics and existing combat calculations remain intact for existing consumers.
- Mage and Fire Mage identify their existing redirector implementations as Mana absorbers. Their fractions, efficiencies, Mana spending and damage formulas were unchanged. The Health contract test uses a controlled absorber to verify full and insufficient Mana accounting; it is not a full class playthrough.
- Healing facts retain original caster, effective restored HP, recovery category, effect identity and optional authored coefficient. Ordinary spell healing, potions, drain and environmental recovery preserve their previous HP math. Spell call sites carry attribution; drain and environmental healing default to zero threat.
- Conventional shield facts report before/after remaining capacity. Priest shields mark their ally-capable targeting. Psion shared pools report once for the complete recipient set; replacements compare against previous remaining pool capacity. Consumption, expiry and recipient membership do not publish additional application credit. Self-only barriers default to zero.
- `CombatStatusController` records actual post-resistance before/after timers and canonical stored effect keys. Existing stun, blind and slow producers supply their caster. Repeated same-key control credits only added duration; magnitude upgrades alone do not add threat. Status stacking, resistance and immunity mechanics were unchanged.
- `CombatThreatSession` subscribes to explicitly registered authoritative actors, resolves live modifiers through an injected policy and sends their generated contributions to the shared store. Its action scope stages a complete composite before one commit. Disposal removes subscriptions. It has no automatic scene bootstrap or target-selection logic.
- `ThreatSupportRouting` consumes authoritative encounter engagement separately from threat entries, applies the approved recipient-party rule, excludes invalid/resetting/other-instance encounters and tests range plus LOS at the same endpoint. `PhysicsThreatSupportGeometry` takes explicit world-blocker masks, boundary metrics and ray origins. It does not change cast LOS or cast range.

The calculation layer remains independent of Unity. Combat/session/spatial adapters stay inside the existing Gameplay assembly; the development network adapter remains in Application. No assembly cycle, scene change or save migration was introduced.

## Authority and integration contract

Only the authoritative simulation installs a session and assigns stable actor IDs. A session must receive canonical outcome identity from the original resolver, not invent new IDs at duplicate legacy callbacks. A composite adapter wraps all its resolved outcomes in one action scope. Independent delayed impacts/ticks resolve at their actual impact time, with live modifiers and support eligibility. Read-only client replication continues to use committed snapshots.

The world adapter must supply current world/instance keys, actual party engagement, resetting state and approved geometry configuration. It must not infer engagement from the presence of threat entries or use Unity runtime object IDs as shared identities. No default global world service or speculative party membership was installed. Geometry tests use an explicit spherical boundary metric, 0.8m ray origin and world layer 9; these are fixture settings, not newly finalized world-wide geometry policy.

The existing numerical-taunt/forced-target behavior and class rewards are unchanged. The current-class-level CC cap and level reset on advancement remain intentional. No global CC or taunt diminishing returns were added. Mana regeneration, Mana costs and class damage coefficients were not changed.

## Validation

QA: Unity 6000.6.3f1 in `T:/TEMP/DiceFree-Roadwarden-QA`, using source matched to `T:/TEMP/DiceFree-Options`. Isolated fixtures run from StartMenu without loading a normal saved Echo.

| Coverage | Result |
| --- | --- |
| G01–G04 | HP/conventional/Mana absorption, insufficient Mana, multiple shields, original-target redirection exclusion, overkill and immunity verified through formulas and actual Health application. Full redirected secondary-packet ownership still needs its class adapter. |
| G05–G09 | Category weights, level/HP caps, effective Tenacity duration, cross-caster same-key stun/slow refreshes, strength-only upgrades, replacement weights and independent contributions verified. Successful/failed displacement formulas exist; movement-resolver integration is explicit, never inferred from ordinary movement. |
| G10–G12 | Effective healing/overheal, recovery coefficients, recipient budgets, overlapping shares, inactive eligibility and no banking verified. |
| G13–G14 | Inclusive 30m boundary, independent endpoint tests, configured collider boundary, walls/closed doors, open doors, actor/decor layers, instance separation and approved recipient-party scope verified with actual Unity Physics. Normal world binding remains for the AI migration. |
| G15 | Live modifier sequence verified; callbacks resolve policy per outcome. Full class HoT/delayed-effect lifecycle regression remains integration work. |
| G16–G17 | Ally-capable/self-only shields, new-capacity replacement, zero duration-refresh credit, shared union splitting, single pool publication and expiry behavior verified. |
| G18–G19 | Zero-default category behavior, explicit coefficient replacement and the approved L60-to-L1 CC-cap reset verified. Ordinary buff/resource changes are not subscribed as generators. |
| F regression | All 48 foundation assertions still pass. |
| Real host/client | Nine checks pass, including the original seven foundation checks. Actual Health damage, status application, healing and shared-shield calls commit together at sequence 4 and replicate exactly; client-supplied amounts are ignored, and replaying the probe is rejected. |

The final generation harness passed **100 assertions**, with individual expected/actual cases saved. It produced **zero new console errors and zero new warnings**. The Windows development build succeeded with **zero build errors and zero build-report warnings**. Final host/guest logs and reports are retained alongside [the validation evidence](validation/threat-generation-2026-12-07/).

The nominal transport fixture adds 400 damage + 30 CC + 50 healing + 125 shield threat to 29580. Unity stores status expiry in float time, so actual credited duration can differ from exactly two seconds by a float ULP. The test allows a 0.001 nominal-total tolerance while requiring exact host/client double equality. Gameplay amounts are not rounded. Unit/integration assertions compare against actual resolved control durations; pure double rules retain the tighter arithmetic tolerance. Earlier integral-expectation failures are retained in the external work directory and were test-expectation issues, not replication divergence.

An initial navigation warning came from test actors being activated without a NavMesh. The fixture now disables navigation agents; final tests add no diagnostics. No navigation gameplay code changed.

## Reproduction and remaining migration

Run `ThreatGenerationValidation.Run` through `unity command run_script` while the QA editor is in Play Mode at StartMenu. Run `ThreatFoundationValidation.Run` for foundation regression. `BuildThreatGeneration.Schedule` creates the Windows development build; `Invoke-ThreatFoundationNetwork.ps1 -Executable <built DiceFree.exe> -OutputRoot <output> -Generation` executes both transport suites and stops only its owned executable processes.

Before enabling this for normal enemies, replace the current AI consumers coherently and bind authoritative encounter/party/instance state. Finalize canonical identities for genuinely stacking or class-managed status effects and fully audit manual packet writers and summon attribution. Priest Wild Growth's custom slow and Acolyte's custom curse are examples of class-managed control outside the shared controller; their threat adapters remain part of that integration. Avoid guessing those semantics from stat modifiers. Other previously recorded policy boundaries (partial displacement, exact world geometry choices, nested fixates, leash/recruit ordering, summon splits and UI cadence) remain open for their relevant gates.

No normal-world threat behavior is claimed changed by the opt-in fixture. No commit, push or merge was performed.
