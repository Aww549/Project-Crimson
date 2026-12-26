# Hale, Sarah and Isaac: how they look

Agreed with the user on 2026-12-26. Only Isaac's silver hair is new: the user asked for a color that does not clash with Sarah's, and has not confirmed this one yet. Who they are is in `story_outline.md`, and where their portraits appear is in `story_brief.md`.

**For Claude Code:**
- Show the user a sheet in `ArtReview` before anything goes into the game: all three side by side, large and at the size of the radio box, with and without the radio look. **One round of faces first, everything else after that.**
- Start from what exists: `PeopleArt.cs` (heads and hair), `SurvivorArt.cs` (bodies) and the studio in `PortraitArt.cs`. The heads there are far too simple for these portraits, so the three get heads of their own.
- They are not Specialists. They never join the list of names in `PeopleArt`, the roster or a rescue.
- They look the same at every Rank of Sanctuary, so one set of portraits is enough.
- Their full bodies are needed for the prologue (Hale, mostly from behind), the talk in the camp and the ending.

Players look at these three faces for 30 stages. They have to be good-looking, cool, and obviously in charge. Everything is designed from the chest up, because that is all a portrait shows.

## At a glance

|           | Hale                          | Sarah                                          | Isaac                                     |
|-----------|-------------------------------|------------------------------------------------|-------------------------------------------|
| You think | I want to be him              | Do not lie to her                              | He decides, and everybody is fine with it |
| Age       | Mid forties                   | Mid thirties                                   | Early forties                             |
| Hair      | Dark sandy brown, pushed back | Black wolf cut, to the shoulders or just below | Silver-gray, short and combed back        |
| Collar    | Turned up, thick fleece       | Dark red leather, open                         | Tall dark wool, turned up                 |
| Eyes      | Narrow and amused             | Gray-green, straight at you                    | Dark and steady                           |

Three faces and three collars. That is what is left of a person in a small picture, so each collar has its own shape and color.

## Marcus Hale

**Idea:** he has done this a thousand times and he is still here. He is the first person you play, so he should look better equipped than you will be for a long time.

- **Face:** strong jaw, short full beard, deep lines around the eyes from the sun. An old scar runs from the cheekbone into the beard.
- **Expression:** half a smile, on one side only. He is not showing off. He is just not worried.
- **Hair:** pushed back with one hand, one strand loose, a little gray at the sides.
- **Jacket:** heavy brown army leather, thick cream fleece collar turned up. One shoulder has four long claw marks, stitched shut with thick thread. Something got him once, and he sewed it up and went back out.
- **The missing patch:** a lighter square on the other shoulder, where a unit patch was torn off.
- **Chest:** a rifle strap across it, a knife upside down on the strap, and his dog tags at the open collar.
- **From behind,** for the prologue: the fleece collar, a rifle across the back and the claw marks. In the game he also has tall sand-colored army boots.

## Sarah

**Idea:** the most capable person in any room, and she knows it. Her appeal comes from her face, her hair and her confidence.

- **Face:** high cheekbones, full lips, strong dark eyebrows, light olive skin. A small scar through one eyebrow, and a smudge of oil on the cheek.
- **Expression:** chin slightly down, eyes up, one corner of the mouth ready to laugh at you.
- **Hair:** a black wolf cut to the shoulders or just below. Short, choppy layers on top, longer ones underneath, loose strands that frame the face. Scruffy, but it suits her.
- **Pencil:** behind the ear on the far side, so the yellow end sticks out of the black hair.
- **Earpiece:** a military one on one ear only, on the side that faces the camera. A chunky black piece over the ear and a short arm with a microphone along the jaw. The hair is tucked behind that ear so it can be seen.
- **Clothes:** a worn dark red leather jacket, open, sleeves pushed up, over a fitted black tank top. A thin chain at the collarbone, and a holster strap over one shoulder.

## Isaac

**Idea:** he used to be in charge of security, and people still stand up straight when he walks in. He never has to raise his voice.

- **Face:** square and well-kept, sharp jaw, heavy stubble, strong straight eyebrows. Olive skin. Eyebrows and stubble are still dark, which keeps him in his early forties. A nose that was broken once.
- **Hair:** silver-gray, and it turned early. Short at the sides, a little longer and combed back on top. So the three are sandy brown, black and silver, and nobody gets mixed up in a small picture.
- **Expression:** still. He looks at you a second longer than is comfortable, but his eyes are kind.
- **Coat:** a dark navy wool coat with a tall collar turned up, over a charcoal rollneck. It is the best-kept piece of clothing in Sanctuary.
- **Chest:** a radio handset clipped to the coat, with a coiled cable that runs over the shoulder, and a leather strap across.

## Two versions of each

|         | Portrait                                                                       | In the game and in scenes                  |
|---------|--------------------------------------------------------------------------------|--------------------------------------------|
| Shows   | Chest and face                                                                 | The whole body                             |
| Detail  | High                                                                           | The usual level                            |
| Face    | Shaped eyelids, colored eyes with a light in them, nose, lips, cheekbones, jaw | Simple blocks, same hair, beard and colors |
| Hair    | Many separate layers and strands                                               | A few big pieces with the same outline     |
| Clothes | Folds, seams, stitches, fleece, buckles                                        | Same colors and collar shape               |

Still faceted and low-poly, only with many more facets. A portrait is a picture taken once in the Editor, so the extra detail costs nothing on the phone. Take it at 512 pixels or more, not at 192.

**The hero needs the same level.** They speak more than anyone else, and their picture sits in the same box. That has to be planned into the customization from the start, with a detailed version of every haircut, beard and face.

**The background has to get lighter for these portraits.** It is dark blue now, and Sarah's black hair and Isaac's navy coat would vanish in it. A lighter background and a cool light from behind on the hair solve that.

## The radio look

**The rule:** everybody who speaks into a radio has it, the hero included. The picture is only clean when people talk to someone who stands next to them.

| Talk                                              | Hero                                                                          | The others                                  |
|---------------------------------------------------|-------------------------------------------------------------------------------|---------------------------------------------|
| With Sarah, Isaac or Hale over the radio          | Radio look                                                                    | Radio look                                  |
| Hero and Specialists or Riflemen among themselves | Clean                                                                         | Clean                                       |
| A Rifleman shouts in a boss fight                 | Not shown                                                                     | Clean                                       |
| With the unknown voices                           | Radio look                                                                    | No face, only static and a faint outline    |
| Scenes in the camp                                | Clean                                                                         | Clean, but Hale's last call is on the radio |
| Prologue runs                                     | Hale has the radio look when he talks to camp, and is clean with the survivor | Sarah and Isaac have the radio look         |

**What it is made of:** thin lines across the picture, a little grain, slightly faded colors, and three small signal bars in the corner. The picture jumps once when somebody starts to talk. With Reduced Flashes on, nothing jumps or flickers.

**Hale's signal gets worse over the campaign.** Nobody ever mentions it:

| Call             | Bars | Picture                      |
|------------------|------|------------------------------|
| Stage 2          | 3    | As clear as Sarah's          |
| Stages 14 and 16 | 2    | Some grain                   |
| Stage 22         | 1    | Lines that jump              |
| Stage 28         | 1    | You can barely see him       |
| The last call    | 0    | An outline, then only static |

## Two pictures of each

|       | Normal         | Serious                                                     |
|-------|----------------|-------------------------------------------------------------|
| Hale  | Half a smile   | No smile, eyes down. Stages 22 and 28, and the last call    |
| Sarah | About to laugh | Eyebrows down, lips slightly open. Stage 20, and the ending |
| Isaac | Steady         | Jaw tight, looking away. Stage 26, and the ending           |
