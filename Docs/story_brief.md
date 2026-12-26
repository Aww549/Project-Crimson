# The Last Mile: story brief for Phase 5A

This is the story brief that `E0_Plan.md` is waiting for ("5A, the story brief"). It says how the story is told and what has to change. Four files in `Docs` belong together:

| File | What it is for |
| :--- | :--- |
| `story_brief.md` | This one: what to build, and in which order. Start here |
| `story_script.md` | Every line, word for word |
| `story_outline.md` | The whole story, the hidden truth and what the signs mean. Background |
| `character_looks.md` | How Hale, Sarah and Isaac look, and the radio look of the portraits |

**When:** this is Phase 5A. The order in `E0_Plan.md` stands: the playtest of 5d, pacing, phone build, Easter egg, tablet and PC, and then this. Only the user can move it forward. Then one step at a time, in Plan Mode, each with a playtest and a commit by the user.

**Must not change:** combat. Everything here except the prologue is text, pictures and timing, so the golden batch stays as it is. No `UnityEngine.Random` (use `CampDice`), `#if !SWARM_SIM` where it is only for show, no garbage per frame, a tall and a wide layout for every new screen, `SAVE_VERSION` stays 1.

---

## 1. The story in short

Marcus Hale, a veteran runner, saves a lone survivor who has lost their squad. That survivor is the player's hero. Over 30 stages they go from being allowed on the camp road to being the one Sanctuary relies on, and from "I" to "we". They follow three lost medicine convoys to the lab where it began and end Subject 9 there. Back home, Hale calls for backup from the north, and the line goes dead.

| Who | Role | Voice |
| :--- | :--- | :--- |
| Hero | Supply runner. The player chooses the look and types the name | Guarded, dry, says what they see and guesses the rest |
| Marcus Hale | Veteran runner, ex-soldier, a man. Always out on a run of his own | Warm and teasing. Only ever says "kid", never the hero's name |
| Sarah | Runs the raids and supplies. The usual voice on the radio | Practical, on the hero's side. Dismisses Isaac's theory |
| Isaac | Runs the camp | Careful, kind, half believes his own theory |
| Riflemen | People from Sanctuary | Short and practical in a fight. They know Hale |
| Specialists | Joined while Hale was away | Barely know Hale. They react to the run, never to their trait name |
| Unknown voice, Second voice | People at an outpost in the north | Official. The second one feels guilty |

**The hidden truth. Never explain it in the game:**
- The government tried to save wounded soldiers by bonding living tissue to metal, and then saw a weapon in it. Subject 9 lost both legs, volunteered, and mutated.
- It spreads by bite, and the bitten fuse with whatever they touch. That is why bosses carry car parts, helmets and speakers.
- The city was sealed and the lines were cut. First help was sent, then the order became "nobody leaves".
- There were at least twelve subjects. Twelve is loose in the north, and that is the next chapter.
- The medicine is the Medevac. Being Downed means being bitten. It holds the bite back only once, and only within one run. That is why a Scarred Specialist who goes down again is lost. This part the player does hear, at Stage 25.
- The government is gray, not evil.

**Rules for any text added later:** no long explanations, mild swearing at most, "medicine" and never the word for a shot against a disease, Sanctuary guesses and can be wrong, nobody asks for or accepts a mission, only the Siren gathers the dead.

---

## 2. How dialogue plays

| | Start of a stage | During a boss fight | End of a stage |
| :--- | :--- | :--- | :--- |
| Moves on | By itself | By itself | By itself, or with a tap |
| Can be skipped | By tapping the radio box itself | No | Yes, with a small SKIP button |
| A tap anywhere else | Steers, as today | Steers, as today | Next line |

- **Never cost the player a lane change.** Taps and swipes steer the squad, so during a run only the box itself may react to a tap. At the end nothing needs steering, so the whole screen may.
- **The radio box** gets the speaker's name instead of "SANCTUARY RADIO", a small portrait, and a queue of lines. It keeps the paper look of `HudPaper`.
- **Length:** a line has to fit in two rows beside the portrait. One that does not fit is split at the end of a sentence and shown as two. The longest is 103 letters.
- **Pace:** today's typing speed and reading time work. Some openings take about 25 seconds and run on while the squad is already fighting. That is fine.
- **A boss arrives while the opening still plays:** drop the rest of the opening. Boss lines go first.
- **Boss lines** only read the fight (`Phase`, `IsVulnerable`, `IsChanneling`, `HasBarricade`, `ShieldedLane`). Each plays once per fight. If a line is late because another is still on screen, drop it: a late warning is worse than none.
- **Tips** of `TutorialDirector` still wait for the story and never play during a boss.
- **`{name}`** is the typed name, about 12 letters at most. Until the player can type one, use "Runner". Hale has no line with it.
- **Portraits:** detailed ones for Hale, Sarah, Isaac and the hero, each with a normal and a serious picture. `character_looks.md` has the designs, and says which talks use the serious one. A Rifleman line shows a regular soldier of the squad. If there is none, the hero says it. Specialists keep the portraits they have.
- **The hero needs the same detail as the three.** They speak more than anybody else, in the same box. Until the player can choose a look, that is today's hero. Hero customization then needs a detailed version of every haircut, beard and face, so plan for it from the start.
- **The radio look** lies over the portrait of everybody who speaks into a radio, the hero included. It is only gone when people talk to somebody who stands next to them. The details, and how Hale's signal gets worse over the campaign, are in `character_looks.md`.

**Repeats (the default, to be judged in the S1 playtest):** a talk that was seen or skipped does not play again when a stage is retried. Boss warnings play on every try until the stage is cleared. A cleared stage has no story when it is replayed.

### The end of a stage

Today `Departure` lets the mist close after a few seconds, and one tap goes straight to the results. The user wants this order:

1. The run is won and paid out, as today.
2. The squad walks on, the camera follows, and the talk plays.
3. Only when the talk has ended or been skipped does the mist close.
4. Then the results.

So the mist bank has to keep its distance while the talk runs, and `LONGEST` only counts from its end. **The tap that ends the talk must not skip the mist or press a button on the results.** A run without a talk leaves as it does now, and in Endless the short talk after Extract plays over the drive home.

---

## 3. Where the lines live

One asset with all talks, like `CampChatter`, filled by an Editor menu that reads `story_script.md`. That way nobody retypes 455 lines, and the user can keep editing the text. The top of that file explains its format.

- `radioLine` and `bossRadioLine` in `StageData` retire once their stage has a talk.
- New save fields: the name of the hero, the talks already seen, the ending seen. The look of the hero comes with hero customization. *New Game* clears them all.
- An older save past Stage 30 has not seen the ending. Show it once after the next win on Stage 30, and count it as seen only then.

---

## 4. Signs

Painted once per stage where possible, at most twice, because a line that repeats every few seconds is only decoration. Nobody mentions them except where noted. Same rules as today: no pure red, no magenta, no bodies.

`SceneryKit.Text` has only capitals and digits. These signs also need a period, a comma and an apostrophe.

| Stage | Text | Where |
| :--- | :--- | :--- |
| 2 | THEY SAID WAIT | A boarded-up house |
| 3 | THEY NEVER CAME | A garden wall. The hero reads it out at the end, so it has to be easy to see |
| 4 | NO SIGNAL SINCE MAY | The gas station |
| 5 | CLOSED BY ORDER | The highway ramp |
| 6 | 25.49 | Replaces NONE on the FUEL board. The hero reads it out |
| 7 | WE CALLED. NO ONE PICKED UP | The factory gate |
| 9 | THEY TURNED US AROUND | The side of the derailed train |
| 11 | THEY LIKE US QUIET | The cut fence |
| 13 | HE STILL WORKS HERE | The foundry wall |
| 19 | STILL WAITING | A tent on the Row |
| 21 | THEY TOOK THE DOCTORS FIRST | The pharmacy |
| 22 | WE WERE TOLD TO | The guard hut |
| 23 | TELL THEM I TRIED | The fence, above the bags |
| 24 | WHO WERE YOU SAVING IT FOR | The stacked crates |
| 26 | THEY SHOULD HAVE SENT BACKUP | An empty guard post |
| 27 | HE SAID YES | A bed on the lawn |
| 28 | 1 to 12, all crossed out except 9 and 12 | A board by the entrance |
| 28 | WE SHOULD HAVE SPOKEN UP | The staff door |
| 29 | THIS ISN'T RIGHT | The road to the door, under a streetlight |
| 30 | WE'RE SORRY, NINE | A torn containment tent |

**Has to be there because somebody mentions it:** TOO MANY (8), helmets on poles, TURN BACK and HARD HAT (12), four packs around a dead fire (12), tents and speakers on every corner (19), ambulances in a row (21), bags along the fence and a chained gate (23), beds and wheelchairs on the lawn (27), and a nine on the shoulder of Subject 9 (30). Much of this exists already. Check each one and add what is missing.

**Renames:** PATIENT ZERO becomes SUBJECT 9 (`displayName` of the boss, and the docs). The PATIENT 0 boards in `QuarantineArt.cs` become SUBJECT 9. WARD 0 and WARD 1 stay.

---

## 5. Map, remarks and end screens

These were written before the story. The user approved the new texts on 2026-12-26.

| Remark after stage | Now | New |
| :--- | :--- | :--- |
| 5 | Finally! | That was no wreck. |
| 7 | Fuel smells like hope. | Lights on. Nobody home. |
| 12 | Who turns off the lights? | Four packs. One came home. |
| 18 | Empty tents. All of them. | Same text, moved to Stage 19 |
| 22 | Don't look inside. | They're still on duty. |
| 28 | Almost there. | One more night. |

The others stay (2, 10, 15, 20, 25, 30). Edit the asset, then run *Generate Road Map*.

| Where | Now | New |
| :--- | :--- | :--- |
| Map, Stage 5 | SOMETHING BIG HERE | NOTHING BUT WRECKS (the Roadblock stays a surprise) |
| Map, Stage 25 | WHAT IS THAT THING? | JUST A GUESS FROM HERE |
| Results after Stage 30 | The road is clear. More sectors to come. | Hale is still out there. |
| Main menu after Stage 30 | MORE SECTORS TO COME | HALE IS STILL OUT THERE. REPLAY ANY STAGE, OR STOCK UP IN ENDLESS |

**North:** nobody goes north, but the road runs up the page, which reads as north. A small hand-drawn compass solves it: N points to the left edge, and the paper stays blank there. Next to it: "NORTH. NOBODY COMES BACK". Once the ending has been seen, a second note appears: "HALE?"

**The end of the map:** the user wants a new design for the part past Stage 30. It has two states:
- **Before the ending,** the road breaks off as today, with "ROAD'S OUT. FOR NOW."
- **After the ending,** the road bends left, toward the north, and Isaac has started to fill in the blank paper. Only draw what the player has already heard about. Ideas: two thin routes that stop in the middle of nowhere (the two teams that never came back), a tunnel with a question mark and "OUTPOST SIX?" (the call in Stage 26), and "HALE?" circled, further out than anything else.

Show the user a picture in `ArtReview` before building it in. These are ideas, not a final layout.

---

## 6. The ending

After the first win on Stage 30: the talk on the road, the ambulance, the mist. Then, before the results, one scene in Sanctuary.

- The squad comes in through the gate and people are waiting. A few quiet seconds, so the win can land. Then the radio crackles.
- The signal gets worse line by line, and then there is only static.
- At the end the hero puts the dog tags down at Hale's empty seat by the fire.
- A tap goes to the next line, SKIP ends the scene. The run is paid out and saved before the scene starts.
- From then on the tags stay at that seat in the camp. Hale's seat is free from the start of the game.

---

## 7. Endless

The government jams the radio on these roads, so Sanctuary is gone soon after the start, and the squad talks among itself.

- **One opening per run,** from the pool before or after the ending. It breaks off in static.
- **Talks are picked at random among those that fit,** and none repeats until the others in its pool have been used. Keep that across runs.
- **When the way out opens,** the talk has to be over well inside the 12 seconds. Situations come first, in this order: somebody is Scarred, the squad is hurt, lots of loot, very strong, far out, early.
- **At a defeat** the results come at once today. Give the line a moment of its own first, or show it on the results.
- **Voices from outside:** rare, one per run at most, and only once Stage 26 is cleared. How far "far" and "very far" are belongs in the data.
- **`outside_8`,** the man near the tunnel, hints at what happened to Hale. The user approved it because it is vague enough to change course later. Do not make it more precise.
- **No bosses in Endless for now.** They come after the balance pass, with their own lines.

---

## 8. The prologue

It replaces the first-run tutorial, and it is the only part here that changes combat. It also depends on the leader's power (`E0_Plan.md`, 5A), because the second run teaches the skill.

1. **Run 1, as Hale,** about a minute. Teaches lanes, gates and the rescue. The rescued survivor is the hero.
2. **Run 2, as Hale,** shorter. Teaches the skill.
3. **In the camp, close up.** Hale hands over a mirror and the player customizes the hero. Then the player types the name. Then Sarah and Isaac join.
4. **Stage 1.**

Teach by doing: the lines hint at what to do, and the ghost hand and the button light of today still help. Note that a survivor in the other lane means going **towards** the dead. My suggestions, not decided yet: a defeat in the prologue only starts that run again, and a player with an older save skips it but gets the mirror and the name once.

---

## 9. Order of the steps

Each one ends with a playtest and a commit.

| Step | What | Changes combat? |
| :--- | :--- | :--- |
| S1 | The dialogue system, the importer and the mist, with Stages 1 to 5 only. Simple stand-ins for the portraits | No |
| S2 | The portraits of Hale, Sarah, Isaac and today's hero, and the radio look | No |
| S3 | Stages 6 to 30, with all boss lines | No |
| S4 | Signs, renames, the map with its new end, remarks and end screens | No |
| S5 | The ending in the camp, with the full bodies of Sarah and Isaac | No |
| S6 | Endless | No |
| S7 | The prologue, after the leader's power and hero customization, with the full body of Hale | **Yes** |

S1 is the one to playtest most carefully: whether talk and fight get in each other's way, and whether the wait for the mist feels right.

**Docs to update along the way:** the GDD (premise, Radio Dispatches, Story, the Stage 30 boss, First Minutes) and `E0_Plan.md` (the rescuer is Marcus Hale, a man, and the camp leader is Isaac, with Sarah in charge of the raids).

## 10. Open questions for the user

1. What happens at a defeat in the prologue, and to older saves (section 8).
2. The final look of the end of the map (section 5).
3. Later: Endless bosses, and which power Hale uses in the second run.
