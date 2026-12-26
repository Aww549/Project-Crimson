# The Playtest Swarm

Bots play the real highway scene in many headless processes at once, and one report sums up the balance. Section 1 is how to run it. The rest maps the rules it calls.

## 1. Running It

1. In Unity: **The Last Mile > Swarm > Build Player**. Repeat after any change to code, stages or tuning. The build goes to `Builds/Swarm/` and leaves project settings as they were.
2. In PowerShell, from the project folder:

```
powershell -ExecutionPolicy Bypass -File Tools\RunSwarm.ps1 -Campaigns 25 -EndlessRuns 10
```

3. Read `SwarmOutput/<time>/Report.md`. The raw CSVs are beside it. Git ignores both folders.

You can keep working in the Editor meanwhile. The swarm never reads or writes `gameData.json`, and the launcher checks that.

| Option | Meaning | Default |
| :--- | :--- | :--- |
| `-Campaigns` | New save to `-LastStage`, at most 4 runs per stage, for each profile and ads setting | 0 |
| `-LastStage` | The stage a campaign has to clear. It decides the columns of `campaigns_*.csv` and how many campaigns share a worker: 5 to Stage 15, 2 to Stage 30 | The last one |
| `-EndlessRuns` | Endless runs for each profile and each gear snapshot | 0 |
| `-StageRuns` | Runs of Stages 3, 5, 10, 15, 20, 22, 25 and 30 at fixed gear, for each profile | 0 |
| `-Squad` | Replaces the Specialists in `-StageRuns` and `-EndlessRuns`, for example `-Squad Sniper` or `-Squad Engineer+Grenadier` | The usual ones |
| `-Profiles`, `-Ads` | Which players, for example `-Profiles Balanced -Ads off` | All, both |
| `-Workers` | Processes at once. Each uses one CPU thread and about 180 MB | 12, fewer on small PCs |
| `-Seed` | The same seed plays exactly the same games | 1 |
| `-TimeoutMinutes` | A slower worker is stopped and named in the report | 20 |

With `-File`, PowerShell cannot pass lists. For several profiles, run `& Tools\RunSwarm.ps1 -Profiles Careful,Greedy ...` from inside PowerShell.

### The players
`SwarmProfile` holds every number for Careful, Balanced, Greedy and Sloppy. `SwarmBot` drives and `SwarmPolicy` makes the Sanctuary choices.

* **Ads on**, the same for every profile: 2x collected and kill Scrap after every victory or extraction, never after a defeat, and a free Medevac for everyone Downed. This is the most any player could get from ads.
* **Squad, the same for every profile:** Slot 2 is the first thing bought once two Ready Specialists of different classes could fill it and there is enough Scrap. A Medevac is always bought if nobody else is Ready.
* **Stage 1 rule:** the swarm plays by it too. Until Stage 1 is cleared, a defeat downs nobody.
* **Farming:** after enough losses in a row, Careful and Balanced replay the last boss stage they cleared. Greedy and Sloppy play Endless. Everyone plays Endless until a boss has been cleared.
* **Fixed gear** for the benchmarks is in `SwarmDriver`: Fresh, Stage 8, Stage 15, Stage 22 and Stage 30. All but the first are estimates until a large batch shows what players really own by then. Endless uses only the first three.
* **Bosses 4 to 6:** bots treat a scream like a Vulnerable Window, stay in front of the Warden without the shield, leave a lane that Patient Zero has taken, and save the grenade for a scream, a shield or an open boss.

Bots show which stages and prices stand out. Their win rates are not real players' win rates.

### What hurt the squad
Each row of `runs_*.csv` splits the health lost by source (`lostShambler` to `lostSpitter`), and names the last blow (`killedBy`), the deployed `classes` and the health when the boss arrived (`bossStartHp`, 0 if it never did). `bossLostZombies` is the part lost to zombies during the boss fight. `lostSpitter` covers a Spitter's pools as well as its touch, and `lostHazard` is only what bosses leave on the road. Anything new that calls `PlayerManager.TakeHit` must set `SwarmTelemetry.NextHit` first, or the worker fails.

### Quiet stretches
`quietLongest` and `quietShare` say how long nothing was coming at the squad: no zombie on its way, and no boss. Before the pacing step (2026-12-26), nothing came for 54% of an Endless run and a third of a normal stage. In Endless, 9 of 10 runs should stay under about 4 seconds.

### Speed and accuracy
Every frame is 1/60 of a second of game time, give or take 5% (`Time.captureDeltaTime`), and frames run as fast as the CPU allows. Lane changes and contact depend slightly on frame length, so this plays like a 60 fps phone.

`Tools\TestSwarmFidelity.ps1` compared each mode with real time at 60 fps, run by run on the same seeds: 128 stage runs and 48 Endless runs, Balanced, on 2026-12-22.

| Measure | Real time | Swarm default | 10x `timeScale` | 15x `timeScale` |
| :--- | :--- | :--- | :--- | :--- |
| Shots per second | 3.744 | 3.747 | 3.742 | 3.739 |
| Lane change, seconds | 0.183 | 0.183 | 0.199 | 0.198 |
| Lunge to contact, seconds | 0.82 | 0.81 | 0.81 | 0.81 |
| Boss telegraph, seconds | 1.520 | 1.525 | 1.532 | 1.531 |
| Stage HP left | 104.5 | 104.4 | 104.5 | 104.4 |
| Stage kills | 25.8 | 25.8 | 25.8 | 25.8 |
| Boss fight, seconds | 30.9 | 30.9 | 30.9 | 30.9 |
| Endless meters | 1861 | 1908 | 1795 | 1822 |

Every mode passed on every measure. Still use the default for all batches: it is the only one whose lane changes take exactly as long as in real time.

**Cooldown carryover.** `PlayerManager` keeps the leftover of each firing cooldown, so the squad fires at the same rate at 30, 60 and 120 fps. Before that fix (Phase 4B, 2026-12-22) it lost about half a frame per shot, and `-TimeScale` made the game easier. The fix raised ads-off win rates from 84.0% to 87.5% in the 240-campaign batch. That was accepted: `baseFireRate` stays at 2.3. Do not compare batches from before it with later ones.

The 5% variation matters. With perfectly even frames, timers that last a whole number of frames always round the same way, and the first run in every process lost about 20 more HP than in real time.

Run `Tools\TestSwarmFidelity.ps1` again after changing movement, firing or physics. It takes about 30 minutes, because the reference runs in real time.

The 30-stage repeat on 2026-12-23 (256 stage and 48 Endless runs) matched on 29 of 30 comparisons. The other was 0.7% more stage kills in lockstep, which chance explains. Two real-time workers were marked failed only because Windows switched its audio device; workers now ignore that one message.

### The golden check
The same seed plays exactly the same games, so work that should not change gameplay (UI, effects, sound, text) must leave the run CSVs byte for byte the same. This is a much sharper test than comparing win rates, and takes about 2 minutes.

`SwarmOutput\E6_pacing` (2026-12-26) is the golden batch since the pacing step: zombies wake earlier and walk faster, and flashes no longer share the random generator of the spawns. `E2a_shield` was the one before, and matched to the last byte until then. It holds one 30-stage campaign for every profile and ads setting, plus every benchmark stage and Endless gear snapshot once per profile. It is a fingerprint, too small to judge balance. The older `B4_cooldown` no longer matches anything after D0. To check a change, rebuild the player, then from inside PowerShell:

```
& Tools\RunSwarm.ps1 -Campaigns 1 -StageRuns 1 -EndlessRuns 1 -RunsPerWorker 1 -Workers 16 -Seed 7 -OutDir SwarmOutput\Check
Get-ChildItem SwarmOutput\E6_pacing -Filter *.csv | Where-Object Name -match '^(runs|campaigns)_' | Where-Object {
    (Get-FileHash $_.FullName).Hash -ne (Get-FileHash "SwarmOutput\Check\$($_.Name)").Hash } | Select-Object Name
```

* **No output** means all 32 files match and gameplay is untouched. Also check that every worker in `workers.csv` ended `ok`.
* `-OutDir` must be a new folder each time. `-Workers` changes only the speed, but `-RunsPerWorker` and `-Seed` change which games are played, so keep them.
* **Any file listed** means gameplay changed. If that was not intended, look first for a new call to `UnityEngine.Random`, which shifts every later spawn. Cosmetic code must use its own generator.
* **After an intended change** to balance, stages or physics, run a full batch, agree on the result, and make a new golden batch. Git ignores `SwarmOutput`, so keep a copy of the folder. The batch can also be made again from the matching commit.
* Do not rebuild the player while a batch is running.

### Release builds
All swarm code sits behind `SWARM_SIM`, which only the swarm build defines. Never add it to the Player Settings.

## 2. Ground Rules for Code That Simulates Careers

* **Work on a plain `GameData`.** Create one with `new GameData { saveVersion = GameDataManager.SAVE_VERSION }`. Every rules class changes the object it is given and never saves.
* **Never create a `GameDataManager` outside a swarm build.** It reads and writes the player's real `gameData.json`. With `SWARM_SIM` defined, it contains no file code at all.
* **Randomness belongs to the caller.** `RescueRules.Appears` takes a 0-1 roll, and `SpecialistRules` takes a function that returns one. The highway itself uses `UnityEngine.Random`, so the swarm calls `Random.InitState` before every run.
* **One thread per process.** The rules read ScriptableObjects and, in the Editor, `Application.isBatchMode`. Treat them as main-thread only, and run more processes for more speed.
* **One Editor per project folder.** Unity locks the project. The swarm avoids that by running a built player.

### Debug overrides are already guarded
Headless Editor runs share `EditorPrefs` with your normal Editor, so these ignore them when `Application.isBatchMode` is true:

| Override | Guarded in |
| :--- | :--- |
| Squad Slot override | `RosterRules.SquadSlots` |
| Unlock All Stages | `CampaignRules.IsUnlocked` |
| Mock ads | `MockRewardedAdService.Install` (no ad service, so nothing is ever ready) |

The guard only works in batchmode. The same driver run from a menu item in an open Editor would still see the first two overrides.

## 3. Tuning Data

| Asset | Holds |
| :--- | :--- |
| `Assets/GameData/RunConfig.asset` | Kill bonus step and caps (campaign and Endless), extraction bonus, stage and Endless rescue chance, pity increase, how much rescues favour missing classes |
| `Assets/GameData/SanctuaryConfig.asset` | Tier stages, level caps, upgrade and slot prices, kill Scrap per Scavenging level |
| `Assets/GameData/Campaign.asset` | The 30 stages: waves, duration, Scrap reward, boss |
| `Resources/Traits`, `Resources/SurvivorArchetypes` | Trait and class numbers |

Load the first three with `AssetDatabase.LoadAssetAtPath`. Passing a null config uses the defaults written in code, which would hide a change made in the asset, so the driver should fail if an asset does not load.

Still constants in code: Medevac prices, `ROSTER_CAP` and `MAX_SLOTS` (`RosterRules`), the other upgrade effects (`SanctuaryRules`), extraction timing (`EndlessRules`), and tier and flaw odds (`SpecialistRules`).

## 4. One Campaign Run

### Before the run
1. `RosterRules.IsOverCap(data)`: if true, no run can start. `RosterRules.Dismiss` until it is false.
2. `RosterRules.LoseUntreated(data)`: loses anyone still on their FINAL CHANCE.
3. `CampaignRules.IsUnlocked(data, number)`, then `campaign.GetStage(number)`.
4. `SquadModifiers.Of(data, getTrait)`: `scrapBonus`, `extraZombies` and `cooldownReduction` of the deployed squad.
5. Starting power, from the levels in `data`: `SanctuaryRules.StartingRiflemen`, `BonusDamage`, `HasStartingShield`, `BonusHealth`, `PickupBonus`, `VaultMultiplier`.

### During the run
* **Rescue:** each stage has one Rescue spot. Call `RescueRules.Appears(data, false, roll, runConfig)` there. If true, `SpecialistRules.CreateRescue` rolls the Specialist.
* **Clock:** `RunRules.TimeLeft(duration, elapsed, isRoadClear)`.
* **The run model must supply:** victory or defeat, kills, Scrap collected, seconds, and whether the rescue was reached.

### Payout
`RunRules.Bank(data, report, ...)` does all of it, in the only correct order, and returns the `RunResult`. The game and the swarm both use it. `RunRules.Tally` works out the payout without changing the save. Pass `false, false` for the ad arguments for a player without ads.

**Pity** resets only when someone is brought home. A rescue that never appeared, was not reached, or was lost in a defeat all raise it.

### Results screen choices
* `RosterRules.Medevac(data, specialist)` for Scrap.
* With ads: `RunRules.DoubleScrap(data, ref result)` and `RosterRules.MedevacFree(data, specialist)`.
* Leaving the screen calls `RosterRules.LoseUntreated(data)`.

## 5. Sanctuary, Then the Next Run

* **Upgrades:** `SanctuaryRules.Status`, `Cost` and `TryBuy(data, upgrade, sanctuaryConfig)`.
* **Squad Slots:** `SanctuaryRules.SlotStatus`, `SlotCost` and `TryBuySlot(data, sanctuaryConfig)`.
* **Tier:** `SanctuaryRules.Tier(data, sanctuaryConfig)`. Always derived, never read `data.sanctuaryTier`.
* **Roster:** `RosterRules.Deploy`, `WouldReplace`, `Undeploy`, `Dismiss`, `CanMedevac` and `Medevac`.

What to buy, whom to deploy and when to replay a stage are the driver's player policy (`SwarmPolicy`), not game rules.

## 6. One Endless Run

The payout is the same, with these differences:

* **Rescue:** every Loot wave is a Rescue spot. Call `RescueRules.Appears(data, true, roll, runConfig)` at each, and stop after the first success. Only one can appear per run.
* **Extraction:** the player can leave while `EndlessRules.ExtractionTimeLeft(elapsed) > 0`. It opens every 90 seconds for 12 seconds. Extracting is a Victory and pays `EndlessRules.ExtractionBonus` on top of the run's Scrap; dying is a Defeat and pays no bonus.
* **No stage reward**, and no `RecordClear` or `NextStage`. The stage number is 0.
* **Bests:** `Bank` records them. Defeats count too.

## 7. Limits

* **Lane changes and the camera still depend slightly on frame rate.** The swarm plays at 60. Fire rate no longer does (see Speed and accuracy).
* **Bots never use Second Wind.** `SwarmAds` always refuses it, so ads-on results leave out what a revive on a boss stage is worth.
