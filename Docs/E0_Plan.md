# Phase 4E: Living World & In-House Visual Identity

## Context (from the start of 4E, 2026-12-24)

D5 is complete and gameplay is frozen. The highway still shows cylinders, capsules and cubes on an empty road, and Sanctuary is four flat buttons on a dark background.

We no longer plan to buy asset packs, so what 4E builds **is** the game's look. The bar is commercial-grade low-poly, not placeholder. Combat must not change: all 32 files in the golden batch stay byte-identical at every checkpoint. That was `D3_30stage` up to E2a, and is `E2a_shield` from the shield wall on (see E2 details).

**Decided by you** (light, type colors and gate shades were replaced later, see decisions 5, 9, 10 and 12 below)
- **Zombies:** pale flesh, with the type color on torn clothing.
- **Light:** dusk in every biome, roads at about L* 35 to 42.
- **Gates:** meanings stay as D4 taught them, in colorblind-safe shades.
- **Damage numbers:** all stay. This replaces rulebook point 10 for Heavies and bosses.

---

## Where we stand (2026-12-26)

**Start here in a new session.** This part always describes the current state. The table "E5 and E6 steps" has the whole order.

- **Done:** E0 to E4, Sanctuary steps 1 to 5e, and step 6, the pacing, which passed on 2026-12-26. 5e passed on 2026-12-26: a plain blue shield, the pistol up in both hands after a win, and a main menu in which the hero rides home in the vehicle. It also carries two fixes: the squad no longer slides back and forth when the frame rate changes (`CameraFollow`), and development builds no longer throw an error on every frame (`FrameRateLabel`). The APK of 5d has neither. All 32 golden files matched.
- **Pacing in numbers**, from 240 campaigns (`SwarmOutput/E6_240`) against 64 from before (`E6_base`): 89.3% of stages won without ads (88.6% before), boss stages 90.1% (91.4%), 40 minutes on the highway (40). Nothing is coming at the squad for 4% of an Endless run (54%) and 10% of a normal stage (33%). Endless with Stage 8 gear is about 9% shorter.
- **Now:** step 7, the regular phone build. It carries the pacing, the 5 soldiers and both fixes of 5e. The user watches for the rubberbanding on the phone.
- **Rules that came out of it:** a zombie starts as far away as it walks until it meets the squad (`Spawner.Walk`), but never behind the next gate in its lane, nor behind a survivor it guards. Soldiers have no colliders, and their flashes have a random generator of their own, so visuals can no longer change what spawns.
- **The order:** 7 phone build, 7b Easter egg, 8 tablet and PC, then Phase 5A.
- **Phase 5A in short** (details under "Logged for later"): prologue and story rewrite after the user's story brief, choice and looks of the hero, the active skill moves to the hero, bosses with outlines of their own and a stronger Patient Zero, rescued survivors who join the crew, pause and retreat, achievements, a memorial wall, online leaderboards for Endless, and the balance pass.
- **Checks:** the Play Mode checks of steps 4b to 5d are kept in `ArtReview/Checks` (not in git). They were written for one session, so paths to its temporary folder inside them have to be adjusted. The golden check is in `Docs/SwarmPrep.md`, and the golden batch is `SwarmOutput/E6_pacing`.

---

## Status and approved adjustments

**Status:** E0 to E4 are done. This part and everything below keep the decisions in the order they were made. Where two disagree, the newer one counts.

**These four adjustments were made when E0 was approved:**

1. **Walk phase and road travel (5.1).** Checked in code: `PlayerMovement` really moves the squad forward in world Z and `RoadManager` recycles 50 m tiles around it. Still drive the squad's walk from travelled distance through a global `_RoadScrollDist`, and settle into a braced stance when movement stops. Zombies use their own progress along the road.
2. **Bloom headroom (5.1).** Cap lit *diffuse* below the 1.0 bloom threshold. The mesh's glow mask may go above 1.0 on purpose, for focal details: emitter pods, Vault inner light, Spitter glow, boss flashes.
3. **No runtime material clones (5.2).** `HitFlash` and `PulseRing` only ever assign `sharedMaterial` or `sharedMaterials`, never `.material`, in every flash and resting-tint state.
4. **Testing and later checkpoints.**
   - E0 phone test: compare `0.8 render scale + 4x MSAA` with `1.0 render scale + 2x MSAA`, and pick the cleanest bevels at 60 fps.
   - E4: the yellow Overdrive gate (`#F0E442`) gets a dark recessed backing behind its icon.
   - E5: the real roster Specialists sit at the Campfire from Rank 1 onward, not only at Rank 4.

**Decided on 2026-12-24, when E0 started. These win over everything else in this file:**

5. **Gate colors.** The colorblind-safe palette is dropped. E4 picks colors for the greatest difference between gates, and from the road and enemies.
6. **Blood instead of a hit flash.** Every bullet that hurts an enemy or boss throws a burst of stylized blood, more on a kill. A shield or barricade throws sparks and still flashes. Gates keep their hit flash.
7. **Muzzle flashes** look like real ones: a white-hot core, a tongue of flame along the barrel and side spikes.
8. **Graphics presets** in Settings on phones: Low (0.7 scale, 2x MSAA), Medium (0.8, 4x, the default), High (1.0, 2x) and Ultra (1.0, 4x, sharper soft shadows). They replace the choice between two settings in adjustment 4.

**E0 passed its playtest on 2026-12-24.** Medium stays the default graphics preset. The Frame Debugger check of zombie batching was closed in E2b (see E2 details).

**Narrative-driven art direction, decided on 2026-12-24 for E1 onward. These win over the old rules for dusk, type colors, 25 L* and triangles anywhere below:**

9. **Story over formulas.** The 25 L* difference is no longer pass or fail, and uniform color-coding is gone. `ArtReview` contrast and grayscale sheets are an informal readability check. `Last Mile Retention and Design.md` is a break-glass reference, not a rulebook. Threats and rewards must still read at a glance, and gates stay as distinct as possible (adjustment 5).
10. **Varied sectors, grounds and times of day.** No more dusk in every biome. Each campaign sector has its own named place, ground, light and time of day, and changes from stage to stage on the way to its boss.
11. **Riflemen evolve with Sanctuary Rank (E2).** Four Rifleman meshes, from desperate civilians in shredded clothes at Rank 1 to the armored Sanctuary Guard at Rank 4. Specialists still change by Tier 1 to 3, male or female from `survivorName`. The E0 models stay until E2.
12. **Turned civilians and mutations (E2).** No uniform type-colored shirts on Shamblers. Male and female Shamblers wear 3 or 4 torn civilian palettes in vertex colors, with one shared material and batch. Runners are an agile mutation, Heavies a bloated one, and Spitters are gaunt with a glowing, swollen throat.
13. **Relaxed triangle targets**, as a guide:

| Item | Triangles |
| :--- | :--- |
| Rifleman, Shambler, Runner | 900 to 1,200 |
| Leader, Specialists, Heavy, Spitter | 1,500 to 2,200 |
| Gates | up to 3,500 |
| Bosses | 3,500 to 7,000 |
| Roadside in view | up to 30,000 in 12 draw calls |

**Logged for later (not part of E1):**
- **E2, zombie hit reactions:** a quick recoil or flinch on `Visual` when a bullet lands, on top of the blood. Visual only: no effect on colliders or movement, 0 B per frame, off under `SWARM_SIM`. `HitPunch` already swells and holds `Visual` for 0.04 s, but `ZombieLogic` only calls it for Heavies. The two must share `Visual` cleanly and reset when a zombie returns to the pool.
- **E2, background Rifleman tracers:** subtle pooled tracers, staggered and sparse so they never compete with the Leader's and Specialists' shots. 0 B per frame, off under `SWARM_SIM`. Specialist tracers already use `PoolManager` and `PooledEffect`. Never add or remove a `UnityEngine.Random` call for them, because spawns share it.
- **Rifleman squad cap:** done in step 6, earlier than planned. At most 5 are seen, who join at 1, 3, 6, 10 and 15 extra rifles (`PlayerVisuals.JOINS_AT`). Firepower counts every rifle.
- **Post-4E / Phase 5A, mid-run Pause and Retreat:** pause during a run, then Continue or Exit Level. Exiting damages the deployed Specialists, after a clear warning and a second confirmation, so nobody can bail out of a bad run for free. To decide in 5A:
  - Does "damages" mean Downed, as in a defeat? A `Scarred` Specialist would then be lost for good.
  - Does the Stage 1 exception apply, is collected Scrap kept, and how does it sit beside Extract in Endless?
  - Only `RunManager.EndRun` pays out or changes the roster, so force-closing the app mid-run costs nothing today. Retreat needs an answer to that, or players will use it instead.
- **Post-4E / Phase 5A, prologue, core cast and story rewrite:**
  - **Prologue:** a short, narrative-driven prologue replaces the current abstract first-run tutorial. Likely one seamless run, or a few quick chained beats, that ends by reaching Sanctuary. That naturally unlocks the camp with a small starting Scrap stash, lets players pick their own main character (leaving room for optional customization), and pairs them with the Grenadier for today's Stage 1.
  - **The rescuer (prologue character):** not a throwaway tutorial model. She gets intentional character design and a recurring role in the main story, as the runner who brought the player into camp.
  - **Core cast:** the player is *not* a camp commander, just a capable supply runner. "Leader" is only a code and gameplay label. Three recurring figures anchor the story: the **player (supply runner)**, the **rescuer (veteran runner)** and the **actual Camp Leader**. They guide the player across the campaign with real back-and-forth radio dialogue on missions, with room for them in Sanctuary.
  - **Decided on 2026-12-25, the leader's power:** the active skill moves from the Grenadier to the player's own character. The player picks one power on the character screen, and new ones can come from bosses. The Grenadier then lobs grenades by himself at the thickest group in the lane, on his own cooldown, so all three Specialists are automatic. `SkillButton.SetSkill` already takes any picture and color. Still open:
    - Which powers. None may copy a gate (Shield, Overdrive).
    - The Siren counts a grenade three times and the Wardens' shield breaks on one. The Reset gate only appears with a Grenadier. All three need a new rule.
    - It needs a save field, a new golden batch and a balance pass.
  - Open points for 5A:
    - It replaces the D5 first-run tutorial and the single dispatcher behind today's radio lines (GDD section 2).
    - Starting Scrap and an earlier Grenadier change the economy and the `SWARM_SIM` saves, so they need a new golden batch.
    - A chosen character needs a save field.
- **Endless unlock and button (noted on 2026-12-25):** today's "Endless unlocked" notice is too bland. The unlock should celebrate the player, and the Endless button should react and invite them to tap it and play the mode. Within the tone rules: weight, light and embers, no confetti.
- **Endless online leaderboards (noted on 2026-12-25):** players ranked with their hero icon, nationality and stats (distance, kills, time and so on). To decide:
  - Which online service and sign-in, and how to keep cheated scores out.
  - Privacy: nationality chosen by the player, consent, and the store data forms.
  - The hero icon depends on the character choice in 5A. Kills and time may need new save fields.
- **Phase 5A, rescued survivors join the crew (noted on 2026-12-25):** a picked-up survivor no longer just despawns. They walk over to the squad and finish the run as a rifleman, in their own clothes and with a rifle, then become a Specialist after recovering. A short flicker or animation on pickup tells the player it worked. To decide: whether they add firepower or are only seen, and how they count toward the Rifleman cap above. An extra shooter or collider changes combat and needs a new golden batch.
- **Phase 5A, boss rework with the balance pass:** Tanker, Foreman and Patient Zero share the Heavy's outline (wide hunched torso, long arms, low head), which gets generic over time. Each boss gets an outline of its own. Patient Zero is too weak for a finale and no taller on the road than the rest: he becomes far bigger and harder. Size affects hitboxes, so this changes the golden batch.
- **Cleanup, once the designs are final:** the user keeps all old files for now, in case a design falls back. Nothing uses these 36 since E4, and earlier phases left more (old `Boss_*`, `Road_*` and `Dash_*` materials, for example). Check references again before deleting.
  - `Assets/Materials/`, each ending in `_Mat.mat`: `Green_Gate`, `Gold_Vault`, `Cyan_Shield_Gate`, `Orange_Overdrive_Gate`, `Violet_Reset_Gate`, `Cyan_RunThrough`, `Orange_RunThrough`, `Violet_RunThrough`, `Gate_DarkSteel`, `Gate_Steel`, `Gate_Sand`, `Gate_Timber`, `Yellow_Scrap`, `Orange_Blast`, `Sniper_Tracer`, `Engineer_Tracer`, `Overdrive_Tracer`, `Pale_Tracer`, `Olive_Grenadier`, `Road_Dash`. Also `GatePaint.png`.
  - `Assets/Prefabs/GreyboxMeshes/`: `Gate_Checkpoint0` to `2` and `Gate_Roadblock0` to `2`, each `_Paint` and `_Trim`, `Gate_Shutter`, `Chevrons`.
  - `Assets/Prefabs/GateIcons/Bolt.png`.
  - Since step 5e: `Assets/Prefabs/GreyboxMeshes/ScrapShield.asset`. Nothing loads it.
  - Since step 4b: the 18 old portraits in `Assets/Resources/UI/Portraits/` (`Sniper1_F.png` and so on), `UI/Ring.png` and `UI/Disc.png`. Since step 5a, `Camp1_CampfireSign.asset` to `Camp4_CampfireSign.asset` `TitleRoad.png` and `TitleHorizon.png`, which are not in a build. They are in Resources, so they still go into every build: clean these up before the next APK.
  - Also since step 4b, in `Assets/Prefabs/Camp/`: `RankLamp.asset` and `Camp1_Signs.asset` to `Camp4_Signs.asset`. Nothing loads them, so they do not go into a build.
- **E2, "Leader" visual identity:** the player's `Leader` model is a grounded, distinct **supply runner**, not a military officer or faction commander. It must match the story above and the Rank 1 to 4 progression.
- **5A, hero customization (noted on 2026-12-26):** the hero's own corner in the camp, built in step 4b part B, becomes the way in. The haircuts, beards, skin tones and small features of `PeopleArt.cs` are separate pieces on a separate head, so the hero can choose from the same ones.
- **5A, a memorial wall (noted on 2026-12-26):** the names of the Specialists who were lost, somewhere in the camp. Needs a new save field.
- **5A, achievements (decided on 2026-12-26):** about 15 to 20, on a wall in the camp, as unlocks for the look of the hero (hair, clothes, gear), never power and never only Scrap. Together with hero customization and the memorial wall.
- **5A, the story brief:** written, in `story_brief.md`, `story_script.md`, `story_outline.md` and `character_looks.md`. Remarks, notes on the map, the ending and subtle hints follow it.
- **5A, powers and upgrades (noted on 2026-12-26):** today's upgrades are mostly bigger numbers, and only the Squad Slots feel exciting. Hospital levels after the first one are hardly worth buying. The user's verdicts on the first ideas:
  - **Yes:** Adrenaline, a hero power that slows time. Calling the truck to plow through a lane, once only and unlocked late, as a way out of a lost fight.
  - **Maybe:** piercing shots, as an upgrade of their own.
  - **No:** exploding kills (too close to the Specialists), a shield that knocks the lane back or faster fire at low health in the Hospital, swapping gates in the Workshop (gets in the way of playing), and a flare that lures zombies into one lane (they end up in the squad's lane anyway).
  - More ideas are needed. A new one must not copy a Specialist or a gate, must not interrupt the run, and must make sense with two lanes and convergence.
- **5A, Back during a run:** the phone's Back button opens the pause menu, which only arrives in 5A. Until then it does nothing mid-run.
- **Sequencing:** decided after Outskirts passed: Industrial (done), then Quarantine (done), then E2 in two gates: **E2a Survivors** (done, passed on 2026-12-25), then **E2b Zombies** (redesigned as beasts after the first version was rejected, done, passed on 2026-12-25). **E3 Bosses and convoy** and **E4 Gates and Vault** passed on the phone on 2026-12-25 and run smoothly. **E4b** (skill button, Endless unlock) is built. **E5a to 5c** passed as well, see "E5 and E6 steps". Each later gate rechecks how well the figures read.
- **Phone builds:** no APK for the Industrial and Quarantine gates. They rely on Mobile-pipeline `ArtReview` sheets, Play Mode checks and the golden check. The builds so far: E0, E1 Outskirts, E2, E2b, E4, and an extra one for 5d on 2026-12-26.

**Changed while building:** a pulse ring has one authored material per color instead of six per ring. It fades through its own flat Y scale, so no material asset is ever written to at runtime.

**Standing rules:** you run every git command that changes something. No scene YAML by hand. `SAVE_VERSION` stays 1. A golden mismatch stops the work.

---

## 1. Audit

### Rendering
| Found | Meaning for 4E |
| :--- | :--- |
| URP Forward+, SRP Batcher on, HDR on, no lightmaps | Good base |
| **The Editor renders with the PC pipeline** (full resolution, ambient occlusion, soft shadows, 4 cascades). Android uses `Mobile_RPAsset`: 0.8 scale, hard shadows, 1 cascade, no ambient occlusion | Every review shot so far flattered the game. 4E reviews run on the Mobile quality level |
| Anti-aliasing is off in both, and at the camera | Thin bevels will shimmer. E0 tests two MSAA and render scale settings on your phone |
| Bloom starts at 1.0, but the sun is 1.5 to 2.0 | Bright paint can bloom today. The new shader must cap lit surfaces below the threshold |
| 65 materials, nearly all URP Lit or Unlit with one flat color | Vertex colors let most models share one material |
| Flat ambient and fog per biome in `BiomeData`. **Six looks across three locations** | The value rules apply to all six |

### `MaterialPropertyBlock` (2 uses)
1. **`HitFlash.cs`**: zombies, bosses, gates, the rescue and the leader. It is also set *permanently* as a resting tint: damaged and locked gates, locked rescues, boss phases. Those renderers never return to the SRP Batcher.
2. **`PulseRing.cs`**: gate, Vault and scream rings, every frame they show. Not an enemy, but easy to fix the same way.

### Models
- **Figures** are 1 m primitives, 12 to 832 triangles. The Heavy (`HeavyBrute`, 232) is the only modelled one.
- **Bosses** are 2 to 9 primitives, with up to 10 material slots each.
- **Barricades** (`GateMeshes`) have good shapes and three damage stages, but plain boxes with no bevels, no occlusion and hard normals everywhere.
- **Run-through arches** are 3 stretched cubes plus chevrons. **The Vault is one scaled box** with an icon and a number.
- **Shutter and padlock** animate in `Gate.MoveShutter`. They stay as they are.
- **`ReadabilityArtGenerator`** already saves meshes and sprites without breaking references (`SaveMesh`, `SaveSprite`). Reused.
- **Sanctuary hub** (`CampUI`) is UI only. The Main Menu backdrop has the closest thing to our style: vertex-colored figures, truck and camp, about 180 vertices per figure, unlit.
- **`GateDebris`** throws plain cubes.

### What the camera sees
The camera looks down 32 degrees from 15 m up. We mostly see **tops of heads, shoulders and backs**. A 2 m figure is about 150 px tall next to the squad and 75 px at 40 m. So:
- Silhouette features need at least 12 cm, and bevels 4 to 6 cm. Anything finer is invisible on the road.
- Fine detail belongs to bosses, gates and Sanctuary.

### Contrast today (measured on screen)
| Actor | Road | Difference | Target |
| :--- | :--- | :--- | :--- |
| Shambler, L* 41 | Outskirts, 61 | 20 | 25 |
| Shambler, L* 41 | Checkpoint Row, 45 | **4** | 25 |
| Leader, L* 24 | Outskirts, 61 | 37 | Fails once roads are dusk, so he gets brighter |

---

## 2. Friction with Section 4

| Rulebook | Today | Plan |
| :--- | :--- | :--- |
| Road L* 35 to 55, saturation up to 30% | Outskirts 61, white lane dashes 91 | Dusk roads, worn dashes at about 60 |
| No pure flat color blocks | Red, orange, pink, magenta, lime and white bodies | Pale flesh plus cloth. Squad in muted gear with class accents |
| All power gates blue, green means healing | Green Riflemen, blue damage | Riflemen `#009E73`, damage `#0072B2`, Shield `#56B4E9`, Overdrive `#F0E442`, Reset `#CC79A7` toward purple, Vault `#E69F00`, danger `#D55E00` |
| Danger is vermillion with chevrons and a closing border | Pure red fill | Restyled. Infected bosses and screams stay magenta, acid is yellow-green since E2b, with a vermillion edge on anything that hurts |
| Telegraphs never shorten | Warnings start at 1.5 to 1.8 s, then shrink 12% per boss cycle, never under 0.7 s | **Unchanged**: it is gameplay, and still above the 680 ms floor. The final flash fits inside the existing time |
| Hit-stop by freezing time | `HitPunch` freezes only the visual | Stay visual-only, on real time, longest request wins. A global freeze would delay the player's input |
| Camera shake as trauma squared | Directional kick that already fades quadratically | Same strength curve, but keep the direction: a slam should push toward its lane |
| Reduced Flashes setting | Missing | Added in E0 |
| Numbers for special hits only | On every Heavy and boss hit | Kept, your decision |
| Regular-width fonts | Bebas Neue is condensed | Kept, it is the brand. Gameplay relies on icons |
| Environment never near black | Menu backdrop and hub sit at L* 8 to 16 | The budget covers the road and its edges. Sky, horizon and menu may go darker |

---

## 3. Rules for every checkpoint

- **Combat cannot notice:** prefab roots, colliders, component order, tags and spawn calls stay as they are. New art only replaces what is under `Visual`. Where a collider appears decides physics order, and with it the swarm results.
- **Randomness** in art uses seeded `System.Random`. Cosmetic runtime code is off under `SWARM_SIM`.
- **Memory:** 0 B per frame. Everything is built at scene start or pooled.
- **One figure = one mesh, one material, one draw call.**
- **Triangle budgets, to confirm on your phone in E0:**

| Item | Triangles |
| :--- | :--- |
| Rifleman, Shambler, Runner | 600 to 800 |
| Leader, Specialists, Heavy, Spitter | 1,000 to 1,500 |
| Gates | up to 3,000 |
| Bosses | 3,000 to 6,000 |
| Roadside in view | up to 25,000 in 12 draw calls |

- **Self-review loop, per model:** three quarter close-up, back view, real 9:16 gameplay shot, grayscale, plain black silhouette, three color vision simulations, and the measured L* difference. I list what still looks like stacked boxes, fix it, and repeat. You get the before and after sheets.
- **Contrast is measured** on the upper 60% of a figure, because boots are dark on purpose.
- **Gate at each step:** golden check, 0 B, zero Console errors, no scene YAML by hand, then I stop for your playtest and commit.

---

## 4. Roadmap

| Step | Work | You check |
| :--- | :--- | :--- |
| **E0 Shader and craft contract** | Section 5: shader, mesh kit, review tools, and one Shambler, one Rifleman and one barrier on a dusk Outskirts road | Is this the game's look? Is the phone smooth? |
| **E1 Biomes and roadside** | Three gates, one sector each: **Outskirts** (Stages 1-5), then **Industrial** (6-15), then **Quarantine** (16-30). Every stage gets its own ground, divider, light and about 8 roadside pieces. Details below | Mood, speed, clutter, and each stage feeling like a new place |
| **E2 Characters and zombies** | Leader, Rifleman, 3 Specialists by 3 Tiers in male and female variants, the stranded survivor, 4 zombies. Walk and lunge motion | Name every class, Tier and zombie from its silhouette |
| **E3 Bosses and convoy** | Six bosses with towering, uneven shapes and readable states. New lane warnings. A vehicle for every boss arc that follows the squad and comes for them after a win, without delaying input or the clock | Every attack readable with sound off |
| **E4 Gates and Vault** | See below. **E4b:** skill button and Endless unlock | Best-feeling Vault yet, shutter feel unchanged |
| **E5 Sanctuary and cohesion** | See below | Does each Rank feel earned? |

**E1 details, Outskirts: a day's journey away from Sanctuary**

| Stage | Place | Ground | Light |
| :--- | :--- | :--- | :--- |
| 1 | Camp road: fields, wire fences, scarecrow, water tank, farmhouse | Packed dirt, grass strip divider | Clear, cool morning |
| 2 | First houses: picket fences, mailboxes, boarded homes, parked car | Old patched asphalt, dirt edges | Pale late morning |
| 3 | The neighborhood: broken roofs, crashed cars, painted X marks, dropped luggage. Also the Endless look | Same asphalt, kerbs and sidewalks | Hard midday sun |
| 4 | The strip: gas station, motel, shuttered shops, storage units | Stained, littered street | Hot late afternoon, long shadows |
| 5 | The on-ramp: jersey barriers, wrecks, jackknifed truck. Roadblock | Wide highway | Red sunset, asphalt kept cool gray for the lane warnings |

**E1 details, Industrial Corridor: reopen the fuel route, then hunt the Foreman through the night**

| Stage | Place | Ground | Light |
| :--- | :--- | :--- | :--- |
| 6 | Service road: drainage canal, pylons, dead fuel sign, first warehouses | Concrete slabs, tar joints | Cold blue-gray dawn |
| 7 | Factory gates: lit windows, time clock, bus stop with dropped lunch boxes and hard hats | Old asphalt, rails along the edges | Pale early sun, thin mist |
| 8 | Container yard: stacks, some burst open, forklifts | Oil-stained concrete, painted bays | Hard, clear late morning |
| 9 | Rail yard and weigh station: tank wagons, a derailed train, a checkpoint | Rutted truck asphalt, gravel | Dusty afternoon, first smoke |
| 10 | Fuel depot: storage tanks, one burning, pipe racks. Tanker | Dark, scorched, cool gray | Sun behind black smoke |
| 11 | Ambush road: looted Sanctuary fuel trucks, cut fences | Skid marks | Last blue dusk |
| 12 | Drivers' stop: parked rigs, sprayed warnings, helmets on poles | Patched asphalt, gravel | Clear moonlight |
| 13 | Foundry: furnace halls, ladles, slag heaps, a tally of shifts | Cinders, steel plates | Deep teal night, amber glow far off |
| 14 | Scrapyard: crushed cars, magnet crane, floodlights, barricades | Packed dirt, steel plates | Pale floodlight, navy night |
| 15 | The Foreman's site: unfinished overpass, scaffolding, his stolen trucks. Foreman | Clean new concrete | First light, pale gold horizon |

**E1 details, Quarantine Zone: follow three lost medicine convoys to where it began**

| Stage | Place | Ground | Light |
| :--- | :--- | :--- | :--- |
| 16 | Outer cordon: abandoned checkpoint, queue of open cars, QUARANTINE boards | Patched asphalt, stop lines | Flat, pale overcast |
| 17 | First convoy: open, empty trucks, paint eaten away by Spitters | Asphalt with pale etched blotches | Sour yellow-gray haze |
| 18 | Second convoy: trucks, trees, poles and fences all flattened up the road | Muddy asphalt, drag marks one way | Cold rain gray |
| 19 | The Row: apartment fronts, barricaded doors, tents, overturned barriers | Trampled, littered street, sidewalks | Storm dusk, slate blue |
| 20 | End of the Row: leaning speaker masts, radio relay, dead screens. Siren | Wet dark concrete | Black-green storm night, cold lamps |
| 21 | Hospital road: avenue trees, ambulances, pharmacy, first inner fence | Clean old asphalt, puddles | Clear, washed morning |
| 22 | Guard camp: tents, watchtowers, riot shields still in line, TURN BACK | Dark gravel, duckboards | Hard white noon |
| 23 | The last order: NOBODY LEAVES, fences that face inward, shoes and bags at the wire | Concrete slabs, yellow double line | Low, cold late sun |
| 24 | Supply yard: the third convoy unloaded and stacked, cold stores, generators | Bay marks, steel plates | Blue hour, cold lamps |
| 25 | The last gate: concrete wall, towers, gate leaves swung open. Wardens | Neutral gray concrete | Clear night, searchlight pools |
| 26 | Past the line: overgrown city, trees through roofs, cars sunk in grass | Split asphalt, a strip of moss | Still, green-gold afternoon |
| 27 | Ward 1: beds and wheelchairs on the lawn, PATIENT 0 boards | Pale paving, faded blue line | Mauve dusk |
| 28 | The building: hospital wings on both sides, broken footbridge, a few floors still lit | Dark tile, steel strip | Charcoal night |
| 29 | The long night: streetlights burning all the way to the door | Smooth dark asphalt | Deep indigo, amber pools |
| 30 | Ground Zero: collapsed atrium, torn containment tents, ash. Patient Zero | Bare gray concrete, cracks | Silent white dawn |

- Convoy trucks and medical props are cream and teal. The cross is never red on white, because that emblem is legally protected.
- No bodies and no standing human shapes: they would read as enemies. Empty shields, beds and shoes tell it instead.
- No scenery uses magenta or pure red, so pools, screams and lane warnings keep those colors.

**E1, all sectors**

- Night is in the sky and fog, never on the road. Fire is amber, never red, and at least 9 m from the road center. Nothing ever spans the road, because the camera would look into it.
- Stages 11 to 15 are announced as *INDUSTRIAL CORRIDOR: NIGHT*.
- Radio lines stay as they are, and stage banners get no place names yet.
- All scenery meshes load with the campaign, in the menu too. The budget is 60 MB for 30 stages; above that, per-stage loading comes first.
- Measured on 2026-12-24: Outskirts takes 8.9 MB, Industrial 10.0 MB and Quarantine 17.3 MB. All 30 stages together are **36.2 MB**, so per-stage loading is not needed. This is scenery only: the models from E2 to E5 come on top.

**E2 details**
- **Two gates:** E2a covers the leader, Riflemen, Specialists, the stranded survivor and Rifleman tracers. E2b covers the four zombies, the lunge walk, hit reactions, the Frame Debugger check and the APK.
- **Rifleman looks:** 6, 5, 4 and 4 for Ranks 1 to 4. Helmets belong to Rank 4 alone, so the Sanctuary Guard stands out. Rank 3 wears matching vests and shoulder pads with caps, bandanas or bare heads.
- **Figure meshes** are packed, on the GPU only, and listed in `Resources/FigureLibrary`. Measured on 2026-12-25: all 47 survivors take **4.9 MB**, on top of the scenery.
- **Rifleman tracers** are one particle system in `HitSpray`: 0.5 per second for each Rifleman, at most 3 per second, never past the nearest enemy.
- **Leader:** a supply runner, not an officer, redesigned after the first E2a playtest. Minimal tactical: slate top with rolled sleeves, crossed leather holster harness, thigh holster and a two-handed pistol. Never a hood, scarf, vest or backpack. The woman has layered ash-blond hair to the shoulders under a thin blue metal headband, the man short swept hair. Better Ranks add gloves and pouches, a second holster and radio, then slim guards and a blue armband.
- **Which leader:** the woman, through `PlayerVisuals.IS_LEADER_FEMALE`, until 5A brings the character choice and its save field.
- **Formation:** `SquadFormation` decides where the squad is *seen*: the leader half a meter ahead, Specialists on the flanks and never behind the leader, Riflemen in loose rows that fill from beside the center. Hitboxes and aim stay on the old grid, because the golden batch depends on them.
- **Shield wall** (looks replaced by a shield from scrap in step 5d, the rule stays): a small see-through honeycomb of 17 cells, 1.9 m ahead of the squad, instead of the bubble that hid the leader. It breaks into its cells. `ShieldWall` holds its place, shape and rule. **This changes gameplay on purpose:** a lunging zombie is absorbed when it runs into the wall, about 1.4 m earlier than before. One that comes in from the side, a slam or a pool still has to reach the squad itself. New golden batch: `E2a_shield`.
- **Squad shapes:** Sniper tall and hooded with a long barrel, Engineer boxy with backpack and mast, Grenadier broad with a drum launcher. Tier 1 bare, Tier 2 vest and pack, Tier 3 full armor with a gold accent.
- **Variants** come from the name (`survivorName`), as you decided earlier. No save change.
- **Zombie shapes (E2b):** redesigned as pale starved beasts with dark blood, open wounds, ribs and bone. Stages 1 to 5 carry the mark of Roadblock, car metal and glass grown into the flesh: 4 hunched Shamblers, 2 spider-like Runners on all fours, a 3.8 m Heavy that walks on its fists. A gaunt Spitter with a split, glowing throat. Every boss marks its own horde, on the same four outlines: Tanker burnt and tarred with embers in the cracks (6 to 10), Foreman a work crew with tools and rebar grown in (11 to 15), Siren blind with split, swollen throats and loudspeakers (16 to 20), Wardens in broken guard armor (21 to 25), Patient Zero with spare arms and bone spikes (26 to 30). Spitters have own looks from Stage 16. `BiomeData.horde` names a `HordeData` asset in `Resources/Hordes`, which `RunManager` loads for the run, and `ZombieLook` deals its bodies. Shared bodies are in `ZombieArt.cs`, the marks in `ZombieMarks.cs`. Open wounds may raise the store age rating: check before release. All share `Zombie.mat`.
- **Zombie looks:** `ZombieLook` swaps the shared mesh on every spawn, never the same one twice in a row, with its own randomness. Off under `SWARM_SIM`.
- **Acid is yellow-green** (`Acid.mat`), like the throat it comes from, for Spitters and Patient Zero. Magenta is left to screams, the Siren and Patient Zero himself.
- **`Unstretch`:** an empty parent between root and `Visual` on Heavy and Runner undoes the stretch of the root. Without it, a tilting model is skewed.
- **Lunge walk:** within 9 m the feet also follow the closing gap, so nothing glides. The 9 is in `Stylized.hlsl` too, and `ModelArt` stops if a prefab says otherwise.
- **Hit reactions:** `HitPunch` snaps Shamblers, Runners and Spitters back 22 degrees with a twist to alternating sides and settles within about 0.28 s. Heavies jolt 7 degrees and stop for 0.06 s. Bosses keep their hit-stop. The 0.3 s gap of Reduced Flashes works now; before, every flash cleared it.
- **Measured on 2026-12-25, after the beasts and hordes:** all 46 zombie meshes take **12.7 MB**, survivors 4.9 MB, scenery 36.2 MB and older meshes 0.5 MB: **54.3 MB** of the 60 MB budget. The 42.9 MB noted earlier was from before the beasts. Since E3 only the horde of the current run is loaded.
- **Horde loading (E3):** `RunManager` loads one `HordeData` from `Resources/Hordes`. Nothing static may hold a horde or its meshes, or all six stay in memory. With all of E3 the files hold 57.1 MB, but one run needs at most **48.8 MB** (all six bosses 2.6 MB).
- **Boss bodies (E3, style passed on 2026-12-25):** a boss is legs that walk in the shader plus a few stiff parts that `BossPose` turns: walk, wind up, strike, open, throw, channel, guard. A part can hide in some of them (fire, the glow of a scream) or grow out in a later phase (the thorns of Patient Zero). It only reads the fight. `BossBodies.cs` builds the bodies, `BossArt.cs` dresses the prefabs, and `ArtReview.Boss` takes the review sheet. State materials only tint, because the pose carries the state. Bosses flash with `HitBoss`, which has their stride.
- **Lane warnings (E3):** `LaneWarning.shader` draws chevrons and a border in meters on the same two strips as before. The border closes in as the strip fills. `LaneStrike` only gained getters. Everything that hurts to stand in has a vermillion edge. Magenta is only for a scream and the lane flood of Patient Zero.
- **Shields of the Wardens (E3):** the object that combat switches on and off is only the lamps around the shield. `BossPose` sees them light up and raises the arm that carries it.
- **Convoy (E3, style passed on 2026-12-25):** the squad clears the road for the vehicle behind it. The first version, a van dropping them off at the roadside, was rejected.
  - **Start:** the camera opens wide, the vehicle drives behind the squad for about a second, then holds back. **Win:** it comes up the other lane and keeps pace, about 2 s. **Boss win and Endless extraction:** the squad stops, climbs in the back and is driven off, about 3 s. A tap skips it after 0.4 s. A loss goes straight to the results.
  - **Boss stages** start without it. **Stages 26 to 29** have none. After Patient Zero the ambulance comes after all.
  - One vehicle per arc: camp pickup (1-5 and Endless), fuel tanker (6-10), work truck (11-15), medicine truck (16-20), armored ambulance (21-25 and the end of 30). All are worn and patched. The medicine truck is battered on purpose, never clean.
  - `RunManager.EndRun` pays and saves first. Only the results wait for `Convoy`. It is not compiled under `SWARM_SIM`.
  - `SceneryKit.Convoy.cs` has the shapes, `ConvoyArt` makes the prefabs in `Resources/Convoy`, and `Convoy.VEHICLES` maps them to stages by name.
  - No Scrap flies to the vehicle: the user finds it clutter. The vehicles have no engine or brake sound yet.
- **Batching, checked in the Frame Debugger** on the Mobile pipeline with 38 zombies, lunges and flinches included: every zombie is in an SRP batch. Batches only split where another shader is drawn in between.
- **Phone test buttons** in About, development builds only: UNLOCK STAGES opens every stage and LOOKS cycles through Ranks and Tiers. Neither is saved, but runs count as normal.

**E4 details (passed on the phone on 2026-12-25)**
- **One rule for all six:** a gate you shoot shows its reward from the start and more of it as it breaks. A gate you run through is a calm, open frame with one decoration. Only the shutter may say "closed": no hazard stripes or long bars on anything the player should shoot. The first Vault front was rejected for that, and the first Overdrive arch as too busy.
- **Colors** live in `GateArt.cs` and also drive the claim rings and reward words: Riflemen leaf green, Damage cobalt, Shield cyan, Overdrive hot orange, Reset violet, Vault worn gold. Checked on all 30 looks.
- **Arches:** steel columns on concrete feet with an open truss. Shield has a row of scrap plates (a dome until step 5d), Overdrive a belt of cartridges, Reset a broken ring. The Overdrive icon is a bullet through a wall.
- **Vault:** gold doors, Scrap heaped over the open top, and light in the seam. `VaultDoors` drops a lock and opens further at 25, 50 and 75%, driven by `Gate.FillVault`. The gate leaves the pool as before, and `CombatFx` plays the prebuilt `VaultWreck`. Neither runs under `SWARM_SIM`.
- **Barricades:** a survivor outpost for Riflemen, an ammo cache for Damage. Three stages each. On the cache the icon plate and the back wall tear together with the armor.
- **Locked gates** go dark completely: `HitFlash` covers the painted parts, `Gate.alsoLocked` the rest.
- **Props:** Scrap pickup, grenade, blast (`PooledEffect.burnsOut`) and the tracers of Sniper and Engineer.
- **Measured in the Editor:** meshes in a run 49.2 MB, of which gates and props 3.1 MB, and in Sanctuary 5.1 MB, against 60 MB. The game code allocates nothing per frame during hits, breaks and the wreck. TextMeshPro does in the Editor only.
- **URP Lit is gone** from everything the game shows. `Road.prefab` was the last to hold it.
- **Tools:** `GateArt.Generate()` builds everything, `ArtReview.Gates` and `ArtReview.Props` take the sheets. `SaveMesh` now refreshes the graphics card, because sheets showed the old shape.
**E4b details (built on 2026-12-25)**
- **Skill button** (replaced by the pouch in step 5d): a worn steel ring, a gauge of sixteen lights and a painted face with a grenade. It sinks with sparks when pressed, slams up with a flash when ready, knocks when tapped too early, and a Reset gate runs the ring full in violet. `SkillButton` builds itself in code on the two images and the label in the scene. The sprites come from `ReadabilityArtGenerator.SaveSkillButton`. None of the motion is in swarm builds.
- **Endless** opens once Stage 5 is cleared (`CampaignRules.IsEndlessUnlocked`). Until then the menu shows it with a padlock. The swarm starts it directly.

**E5 and E6 steps** (decided on 2026-12-25 after the E5a playtest). Each one ends with a playtest and a commit.

| Step | What | Changes combat? |
| :--- | :--- | :--- |
| 1. E5a, second pass | Signs instead of name plates, markers only when needed, no header (done, passed on 2026-12-25) | No |
| 2. E5b test | The Armory only, at Ranks 1 and 4: the camera glides in, the open building with its gunsmith fills the left 40%, and the upgrades drop down on the right. New narrow upgrade card. Also the hover light, and the Armory sign on its roof (done, passed on 2026-12-25) | No |
| 3. E5b | All buildings and four Ranks. A nurse, a gunsmith and a mechanic who change with the Rank, and nobody at the Campfire but your own crew. Specialists sit (done, passed on 2026-12-25) | No |
| 4. E5c, part 1 | Portraits with a ring in the color of the Tier, class and Scrap icons, roster order (Tier, traits, class), deployed Specialists only in their slots, phone Back button and input handling (done, passed on 2026-12-25) | No |
| 4b. The people, part A | A face for each of the 44 names, off duty in the camp. Square portraits with a broken, bloody frame for Scarred. Effects under each deployed Specialist. Patients in beds (done, passed on 2026-12-26) | No |
| 4b. The life, part B | The hero's own corner, breathing, vendors at work, short talks at the fire, a gardener, a zombie outside, a guard, HOME over the gate at Rank 4 (done, passed on 2026-12-26) | No |
| 5a. Camp fixes and main menu | The Campfire sign goes, the fire and the hero's corner get more room. A new menu background with the player's own squad, vehicle and gate, and a new title on one line (done, passed on 2026-12-26 with changes: no road under the title, a larger camp, people inside the gate, no bubble over the hero) | No |
| 5b. Road map | The campaign as a worn paper map with all 30 stages, and one shared launch part for Campaign and Endless (done, passed on 2026-12-26) | No |
| 5c. A map that talks back, a broken road, and the end of a run | Notes and more drawings on the map, a road beyond Stage 30 that is out for now, HOME built from scrap, real cracks and potholes. Then the HUD on one line, the vehicle drives off into the mist, results with a strip of the map, and remarks of the squad that stay on the map and are said in the main menu (done on 2026-12-26 in two passes) | No |
| 5d. One look | Where you are on the map, a torn map that lies in the mist, weapons lowered and a calm walk after a win. HUD on paper, a pouch as the skill button, a shield from scrap, best gear in worn steel and leather, Settings on the shutter (done, passed on 2026-12-26 with the changes in 5e) | No |
| 5e. The hero | A plain blue shield in place of the scrap one, the pistol up in both hands after a win (`HeroArms`), and the ride home in the main menu: the hero in the open back of the vehicle, with a life of their own and a feeling for bumps (`MenuHero`), and no more family in the gate (done, passed on 2026-12-26) | No |
| 6. E6 Pacing | Zombies wake at the edge of the mist (110 m) and walk faster, packs behind the last gates of boss stages, no long quiet stretches in Endless, at most 5 visible soldiers, new golden batch `E6_pacing` (done, passed on 2026-12-26) | **Yes** |
| 7. Phone build | The APK with the new pacing, only once the pacing is tested. The extra APK for 5d does not replace it | |
| 7b. Easter egg "The Last Mile" | Tap the title five times. A one-button game on the paper map: the truck jumps over wrecks, barriers and craters for exactly one mile (1,609 m, about a minute) and ends at HOME. 50 Scrap for the first finish only, then best time. Never Scrap for every run, because it would be the safest way to earn it. One new save field | No |
| 8. Tablet and PC | See "Phone, tablet and PC" below. The last wide layouts, scenery out to the edges, input, settings, and both builds | No |

**Phone, tablet and PC** (decided on 2026-12-25)
- **One project, two builds.** Phones and tablets get the same mobile app, and PC gets a build of its own from the same scenes, code and balance. Phones hold the game upright. Tablets and PC show it on its side.
- **Two layouts, tall and wide.** `ScreenShape.IsWide` decides by the shape of the screen, never by the device. From step 2 on, every screen that is rebuilt gets both right away. What still assumes an upright screen is finished in step 8.
- **The run camera** already shows the same stretch of road in both shapes, so the balance stays the same.
- **Step 8 does:** landscape on large screens, chosen when the app starts. The wide layouts of whatever steps 2 to 5 did not rebuild. Wider surroundings for the camp, the roadside out to the edges, the Main Menu backdrop. Swipes measured on the shorter side (`PlayerMovement` uses the width). Key hints, menus on the keyboard, Esc as Back. A resizable window, full screen, resolution and graphics quality on PC. Check then how current Android versions treat an app that locks its orientation on a tablet.
- **To decide in step 8:** what replaces ads on PC (free Medevac, 2x Loot), whether a save moves between devices, and the store for PC.

**Step 2, as built**
- **Camera:** `CampView` holds a `Shop` for every building that opens up: where the camera stands on a tall and on a wide screen, its lid, its inside and its vendor. It glides in within 0.6 s and out within 0.45 s, on real time, and never swings past its goal. It aims so the vendor stands in the middle of the free 40%, on any screen shape.
- **The building opens:** at Rank 1 the tarp slides up its poles, at Rank 4 a hatch lifts. The inside and the vendor only exist while somebody looks in. Their lamplight is painted on (`MeshKit.LampLit`, material `CampInside`). Up close the building casts no shadow, because the edges would be jagged on a phone.
- **Panel:** `BuildingPanel` is a steel shutter that falls and stops without a bounce. Cards are stacked on a tall screen and side by side on a wide one. `UpgradeCardUI` is the new card.

**Step 3, as built**
- **Four Ranks:** `Camp_Rank1` to `Camp_Rank4`, from `CampArt.cs` (ground, wall, gate, yard) and `CampArt.Buildings.cs`. Ruins: scrap wall, tarp, torn tent, broken garage, barrel fire. Outpost: log palisade, plank stall, mended tent, timber workshop, stone ring and logs. Fortified Camp: steel sheets, container, clean ward, steel hall, a pot over the fire. Stronghold: concrete, two towers, monitors, crane, banners.
- **Every building opens:** two curtains at the Hospital. A tarp, two barn doors or a roller shutter at the Workshop. The board with the name folds back, so no cut-off letters hang over the vendor.
- **Vendors:** `VendorArt.cs` has the gunsmith, the nurse and the mechanic at four Ranks, always the same faces. They stay nameless until the story pass in 5A.
- **The crew sits** (`MeshKit.Sit`, `SpecialistArt.Build` with isSeated) with the weapon leaning beside them, on seats that get better with the Rank. A Downed Specialist leaves an empty seat. Recovering ones sit on two benches at the Hospital. These figures belong to the camp prefab, so a run never loads them.
- **Panels:** `BuildingPanel` takes any `PanelBlock` and scrolls when they do not fit. `PatientListUI` replaces `HospitalPanel`, and `UpgradeRowUI` is gone. The Campfire has a `RosterSheet`: its cards need the width, so on a tall screen the crew sits above and the roster rises below.
- **Cost:** 132 to 139 draw calls in the hub, 93 to 149 inside, 98,000 to 157,000 triangles with shadows (PC pipeline), no memory per frame. A camp has 4.1 to 5.5 MB of meshes. To check on the phone in step 7.

**Step 4, as built**
- **Portraits:** `PortraitArt.cs` (menu *The Last Mile/Art/Generate Portraits*) photographs the real models: 3 classes, 3 Tiers, 2 bodies. Run it again when a model changes. `Portrait` adds a ring in the color of the Tier (steel, blue, gold) and a sign for the class (scope, cog, grenade). It stands in the roster, the slots, the Hospital and on the results. Whoever is away is darker.
- **Roster:** `RosterOrder` lists the highest Tier first, then the better traits (drawbacks count against someone), then the class. Recovering and Downed come below, under a heading. Whoever is deployed leaves the list and stands in a slot. The save keeps the order people joined in.
- **Cards:** the whole card is the button. A word at the right says what a tap does: DEPLOY, SWAP for whom, or TREAT. Dismissing still takes DISMISS and then two taps. `RosterCardUI` and `SlotUI` replace `SurvivorListItemUI` and its prefab.
- **Scrap icon:** in a text it is a letter, `MenuFactory.SCRAP`. Used in the HUD, on prices, in the menu and on the results.
- **Back:** `OnBackKey` on a button lets the phone's Back button, and Esc on a PC, press it. Only the screen that opened last answers, and nothing answers during an ad or a run. On the front page of the menu, Android puts the game away.
- **Input:** only the new Input System. It takes effect once the Editor has been restarted.

**Step 4b, part A, as built** (replaces the ring, the summary lines and the hospital benches above)
- **44 people:** `PeopleArt.cs` has one look for each name: skin (five tones), hair color, haircut, beard, and small things such as freckles, a scar or an earring. The name decides, so nothing new is saved. An unknown name from an old save gets a fixed person by its id. A new name in `SpecialistRules` needs a look there too.
- **Head and body are two pieces.** `SpecialistArt` builds bodies without heads, for the road, seated, or for a picture. Every head comes in three cuts (`HeadFit`): bare, under a hat, inside a hood. `SpecialistLooks` (one asset in Resources) puts them together. Heads load one by one from `Resources/People`.
- **Skin is a color of the material** (`_SkinColor`). Bare arms and hands are painted white with a glow mask of -0.25 (`MeshKit.SKIN`). Every other model ignores it.
- **Off duty:** no helmets, hoods or bandanas in the camp and on portraits.
- **Portraits:** one sheet for each person, three Tiers wide and three classes high, about 25 s for all. Generate Models, then Camp, then Portraits after a change to a body or a head.
- **Frame:** `UI/Frame` in the color of the Tier. Scarred uses `UI/FrameBroken` and `UI/FrameBlood`.
- **Slots:** the effects of each Specialist under their name (`SquadText.Effects`), and LOST IF YOU FAIL only for Scarred.
- **Hospital:** whoever recovers lies in a bed, up to seven. The bed gets better with the Rank. Two beds always stand there.
- **Cost:** about 150 draw calls in the hub with four people in beds. Heads add one for each person, and one for its shadow at the fire.

**Step 4b, part B, as built**
- **Scripts on the camp prefab:** `CampCrew` (who sits or lies where, breathing, glances, turns in bed), `CampHero` (a fixed round of poses), `CampVisitors` with `CampWalker` (gardener, zombie, guard). `CampVendor` works only while its room is open. `CampTalk` and `CampBubble` belong to the screen. All chance comes from `CampDice`, never from `UnityEngine.Random`.
- **Moving without clips:** heads and arms are pieces that turn around a neck or a shoulder. Walkers are one piece: their legs move in the shader, and the way they went is a value of the renderer (`SetShaderUserValue`), so they cost no extra draw call. `_Walk` 3 is a person and 4 a zombie.
- **The hero's corner** is at the left, between the fire and the wall (`HERO` in `CampArt.cs`). Rank 1: crate and bedroll. Rank 2: lean-to, two barrels, a map. Rank 3: workbench under canvas. Rank 4: a shed with a light on.
- **The talks** are in one list, `Assets/Resources/CampChatter`, with 26 exchanges as a first draft. Edit them there. The menu *Create Chatter Draft* never overwrites the list. Small talk only, so the story stays free for 5A.
- **A talk** needs two people at the fire, then it is quiet for 15 to 25 seconds. It ends when a building opens or somebody leaves. No talk while the roster is over its cap, because a marker hangs over the fire then.
- **Visitors** come one at a time, with 18 to 38 seconds in between. Rank 1 has no gardener and no guard yet.
- **Cost:** with the phone's settings about 91 draw calls in the hub and 102 at the fire, with six people. With the PC settings 155 to 176, and up to 213 at the fire. No memory per frame.

**Step 5a, as built**
- **Camp:** no sign at the Campfire. The fire stands 1.5 meters lower (`FIRE` in `CampArt.cs`), the hero sits further forward in the light, and whatever stands behind them is at `HERO_ROOM`. A phone sees 6.3 meters to each side there, so no roof may reach further. Water tank and plant beds moved toward the Armory.
- **Menu scene:** `MenuArt.cs` (menu *Generate Main Menu*) builds `MenuBackdrop.prefab` from the road and houses of Outskirts stage 2, extras of its own, and `CampArt.Front` for the gate of each Rank. Sky, city, searchlights and mist stay from the first version, which is kept as `MenuBackdrop_First.prefab` and is the source of those parts.
- **Who walks there:** `MenuBackdrop` puts in the hero, `RosterRules.GetDeployed` and `Convoy.Show` for the vehicle of the next stage. None from stage 26 to 29, the ambulance once the campaign is won. Run Generate Camp and Generate Main Menu again after a change to a gate.
- **The gate stands far away and is almost three times as large**, so houses and trees can come out of the mist in front of it. `_Fogged` on its material lets it show through the mist.
- **Inside the open gate** (`CampArt.Front`): a fire, two or three people, one of them waving, and the first house. Behind the wall the camp climbs a hill, with more houses, lights and height at every Rank.
- **Speech bubbles** stay clear of the hero (`CampTalk` leaves out the part of the screen they take) and cover whoever sits beside them instead.
- **Framing:** the same width on every phone. On a wide screen the menu takes 940 units on the left (`MenuBackdrop.WIDE_MENU`), and the road leads to the middle of the rest.
- **Title:** `TitleLockup.prefab`, also from `MenuArt`. THE at the left, above LAST MILE in one line with worn paint (`Title_Worn.mat`), and the motto as wide as the name.
- **Cost:** 81 draw calls with the phone's settings, 4.3 MB of meshes, no memory per frame.

**Step 5b, as built**
- **The sheet:** `MapArt.cs` (menu *Generate Road Map*) draws it with `InkPage.cs`: paper, height lines, folds, the printed road, and drawings and names by hand. Three pictures in `Resources/UI/Map`, loaded when the map opens for the first time.
- **`MapRoute`** knows where every stop is. The drawing and the game both ask it, so run Generate Road Map after any change there.
- **`RoadMap`** puts on it what changes: stops, crosses, the red way so far (`MapLine`), a veil over what lies ahead, a light behind the next stage, and the vehicle. If a stage was cleared since the last look, the vehicle drives on. The loop beside stage 5 opens Endless.
- **`LaunchFooter`** is the shared lower part: stage, place, pay, squad with portraits, warnings, SANCTUARY and START RUN. At the bottom of an upright screen, at the left of a wide one. The squad row leads to Sanctuary too.
- **Endless** shows the bests on a torn corner of the same map, and the own record as the next goal.
- **Cost:** 4.6 MB of pictures, no memory per frame.

**Step 5c, as built** (first pass; the second one below replaces parts of it)
- **Remarks:** `Assets/Resources/CampaignRemarks` holds the texts for stages 2, 5, 7, 10, 12, 15, 18, 20, 22, 25, 28 and 30. After a change there run *Generate Road Map*: it writes each one by hand, finds a free place on the map and stores it in the same asset. Nothing is saved for them, because each belongs to its stage.
- **Where they show:** written on the results after the first win, on the map from then on, and once in the main menu, said by one of the equipped Specialists (`MenuRemark`). Not after a replay, and not once a later run was lost.
- **Map:** `MapRoute.BEYOND` is the number of stops past the last stage. `RoadMap.CreatePart` makes the part that `MapStrip` shows on the results. Notes look for free room by themselves, and the generator warns if one is too tight.
- **Road damage** lives in `SectorArt.Damage.cs`, in the layer of the lane lines, so no draw call was added. `Decay` says how bad it is at each stage. Stage 1 has none.
- **HOME** is four letters from scrap in `CampArt.Front`, for the camp and the menu gate. **THE** is placed from the measured edges of the letters in `MenuArt`.
- **HUD:** `UIManager.Arrange` lays out the line, tall and wide. The end of the progress bar shows the stop on the map. The scene still holds the old timer text, which stays off.
- **Departure** (`Departure.cs`) runs the end of a won run: the camera stays, the mist closes in, the vehicle or the squad goes into it, and the results come up while time goes on. A defeat still stands still.
- **Results:** the total is gone. Loot and stage reward have a line each, and the squad is shown with portraits.
- **Checked:** golden batch `SwarmOutput/S5c_end`, 32 of 32 files equal to `E2a_shield`. No memory per frame in the HUD and the departure. Up to 141 draw calls on the results with the PC settings.

**Step 5c, second pass, as built** (passed on 2026-12-26, with the feedback that became step 5d)
- **HUD that reacts:** `HealthBar` (flash, shake, red remainder, pulse under 30%, blue edge for the shield), `ScrapCounter` (gold light on every gain, longer for a Vault), `ProgressRoad` (the vehicle of the stage on a strip of the map, moves in every frame). Each moves on a canvas of its own.
- **Departure:** `CameraFollow.Chase` brings the camera down behind the squad. `MistBank` stands at a fixed place on the road: nine layers in one mesh, one draw call. The normal fog only closes once the camera is inside. About 3.2 s, 4.6 s when the squad climbs in.
- **Mist materials:** `Resources/Mist`, made by *Generate Mist* (`MistArt`). `MistSheet.shader` is the same mist for the interface: cover, rim and shade of the results.
- **Results:** the map fills the upper part up to the edges, or the left of a wide screen. The steel shutter is as high as what is on it, and the map gets the rest (`RunEndPanel.Arrange`). The title uses `Resources/UI/TitlePaint`, a copy of the paint of the game's title that *Generate Main Menu* keeps up to date.
- **HOME:** boards with grain, cracks, nails and rust (`CampArt.Home`). It replaces the four kinds of scrap.
- **Checked:** golden batch `SwarmOutput/S5c_second`, 32 of 32 files equal to `E2a_shield`. No memory per frame. With the phone's settings 75 draw calls in the run and the drive, 102 on the results.

**Step 5d, as built** (waits for the playtest)
- **Where you are:** `MapCircle` draws two hasty loops, flashes twice and stays. `MapStrip` circles the stage that was played, moves to the next one after every win and circles that. NEXT moves in on it while the mist closes (`RunEndPanel.GoOn`). The campaign map uses the same circle.
- **The map lies in the mist:** `MistSheet.shader` has four kinds: cover, ground, torn edge and wisps. The torn edge paints the ground over the rim of the map, so nothing needs a mask. `RunEndMood` feeds its clock, so it also moves while the game stands still.
- **Weapons down:** arms and weapon carry `MeshKit.HELD` in place of a swing. `PlayerVisuals.Lowered` tips them in the shader, everyone at a moment of their own. New arms or weapons need `HeldSince`.
- **HUD on paper:** `HudPaper` has the colors, `HudArt` (menu *Generate HUD*) draws paper, tag, paint, cross, the Back arrow and the pouch.
- **Skill button:** a pouch from four pictures shot from the same place. `SetSkill` changes what lies in it. A new picture has to be made like `PouchGrenade` in `HudArt`.
- **Shield:** `CombatArt.ScrapShield`. `ShieldWall` keeps its size and rule, and still counts in the cells of the old honeycomb. The Shield gate has the same plates (`GateArt.PlateRow`).
- **Best gear:** `PLATE` in `SoldierArt`, `SpecialistArt` and `LeaderArt` is dark steel now, and nothing is white. After a change to the bodies: Generate Models, Camp, Main Menu and Portraits.
- **Settings and About:** both are a `ShutterPage`, with `FlipSwitch` for whatever is on or off.
- **For the cleanup, once the designs are final:** `UI/Back.png`, the six `UI/Skill*.png`, `UI/Map/Mark.png`, `Mist/Rim.mat` and `Mist/Shade.mat`, `ShieldCell.asset`, `ShieldWall.asset` and `Shield.mat`.
- **Checked:** golden batch `SwarmOutput/S5d`, 32 of 32 files equal to `E2a_shield`. No memory per frame. With the phone's settings 83 draw calls in the run and the drive, 102 on the results.

**Decided after step 4b (2026-12-26)**
- **Draw calls:** the limit is 200 now, measured with the phone's settings (`Mobile_RPAsset`). The Editor counts about twice as many with the PC settings.
- **The guard never shoots.** The noise would bring more of them. Step 8 makes that visible: on tablets and PC, many more zombies stand in the distance, and nobody wants to wake them.
- **The talks** keep their frequency. Their tone comes with the story pass in 5A.
- **The hero** becomes the way to their own screen in 5A. Until then they only get more room and light. Then a ring of light under them, like the ones around the buildings, shows that they can be tapped.

**Steps 5 and 6 in detail**
- **Step 5, campaign:** a road that winds through the sectors with all 30 stages, the vehicle at the current one, bosses as larger stops, squad portraits below. HUD on one line: health, progress bar, Scrap, with meters instead of the bar in Endless. The vehicle speeds off into the mist in about 2.5 s, a tap skips it, and the results fade in without a freeze.
- **Step 6, pacing, values to start from:** wake at about 110 m instead of 55 to 60. Shambler 2.2 m/s (0.8 today), Heavy 1.5 (0.5), Spitter 1.5 (0.6), Runner 7 (4.5). Spitters get their own spitting range, or they would spit more often. A small pack behind the last gates of all six boss stages. In Endless, loot rows always bring a few enemies and Runners come in pairs. The swarm gets a "longest quiet time" column. Order: golden check, change, small batch, 240 campaigns, playtest, new golden batch.

**E5 details, in three gates**
- **E5a Blockout:** composition, camera and tap areas for Rank 1 and Rank 4 only, so you can redirect it cheaply. Ends with a playtest in the Editor. The next APK comes after E6 Pacing (decided on 2026-12-25), and also carries the new skill button to the phone. The camp stays in portrait. Specialists stand at the fire until E5b seats them. A Downed one leaves an empty place, and Recovering ones stand outside the Hospital.
  - **Camera:** 45 degrees from above, fixed, and always the same width of camp. The first version looked across the camp at 20 degrees: it was too bunched up, and sky and road wasted a quarter of the screen. The skyline is gone for that reason.
  - **Layout, portrait:** Campfire at the front under the thumb, with the roster Specialists around it and a spot for the leader, for the character screen of 5A. Armory left, Hospital right, Workshop at the back right. A closed wall runs around all of it, with one lit gate under a SANCTUARY sign: patched scrap and timber at Rank 1, concrete, steel and watchtowers at Rank 4. It has to read as a camp from the first Rank on.
  - **Outside:** a blocked country road that bends away, ruined houses, wrecks and woods. Not a straight highway.
  - **Halos:** a faint light on the ground around everything that can be tapped. It breathes, and a brighter spot walks around it (`CampHalo.shader`, nothing to update per frame). It flares under a finger, burns amber around the Armory for the first purchase, and lights up under the mouse, but never from a finger.
  - **Signs:** the name of each building is a painted board in the scene, tipped toward the camera. Scrap wood at Rank 1, a steel board with lamps at Rank 4. The Campfire has one on two posts. Four lamps over the gate, one lit for every Rank.
  - **Markers:** nothing floats over the camp unless it needs the player: DOWNED and FINAL CHANCE over the Hospital, DISMISS over the Campfire. Only FINAL CHANCE pulses. Whoever recovers stands there, so that needs no marker.
  - **Light:** dusk at every Rank, close to the Main Menu. Rank 1 has little more than a barrel fire, Rank 4 glows. Progress reads as light and safety.
  - **Tapping:** the building is the button. An invisible area covers it and its sign (`CampTouch`), at least 200 units, and opens today's screen through `SceneTransitionManager.OpenSanctuaryOverlay`.
  - **Building it:** `CampArt.cs` with `MeshKit` and `SectorArt.Save`, one prefab per Rank in `Resources/Camp`, and a `CampView` that loads only the current Rank and seats people from `FigureLibrary`. No scene edit.
  - **Screens:** 16:9 to 19.5:9. There is no header: Scrap shows inside every building, the squad at the fire and the Rank over the gate. Each camp has under 4 MB of meshes, figures included, on top of the 5.1 MB before, against 60 MB. 100 to 108 draw calls, 97,000 to 111,000 triangles with shadows, and no memory per frame.
- **E5b Build:** all four Ranks. Each building has four states:

| Building | Rank 1 Ruins | Rank 4 Stronghold |
| :--- | :--- | :--- |
| Armory | Tarp over crates | Armored workshop, weapon racks, floodlight |
| Hospital | Torn tent, one lamp | Clean field hospital, lit cross |
| Workshop | Broken garage | Running shop with crane and sparks |
| Campfire | Barrel fire in rubble, roster Specialists around it | Warm square with banners, roster Specialists around it |

- **E5c Screens and cohesion:** see steps 4 and 5 above. The phone Back button is under "Logged for later". Then a last pass over the whole game, including the Main Menu.
- **Alerts:** pulsing vermillion only for FINAL CHANCE, amber glow on one building at a time, white dots for information.

---

## 5. E0 in detail

**Goal:** prove the whole look and every technical rule on a tiny slice, inside the real Stage 1.

### 5.1 Shader: `Assets/Shaders/Stylized.shader`
- Hand-written URP shader for every opaque model. SRP Batcher compatible, with very few variants.
- Half-Lambert light, cool shadows, biome fog, and lit diffuse capped below the bloom threshold. The glow mask may exceed it.
- **Data in the mesh:** color, ambient occlusion, height from 0 to 1, glow mask and limb weights.
- **Bottom-to-top gradient** from the stored height, adjustable on the material without rebuilding meshes.
- **Upward rim light:** `saturate(dot(N, up)) * pow(1 - NdotV, 4)`. Its color is set once per biome.
- **Walk motion in the vertex stage**, driven by `_RoadScrollDist` for the squad and by each zombie's own road progress, so feet do not slide. The squad braces when it stops, and a standing zombie stands still. No Animators.

### 5.2 Hit flash without property blocks
- `HitFlash` swaps shared materials: `Mat_HitFlash_White` (2 to 4 frames), a lunge cue, hurt, immune and locked. Same shader, so walking continues through a flash.
- **Every existing use moves over:** resting tints become authored materials. A gate's effect color becomes a field on `Gate` instead of being read from its material. The slow whitening of damaged barricades goes, because their three damage stages already show it.
- `PulseRing` gets one prebuilt material per ring, six in all.
- **Reduced Flashes** joins the Settings page: softer color and a minimum gap between flashes.

### 5.3 Mesh kit: `Assets/Editor/Art/MeshKit.cs`
- Beveled boxes, tapered limbs, lathed and extruded shapes, plates with bolts, and cloth edges, with hard or smooth normals per part.
- Bakes ambient occlusion and height with a fixed pattern, so the same code always gives the same mesh.
- Saves through `SectorArt.Save`. Effects use `ReadabilityArtGenerator.SaveMesh`.

### 5.4 Review tools: `Assets/Editor/Art/ArtReview.cs`
- One menu command makes the full review sheet from Section 3 on the Mobile quality level, with the L* table for each biome.
- Files go outside `Assets`. The Editor returns to its own quality level afterwards.

### 5.5 The slice
- **Shambler:** pale head and arms, one shoulder dropped, torn rust-red shirt, one bare foot.
- **Rifleman:** helmet, vest, backpack, rifle held forward. Most often seen from behind and above.
- **Concrete jersey barrier:** tapered profile, chipped edge, one stripe of worn paint, placed along both shoulders by a small recycled ring (`RoadsideManager`, which E1 extends).
- **Outskirts at golden dusk:** road, dashes, fog and light in `Biome_Outskirts`.
- Everything else stays greybox until its own checkpoint. It will look mixed for a while.

### 5.6 Order
1. Back up the save and the files I will touch.
2. Docs: `CLAUDE.md` (in-house art is final, no packs, no Phase 5 swap), GDD section 2 and philosophy line, roadmap (new E0 to E5, D5 done, Phase 5 art lines), and the decisions above.
3. Shader and `HitFlash`, still on the old shapes. **Golden check.**
4. Mesh kit and review tools.
5. Barrier and dusk road, then Rifleman, then Shambler. Each goes through the review loop until it passes.
6. Full verification, then stop at the E0 gate.

### 5.7 Files
- **New:** the shader, `MeshKit`, `ArtReview`, one generator per model group, `RoadsideManager.cs`, materials and generated meshes.
- **Changed:** `HitFlash.cs`, `PulseRing.cs`, `Gate.cs`, `HelplessSurvivorPickup.cs`, `BossController.cs`, `PlayerManager.cs`, `ZombieLogic.cs`, `BiomeData.cs`, `BiomeApplier.cs`, `GameSettings.cs`, `SettingsPanel.cs`.
- **Prefabs, through the Editor:** `Zombie`, `Survivor_Prefab_New`, `Road`, and the flash materials on every prefab that has `HitFlash`.
- **Scene, through the Editor:** `RoadsideManager` on `GameManager` in `SampleScene`.

### 5.8 Verification
- **Golden check** twice: after step 3 and on the final code. All 32 files match, all workers `ok`. Any mismatch stops the work.
- **Contrast:** Shambler and Rifleman at least 25 L* from the Outskirts road, plus test shots on the other five looks.
- **Batching:** no property block left in `Assets/Scripts`. Frame Debugger shows zombies in one SRP batch, also during flashes.
- **Flash cases:** hit, lunge, hurt, revive glow, locked gate and rescue, boss phases, and a zombie that returns to the pool mid-flash.
- **Performance:** 0 B per frame with 20 Riflemen and a full wave, zero Console errors.
- **On your phone:** a development build, comparing 0.8 render scale with 4x MSAA against 1.0 render scale with 2x MSAA. This fixes the budgets for E1 to E5.

---

## Out of scope
- Every gameplay, economy, ad, Daily Run, Doctrine, Threat Board and telemetry idea in the research doc.
- The D5 copy and the starter Grenadier stay as built.
- Audio stays as is.
