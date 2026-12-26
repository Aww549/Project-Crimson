# The Last Mile — Phased Development Roadmap (v4.0)

## 1. Execution Principles & AI Workflow Guardrails

This roadmap defines the build order for both you and **Claude Code**. Rather than prescribing exact script edits, Claude Code should scan the existing repository first, map existing systems to these milestones, and work strictly **one phase at a time**.

* **Preserve What Works:** Keep the existing Bootstrapper initialization flow, persistent data/manager lifecycle, additive camp-to-overlay UI scene split, and procedural Main Menu intact rather than rewriting working infrastructure.
* **Greybox Until Fun:** Do not import, model, or rig final 3D art during Phases 0–4. Use color-coded primitives (cylinders, capsules, cubes) and clear UI text until the game is genuinely fun to replay. **From Phase 4E on,** low-poly meshes generated in the project replace them and are the final art. No bought or imported art packs.
* **Portrait-First Framing:** Configure primary camera framing, lane width, and HUD layout for **9:16 Portrait (mobile)** first, with clean keyboard bindings (`A`/`D` or Arrows + ability hotkey) so desktop playtesting stays effortless.
* **Hard Playtest Gates:** Never advance to the next phase until the current phase passes its **Exit Gate** in actual playtesting.

---

## 2. Roadmap Overview

| Phase | Milestone Focus | Primary Deliverable | Exit Gate |
| :--- | :--- | :--- | :--- |
| **Phase 0** | Audit & Cleanup | Legacy mission systems removed; Portrait framing & clean baseline | Project boots cleanly with zero console errors |
| **Phase 1** | 2-Lane Combat Core | Shootable feedback gates, 3 zombie archetypes, swarm convergence, stage timer | **Cylinder Test:** 60s greybox stage feels snappy & tense |
| **Phase 2** | Specialists & Bosses | Sniper/Engineer/Grenadier + Traits, rescues, modular Boss (Stages 1–15) | Locations 1 & 2 playable with staggered boss & biome transition |
| **Phase 3** | Sanctuary & Permadeath | 4-building Sanctuary tabs, Squad Loadout, Hospital Recovery & `Scarred` rule | Complete closed loop: Raid → Scrap/Rescue → Upgrade → Raid |
| **Phase 4** | Juice, Audio & Balance | Existing SFX/music integrated, combat feedback, 30-stage curve & economy tuning | Playtesters want to hit "Next Stage" without 3D art |
| **Phase 5** | Endgame & Release | Hard Mode, live Ad SDK, final sound effects, device profiling | Release-candidate mobile (and optional PC) build |

---

## Phase 0: Codebase Audit & Architecture Reset

**Objective:** Clear out retired legacy systems so new development builds on a clean, bug-free foundation without dead code or conflicting data models.

* **Full Repository Scan:** Audit all scenes, prefabs, data models, and initialization scripts; remove any duplicate/unused initializer leftovers.
* **Retire Legacy Meta-Systems:** Strip out off-screen mission timers, mission-completion RNG rolls, mission-board UI flows, and the secondary "Materials" currency.
* **Unify Persistence:** Refactor the persistent save/data schema around **Scrap**, **Campaign Stage/Location progress**, **Sanctuary Rank & Building Upgrade Levels** (Armory, Hospital, Workshop), and the **Specialist Roster** (including `Ready`, `Recovering`, `Downed`, and `Scarred` states).
* **Viewport & Input Baseline:** Establish Portrait (9:16) camera framing so the 2 lanes fill the horizontal play space cleanly without excessive empty road shoulder, ensuring responsive swipe/tap and keyboard lane-snapping.

**Exit Gate:** The game boots cleanly from initialization to Main Menu → Sanctuary → Highway → Sanctuary with zero broken references or legacy mission warnings.

---

## Phase 1: The Greybox Combat Core

**Objective:** Make a single 60-second highway run feel tight, readable, and rewarding with primitive shapes before layering meta-systems on top.

* **Stage-Driven Spawning:** Fix the legacy wave probability bug and shift spawning from pure endless looping to modular **Stage Data** definitions (finite wave sequences, Breather Waves, stage duration, and Scrap rewards), while keeping Endless ("Scavenge Run") as a secondary mode.
* **Late-Lane Swarm Convergence:** Replace abstract off-screen leak damage with a close-range convergence threshold—any zombie in either lane that reaches the front line breaks lane and lunges directly into the player's squad.
* **Distinct Primitive Enemies:** Establish clear silhouette, scale, color, and stat separation for **Normal (Shambler)**, **Fast Runner**, and **Heavy Tank** archetypes so left-vs-right DPS triage is readable at a glance.
* **Shoot-to-Break Gates with Live Feedback:**
  * Add world-space hit/value counters and hit-flash/color feedback on every bullet impact so shooting gates feels tactile.
  * Implement all three gate categories: **Power Escalation** (`+Squad Riflemen`, `+Burst Damage`), **Gold Scrap Vault** (scales Scrap payout with damage dealt before passing), and **Tactical Utility** (Shield Refresh, temporary Overdrive/Piercing, or Ability Cooldown Reset).
* **HUD Clarity:** Display Stage Progress / Countdown, Squad/HP state, and live Scrap counter cleanly within Portrait safe areas.

**Exit Gate (The Cylinder Test):** Playing a 60-second greybox stage creates genuine split-second tension between shooting a Gold Scrap Vault, flipping a Power Gate, and snapping lanes to stop a Runner or Heavy.

---

## Phase 2: Specialists, Combat Traits & Modular Bosses

**Objective:** Add the tactical depth and climactic pacing that turn a prototype runner into a complete game, proving out the staggered Location curve.

* **Active Specialist Deployment:** Render equipped Specialists visually within the player's squad formation using distinct greybox shapes/colors so their contributions are immediately legible on the road.
* **Three Specialist Classes:**
  * **Sniper (Passive):** Targets the highest-HP enemy or pierces deep single-file stacks.
  * **Engineer (Passive):** Fires across into the opposite lane to relieve cross-lane pressure.
  * **Grenadier (Manual Active Skill):** Wire a single, responsive on-screen ability button (with cooldown visual + PC hotkey) that blasts a lane swarm, cracks stubborn gates, or damages bosses.
* **Tiered Rolling & Live Combat Traits:** Implement Tier 1–3 Specialist generation with live highway modifiers (**Pack Rat**, **Optimist**, **Clumsy**, **Loud**) affecting Scrap drops, ability cooldowns, firing cadence, and wave density.
* **Mid-Run Extraction:** Place stranded Specialists in risky lanes behind tough waves; clearing the threat banks them for extraction upon stage completion.
* **Modular 2-Lane Boss Controller:** Build one reusable boss framework cycling through three states:
  1. *Add Phase* (spawning lane pressure while shifting lanes)
  2. *Telegraphed Lane Attack* (clear red lane warning indicator before impact)
  3. *Vulnerable Window* (exposed DPS opportunity)
* **Vertical Slice Campaign (Locations 1 & 2):** Author **Location 1: Outskirts** (Stages 1–5, ~60s each, Boss at Stage 5) and **Location 2: Industrial Corridor** (Stages 6–15, ~75s each, Bosses at Stages 10 & 15) to test the staggered `5 → 10` progression curve and biome swap, alongside the optional **Endless Scavenge Run** toggle.

**Exit Gate:** You can play through Stages 1–15 in greybox, rescue Specialists, trigger Grenadier blasts, watch Sniper/Engineer solve real lane problems, and defeat the telegraphed bosses at Stages 5, 10, and 15.

---

## Phase 3: Sanctuary Hub, Building Tabs & Permadeath (`Scarred`)

**Objective:** Close the full Sanctuary ↔ Highway loop using the existing additive UI architecture.

* **Sanctuary Hub:** Show Scrap, Sanctuary Rank and building alerts, and open each building in the repurposed additive overlay. Raids launch from the Main Menu (Campaign or Endless).
* **Four Themed Building Mini-Tabs (Scrap Only):**
  * **Armory:** Permanent **Fortify Ammo** (damage floor) and **Combat Training** (starting riflemen).
  * **Hospital:** Permanent **First Aid Kit** (starting HP/shield capacity), **Rescue Stabilization**, and **Trauma Care**.
  * **Workshop:** Permanent **Scrap Scavenging** (payout multiplier) and **Squad Slot Unlocks** (`1 → 2 → 3` active slots; 300 Scrap at Rank 1, 800 Scrap at Rank 2).
  * **Campfire:** **Squad Loadout** slots and the Specialist roster (cap of 6; over the cap, no raid can launch).
* **Milestone-Driven Upgrade Caps:** Tie Sanctuary Rank unlocks (and upgrade-cap raises) to clearing Location Bosses (Stage 5 → Rank 2, Stage 15 → Rank 3, Stage 30 → Rank 4). Caps are 5 / 10 / 15 / 20, and 2 / 3 / 4 / 5 for First Aid Kit. Levels already above a cap keep working. Numbers live in the `SanctuaryConfig` asset.
* **Run-Based Rescue Stabilization:** Newly extracted Specialists enter Hospital recovery and automatically become `Ready` after **1 completed run** (zero real-time timers).
* **One-Time Medevac (`Scarred`) Loop:**
  * Failing a raid downs equipped Specialists and moves them to Hospital Trauma Care.
  * Offer a **One-Time Medevac** (Scrap cost or optional Rewarded Ad) that restores a Specialist permanently tagged **`Scarred`**.
  * A Downed Specialist can wait through 1 more run, then is on a **FINAL CHANCE** and is lost if left untreated.
  * Going down a second time while **`Scarred`** permanently removes the Specialist from the roster with a clear, weighty post-run summary.
* **Monetization Interface Stubs:** Implement clean, toggleable mock hooks for two opt-in Rewarded Ad placements (**2x Post-Run Scrap** and **Emergency Medevac**, in the Hospital and on the results screen) so the UX flow is fully testable without an ad SDK. **Second Wind** moves to Phase 4.
* **Seamless Campaign Flow:** Clearing Stages 1–14 offers **Next Stage**, each stage opens with a brief title banner, and the stage clock drops to 3 seconds once the road ahead is empty (campaign only).

**Exit Gate:** Full end-to-end persistence works across restarts; clearing Stage 5 unlocks Sanctuary Rank 2 and raises upgrade caps; upgrading Sanctuary visibly shifts your combat floor against bosses; losing a run triggers the `Scarred` Medevac decision cleanly.

---

## Phase 4: Game Feel ("Juice"), Audio & Full Campaign Balance

**Objective:** Elevate the greybox build so it *feels* like a commercial game and complete the full 30-stage v1.0 campaign curve before spending time or budget on 3D art.

* **Audio Integration:** Wire your existing music tracks and SFX—escalating gunfire intensity, metallic gate hits and breaks, zombie impacts, Grenadier explosions, rescue chimes, boss telegraph alarms, and crisp UI clicks/transitions.
* **Combat Juice:** Add muzzle flashes, bullet tracers, brief hit-stop/impact recoil on Heavies and Bosses, subtle camera shake on explosions and damage taken, floating damage/Scrap pop-ups, and smooth lane-snap lean animations.
* **Second Wind Revive:** Add the third opt-in Rewarded Ad placement, a revive once per attempt, on boss stages only, with 50% HP and a brief shield, on the existing mock ad service.
* **UI Polish:** Add smooth panel transitions, clear status badges for `Scarred` and Tier 3 Specialists, and concise 1–2 line radio-dispatch flavor text when entering new locations or unlocking bosses.
* **Complete 30-Stage Curve & Balance Pass:** Author **Location 3: Quarantine Zone** (Stages 16–30, ~90s each, Bosses at Stages 20, 25, and 30) and tune Scrap drop rates, Scrap Vault payouts, facility upgrade curves, and boss HP so the 30-stage launch campaign has no tedious grind walls. Target: **38 to 50 minutes on the highway** for the median swarm campaign. Losses, farming and the Sanctuary come on top.

**Checkpoints:**
* **4A Audio:** done.
* **4B Combat juice, Second Wind and the fire-rate fix:** done. `SwarmOutput\B4_cooldown` was the golden swarm batch until D3.
* **4C UI polish, radio and Main Menu:** done. The menu backdrop and title live in `Assets/MenuBackdrop` and get their last pass in 4E, step E5.
* **4C.5 Mobile playtest polish:** done. Hold-and-drag steering, Android haptics, the Extract offer in the timer slot, clearer ways out of a run, one button per roster card, the About page, gate and Vault pulses, a new greybox Heavy, and 60 fps on phones.
* **4D Gameplay freeze:** done. The world and the models wait for 4E, so one golden check can prove that art never touched combat.
    * **D0 Foundations:** done. Hitboxes split from visuals, prebuilt riflemen and shield, no 15-stage limits in the tools.
    * **D1 Economy:** done. The 2x ad doubles only collected and kill Scrap, a lower kill cap in the campaign, one of each class deployed, unique names, and rescues that favour missing classes.
    * **D2 Quarantine:** done. Stages 16 to 30 in three biomes (colors only), the Spitter from Stage 17, the Siren, the Wardens and Patient Zero, and the radio story for all 30 stages. Balance numbers were a first pass.
    * **D3 Baseline:** done. The Engineer hits bosses only in the squad's own lane, late upgrades cost more, and Stages 8, 9, 11, 17 to 19 and 21 to 29 are retuned. The Sniper does 20% less and the Engineer 15% more damage at Tiers 2 and 3. `SwarmOutput\D3_30stage` is the golden batch. Balance stops here on purpose, because power-ups and new Specialists may change it later: squads with a Sniper still win more than others, and ads-on players rarely lose.
    * **D4 Menu and results:** done. One button stack with a gold finished Campaign, one results screen with a slim row per casualty and tap again to confirm, a Medevac from the first Downed, barricades that visibly fall apart, steel shutters on locked gates, embers for wins, blood for defeats, a next goal on every results screen, and icons instead of text. Sanctuary progress is now called Rank.
    * **D5 Tutorial:** done. Seven just-in-time beats that never stop the game: a ghost hand for lanes, a light behind the button that matters, and one-line radio tips. Words and timing are in `TutorialConfig`. Until Stage 1 is cleared, a defeat hurts nobody. The About page of development builds can reset the tutorial or start a new save.
* **4E Living world:** in progress. In-house low-poly art that is the final look. The full plan is `Docs/E0_Plan.md`. Each step ends at its own playtest gate, follows the tone rules in `CLAUDE.md` and GDD section 2, and must leave the golden CSVs unchanged (`D3_30stage`, and `E2a_shield` since the shield wall).
    * **E0 Shader and craft contract:** done. One shader, the mesh kit and the review tools, blood and muzzle flashes, graphics presets, and one Shambler, one Rifleman and one barrier on a dusk Outskirts road.
    * **E1 Biomes and roadside:** done. Each stage gets its own place, ground, light and roadside, in three gates: **Outskirts** (Stages 1–5, morning to sunset, done), **Industrial** (Stages 6–15, dawn through smoke and night to first light, done), then **Quarantine** (Stages 16–30, a pale cordon through storm and wards to a white dawn, done).
    * **E2 Characters and zombies:** Riflemen in four Rank looks, every Specialist class and Tier, all four zombies as turned civilians and mutations, hit reactions and subtle Rifleman tracers. Two gates: **E2a Survivors** (done), then **E2b Zombies** (redesigned with one horde per boss, done).
    * **E3 Bosses and convoy:** done. Six bosses, new lane warnings and a convoy vehicle for every boss arc. 
    * **E4 Gates and Vault:** done, on the phone together with E3. Six new gates, the armored Vault that opens in stages, and new Scrap, grenade, blast and tracers. **E4b** (built): the skill button gets its final look, and Endless opens after Stage 5.
    * **E5 Sanctuary and cohesion:** the camp with four Rank looks (Starting Ruins → Rank 2 Outpost → Rank 3 Fortified Camp → Rank 4 Stronghold), tappable buildings with painted signs (all four Ranks built in E5b), building screens you step into with a vendor in each, portraits and icons, a face for every Specialist and a camp that lives (step 4b), a campaign road map the squad writes on, a HUD on one line, results that carry on from the run, and phone Back button support. Steps 1 to 5e are done. **5d** (one look: circle and torn map, lowered weapons, HUD on paper, pouch, scrap shield, dark gear, Settings) passed. **5e** (a plain blue shield, the pistol up after a win, the hero riding home in the main menu) passed too.
    * **E6 Pacing:** enemies that come at you from the mist, and no empty stretches. The one step here that changes combat, so it ends with a new golden batch. **In progress.** The regular phone build comes after it. An extra one was made for 5d.
    * **Easter egg "The Last Mile":** a small one-button game on the paper map, after the phone build.
    * **Tablet and PC:** follows the phone build. The same app in landscape on tablets, and a PC build from the same project. Every screen rebuilt from E5b on already has a wide layout.

**Exit Gate:** Even with placeholder geometry, a 10-minute play session feels punchy, readable, fair, and genuinely addictive on a phone screen.

---

## Phase 5: Endgame & Release Prep

**Objective:** Wire zero-art replayability, and ship. The art is already final after Phase 4E, so nothing is swapped here.

* **5A Gameplay & Campaign Rework:** replace the first-run tutorial with a playable prologue and rewrite the story around the player as a supply runner, the rescuer and the Camp Leader, following the user's story brief. The player chooses the hero and their looks. Cap visible Riflemen at about 5 so the squad stays readable. Move the active skill to the player's own character, who picks a power, while the Grenadier throws on his own. Give every boss an outline of its own and make Patient Zero a true finale, together with a new balance pass. Add a mid-run pause with Continue or Exit Level, where leaving costs the deployed Specialists after a clear warning. Rescued survivors join the crew for the rest of the run. Achievements unlock looks for the hero, on a wall in the camp, beside a memorial wall for the lost. Online leaderboards for Endless. Options, open questions and the golden batch note are in `Docs/E0_Plan.md`.
* **Zero-Art Replayability:** Unlock **Hard / Nightmare Mode** across Locations 1–3 upon clearing Stage 30 (higher scaling + boosted Tier 3 Specialist drop rates) alongside Endless Scavenge Mode.
* **Live SDK & Store Readiness:** Replace Rewarded Ad stubs with a live mobile ad SDK, profile frame rate and battery/memory usage on target mobile devices, verify Portrait safe areas across aspect ratios, and package builds for mobile testing (plus optional PC build).