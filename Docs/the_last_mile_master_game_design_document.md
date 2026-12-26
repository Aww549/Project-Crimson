# The Last Mile — Master Game Design Document (v4.0)

## 1. Executive Overview & Product Identity

**Title:** *The Last Mile* (formerly *Dead Ahead: Zombie Runner*)  
**Genre:** 2-Lane Tactical Gate-Runner with Roguelite Squad Permadeath & Evolving Camp Progression  
**Target Platform:** Mobile-first (Portrait 9:16 primary framing; one-thumb lane control + single active skill button), then tablets in landscape with the same app, and PC in landscape with its own build (keyboard lane switching + ability hotkey). One project, and the layout follows the shape of the screen.  
**Development Philosophy:** Fun first, then the look. Lane combat, gates, Specialists, bosses and camp progression were proven with primitive shapes. From Phase 4E on, low-poly models generated in the project replace them and are the final art, never bought or imported packs.

### Core Pitch
*The Last Mile* delivers the fast, satisfying 2-lane shoot-the-gate experience players expect from viral mobile runner ads—without bait-and-switching into a slow 4X base-builder or locking progression behind real-time wait walls. Instead of stapling an unrelated idle management game onto a shallow runner, all strategic depth lives directly on the highway: rapid left-vs-right DPS triage, shoot-to-break power and greed gates, deployable combat Specialists with roguelike permadeath stakes, and a staggered multi-location campaign capped by telegraphed boss fights.

---

## 2. World, Premise & Aesthetic Direction

### Setting & Narrative Premise
**Sanctuary** is a battered, stationary survivor stronghold clinging to survival in an overrun world. Players lead outward supply raids from Sanctuary into surrounding infected territories—pushing through *the last mile* of hostile highways to haul back Scrap, eliminate escalating infected threats, and extract stranded Specialists.

The squad goes ahead on foot to clear the road for the Sanctuary vehicle behind it. It sets out behind them, holds back during the fight, and comes up the road once it is clear. Each boss arc has its own: an old camp pickup, a fuel tanker, an armored work truck, a battered medicine truck and an armored ambulance. The squad faces every boss alone, and Ground Zero without any vehicle, until the ambulance comes for them at the very end. Clearing regional bosses visibly strengthens Sanctuary back home—transforming makeshift ruins into a fortified stronghold as expeditions push deeper into new territory.

### Visual Direction: Grounded Stylized
**"Into the Dead" meets low-poly.** The game pairs a serious survival atmosphere with instant arcade readability on small mobile screens. Moody and tense, but welcoming to a broad audience: neither a toy-like arcade runner nor a drab military simulation. Dread comes from the places themselves, in daylight as well as in the dark.
* **World & Characters (Grounded):** Muted, weathered environments (cracked asphalt, rusted barricades, shifting regional lighting palettes) and believable tactical silhouettes rather than cartoonish hyper-casual props.
* **Places Tell the Story:** Each sector has its own named place, ground surface and time of day, and changes from stage to stage on the way to its boss. The Outskirts run from a clear morning on the camp road to a red sunset at the on-ramp. The Industrial Corridor starts in a cold dawn, loses the sun behind the burning fuel depot, hunts the Foreman through the night and ends at first light. The Quarantine Zone follows three lost medicine convoys from a pale outer cordon into a storm, through wards that dead guards still hold, and ends in a silent white dawn where it all began. Whatever the light, threats, gates and warnings must read at a glance.
* **Turned Civilians:** Zombies have pale flesh and torn everyday clothes, not uniforms in a type color. Their type shows in the shape of the mutation. Riflemen start as desperate civilians and become the armored Sanctuary Guard as Sanctuary's Rank rises. The best gear is dark, scratched steel and leather over work clothes, never clean or white.
* **Combat Feedback (High-Contrast Stylized):** Muzzle flashes shaped like real ones, a stylized burst of blood off an enemy for every bullet that lands, sparks where a shield or barricade stops it, punchy hit-stop and screen shake, color-coded barricades that visibly fall apart, distinct enemy silhouettes, and unmistakable vermillion lane warnings with chevrons and a closing border during boss attacks.
* **Gate Colors:** Every gate gets its own strong color, as far as possible from the others, from the road and from enemies. Shape and icon carry the meaning too. There is no colorblind-safe palette to follow.
* **Player Choice:** Settings offer a Graphics preset (Low, Medium, High, Ultra) on phones, Reduced Flashes and reduced screen shake.
* **Color Belongs to the Prop:** Gameplay colors stay clear at highway speed, but as painted wood, painted steel, cloth or light, never as a flat colored block. Things have weight: they slam, settle, splinter and burn out.
* **Audio:** Sound anchors tactile feedback—ramping gunfire intensity as squad fire rate scales, crisp metallic hits on gates, and clear audio cues for rescues, ability readiness, and boss telegraphs. The music is real tracks. All sound effects are generated placeholders until final ones are assigned in `SoundBank`.
* **Radio Dispatches:** One or two short lines from Sanctuary open every stage and announce every boss. They are written on each stage (`StageData`), never stop play and never catch taps.

---

## 3. The Unified Core Gameplay Loop

The entire game operates as a single closed loop using **one progression currency (Scrap)** and zero off-screen mission timers:

1. **Prep at Sanctuary:** Spend Scrap inside themed building mini-tabs on permanent baseline upgrades, manage recovering or downed Specialists at the Hospital, and slot active Specialists into available Squad Slots at the Campfire. Raids launch from the **Main Menu** (Campaign or Endless).
2. **Raid the Highway:** Run a 60–90 second 2-lane supply raid—juggling left-vs-right DPS, breaking gates for mid-run scaling and Scrap, triggering Specialist abilities, rescuing stranded survivors, and surviving boss encounters.
3. **Extract or Medevac:**
   * *Victory:* Bank earned Scrap and any rescued Specialists (who stabilize at the Hospital and become deployable after **1 completed run**), then go straight into the **Next Stage** or back to Sanctuary.
   * *Defeat:* Keep collected Scrap, but equipped Specialists go down and enter Hospital Trauma Care under the **One-Time Medevac (`Scarred`)** rule.
4. **Evolve & Advance:** Upgrading Sanctuary raises your permanent combat floor, while clearing Location Bosses visually evolves Sanctuary, unlocks higher upgrade caps, and opens the next highway biome.

---

## 4. Core Highway Mechanics (2-Lane Tactical Combat)

### 2-Lane Spatial Design & Controls
* **50/50 Lane Split:** The road is divided cleanly into Left and Right lanes, optimized for immediate split-second readability in Portrait (9:16) orientation.
* **Snap Movement:** Crisp Left/Right lane switching (swipe, tap sides, or hold and drag left and right without lifting on mobile; `A`/`D` or Arrow keys on PC).
* **Autonomous Forward Fire:** The player's lead defender and accompanying riflemen automatically fire straight down their current lane. Every rifle counts for the firepower, but at most **5 soldiers** are ever seen, so the squad stays readable: one joins at 1, 3, 6, 10 and 15 extra rifles. In between, those who are there fire faster.

### Late-Lane Swarm Convergence (Damage Rule)
Players must actively manage **both** lanes rather than camping one side. Once any surviving zombie in *either* lane crosses a close-range threshold near the bottom of the screen, it breaks out of its lane and lunges directly toward the player's squad to attack. This makes missed enemies visually intuitive in any location while preserving tight 2-lane triage pressure.

### Enemy Archetypes & Pacing
Waves escalate dynamically across each stage and include brief **Breather Waves** to maintain rhythm and fairness. The road never feels empty: zombies wake at the edge of the mist, about 110 m away, and come at the squad (Shambler 2.2 m/s, Heavy and Spitter 1.5, Runner 7). A pack always waits behind the last gates before a boss, and every loot row in Endless brings a few zombies. Nobody walks through a gate or through a survivor they guard. Distinct archetypes force constant target-priority decisions:
* **Normal (Shambler):** Baseline horde threat that creates stack depth in a lane.
* **Fast Runner:** High-speed sprinter that punishes autopilot and forces urgent lane snaps.
* **Heavy Tank:** High-HP anchor that absorbs sustained gunfire and body-blocks shots meant for threats behind it.
* **Spitter** *(Quarantine, from Stage 17)*: Keeps walking slowly and spits yellow-green acid pools into the squad's lane, at least two seconds ahead. It never closes both lanes at once. Kill it early or keep weaving. Never appears in Endless.

### Shoot-to-Break Gates (Run Ceiling & Risk/Reward)
Permanent Sanctuary upgrades set your **starting floor**; mid-run gates control your **temporary power ceiling** and reset after every stage. Gates must be shot to break and show live visual feedback (hit flash, damage to the barricade, a growing Vault payout) on every bullet impact:
* **Power Escalation Gates (Blue / Green):** Temporary run-only boosts (`+Squad Riflemen / Fire Rate` and `+Burst Damage`) that ramp the player from a lone defender at stage start into a dense wall of gunfire by the final wave.
* **Scrap Vault Gates (Gold):** High-HP armored supply gates that spill out increasing amounts of Scrap the more bullets are poured into them before they pass. Creates a core greed-vs-survival dilemma: *invest bullets into the Vault for camp progression, or snap over to stop an incoming Runner/Heavy?*
* **Tactical Utility Gates (Cyan / Orange / Violet):** Run-only situational spikes that cannot be permanently maxed at camp, such as an Emergency Shield Refresh, brief Overdrive/Piercing Ammo, or an Instant Specialist Cooldown Reset. These are claimed by running through them, not by shooting.
* **Readable by Shape, Not Text:** Gates to shoot are solid barricades that fall apart in three stages and then burst: a green survivor outpost with sandbags and gear for Riflemen, a blue ammo cache with a row of big shells for damage. The Vault has gold doors and Scrap heaped on top, and opens further the more it pays. Whatever is shot shows its reward from the start. Gates to run through are open steel arches with chevrons on the road: scrap plates for the Shield, a belt of cartridges for Overdrive, a broken ring for the skill reset. Rewards are icons without numbers: a soldier or three bullets, each with a small plus, a shield, a bullet through a wall for Overdrive, a circular arrow for the skill reset and a pile of parts for Scrap. A Vault also shows one glowing number that grows as it pays. A locked gate turns gray and a steel shutter with a padlock slams down over it.

### Mid-Run Survivor Rescues
Stranded Specialists spawn in high-risk lanes behind heavy zombie stacks or tough waves. Clearing the threat extracts them to Sanctuary at the end of the raid, turning risky lane plays into high-value roster progression.

### Stage Flow
* **Stage Banner:** Each campaign stage opens with its number and location (e.g. *STAGE 2 — OUTSKIRTS*) for about 2 seconds, without blocking input.
* **No Dead Air:** On campaign stages, including the stretch before a boss, the clock drops to **3 seconds** once every wave has spawned, no enemy is left, and no open gate, Scrap pickup or rescue is still ahead. This never applies in Endless.
* **The Convoy:** A won stage shows the vehicle rolling past on the cleared road before the results, for about 4 seconds. After a boss it picks the squad up, which takes about a second longer. A tap skips it. Rewards are saved before it arrives.
* **Next Stage:** Clearing Stages 1–29 offers *Next Stage*, which launches the following stage directly. A defeat offers *Retry* instead. Clearing the last authored stage returns to the Campaign view. *Sanctuary* and *Main Menu* are always offered too.
* **One Results Screen:** A torn piece of the road map comes first, lying in the mist. Somebody circles the stage that was played. After a first win it is crossed off and the vehicle drives on. After every win, also a replay, the map moves to the next stage and circles that one. After a defeat the circle stays where the squad fell. Then the loot with the 2x offer beside it, the stage reward, the squad with portraits, one slim row per casualty with its own Medevac, and the ways on. Endless shows its loop, the meters and how far that is from the best run. After a win everybody lowers their weapon and falls into a walk. The camera comes down behind the squad, and the vehicle, the squad and the camera go into a bank of mist one after the other. The map comes out of that same mist, with the title above it and everything else on a steel shutter below. A win gets a gold title and a burst of embers. In a defeat, blood soaks in from the edges. Either way, a warm light breathes behind the button that starts the next run, which also names the next goal (stages to the boss, or the best distance to beat). *Sanctuary* says when an upgrade can be bought. Nothing is locked. If going straight into the next run would cost a Specialist, the button turns red, says who, and takes a second tap: anyone untreated on a **FINAL CHANCE** is lost, and a roster still over its cap dismisses the newest recruit. *Sanctuary* and *Main Menu* cost nobody.

---

## 5. Staggered Campaign Structure & Boss Encounters

### Staggered Location Pacing (30-Stage v1.0 Launch Campaign)
To deliver an immediate Session 1 hook without bloating 3D environment scope, **Boss Fights occur on a fixed 5-stage rhythm**, while **Location swaps and Sanctuary visual evolutions stagger outward** (`5 → 10 → 15` stages). Stage durations also scale gently as difficulty climbs, for a target of **38 to 50 minutes on the highway** across all 30 stages. Losses, Scrap farming and time in the Sanctuary come on top.

| Location (Biome) | Stage Range | Length | Target Stage Duration | Boss Stages | Milestone Reward on Clear |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **1. Outskirts** *(Onboarding)* | Stages 1–5 | 5 stages | ~60 sec | Stage 5 | **Sanctuary Rank 2** + Unlock Rank 2 upgrade caps |
| **2. Industrial Corridor** | Stages 6–15 | 10 stages | ~75 sec | Stages 10 & 15 | **Sanctuary Rank 3** + Unlock Rank 3 upgrade caps |
| **3. Quarantine Zone** | Stages 16–30 | 15 stages | ~90 sec | Stages 20, 25 & 30 | **Sanctuary Rank 4 (Stronghold)** + Unlock Rank 4 caps + Hard Mode |
| **4+. Deep Zone** *(Post-Launch)* | Stages 31–50 | 20 stages | ~90 sec | Every 5 stages | Future expansion content |

### Modular 2-Lane Boss Encounters
Bosses hold the far end of the road, reposition between lanes, and cycle through three readable states:
1. **Add Phase:** Spawns supporting zombies down the lanes while shifting position.
2. **Telegraphed Attack:** Highlights a targeted lane with a clear vermillion warning before unleashing a heavy strike or hazard, forcing the player to dodge into the safe lane.
3. **Vulnerable Window:** Pauses briefly to allow focused DPS dumps and Grenadier bursts.

| Stage | Boss | Attack | Counterplay |
| :--- | :--- | :--- | :--- |
| 5 | **Roadblock** | Slams the squad's lane | Leave the marked lane |
| 10 | **Tanker** | Leaves burning pools in alternating lanes | Weave |
| 15 | **Foreman** | Hides behind a barricade and uses both attacks above | Break the barricade in time for a full window |
| 20 | **The Siren** | Channels a scream in the other lane while Runners rush yours. If it finishes, a large wave comes | Shoot her until the magenta bar is empty. A grenade counts three times |
| 25 | **The Wardens** | Two bodies, one per lane, one health bar. The shielded one takes no damage and slams its lane. The shield blinks, then swaps | Stay in front of the open one. A grenade breaks the shield and opens both |
| 30 | **Patient Zero** | Infected pools, then the scream, then it takes a whole lane while a Heavy walks down the other. The next phase starts at 66% and 33% health, and always opens a Vulnerable Window | Everything learned so far |

Every boss must be beatable without a Grenadier.

**The Skill Button:** a worn canvas pouch with a real grenade in it. While the skill recharges, the flap is closed and a stitched seam fills up around it, with the seconds on top. When it is ready, the flap opens and the grenade is there. It answers a tap that came too early.

**The Shield:** one plain, curved pane of soft blue light, a little ahead of the hero and exactly as wide as the area that stops zombies. It rises quickly and breaks into thin slivers. No hexagons, lines or signs. It is the one exception to the rule that nothing in the game looks like science fiction.

### Story
Told only through short radio lines from one dispatcher at Sanctuary, at the start of a stage and when a boss arrives.

| Stages | Sector | Story |
| :--- | :--- | :--- |
| 1-5 | Outskirts | Routine supply runs. The Roadblock is an accidental ambush, so nothing on the radio warns of it |
| 6-15 | Industrial Corridor | Sanctuary's council noticed. Reopen the fuel route, then remove the Foreman |
| 16-20 | Quarantine: Checkpoint Row | Medicine convoys vanish. Something is calling the herds: the Siren |
| 21-25 | Quarantine: The Wards | The medicine is behind a line that dead guards still hold |
| 26-30 | Quarantine: Ground Zero | Find where the outbreak started, and end it |

### Replayability & Endgame (Zero Extra Art)
* **Endless Mode ("Scavenge Run"):** Opens once the first boss (Stage 5) is cleared. Until then the menu shows it with a padlock and what opens it. Secondary optional mode for relaxed Scrap farming, Specialist hunting and personal bests (distance, time, kills) outside the main campaign. Every **90 seconds** an extraction window opens for **12 seconds**: extract to end the run as a success, or push on and risk the deployed squad. The offer takes the timer's place at the top of the screen, so it never covers the road, and does nothing unless it is tapped. The camp pickup then comes to pick the squad up. Extracting pays **20% more Scrap** on everything the run earned; dying pays no bonus. Online leaderboards are planned for later and still need decisions (`Docs/E0_Plan.md`).
* **Hard / Nightmare Mode:** Unlocks across Locations 1–3 upon clearing Stage 30, doubling campaign length with tougher scaling and higher Tier 3 Specialist drop rates.
* **Easter Egg, "The Last Mile"** *(planned, after the next phone build)*: Tapping the title five times starts a one-button game on the paper map. The truck jumps over wrecks, barriers and craters for exactly one mile (1,609 m, about a minute) and ends at HOME. It pays 50 Scrap for the first finish only, then it is about the best time.
* **Achievements** *(planned, Phase 5A)*: 15 to 20 on a wall in the camp. They unlock looks for the hero (hair, clothes, gear), never power.

---

## 6. Active Squad Specialists & Combat Traits

Rescued survivors are **active combat Specialists** who deploy physically alongside the player's squad on the highway—completely replacing off-screen menu timers.

### Specialist Classes
Each class solves a specific 2-lane spatial problem with zero role overlap:

| Class | Control Type | Highway Role & Tactical Value |
| :--- | :--- | :--- |
| **Sniper** | Passive | Prioritizes the highest-HP enemy or fires piercing shots down-lane—eliminating Heavy Tanks and cutting through deep single-file zombie stacks. |
| **Engineer** | Passive | Provides cross-lane cover by targeting threats in the *opposite* lane (or deploying brief cross-lane fire)—buying critical seconds while the player focuses on a boss, tank, or Scrap Vault. Hits a boss only when the squad is in its lane and the other lane is clear, so he never replaces committing to a lane. |
| **Grenadier** | Manual Active Button *(Phase 5A: automatic, and the button moves to the player's own character)* | Triggered on demand via a single corner button (or PC hotkey) on a cooldown timer—wipes dense lane swarms, cracks stubborn gates before impact, or punishes exposed bosses. |

### Tiers (Tier 1 – Tier 3)
Rescued Specialists roll a **Class**, a **Tier (1–3)**, and a set of **Combat Traits**. A class the roster has nobody of is three times as likely. The roster may hold several of one class, but only one of each can deploy, and no two Specialists in it share a name:
* **Tier 1:** Baseline class output; rolls a mix of minor positive perks and flaws.
* **Tier 2:** Improved class output; stronger perks with fewer or no flaws.
* **Tier 3:** Peak class output; guaranteed high-tier positive traits with zero flaws, making them prized extraction targets.

### Live Highway Combat Traits
Legacy survivor traits are repurposed into live highway modifiers so every Specialist drop feels distinct:
* **Pack Rat (Tier 1–3):** Multiplies Scrap earned from enemy kills and Scrap Vault Gates while this Specialist is deployed.
* **Optimist (Tier 1–2):** Boosts squad morale, reducing Specialist ability cooldowns (faster Grenadier recharge and Engineer cross-lane cadence).
* **Clumsy (Lower-Tier Flaw):** Slightly reduces firing cadence or slows ability recharge.
* **Loud (Lower-Tier Flaw):** Attracts denser zombie waves during the raid—creating natural high-risk/high-reward synergy if paired with *Pack Rat* (tougher lanes, bigger Scrap payout).

---

## 7. Sanctuary Hub, Building Tabs & Permadeath

### Single-Screen Evolving Hub
Sanctuary is a pre-built, single-screen hub—not a freeform grid base-builder. The hub is a small walled camp seen from above at 45 degrees. Its **four buildings** are tapped directly. The camera glides in, the building opens with whoever runs it on the left, and its upgrades drop down on a steel shutter on the right: a gunsmith in the Armory, a nurse in the Hospital, a mechanic in the Workshop, and at the Campfire nobody but your own crew. All of them, and the buildings themselves, change with the Rank. Four tabs along the lower edge lead straight from one to the next. Except for the Campfire, their names are painted on signs in the camp, and a faint, breathing halo on the ground marks everything that can be tapped. Ready Specialists sit around the campfire with their weapons put down, Recovering ones lie in beds outside the Hospital, and a Downed one leaves an empty seat. Lamps over the gate show the Sanctuary Rank. A marker appears over a building only when somebody is Downed, on a FINAL CHANCE or has to be dismissed. Scrap shows inside every building. Raids launch from the Main Menu, not from the hub. The Main Menu stacks Campaign, Endless and Sanctuary under the thumb. The Sanctuary button shows Scrap, a small Rank badge and, beside it, any Downed or FINAL CHANCE alert. Settings is a gear in the top corner of the Main Menu, and nowhere else. It opens on the same steel shutter, with flip switches. The hub has a Back arrow in that corner, which goes back to the menu view the player came from. Once Stage 30 is cleared, Endless takes the top spot and Campaign turns gold: *CAMPAIGN COMPLETE*, still replayable, with more sectors to come.

### The Four Sanctuary Buildings
* **Armory (Firepower):**
  * *Fortify Ammo:* Permanently raises starting bullet damage floor.
  * *Combat Training:* Permanently raises the number of rifles the squad starts with.
* **Hospital (Survivability & Trauma Care):**
  * *First Aid Kit:* Permanently raises starting squad HP and shield capacity.
  * *Rescue Stabilization:* Houses newly extracted Specialists recovering for 1 run.
  * *Trauma Care:* Manages downed Specialists and the One-Time Medevac (`Scarred`) save.
* **Workshop (Logistics & Scavenging):**
  * *Scrap Scavenging:* Permanently raises Scrap from pickups (+1 each), Scrap Vaults (+10%) and kills (+5%) with every level bought.
  * *Squad Slot Unlocks:* Expands active Specialist deployment slots (`1 → 2 → 3`).
  * *Future Utility Perks:* Home for specialized late-game perks (e.g., Gate Hacking).
* **Campfire (Squad Loadout & Roster):**
  * *Squad Slots:* Deploy, swap and rest Specialists. Under each one stand their own trait effects, and *LOST IF YOU FAIL* if they are Scarred.
  * *Roster:* Everyone who is not deployed, the highest Tier first, then the better traits, then by class. Recovering and Downed come below. Every card shows a portrait in a square frame in the color of the Tier (steel, blue, gold), with a sign for the class. A tap on the card deploys. Holds up to **6** Specialists. A rescue can push it over the cap. Then the results screen can dismiss the newest recruit, and no raid can launch from the menus until someone is dismissed.

### Upgrade Caps & Prices
Sanctuary progress is called **Rank**, because Tier belongs to Specialists. (The code still says Tier.) The Rank is always worked out from campaign progress and never saved. All values live in one asset, `SanctuaryConfig`.

| Rank | Unlocked by clearing | Fortify Ammo, Combat Training, Scrap Scavenging | First Aid Kit |
| :--- | :--- | :--- | :--- |
| **1** | Start | Level 5 | Level 2 |
| **2** | Stage 5 | Level 10 | Level 3 |
| **3** | Stage 15 | Level 15 | Level 4 |
| **4** | Stage 30 | Level 20 | Level 5 |

* **Upgrade Prices:** 50 Scrap, plus 25 for each level already bought. First Aid Kit costs 150 Scrap, plus 100 for each level already bought. Every level above the Rank 2 cap costs 1.6 times as much, rounded to 5 Scrap, because income is much higher by then.
* **Kill Scrap:** Each kill pays 1 Scrap, plus 0.1 for every 10 kills in the raid, up to 1.5 in the campaign and 2 in Endless.
* **Squad Slots:** The second slot costs **300 Scrap** at Rank 1; the third costs **800 Scrap** at Rank 2.
* **Grandfathering:** Levels above the current cap (from older saves) keep working. Buying is blocked until the cap catches up.

### Milestone-Driven Visual Evolution
Sanctuary's visual aesthetic evolves across **4 cohesive visual ranks** tied directly to clearing campaign Locations (Starting Ruins → Rank 2 Outpost → Rank 3 Fortified Camp → Rank 4 Stronghold). Clearing a Location Boss simultaneously upgrades the camp's appearance and unlocks the next rank of Scrap upgrade caps in the Armory, Hospital and Workshop.

**The camp lives.** Nobody stands still: the crew breathes, looks around and talks a little at the fire when there is company, patients turn in their sleep, and vendors work. The player has a corner of their own that grows with the Rank, from a crate and a bedroll to a small shed, and later becomes the way to the hero's own screen. Now and then somebody waters the plants, or a zombie shuffles past outside while a guard follows it with their eyes. It never gets in. At Rank 4 the crew has nailed *HOME*, four letters made of old boards, over the name on the gate. All of it is small and slow, and none of it needs the player.

**The main menu shows the way home.** The vehicle of the next stage rolls toward Sanctuary in the evening, in the middle of the road. The hero sits in its open back and faces the player: keeps watch with the pistol up in both hands, checks it, brushes the hair back, looks around, and feels every bump. Exactly the Specialists who are equipped walk around it. The gate ahead is the one of the player's own Rank. Where the squad goes in alone (Stages 26 to 29), the camp's pickup brings them home.

**After a win** the hero brings the pistol up beside the head, still in both hands, and everyone else lowers their weapon.

**The campaign is a paper road map** with all 30 stages, from HOME at the lower end to Ground Zero at the upper one. Cleared stops are crossed off, bosses are circled in red, what lies ahead is faint, and the vehicle stands at the next stage. Below it: what the stage pays, who goes, who is at risk, and START RUN. Endless is a loop somebody drew beside the road after Stage 5. The squad writes on the map: warnings at some bosses, and beyond Stage 30 the road is out *for now*. After every boss and some other stages they leave a remark, such as *FINALLY!* It shows on the results, stays on the map, and one of them says it on the way home in the main menu.

**The HUD is one line on paper, and it reacts:** health flashes, drains and beats when it gets low, and has a blue edge while the shield is up. The vehicle of the stage drives along a strip of the map to its stop. Scrap lights up in gold with every gain. No countdown. In Endless the meters take the middle, and the bar below them shows when the next extraction opens.

### Recovery & Roguelite Permadeath: One-Time Medevac (`Scarred`)
* **No Real-Time Recovery Clocks:** Newly rescued Specialists stabilize at the Hospital and automatically become `Ready` after **1 completed run**.
* **Downed Specialists:** Failing a raid downs all equipped Specialists, placing them in Hospital Trauma Care.
* **Stage 1 Exception:** Until Stage 1 is cleared, a defeat in any mode, Endless included, downs nobody and the squad stays deployed. A Specialist being rescued in that raid is still lost.
* **One-Run Bleed-Out:** A downed Specialist can wait through **1 more run**. After that run they are on their **FINAL CHANCE**: they can be saved on the results screen or in the Hospital. Anyone still untreated when the next raid starts is lost. If nothing on offer can still save them (Scrap in hand, a ready Medevac ad, or doubled run Scrap), they are lost at once.
* **One-Time Medevac:** Players can save a downed Specialist **once** by paying a Scrap fee (75 / 150 / 250 for Tier 1 / 2 / 3) or watching an optional Rewarded Ad.
* **The `Scarred` Tag:** A saved Specialist returns to the roster permanently marked **`Scarred`**. The frame of their portrait is broken, with blood running into the picture.
* **Status Badges:** `Tier 3`, `Scarred`, `Recovering`, `Downed` and `Final Chance` always show as the same colored, labelled badge on roster cards and in the Hospital. Squad Slots show the Tier and `Scarred` through the frame of the portrait.
* **Every Specialist is a person:** each of the 44 names has a face of its own, with the same hair, skin and beard on the road, in the camp and on the portrait. In the camp they are off duty, without helmets and hoods. Whoever recovers lies in a bed outside the Hospital.
* **Permanent Loss:** If a **`Scarred`** Specialist goes down a second time, they are **permanently lost**. This protects players from harsh one-mistake frustration while preserving high-stakes roguelike tension whenever a rare Tier 3 Specialist is taken back onto the highway.

### First Minutes: Just-in-Time Tutorial
A new player learns on the highway. There are no pop-ups, no dark overlays and no pause. Each beat appears when it first matters, ends once it is learned, and is remembered in the save. At most one button is lit on a screen.

| Beat | When | Shown as | Until |
| :--- | :--- | :--- | :--- |
| `SwitchLanes` | First run | A ghost hand dragging across the squad | First lane change |
| `OtherLane` | First hit by a zombie that crossed over from the other lane | Radio line | Shown once |
| `Blast` | Skill ready and 3 enemies in range in the squad's lane | Light behind the skill button | First use |
| `FirstRescue` | A rescue comes into view | Radio line | Shown once |
| `FirstExtract` | First Endless extraction window | Light behind the Extract button and a radio line | Shown once |
| `FirstSpend` | Stage 2 or later won, with Scrap for an upgrade and none bought | Light behind Sanctuary, then Armory, then Fortify Ammo | Any Sanctuary purchase, or two results screens |
| `FirstDowned` | First casualty on the results screen | One sentence above the Medevac buttons | Shown once |

* **Tuning:** words, delays, repeats, stage limits and on/off are all in `Assets/Resources/TutorialConfig.asset`.
* **Older saves:** beats about the basics stop at Stage 1, 3 or 5. Rescue, Medevac and extraction can still show once.
* **Radio:** tips wait for the stage's own line and never play during a boss fight.

---

## 8. Free-to-Play Monetization Philosophy

Monetization is built strictly around **opt-in Rewarded Video Ads**—zero forced interstitial ads, zero energy systems, and zero artificial real-time wait walls. The game must be complete with ads switched off. **2x Scrap**, **Emergency Medevac** and **Second Wind** exist today as mock ads behind `IRewardedAdService`. A live SDK follows in Phase 5:
1. **2x Scrap (Post-Run):** Pays the raid's collected and kill Scrap a second time, once per raid. Stage rewards and the extraction bonus are never doubled, so ads help without replacing play.
2. **Second Wind (Mid-Run):** Once per attempt, on boss stages only: revive at 50% HP with a shield and 2.5 seconds of immunity, at any point in the stage.
3. **Emergency Medevac (Hospital & Results Screen):** Optional ad alternative to spending Scrap on a downed Specialist's one-time save.

---

## 9. Explicit Cut List (Legacy Systems Retired)

To keep the codebase and design strictly aligned with v4.0, the following concepts from earlier prototypes are permanently retired:
* Off-screen timed survivor missions, mission countdown clocks, and mission-percentage win/fail RNG rolls.
* Off-screen random survivor permadeath upon mission failure.
* The secondary "Materials" currency and building-tier lockouts gated behind idle timers.
* Passive off-screen "walk-past" leak damage without close-range zombie convergence.