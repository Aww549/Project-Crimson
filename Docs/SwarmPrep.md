# Swarm Prep: Entry Points for a Headless Playtest Driver

What a Unity batchmode driver can call today to simulate many careers of *run -> payout -> Sanctuary -> next run*, and what it still has to supply. This is a map, not a plan for the swarm itself.

## 1. Ground Rules

* **Work on a plain `GameData`.** Create one with `new GameData { saveVersion = GameDataManager.SAVE_VERSION }`. Every rules class changes the object it is given and never saves.
* **Never create a `GameDataManager`.** It reads and writes the player's real `gameData.json`.
* **Randomness belongs to the caller.** `RescueRules.Appears` takes a 0-1 roll. `SanctuaryManager.RollTier` uses `UnityEngine.Random`, so call `Random.InitState(seed)` once per career to make it repeatable.
* **One thread per process.** The rules read ScriptableObjects and, in the Editor, `Application.isBatchMode`. Treat them as main-thread only, and run more processes for more speed.
* **One Editor per project folder.** Unity locks the project, so a batchmode run needs the Editor closed or a second copy of the project.

### Debug overrides are already guarded
Headless Editor runs share `EditorPrefs` with your normal Editor, so these ignore them when `Application.isBatchMode` is true:

| Override | Guarded in |
| :--- | :--- |
| Squad Slot override | `RosterRules.SquadSlots` |
| Unlock All Stages | `CampaignRules.IsUnlocked` |
| Mock ads | `MockRewardedAdService.Install` (no ad service, so nothing is ever ready) |

The guard only works in batchmode. The same driver run from a menu item in an open Editor would still see the first two overrides.

## 2. Tuning Data

| Asset | Holds |
| :--- | :--- |
| `Assets/GameData/RunConfig.asset` | Kill bonus step and cap, stage and Endless rescue chance, pity increase |
| `Assets/GameData/SanctuaryConfig.asset` | Tier stages, level caps, upgrade and slot prices |
| `Assets/GameData/Campaign.asset` | The 15 stages: waves, duration, Scrap reward, boss |
| `Resources/Traits`, `Resources/SurvivorArchetypes` | Trait and class numbers |

Load the first three with `AssetDatabase.LoadAssetAtPath`. Passing a null config uses the defaults written in code, which would hide a change made in the asset, so the driver should fail if an asset does not load.

Still constants in code: Medevac prices, `ROSTER_CAP` and `MAX_SLOTS` (`RosterRules`), upgrade effects (`SanctuaryRules`), extraction timing (`EndlessRules`), and tier and flaw odds (`SanctuaryManager`).

## 3. One Campaign Run

### Before the run
1. `RosterRules.IsOverCap(data)`: if true, no run can start. `RosterRules.Dismiss` until it is false.
2. `RosterRules.LoseUntreated(data)`: loses anyone still on their FINAL CHANCE.
3. `CampaignRules.IsUnlocked(data, number)`, then `campaign.GetStage(number)`.
4. `SquadModifiers.Of(data, getTrait)`: `scrapBonus`, `extraZombies` and `cooldownReduction` of the deployed squad.
5. Starting power, from the levels in `data`: `SanctuaryRules.StartingRiflemen`, `BonusDamage`, `HasStartingShield`, `BonusHealth`, `PickupBonus`, `VaultMultiplier`.

### During the run
* **Rescue:** each stage has one Rescue spot. Call `RescueRules.Appears(data, false, roll, runConfig)` there. If true, create a Specialist with `SanctuaryManager.RollTier()` and a random class and traits (see Gaps).
* **Clock:** `RunRules.TimeLeft(duration, elapsed, isRoadClear)`.
* **The run model must supply:** victory or defeat, kills, Scrap collected, seconds, and whether the rescue was reached.

### Payout, in the order `RunManager` does it
The order matters: a payout can cover a Medevac, and the replay check must come before the clear is recorded.

1. `isReplay = CampaignRules.IsCleared(data, number)`
2. Fill a `RunResult`:
   * `collectedScrap` from the run model
   * `killScrap = RunRules.KillScrap(kills, 1f + squad.scrapBonus, runConfig)`
   * `stageReward = CampaignRules.StageReward(stage, number, isReplay)` on Victory, otherwise 0
3. `outcome = RosterRules.ResolveRun(data, victory, pendingRescue)`
4. `RescueRules.RecordRun(data, outcome.rescued != null, runConfig)`
5. `data.totalScrap += result.Total`
6. `result.roster = outcome`
7. `RunRules.LoseUnsavable(data, result, isMedevacAdReady, isDoubleScrapAdReady)`: pass `false, false` for a player without ads.
8. On Victory: `CampaignRules.RecordClear(data, campaign, number)`, then `CampaignRules.NextStage(data, campaign, number)`, which returns 0 after the last stage.

**Pity** resets only when someone is brought home. A rescue that never appeared, was not reached, or was lost in a defeat all raise it.

### Results screen choices
* `RosterRules.Medevac(data, specialist)` for Scrap.
* With ads: `RunRules.DoubleScrap(data, ref result)` and `RosterRules.MedevacFree(data, specialist)`.
* Leaving the screen calls `RosterRules.LoseUntreated(data)`.

## 4. Sanctuary, Then the Next Run

* **Upgrades:** `SanctuaryRules.Status`, `Cost` and `TryBuy(data, upgrade, sanctuaryConfig)`.
* **Squad Slots:** `SanctuaryRules.SlotStatus`, `SlotCost` and `TryBuySlot(data, sanctuaryConfig)`.
* **Tier:** `SanctuaryRules.Tier(data, sanctuaryConfig)`. Always derived, never read `data.sanctuaryTier`.
* **Roster:** `RosterRules.Deploy`, `WouldReplace`, `Undeploy`, `Dismiss`, `CanMedevac` and `Medevac`.

What to buy, whom to deploy and when to replay a stage are the driver's player policy, not game rules.

## 5. One Endless Run

The payout is the same, with these differences:

* **Rescue:** every Loot wave is a Rescue spot. Call `RescueRules.Appears(data, true, roll, runConfig)` at each, and stop after the first success. Only one can appear per run.
* **Extraction:** the player can leave while `EndlessRules.ExtractionTimeLeft(elapsed) > 0`. It opens every 90 seconds for 12 seconds. Extracting is a Victory; dying is a Defeat.
* **No stage reward**, and no `RecordClear` or `NextStage`. The stage number is 0.
* **Bests:** after step 5, `EndlessRules.RecordBests(data, distanceMeters, seconds, kills)`. Defeats count too.

## 6. Gaps to Settle When Planning the Swarm

1. **The run model.** Nothing in plain C# decides who wins a fight. Either estimate each run from the stage's waves and the squad's power, or play the real highway scene headlessly with a bot. The first is fast but needs calibrating against real runs; the second is accurate but slower.
2. **Creating Specialists.** `RollTier` is static, but `CreateSpecialist`, the trait rolls and the one-time starter Grenadier sit inside the `SanctuaryManager` MonoBehaviour, whose asset lookups are filled in `Awake`. They need extracting, or the driver has to repeat them.
3. **Payout order.** Section 3 lives in `RunManager.BuildResult` and `Bank`. Moving it into one shared rules method would stop the driver's copy from drifting.
4. **Endless waves.** Wave choice and difficulty growth are in `Spawner`, and only `PickWaveType` is static.
5. **Stages 16-30 do not exist yet,** so careers end at Stage 15 and Tier 4 cannot be reached.
