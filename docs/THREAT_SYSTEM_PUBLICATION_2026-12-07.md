# Threat-system publication — 2026-12-07

This publication contains the shared threat foundation, resolved combat generation and the normal-enemy targeting migration described in the three implementation reports. It includes their validation scripts and recorded results.

The earlier reports' statements that no commit or push had been performed describe their original local checkpoints. The user subsequently requested this publication to `feat/verdant-wilds`.

Earlier art/equipment/Assassin working-tree changes were excluded from the scoped patch and left intact locally. Two preexisting untracked World 2 actor scripts also remain local with their related content. Five shared files were rebased onto the committed source baseline; this keeps the threat changes without silently publishing unrelated work.

The publication runtime snapshot was separately compiled from 435 source files using Unity's compiler with existing DiceFree assemblies excluded. It passed with no errors and 13 warnings. This was a source compile, not a fresh asset/player build. The previously recorded 205 regression checks, 15 Cornberg smoke checks, 12 host/client checks and Windows build describe the full local working-tree checkpoint, including the user's existing local content. The Windows build remains at its recorded local path.

Remaining threat phases and validation limits are documented in `THREAT_TARGETING_IMPLEMENTATION_2026-12-07.md`. No merge into `main` is part of this publication.
