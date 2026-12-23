\# Project Crimson — The Last Mile (Unity 6.5 / 6000.5.10f1)



\## Source of Truth Docs

\- Master GDD: `/Docs/the\_last\_mile\_master\_game\_design\_document.md`

\- Phased Roadmap: `/Docs/the\_last\_mile\_phased\_development\_roadmap.md`

Always read both files before planning or refactoring systems.



\## Core Design \& Platform Constraints

\- Genre: 2-Lane Tactical Gate-Runner with roguelite squad permadeath (`Scarred` rule) \& single-screen evolving Sanctuary hub.

\- Target Framing: Portrait 9:16 mobile-first (swipe/tap lane snapping + single Grenadier active skill button), with clean keyboard bindings (`A`/`D` or Arrows + ability hotkey) for desktop playtesting.

\- Single Currency: \*\*Scrap\*\* only. No real-time recovery clocks or idle timers.

\- Greybox First (Phases 0–4): Use color-coded primitives (cylinders, capsules, cubes) and clean UI text. Do NOT import, model, or wire final 3D art until Phase 5. Exception, Phase 4E only: greybox-plus models, meaning low-poly meshes generated in the project, with no bought or imported art packs.

\- Mobile Performance: Minimize GC allocations in `Update` loops, pool zombies/bullets/VFX, and keep draw calls low.



\## Visual \& Tone Direction: "Into the Dead meets low-poly"

Details: GDD section 2.

\- Moody, tense zombie survival in clean, stylized low-poly. Strong silhouettes, dusk and night, warm amber and headlight highlights against dark backdrops.

\- Not cartoony: no sunbursts, confetti, bouncy toy motion or glossy plastic colors.

\- Not drab mil-sim: no brown-and-olive mud and no realistic gore. A broad mobile audience must read threats and rewards at a glance.

\- Gameplay color belongs to the prop: painted wood, painted steel, cloth, light. Never a flat colored block stuck onto it.

\- Things have weight: they slam, settle, splinter and burn out. They do not bounce or wobble.

\- Always pull the player into the next run: show the next goal, and draw the eye to the button that continues. Only with real progress, never false urgency.

\- Test for new art: would it look at home next to the Main Menu backdrop?



\## Architecture Rules (Preserve vs. Retire)

\- \*\*PRESERVE:\*\*

&#x20; 1. Bootstrapper initialization flow (`Initialization.unity` at Build Index 0 holding persistent `DontDestroyOnLoad` managers).

&#x20; 2. Additive UI scene split (keep the additive overlay pattern, repurposing the overlay scene for the Sanctuary Squad Roster / building tabs rather than rebuilding from scratch).

&#x20; 3. Procedural Main Menu infrastructure (`MainMenuStyler.cs`, `MenuButtonAnimator.cs`, `MainMenu.cs`).

\- \*\*EXPLICIT CUT LIST (Retire in Phase 0 — DO NOT build or reintroduce):\*\*

&#x20; - Off-screen timed survivor missions, countdown clocks, and mission-board UI flows.

&#x20; - Mission-completion win/fail RNG rolls and off-screen random permadeath.

&#x20; - The secondary "Materials" currency and idle-timer lockouts.

&#x20; - Passive off-screen "walk-past" leak damage (replaced in Phase 1 by close-range Late-Lane Swarm Convergence).



\## Execution \& Workflow Rules

\- Work strictly \*\*one phase at a time\*\*, starting with \*\*Phase 0\*\*. Never advance past a phase's Exit Gate until I confirm it passes playtesting.

\- Always start in Plan Mode for multi-file or scene changes; list every script, prefab, and scene you will modify before editing.

\- Keep edits scoped to small, committable vertical slices.

\- Never silently rewrite `.unity` scene YAML when a C# fix or prefab tweak works.

\- After every code edit, verify zero Unity Console errors via Unity CLI/MCP before declaring a task complete.

