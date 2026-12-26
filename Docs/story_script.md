# The Last Mile: story script

Every line of the story, final wording. The rules for playing it are in `story_brief.md`.

How to read this file, by eye or by an importer:
- `## id | title` is one talk scene. `### trigger | when it plays` is one beat inside it.
- `- **Who:** line` is one spoken line. `- *text*` is a direction, never shown to the player.
- `{name}` is the name the player typed.
- Rifleman lines go to a regular soldier in the squad. If there is none, the hero says them.

# Campaign

## prologue_run_1 | Prologue, run 1, played as Hale

### start | Start of the stage

- **Sarah:** Hale, you're an hour late. Isaac is pretending not to worry.
- **Isaac:** I'm not worried. I'm counting the fuel.
- **Hale:** One more street and I'm home. Keep my dinner warm.

### first_lane_change | First lane change

- **Hale:** Too many on that side. Better I go to them than they come to me.

### first_gate | First gate in reach

- **Hale:** There's ammo behind that barricade. Mine now.

### survivor_in_view | The survivor comes into view

- **Hale:** Hold on. Somebody's out here.
- **Sarah:** Somebody, or something?
- **Hale:** Somebody. And they're still fighting.
- *Hale shoots the one they were wrestling with.*

### end | End of the stage, after the win

- **Hero:** You should have left me. I failed my squad.
- **Hale:** No, you didn't. I saw you fighting.
- **Hero:** You don't even know me. Why are you helping me?
- **Hale:** Don't die in my truck, and we'll talk about it after.

## prologue_run_2 | Prologue, run 2, played as Hale

### start | Start of the stage

- **Sarah:** Your stray is finally asleep. You could try that.
- **Hale:** Somebody has to pay for the bandages.
- **Isaac:** We agreed you'd take a day off.
- **Hale:** I agreed to think about it.

### skill_ready | Skill ready, enemies bunched up

- **Hale:** They're bunching up. Good. Saves me time.

### end | End of the stage, after the win

- **Hale:** Got what I came for. How's the kid?
- **Sarah:** Awake, and asking who took their boots.

## prologue_camp | Prologue, in the camp, close up

### talk | The talk

- *Hale walks in.*
- **Hale:** Look who's up. You look terrible.
- **Hero:** You should see my week.
- *He hands over a mirror.*
- **Hale:** Here. Clean yourself up.
- *The player customizes the hero.*
- **Hale:** Better. You got a name?
- *The player types a name.*
- **Hale:** That's a nice name, kid. Come on, meet the others.
- *Sarah and Isaac join.*
- **Hale:** That's Sarah. She runs the raids. Out there, she's the voice in your ear.
- **Sarah:** Welcome, {name}. Lose my radio and we're not friends.
- **Hale:** And Isaac runs everything with a wall around it.
- **Isaac:** Stay as long as you need. Nobody has to earn a bed here.
- **Hero:** I'll earn it anyway. I don't like owing people.
- **Sarah:** They could take the camp road tomorrow. It's quiet.
- **Isaac:** The camp road. And only the camp road.

## stage_01 | Stage 1, camp road

### start | Start of the stage

- **Sarah:** Radio check. {name}, can you hear me?
- **Hero:** Loud and clear. So I bring back supplies, and we're even?
- **Sarah:** That's not how it works. Nice try, though.

### end | End of the stage, after the win

- **Isaac:** You came back.
- **Hero:** Was there a bet?
- **Sarah:** There was. I won.

## stage_02 | Stage 2, first houses

### start | Start of the stage

- **Hero:** The scanner's jumping. Small readings, and fast.
- **Sarah:** Hale has sent us readings like that. Runners, most likely.
- **Isaac:** Most likely?
- **Sarah:** It's a dot on a screen, Isaac. I'm doing my best.

### end | End of the stage, after the win

- **Hale:** Not bad, kid. Ten more years and you'll be nearly as good as me.
- **Hero:** Have you been listening this whole time?
- **Hale:** It was you or static.

## stage_03 | Stage 3, the neighborhood

### start | Start of the stage

- **Hero:** Something's off here. One huge reading, and it's barely moving.
- **Isaac:** That's a Heavy. Sarah, you didn't tell them about Heavies?
- **Sarah:** I was getting to it. Big, slow, and hard to put down. Be careful.

### end | End of the stage, after the win

- **Hero:** Somebody painted a wall out here. "They never came." Who's "they"?
- **Isaac:** Depends who you ask.
- **Sarah:** Don't start, Isaac. Come home, all of you.

## stage_04 | Stage 4, the strip

### start | Start of the stage

- **Hero:** There are steel vaults along this road. Still sealed.
- **Sarah:** Then there's something in them. Crack one if you get the chance.
- **Isaac:** If it's safe.
- **Sarah:** He says that about soup.

### end | End of the stage, after the win

- **Sarah:** That's four out of four. They're ready for more.
- **Isaac:** They're ready for five.
- **Hero:** You know I can hear both of you.

## stage_05 | Stage 5, the on-ramp (Roadblock)

### start | Start of the stage

- **Isaac:** Last one this week. Up the ramp and straight back.
- **Hero:** Scanner's quiet. Nothing up here but wrecks.
- **Sarah:** Good. Then you'll be home for dinner.

### boss_arrives | The boss arrives

- **Hero:** That wreck just moved.
- **Sarah:** Wrecks don't move.
- **Hero:** This one does!

### first_lane_warning | First lane warning

- **Hero:** Not sure what's going on. It looks like it's winding up.
- **Isaac:** Then get out of its way!

### first_opening | First opening (vulnerable)

- **Rifleman:** It's wide open! Hit it now!

### end | End of the stage, after the win

- **Isaac:** {name}? Is everyone breathing?
- **Hero:** We are. Its arm was a car.
- **Sarah:** It was holding a car?
- **Hero:** No. It was part of it. Like it grew that way.
- **Isaac:** Come home. We'll talk about it here.

## stage_06 | Stage 6, service road

### start | Start of the stage

- **Isaac:** We've got a week of fuel left, {name}. After that the lights go out.
- **Hero:** Good thing I'm already on the road, then.
- **Sarah:** See? I told you they could handle more than the camp road.
- **Isaac:** I didn't say no, did I?

### end | End of the stage, after the win

- **Hero:** There's a fuel sign still standing out here. 25.49.
- **Sarah:** For gas? That's robbery.
- **Hero:** Lucky for us, nobody has to pay anymore.
- **Isaac:** You think they'll come and collect?
- **Sarah:** They can try.

## stage_07 | Stage 7, factory gates

### start | Start of the stage

- **Hero:** The lights are still on in this factory.
- **Sarah:** Somebody's living there?
- **Hero:** Not living. And they're all fast.

### end | End of the stage, after the win

- **Hero:** There's a row of lunch boxes at the bus stop. They just came to work.
- **Sarah:** They didn't know to stay home?
- **Isaac:** How could they? The phones went dead the night before.
- **Sarah:** Phones break, Isaac.

## stage_08 | Stage 8, container yard

### start | Start of the stage

- **Hero:** It's all shipping containers out here. Stacked up like walls.
- **Sarah:** Anything on the scanner?
- **Hero:** It won't stop beeping.
- **Isaac:** Then watch both sides of that road.

### end | End of the stage, after the win

- **Hero:** Somebody painted "too many" on a door here.
- **Sarah:** Were they right?
- **Hero:** Not anymore.

## stage_09 | Stage 9, rail yard

### start | Start of the stage

- **Hero:** Big readings by the tracks. Three, maybe four.
- **Sarah:** Heavies. You know those by now.
- **Hero:** I know them. I still don't like them.

### end | End of the stage, after the win

- **Hero:** The last train never made it out. It's lying on its side.
- **Sarah:** And the depot?
- **Hero:** Close. I can see the smoke.
- **Isaac:** There shouldn't be smoke.

## stage_10 | Stage 10, fuel depot (Tanker)

### start | Start of the stage

- **Hero:** One of the tanks is on fire. The others look fine.
- **Isaac:** Then be quick, before they catch too.
- **Sarah:** Clear the way and I'll send the truck in.

### boss_arrives | The boss arrives

- **Hero:** Something's walking out of the fire.
- **Sarah:** Out of it?
- **Hero:** Yeah. Definitely doesn't look friendly.

### first_pool | First pool on the road

- **Rifleman:** It's leaking fire! Don't stand in that!

### first_opening | First opening (vulnerable)

- **Rifleman:** It stopped! Give it everything!

### end | End of the stage, after the win

- **Sarah:** The truck's full. That's the whole winter, {name}.
- **Isaac:** I'll say this once. I was wrong to hold you back.
- **Hero:** Could you say it twice?
- **Isaac:** No.

## stage_11 | Stage 11, ambush road

### start | Start of the stage

- **Hero:** This is where the trucks went missing. It's too quiet.
- **Isaac:** The drivers walked home last night. They won't say what they saw.
- **Hero:** There are skid marks. They stopped in a hurry.

### end | End of the stage, after the win

- **Hero:** Found the trucks. They're not wrecked. They've been taken apart.
- **Sarah:** By the dead?
- **Hero:** Every bolt. In neat piles.
- **Isaac:** The dead don't do neat.

## stage_12 | Stage 12, truck stop

### start | Start of the stage

- **Hero:** There are helmets on poles out here. And "turn back", in big letters.
- **Sarah:** That's as far as our drivers ever got.
- **Hero:** One of the trucks says "hard hat".
- **Isaac:** What's that supposed to mean?
- **Hero:** No idea. But I'm not turning back to ask.

### end | End of the stage, after the win

- **Hero:** There's an old camp here. Four packs around a dead fire.
- **Isaac:** Anybody we know?
- **Hero:** One of them is mine.
- **Sarah:** Take all the time you need.

## stage_13 | Stage 13, foundry

### start | Start of the stage

- **Hero:** The furnaces are running. There's somebody in there.
- **Sarah:** Somebody, or something?
- **Isaac:** I'm getting déjà vu. Last time you asked that, it was…
- **Hero:** Something. Definitely something. They go in and come out, like shifts.
- **Isaac:** They're still working?
- **Hero:** Like nobody told them to go home.

### end | End of the stage, after the win

- **Isaac:** People don't turn into this by themselves.
- **Sarah:** Here we go.
- **Isaac:** No phones, no power, no warning. That's not bad luck.
- **Sarah:** It's crazy, Isaac. Why would anyone do that?
- **Hero:** I'd like to know that too.

## stage_14 | Stage 14, scrapyard

### start | Start of the stage

- **Hero:** They've built walls out of our trucks.
- **Sarah:** Walls against what?
- **Hero:** Against us, I think.

### end | End of the stage, after the win

- **Hale:** Kid, you there? I was tracking a big one. Hard hat, hammer, the lot.
- **Hero:** Was?
- **Hale:** It slipped past me. I think it's coming for you.
- **Hero:** Is that an apology?
- **Hale:** It's a head start.

## stage_15 | Stage 15, building site (Foreman)

### start | Start of the stage

- **Hero:** There's a building site at the end of the road. The concrete's still wet.
- **Isaac:** Nobody has poured concrete in years.
- **Sarah:** So it's building something. I don't want to know what.

### boss_arrives | The boss arrives

- **Hero:** Hard hat. Hammer. That's the one.
- **Isaac:** What's it doing?
- **Hero:** Hiding!

### first_barricade | First barricade

- **Rifleman:** Shoot the barricade! Bring it down!

### first_lane_warning | First lane warning

- **Hero:** Here comes the hammer. Move!

### first_opening | First opening (vulnerable)

- **Rifleman:** It's got no cover left! Now!

### end | End of the stage, after the win

- **Sarah:** The fuel road is ours. All of it.
- **Hero:** I tried to take the helmet. It wouldn't come off.
- **Isaac:** Like the car.
- **Hero:** Like the car.
- **Isaac:** Sarah.
- **Sarah:** Don't.

## stage_16 | Stage 16, outer cordon

### start | Start of the stage

- **Isaac:** We're down to our last box of medicine, {name}.
- **Hale:** Then you're on the right road, kid. The army sent three convoys of it in here.
- **Hero:** How do you know that?
- **Hale:** I used to know the people who drove them.

### end | End of the stage, after the win

- **Hero:** There are hundreds of cars here. All empty, all with their doors open.
- **Sarah:** So the people in them ran?
- **Hero:** I don't think so. It looks like they were waiting in line to leave the city.
- **Isaac:** Then where did everybody go?
- **Hero:** Back in. On foot.
- **Sarah:** Why would anybody go back in?
- **Hero:** Maybe nobody asked them.

## stage_17 | Stage 17, first convoy

### start | Start of the stage

- **Hero:** Something new is out here. It's keeping its distance.
- **Sarah:** That's new to me too.
- **Isaac:** Be careful. I've never met a predator that stays away from its prey.

### end | End of the stage, after the win

- **Hero:** Found the first convoy. Five trucks, all empty.
- **Isaac:** Somebody unloaded them?
- **Hero:** Something did. The paint's melted off the doors.
- **Sarah:** That's one. There are two more.

## stage_18 | Stage 18, second convoy

### start | Start of the stage

- **Hero:** Everything's lying down out here. Trees, poles, fences.
- **Sarah:** A storm?
- **Hero:** Storms don't pick a direction.

### end | End of the stage, after the win

- **Hero:** Second convoy. Same as the first, except a herd walked right over it.
- **Isaac:** How big a herd?
- **Hero:** More than one, I think. And they were all heading the same way.
- **Sarah:** {name}, I'm starting to feel like you're following them and not the convoys.
- **Hero:** Good catch.

## stage_19 | Stage 19, the Row

### start | Start of the stage

- **Hero:** The scanner's just one big dot now.
- **Isaac:** Is it broken?
- **Hero:** I really hope you're right.

### end | End of the stage, after the win

- **Hero:** There are tents all along the street. Whole families, by the look of it.
- **Sarah:** What were they waiting for?
- **Hero:** For somebody to come and get them, I guess. There's a speaker on every corner.
- **Isaac:** {name}, do you hear that?
- **Hero:** Yeah. It's coming from the speakers.

## stage_20 | Stage 20, end of the Row (the Siren)

### start | Start of the stage

- **Sarah:** It's on our channel now. It's in my headset.
- **Isaac:** So take it off.
- **Sarah:** I did. I can still hear it.

### boss_arrives | The boss arrives

- **Hero:** It's a woman. She's wired into the speakers.
- **Isaac:** She's the one calling them?
- **Hero:** She's calling all of them!

### first_scream | First scream

- **Rifleman:** Shoot her! Don't let her finish!

### first_opening | First opening (vulnerable)

- **Rifleman:** She's lost her voice! Now!

### end | End of the stage, after the win

- **Sarah:** It stopped. Headset's back on, and it's clear.
- **Hero:** The dead are wandering off. Every direction at once.
- **Isaac:** How many of them?
- **Hero:** Ask me when I'm somewhere else.

## stage_21 | Stage 21, hospital road

### start | Start of the stage

- **Hero:** The sun's out. There are trees. It almost looks normal here.
- **Sarah:** Don't get used to it.
- **Isaac:** If the third convoy got anywhere, it was the hospital.

### end | End of the stage, after the win

- **Hero:** All the ambulances are still here. Parked in a row, keys inside.
- **Isaac:** A hospital that size, and nobody drove them out?
- **Hero:** The road's fenced off. I don't think there was anywhere to drive to.
- **Sarah:** So everyone who was sick just stayed in there?
- **Hero:** Looks like it. Until it wasn't a hospital anymore.

## stage_22 | Stage 22, guard camp

### start | Start of the stage

- **Hero:** There's an army camp here. The shields are still standing in a line.
- **Isaac:** And the soldiers?
- **Hero:** Also still standing. Sort of.

### end | End of the stage, after the win

- **Hale:** Kid. What did it say on the uniforms?
- **Hero:** Quarantine. Why?
- **Hale:** No reason.
- **Sarah:** Hale?
- **Hale:** I have to go. Keep your head down.

## stage_23 | Stage 23, the last order

### start | Start of the stage

- **Hero:** These fences are the wrong way around.
- **Sarah:** What do you mean?
- **Hero:** They don't look like they were built to keep anything out.

### end | End of the stage, after the win

- **Hero:** There are bags along the fence. Suitcases. A kid's backpack.
- **Sarah:** Dropped?
- **Hero:** Lined up. Like somebody told them they'd be leaving in the morning.
- **Isaac:** What about the gate?
- **Hero:** Chained. And the lock's on our side.
- **Sarah:** Maybe it was for their own safety.
- **Isaac:** Maybe.
- **Sarah:** You're doing it again.
- **Isaac:** I said maybe.

## stage_24 | Stage 24, supply yard

### start | Start of the stage

- **Hero:** There's a supply yard up ahead. Crates everywhere.
- **Isaac:** Please tell me they're not empty.
- **Hero:** Let me get there first.

### end | End of the stage, after the win

- **Hero:** It's the third convoy. It's all here. Counted, stacked and signed for.
- **Sarah:** Then why didn't anybody hand it out?
- **Hero:** There's a note on top. "Hold until further orders."
- **Isaac:** And nobody ever sent any.

## stage_25 | Stage 25, the last gate (the Wardens)

### start | Start of the stage

- **Isaac:** All that, and it's the same stuff we already had.
- **Hero:** It says 48 hours after a bite, or don't bother. Why does it only work once?
- **Isaac:** A bite changes you, right down to the DNA. This can hold it back early on.
- **Isaac:** Get bitten again and there's too much damage.
- **Sarah:** There's a real cure out there somewhere. We just haven't found it.
- **Hero:** Then until we do, it's a head start.

### boss_arrives | The boss arrives

- **Hero:** The gate's open. But there are two of them standing in it.
- **Isaac:** Guards?
- **Hero:** They used to be.

### first_shield | First shield

- **Rifleman:** Don't waste it on the shield! Hit the open one!

### first_shield_swap | First time the shield changes lanes

- **Rifleman:** They're switching! Move!

### end | End of the stage, after the win

- **Hero:** They never left their post.
- **Sarah:** Nobody told them they could.
- **Hero:** There's a lot more city behind this gate. What does the map say?
- **Isaac:** From there on, the map is a guess.

## stage_26 | Stage 26, past the line

### start | Start of the stage

- **Hero:** It's all green here. Trees coming up through the roofs.
- **Sarah:** That almost sounds nice.
- **Hero:** It would be, if I could hear a single bird.

### end | End of the stage, after the win

- **Unknown voice:** Outpost Six to command. Twelve got through the northern line again. Pull everyone back from the tunnel.
- **Hero:** Who is this?
- **Unknown voice:** Who's on this channel?
- **Hero:** I asked first.
- **Unknown voice:** Damn it. Wrong frequency.
- *The line goes dead.*
- **Hero:** Did you two hear that?
- **Isaac:** Every word. Somebody's holding a line in the north.
- **Sarah:** Forget the line. What's Twelve?
- **Hero:** No idea. But they sounded scared of it.
- **Isaac:** We stopped sending people north a long time ago. None of them ever came back.
- **Sarah:** Maybe now we know why.

## stage_27 | Stage 27, the hospital lawn

### start | Start of the stage

- **Hero:** There are beds out on the lawn. And wheelchairs.
- **Isaac:** So that's the hospital.
- **Hero:** The front of it, maybe. There's another fence behind it.

### end | End of the stage, after the win

- **Hero:** I found a file. There's no name on it. Just "Subject 9".
- **Isaac:** Subject of what?
- **Hero:** He was a soldier. He'd lost both legs. It says he volunteered.
- **Sarah:** So they were trying to help him?
- **Hero:** I think so. "Bonding successful." Somebody underlined that twice.
- **Isaac:** And after that?
- **Hero:** There is no after that. The rest is torn out.

## stage_28 | Stage 28, the building

### start | Start of the stage

- **Hero:** That building still has power. And there's one reading behind all the others.
- **Isaac:** One is better than a hundred.
- **Hero:** You haven't seen the size of it.

### end | End of the stage, after the win

- **Hale:** Kid. You there? The line's bad out here.
- **Hero:** Barely. Where are you?
- **Hale:** Further north than I told Isaac. So don't tell Isaac.
- **Isaac:** I can hear you, Hale. And I told you to stay out of the north.
- **Hale:** Of course you can. Listen, that soldier in the file. I think I knew him.
- **Hero:** What was his name?
- **Hale:** Doesn't matter now. We were meant to sign up on the same day. He did. I didn't.
- **Hero:** You couldn't have known.
- **Hale:** No. But I've carried it ever since. Don't leave him like that, kid.
- **Hero:** I won't.

## stage_29 | Stage 29, the long night

### start | Start of the stage

- **Hero:** I keep thinking about what Hale said. About the man in the file.
- **Sarah:** He never told us. All those jokes, and he never said a word.
- **Hero:** Well, I gave him mine. And the lights are on all the way to the door.
- **Isaac:** Then we're staying on the line until you're through it.

### end | End of the stage, after the win

- **Sarah:** Nobody's asleep here, {name}. Every light on the wall is on for you.
- **Hero:** That's a waste of fuel.
- **Isaac:** We've got plenty. Somebody opened the road.
- **Hero:** Tell them we'll be back for breakfast.

## stage_30 | Stage 30, Subject 9

### start | Start of the stage

- **Hero:** There's ash on everything. It's completely quiet.
- **Sarah:** And the reading?
- **Hero:** Right in front of us.

### boss_arrives | The boss arrives

- **Isaac:** Is it him?
- **Hero:** There's a nine on his shoulder. It's him.

### first_pool | First pool on the road

- **Rifleman:** Don't step in that stuff!

### first_scream | First scream

- **Rifleman:** He's going to scream! Stop him!

### phase_2 | Second phase begins

- **Hero:** He's growing more arms!

### phase_3 | Third phase begins

- **Rifleman:** He's taking the whole lane! Get to the other side!

### last_opening | First opening of the last phase

- **Hero:** Come on. Let's end this for him.

### end | End of the stage, after the win

- **Hero:** It's over. He's gone.
- **Sarah:** Are you all right?
- **Hero:** He was still wearing his dog tags. I'm bringing them back for Hale.
- **Isaac:** Come home, {name}. All of you. The ambulance is on its way.
- **Sarah:** Breakfast's getting cold.

## ending | The ending, back in camp

### talk | The talk

- *The squad drives in through the gate, people are waiting, and it is quiet for a few seconds. Then the radio crackles.*
- **Hale:** Anyone there? This is Hale. I need backup.
- **Sarah:** Hale? Can you repeat that?
- *The signal gets worse.*
- **Hale:** It's not like the others. It knew I was…
- **Isaac:** Hale, where are you? Say that again!
- *Static.*
- **Sarah:** Hale? Hale!
- **Hero:** He always answers.
- **Isaac:** That came from the north. It's hell up there. We sent two teams once, and nobody came back.
- **Sarah:** You told him not to go.
- **Isaac:** And not to get cocky. He laughed. Said he'd be home for dinner.
- **Hero:** I'm going to get him.
- **Isaac:** {name}…
- **Hero:** I'd given up out there, and he came and got me anyway. I'm not leaving him.
- **Sarah:** Nobody's leaving him. We're all going.
- **Hero:** Then let's go.
- **Sarah:** Not tonight. If it took Hale, it could take any of us.
- **Sarah:** We stock up, we get everyone ready, and we find out what's up there.
- **Isaac:** I'll start on the map.
- **Hero:** How long?
- **Sarah:** As long as it takes to bring him back.
- *The hero looks at Hale's empty seat and puts the dog tags down.*
- **Hero:** Keep his dinner warm.

# Endless

`needs` lists what must be true for a talk to be picked. A and B are two different Specialists on the run.

## endless_opening | Openings

One per run, right after the start. Static cuts it off, and the radio stays dead until the run ends.

### opening_1 | needs: before_ending

- **Sarah:** {name}, which road is this?
- **Hero:** I was hoping you'd tell me.
- **Sarah:** It's not on the map. I think I'm losing…

### opening_2 | needs: before_ending

- **Isaac:** We can't see where you are, {name}.
- **Hero:** Then I'll draw you a new map.

### opening_3 | needs: before_ending

- **Sarah:** I've lost your signal twice already.
- **Hero:** Want me to turn around?
- **Sarah:** I just want you to come back.

### opening_4 | needs: before_ending

- **Isaac:** Nobody drives that road anymore.
- **Hero:** Good. No traffic.

### opening_5 | needs: before_ending

- **Sarah:** If the radio goes, it's up to you when to come home.
- **Hero:** And if I get it wrong?
- **Sarah:** Don't.

### opening_6 | needs: after_ending

- **Sarah:** Every crate counts now, {name}.
- **Hero:** I know. He's waiting.

### opening_7 | needs: after_ending

- **Hero:** Anything from Hale?
- **Isaac:** Only static.
- **Hero:** Then keep listening.

### opening_8 | needs: after_ending

- **Isaac:** I've started on the north. It's mostly blank paper.
- **Hero:** I'll see what I can fill in.

### opening_9 | needs: after_ending

- **Sarah:** Keep an ear open out there. Just in case.
- **Hero:** I always do.

### opening_10 | needs: after_ending

- **Sarah:** You haven't slept, {name}.
- **Hero:** Neither has he.

### opening_11 | needs: after_ending

- **Isaac:** That's your third run this week.
- **Hero:** Are you counting the fuel again?
- **Isaac:** I'm counting you.

### opening_12 | needs: after_ending

- **Sarah:** I still put a plate out for him.
- **Hero:** Good. Don't stop.

## endless_road | On the road

Now and then, in a quiet stretch.

### road_1 | needs: one_specialist

- **A:** Radio's dead. Just us, then.
- **Hero:** Just us.

### road_2 | needs: one_specialist

- **A:** Do you know where we are?
- **Hero:** Not a clue.
- **A:** Great.

### road_3 | needs: two_specialists

- **A:** Are we lost?
- **B:** You can't be lost if everyone's lost.

### road_4 | needs: two_specialists

- **A:** When did you last see another car?
- **B:** Moving? Before all this.

### road_5 | needs: no_specialist

- **Rifleman:** Radio's gone.
- **Hero:** Then stay close.

### road_6 | needs: after_ending, one_specialist

- **A:** Do you think he's gone?
- **Hero:** I think he's late for dinner.

### road_7 | needs: after_ending, one_specialist

- **A:** I never really got to meet him. What's he like?
- **Hero:** Loud. You'll like him.

### road_8 | needs: after_ending, rifleman

- **Rifleman:** Hale would be complaining about the driving by now.
- **Hero:** He'll get his chance.

### road_9 | needs: after_ending, rifleman

- **Rifleman:** Hale taught me how to shoot.
- **Hero:** Remind me to complain to him about it.

## endless_window | The way out opens

When the 12-second offer appears.

### window_1 | needs: early, everybody healthy, two_specialists

- **A:** We could head back now.
- **B:** We just got here.

### window_2 | needs: squad hurt, two_specialists

- **A:** We're not in great shape. I say we go.
- **B:** For once, I agree.

### window_3 | needs: A is Scarred, two_specialists

- **A:** I'm not going through that twice. Let's leave while we can.
- **B:** I've got you. One more stretch.

### window_4 | needs: squad very strong, two_specialists

- **A:** Did you see that? Nothing's stopping us.
- **B:** People always say that right before something does.

### window_5 | needs: far out, one_specialist

- **A:** I've got a bad feeling about this.
- **Hero:** You said that three roads ago.
- **A:** I was right then, too.

### window_6 | needs: lots of loot, two_specialists

- **A:** The truck's nearly full.
- **B:** Nearly isn't full.

### window_7 | needs: no_specialist

- **Hero:** There's the way out. Might be a while before the next one.

## endless_leave | The player leaves

After Extract.

### leave_1 | needs: one_specialist

- **Hero:** You're right. Let's get out of here.
- **A:** Best idea you've had all day.

### leave_2 | needs: one_specialist

- **Hero:** We've got what we came for. Go!
- **A:** You don't have to tell me twice.

### leave_3 | needs: two_specialists

- **A:** I call the front seat.
- **B:** You had it last time.

### leave_4 | needs: any

- **Hero:** That's enough for one day. Everyone in the truck.

### leave_5 | needs: any, radio comes back

- **Sarah:** There you are! Isaac's been counting the fuel again.
- **Isaac:** I was not.

### leave_6 | needs: any, radio comes back

- **Isaac:** You're late, {name}.
- **Hero:** Traffic.

## endless_stay | The player stays

When the offer runs out.

### stay_1 | needs: one_specialist

- **Hero:** Not yet. There's more out here.
- **A:** There always is.

### stay_2 | needs: one_specialist

- **Hero:** One more stretch.
- **A:** You said that last time.

### stay_3 | needs: one_specialist

- **Hero:** We're not done here.
- **A:** Tell that to my legs.

### stay_4 | needs: one_specialist

- **A:** You sure about this?
- **Hero:** No. Stay close.

### stay_5 | needs: one_specialist

- **Hero:** We'll take the next one. I promise.
- **A:** I'm holding you to that.

## endless_down | The squad goes down

At a defeat.

### down_1 | needs: any

- **Sarah:** {name}? If you can hear this, stay where you are. We're coming to get you.

### down_2 | needs: any

- **Isaac:** The signal's back. They're not moving.
- **Sarah:** Then we are.

### down_3 | needs: any

- **Sarah:** {name}, talk to me. Please.
- **Isaac:** I'm getting the truck.

### down_4 | needs: any

- **Isaac:** Which road were they on?
- **Sarah:** The one that isn't on the map.

### down_5 | needs: any

- **Rifleman:** We're down! If anyone can hear this, we need a truck!
- **Sarah:** We hear you. Hold on.

## endless_outside | Voices from outside

Only once Stage 26 is cleared, so the campaign keeps the first contact. "Second voice" is always the same person.

### outside_1 | needs: stage 26 cleared, far, one_specialist

- **Unknown voice:** Hold the tunnel until morning.
- **Hero:** Who is this?
- **Unknown voice:** Get off this channel.
- **A:** Did they just hang up on us?

### outside_2 | needs: stage 26 cleared, far, one_specialist

- **Unknown voice:** Outpost Two, your supplies landed. Thirty crates.
- **A:** Thirty crates? We're out here counting cans.

### outside_3 | needs: stage 26 cleared, far, one_specialist

- **Unknown voice:** The trucks leave at six. Same road as always.
- **A:** They have trucks?
- **Hero:** They have a road.

### outside_4 | needs: stage 26 cleared, far

- **Second voice:** Is anyone else hearing people on this channel?
- **Unknown voice:** It's interference. Ignore it.
- **Hero:** I've been called worse.

### outside_5 | needs: stage 26 cleared, very far, one_specialist

- **Unknown voice:** There's nobody left in that city. Worry about the tunnel.
- **Hero:** We're right here.
- **Second voice:** Wait, did you hear that? I knew there were people in there! We have to do something.
- **Unknown voice:** Get off that line. That's an order. We don't answer outsiders.
- *The line goes dead.*
- **A:** They heard us.

### outside_6 | needs: stage 26 cleared, very far, one_specialist

- **Unknown voice:** Twelve's moving. All posts, lights off.
- **A:** Lights off?
- **Hero:** Do it. Now.

### outside_7 | needs: stage 26 cleared, very far

- **Second voice:** If you can hear me, stay out of the north. Please.
- **Hero:** Who are you?
- *The line goes dead.*

### outside_8 | needs: after_ending, very far

- **Second voice:** They found a man near the tunnel. Old army boots.
- **Hero:** Is he alive?
- *The line goes dead.*
