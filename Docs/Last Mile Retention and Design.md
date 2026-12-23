Player Retention, Design Language, and Long-Term Loop Architecture for The Last Mile
The Last Mile can close its four core retention and balance vulnerabilities—the short 30-stage campaign cliff, the Rewarded Video permadeath tension leak, mono-Sniper meta dominance, and the unbuilt D5 onboarding—using purely data-driven, UI-level, and shader-level interventions that preserve your single-currency (Scrap) economy, zero real-time wait timers, 100% opt-in ad ethics, and solo-developer art budget. Quantitative pacing against 2025–2026 mobile benchmarks makes the urgency concrete: because 30 stages total 38–50 minutes of highway play (76–100 seconds per stage), modeling a 44-minute midpoint with a 70% highway / 30% hub split shows that top-quartile (P75, 22–24 minutes/day) and top-decile (P90, 40–42 minutes/day) mobile players will clear the entire campaign in 1.5 to 3.7 days under 1.0x–1.35x attempts per stage1.
This architectural brief translates 2024–2026 mobile telemetry, indie roguelite postmortems, perceptual readability pipelines, and human-factors ergonomics into actionable specifications ready to feed directly into Claude Code alongside your GDD, Roadmap, and Unity 6.5 codebase. Where industry figures conflict—most notably between pooled global GameAnalytics medians and higher commercial-agency targets, or where circulating 2026 eCPM tables recycle Q2 2024 figures—this report flags those caveats explicitly so your pre-soft-launch gates rest on clean cohort baselines rather than folklore3.
1. Executive Synthesis: Top 5 Highest-Leverage Shifts
Ranked by impact-to-effort ratio across your upcoming D5 Tutorial, 4E Greybox-Plus, and Phase 5 milestones, five coordinated architectural shifts resolve all four known vulnerabilities without expanding 3D art scope.


Rank
	Strategic Shift
	Vulnerability Solved
	Expected Retention & Design Impact
	Implementation Footprint
	1
	Silent Playable D5 Onboarding + Endowed Stage 5 Milestone
	No Tutorial Yet; D1 drop-off risk
	Targets <60s time-to-playable (ideally <15s) and >80% FTUE completion by teaching lane swaps, Power Gates, and Sanctuary Rank 2 through Stage 1–5 choreography (≤8 words/prompt) with a 1-of-6 pre-credited progress strip3.
	UI-Only + Stage 1–5 wave config; zero new 3D art.
	2
	Tension-Preserving RV Calibration & Tiered Daily Cap
	Permadeath Tension Leak; Single-currency Scrap inflation
	Cuts RV-driven Scrap inflation from +100% to +50%, keeps average within-session eCPM at 92.6%–94.3% of Impression 1, and ensures Boss Second Wind still marks the downed Specialist Scarred while FINAL CHANCE removes ad bailouts completely2.
	Zero-Art Data + UI rules; protects golden highway CSVs.
	3
	Zero-Art D14–D30 Replayability Triad (Daily Seed + Modular Threat Board + Mastery Ledger)
	Short 30-stage campaign (Day 2–4 churn cliff for P75/P90)
	Turns existing 3 biomes, 6 bosses, and deterministic sim into weeks of play via UTC-seeded Daily Runs (3 categorized mutators unlocked at Stage 10), toggleable Heat directives, Endless extraction multipliers, and achievement-gated trait/perk unlocks9.
	Zero-Art Data + UI screens; reuses existing highway engine.
	4
	Anti-Sniper Role Counters, Cross-Class Synergies & Veteran Scarred Upsides
	Solved Meta Risk (Sniper dominance + linear bars); Scarred dismissal risk
	Breaks mono-Sniper dominance via Swarm/Hit-Cap Carapace counters, Engineer gate-overcharge, 2-slot Workshop Doctrines, and cross-class Formation bonuses; grants Scarred Specialists a veteran grit upside (+20% DMG/+20% Scrap) so players wrestle with benching vs. deploying them13.
	Moderate Code + Balance pass (re-baseline golden CSVs once pre-launch).
	5
	Value-First Grounded Readability, Okabe-Ito Telegraphs & SRP-Safe Hit Flashes
	60 fps mobile portrait clarity; muted play; Sanctuary red-dot fatigue
	Enforces ΔL* ≥ 25 figure-ground contrast, Valve-style upward rim lighting, ≥680 ms two-stage telegraphs, SRP-Batcher-safe material-swap hit flashes, and a strict 3-tier Sanctuary alert hierarchy reserving pulsing red strictly for FINAL CHANCE trauma2.
	4E URP Shaders/Lighting + Phase 5 Art/UI rules; zero combat determinism drift.
	2. Deep-Dive Analysis: Pillars A–E
Pillar A: Ethical Player Retention (D1, D7, D30 Without Dark Patterns)
Setting accurate internal targets requires separating pooled market baselines from curated commercial averages. GameAnalytics' 2026 Mobile & PC Gaming Benchmarks report (analyzing full-year 2025 data across 16,000+ mobile games with ≥1,000 MAU) places global median (P50) retention at roughly 22% on Day 1, just under 4% on Day 7, and 0.68%–0.79% on Day 30; top-quartile (P75) games hold just above 30% on D1, 6%–7% on D7, and 1.6%–1.8% on D30, while top-1% hits reach 64%–68% D1, >25% D7, and 13%–15% D301. Marketing agency and consulting guides for commercially marketed titles (such as AppAgent and Galaxy4Games) quote higher working benchmarks for healthy casual and mid-core apps—typically 30%–40% D1, 15%–22% D7, and 8%–15% D30—reflecting paid user acquisition and active LiveOps rather than organic global medians4. While industry advisors note that major primary networks have not broadly republished full genre-level splits since 20223, secondary Q3 2026 compilation tables align with GameAnalytics' structural finding: pure Action and Hypercasual apps convert decently on D1 (28.5%–30.2% iOS, 21.6%–22.6% Android) but collapse by D30 (0.67%–2.28%), whereas RPG progression frameworks retain roughly 2x to nearly 4x higher at D3022.
Mobile session behavior makes The Last Mile's stage pacing a major advantage while exposing its campaign length risk. Market-wide median sessions lasted 3.1–3.5 minutes in 2025, and playtime split almost evenly across every day of the week (13%–14% per weekday vs. 15.9% each weekend day), reflecting frequent commute and break bursts rather than marathon weekend sessions1. At 76–100 seconds per stage, The Last Mile fits one to two full highway runs plus a Sanctuary upgrade inside a single 3.5-minute break—cleanly avoiding the 15-minute run-length drag that depressed Survivor.io's D30 retention relative to Archero2. However, modeling total campaign exhaustion across GameAnalytics' 2025 daily playtime percentiles reveals a sharp Day 2–4 content cliff for your most engaged players.
  

Because retention is multiplicative—if 75% of installers leave before Day 1, Day 7 retention can never exceed 25%24—solving retention requires matching distinct design levers to three separate horizons: D1 (onboarding and promise delivery), D3–D7 (habit formation), and D14–D30 (systemic depth)3.
Session 1 and D1 Hook: D5 Tutorial Choreography (First 5–10 Minutes)
Veteran mobile UX designers distinguish FTUE (the first 60 seconds to 15 minutes, answering "Do I want to keep playing?" through kinesthetic play) from Onboarding (the first 7 days of progressive system disclosure, answering "What are my longer-term goals?")27. To clear industry FTUE completion targets (>80% strong; <65% critical churn driver per Galaxy4Games consulting benchmarks)6, The Last Mile's D5 Tutorial should drop players straight from the splash screen onto Highway Stage 1 within 15 seconds—with zero account prompts, zero lore walls, and zero forced Sanctuary walkthrough beforehand3. As Plants vs. Zombies creator George Fan detailed at GDC, never label an opening section "Tutorial"; players disengage when asked to study before playing, whereas learning inside real combat aligns immediately with the arcade action promised by store trailers7.
Cognitive load discipline dictates how cues appear during those opening runs. UX neuroscientist Celia Hodent notes that working memory splits into visual-spatial/motor and phonological channels: forcing a player to parse multi-sentence overlays while steering lanes overloads working memory and prevents System 1 muscle-memory automation31. Apply George Fan's "eloquent caveman" cap of ≤8 words per prompt (such as DRAG TO SWITCH LANES or SHOOT BLUE GATE), favoring animated thumb-drag chevrons and pulsing diegetic highlights over text boxes7. Never isolate controls in a sterile tutorial arena; playtesting firms consistently find that disconnected tutorials train "clicking without learning," causing confusion the moment real gameplay starts29. Instead, borrow Kishōtenketsu progressive pacing across Stages 1–5—mirroring how Plants vs. Zombies delayed even coins until Level 10 so players absorb complexity after emotional investment7—while keeping early win rates in the 85%–95% confidence band6.


Stage & Session Window
	New Verb / System Introduced
	Choreographed Level-Design Cue (≤8 Words)
	Emotional Payoff & Target First-Try Win Rate
	Stage 1 (0:00–1:30)
	One-thumb 2-lane drag + Shootable Power Gate
	Wave 1 places a giant low-HP Power Gate in Lane A and slow zombies in Lane B; subtle thumb-slide arrow fades after first swipe24.
	Instant firepower spike fulfills the viral shoot-the-gate fantasy within 20 seconds (95%+ win rate).
	Stage 2 (1:30–3:15)
	Utility Gate + Scrap Vault Gate + First Sanctuary Upgrade
	Post-stage hub opens with exact Scrap for 1 immediate upgrade; single glowing button teaches the hub loop by doing it once ("Fisher-Price principle")7.
	Tangible feedback loop between highway Scrap and Sanctuary power (90%–95% win rate).
	Stage 3 (3:15–5:00)
	Specialist recruitment + Empty locked slots teased
	Show locked Doctrine slot and dimmed Sanctuary Rank 2 diorama ("show the locks before giving the keys")31.
	Curiosity and medium-term ambition without explaining advanced menus upfront (85%–90% win rate).
	Stage 4 (5:00–6:45)
	Armored/telegraphed threat + Lane dodge timing
	First 680 ms two-stage lane smash telegraph forces an intentional reactive swap.
	Teaches that lane timing and squad composition matter before the boss (80%–85% win rate).
	Stage 5 (6:45–9:00)
	First Telegraphed Boss -> Sanctuary Rank 2 Evolution
	Boss telegraph reuses Stage 4's exact visual language; clearing evolves the camp visually on screen.
	Climactic Session 1 "Aha" payoff inside 9 minutes (~60%–70% first-try clear; slightly gentler than later 35%–55% bosses)6.
	Frame this Stage 5 / Sanctuary Rank 2 arc using the Endowed Progress Effect. In Nunes and Drèze's 2006 field experiments (Journal of Consumer Research), reframing an 8-stamp loyalty goal as a 10-stamp card with 2 stamps pre-credited raised completion from 19% to 34% and accelerated return speed—provided the head start represented 10%–25% of initial effort, carried a plausible rationale, and was never awarded at the finish line8. Display a 6-node Convoy Milestone Strip toward Sanctuary Rank 2 where Node 1 (Outpost Founded) starts pre-checked (1/6 = 16.7% endowed progress) and Stage 1 immediately fills Node 2 (2/6 = 33.3%). New players arrive in the Sanctuary already one-third of the way to their first visible camp transformation rather than staring at an empty meter.
D3–D7 Habit Formation Without Energy Timers
Over 80% of top-grossing F2P mobile games rely on "Play by Appointment" dark patterns—energy caps, real-time heal clocks, and punishing streaks—to manufacture Day 3–7 returns40. The Last Mile can build stronger, ethical return habits by harnessing the Ovsiankina effect and clean hub anticipation. A 2025 systematic review and meta-analysis of 59 studies found that the popular Zeigarnik memory advantage barely replicates (average effect size dz = 0.15; recall ratio 0.99 outside Zeigarnik's 1927 paper), whereas the closely related Ovsiankina effect—the behavioral urge to resume an interrupted, self-chosen task—replicates reliably41. Crucially, UX and cognitive research confirms two boundary conditions: open loops pull hardest between 60% and 90% completion when the exact remaining step is clear, and one or two live loops motivate resumption whereas ten simultaneous loops cause diffuse anxiety and churn43.
Your existing 1-run Hospital stabilization and 1-run bleed-out window are already exemplary zero-timer Ovsiankina loops. Ending a commute session with a favorite Scarred Specialist sitting one highway run away from full stabilization creates an organic, player-owned cliffhanger for the next break. Pair that medical loop with three zero-art hub habits:
* Single Pinned Sanctuary Objective (Hades / Subway Surfers Model): Mirroring Hades' single out-of-combat pinned prophecy47 and Subway Surfers' compact 3-task Mission Sets48, display exactly one visible progress bar on the Sanctuary screen (e.g., 540 / 650 Scrap — Armory Rank 2, 83% full) with a clear done-state burst upon completion46.
* Run-Gated "Highway Dispatch" Events (Darkest Dungeon Adaptation): Darkest Dungeon injects post-expedition anticipation via 1-week Hamlet Town Events such as Bumper Crop (free provisions) or Caregivers Convention (free Sanitarium)49. Trigger a zero-art Next-Run Dispatch card in the Sanctuary every 2–3 runs—for example, "Salvage Convoy: +25% Vault Gate Scrap next run", "Field Triage Surplus: Free Hospital stabilization next run", or "Low Fog: +20% Grenadier blast damage next run." Because the bonus waits indefinitely for the player's next sortie rather than expiring on a countdown, it creates eager anticipation with zero FOMO stress.
* Rotating "Priority Requisition" Bounty (Hades Dark Thirst) & Non-Annoying Comeback Loops: Hades places a +20% Darkness bonus on one unused weapon per run, smoothly preventing playstyle fatigue51. Tag one Specialist class each run with a +20% Scrap Requisition badge (weighted toward classes omitted on the prior run). For players who lapse for 4+ days, avoid nagging broadcast push notifications—industry surveys report annoying notifications as the top uninstall trigger (71% in a cited UX Planet survey) and iOS/Android push opt-outs are effectively permanent3. Instead, trigger a lightweight in-app "Roadside Cache Found" welcome-back dispatch (e.g., 1 free Hospital heal or a +50% warm-up Scrap boost on their first run back) that gives lapsed players a gentle, non-punitive re-entry56.
D14–D30 Zero-Art Replayability Systems
To prevent P75 and P90 players from churning on Days 2–4, unlock zero-art replayability progressively beginning at Stage 10 rather than hiding all endgame content behind Stage 30. Four proven solo-indie roguelite systems adapt directly to The Last Mile's deterministic 2-lane engine with zero new 3D assets:


Zero-Art Replay Mode
	Case Study Origin
	Unlock Timing
	Concrete 2-Lane Runner Adaptation
	Why It Sustains D14–D30
	UTC-Seeded Daily Highway Run
	Slay the Spire Daily Climb + Hoplite Challenger11
	Stage 10
	Derives PRNG seed client-side from UTC date (YYYYMMDD, zero server cost) and rolls 3 categorized mutators: 1 Boon (e.g., Overclocked Vaults: +100% Scrap), 1 Squad Rule (e.g., Demolition Draft: All-Grenadier), and 1 Hazard (e.g., Armored Rush). Grants a non-punitive Hoplite-style badge for 3 first-try Daily clears58.
	Builds a fresh 2-minute daily ritual before Stage 30 ends; mixes empowering twists with hazards so runs feel inventive rather than punishing59.
	Modular Threat Board (Hazard Heat)
	Hades Pact of Punishment + Shattered Pixel Dungeon Challenges10
	Heat 1–4 at Stage 15; Heat 5–15 at Stage 30
	Replaces flat Hard Mode with 7–8 toggleable Highway Directives (1–3 Heat each): Champion Strains (+2 Heat: 10% zombies gain rim-tinted Blazing, Armored, or Swift buffs61), Hardened Gates (+1–2 Heat: +25%/+50% gate HP), Double Boss Escorts (+2 Heat), No Chopper (+3 Heat: disables all RV revives/medevac), and Scarcity Protocol (+2 Heat: no heal Utility Gates). Awards +10% Scrap/Heat + milestones at Heat 3/6/9/12.
	Lets players self-calibrate challenge against Sanctuary meta-power instead of hitting rigid "bigger numbers" walls10.
	Field Manual Mastery Ledger
	Vampire Survivors Unlocks + Hoplite Feats9
	Stage 5 (Sanctuary Rank 2)
	A 30–40 entry transparent UI checklist gating Doctrines, combat traits, and gate mutations behind specific run feats—e.g., "No-Sniper Highway" (clear Biome 2 without Snipers), "Iron Will" (clear a Boss with a FINAL CHANCE Specialist), "Window 4 Greed" (extract at Endless Window 4).
	Vampire Survivors sustains 40–100+ hours because players inspect the Unlocks list before hitting Play to choose one concrete self-directed run goal9.
	Push-Your-Luck Endless Extraction
	Loop Hero 100% / 60% / 30% Retreat Contract12
	Endless Mode Unlock
	Clean extraction at any 90-second checkpoint banks 100% Scrap multiplied by a rising window streak (Window 1: 1.0x, Window 2: 1.35x, Window 3: 1.75x, Window 4+: 2.25x). Mid-window emergency abort extracts safely with 60% Scrap and zero permadeath. Wiping banks 30% Scrap and triggers full Downed -> Scarred / Permadeath checks.
	Turns 90-second checkpoints into tense greed-vs-survival decisions ("push 90 more seconds for 1.75x or bank safely now?") using existing Endless assets12.
	Pillar B: Roguelite Build Variety, Roster Attachment, and Permadeath Psychology
Breaking Sniper Dominance and Expanding Build Depth Without Art Bloat
Mono-Sniper dominance in a 2-lane shooter arises because high single-target range deletes threats before contact, rendering AoE clear (Grenadier) and utility/rate-of-fire (Engineer) mathematically redundant. Deep Rock Galactic solves this exact class imbalance by structuring enemy waves so single-target precision kits (Scout) waste massive overkill damage against dense Swarmer packs and heavily plated targets16. Crucially, Red Hook Studios' Tyler Sigman emphasized in his Darkest Dungeon GDC postmortem that shipping the Corpse system post-launch to break a dominant strategy triggered severe community backlash and review-bombing—demonstrating that anti-dominant-meta counters must be embedded before public launch, not patched in after players have invested in the dominant archetype13.
Rather than bluntly nerfing Sniper damage, sharpen tactical roles across your existing 4 zombie types, 3 Specialist classes, and shootable gates so every biome tests multiple capabilities:


Highway Tactical Problem
	Why Mono-Sniper Struggles
	Intended Specialist Counter
	Zero-Art Implementation Hook
	Swarm Clusters (8–12 low-HP runners packed tightly in one lane)
	Slow fire cadence and high single-target overkill let runners slip past into squad range16.
	Grenadier (blast radius deletes entire pack in 1–2 shells).
	Reuse smallest zombie mesh at 0.75x scale in dense wave clusters starting Stage 6.
	Hit-Cap Carapace Armor (Plated Heavy zombie & Boss shields)
	Per-hit damage cap (e.g., max 25% of plate HP per shot) or 50% pierce mitigation stops one-shot sniping66.
	Engineer (rapid hit-count strips plates fast) & Grenadier (blast cracks plates, like XCOM 2 Shredder14).
	Data property ArmorPlates (3–5 segmented UI pips above enemy HP bar).
	High-HP Gate Races (Power Gates & Scrap Vault Gates)
	Slow Sniper cadence leaves high-HP gates unflipped before contact.
	Engineer passive Overclocked Ballistics (+35% damage vs. gates; +15% Scrap from flipped Vault Gates).
	Data flag GateDamageMultiplier on Engineer projectiles—gives Engineers an unmistakable macro-economy role.
	Back-Row Lane-Lock Elite (Ranged spitter / hazard bomber)
	Short-range splash takes too long to reach the rear lane before hazards fire.
	Sniper (long-range priority lock-on + crit multiplier deletes high-value targets immediately).
	Preserves Sniper's crisp identity as an Elite/Boss Assassin rather than a universal default.
	To move beyond four linear stat bars without UI clutter, layer three compact data-driven build systems onto your existing Sanctuary and highway loop. First, introduce Cross-Class Squad Formation Synergies modeled on Brotato's readable tag combos68: pairing Sniper + Engineer activates Killbox (Engineer hits apply 2s Exposed, giving Sniper shots +35% crit damage); Engineer + Grenadier activates Shock & Awe (flipping any shootable gate triggers a 1.5 m zombie knockback wave); and Sniper + Grenadier activates Artillery Spotter (Sniper kills drop a 3s flare expanding Grenadier splash radius by +40%). Mono-class stacks receive only a minor flat stat nudge (+10% range), making mixed squads mechanically richer without feeling punitive.
Second, unlock 2 Sanctuary Workshop Doctrine Slots (at Sanctuary Rank 2 and Rank 3) inspired by Hades' reversible Mirror toggles52 and Brotato's positive/negative trade-off items69. Each swappable Doctrine delivers a meaningful power shift paired with a tactical cost—such as Volatile Munitions (+30% blast damage, -20% gate flip speed), Salvage Greed (+35% Vault Gate Scrap, zombies move +12% faster), or Hollow-Point Rig (+40% Boss damage, -25% non-boss kill Scrap)—turning pre-run Sanctuary prep into an active boss-countering puzzle. Third, expand your 4 combat traits into 10–12 Risk/Reward Quirks and Mid-Run Gate Mutations: pair flaws like Loud (+25% spawns) with Pack Rat (+25% Scrap) alongside new build-around quirks such as Tunnel Vision (+30% DPS after holding a lane >2s, -25% for 1s after swapping), Blooded (+30% fire rate while Scarred), and Jury-Rigger (+10% stage Scrap per Utility Gate, -15% unit HP)71. On the highway from Stage 10 onward, apply Downwell's Forced Choice with Compensation73 to Utility and mutated gates—offering Volatile Gates (shattering explodes nearby zombies) or Overdrive Utility Gates (+35% fire rate / +20% enemy HP vs. Heal / -15% Scrap)—so lane selection stays engaging deep into Week 2.
Finally, deepen squad attachment with zero-art Field Bonds: tracking shared clears in save data, any two Specialists who survive 3 stages together form a Bonded pair (+10% shared fire cadence). Drawing from XCOM 2: War of the Chosen's Bondmate trauma mechanic74, if one Bondmate suffers permanent death on FINAL CHANCE, the surviving partner enters a 1-run Vengeful state (+25% damage, distinct portrait trim)—turning permadeath into emergent personal drama with a single UI icon.
Permadeath Psychology: Making Scarred and FINAL CHANCE Memorable Instead of Rage-Quit Inducing
Postmortems and player analyses of Darkest Dungeon, XCOM 2, Into the Breach, Wildermyth, and Battle Brothers reveal four design principles that separate emotionally unforgettable permadeath from uninstall-inducing frustration.
First, separate individual mortality from meta-grind erasure. Player feedback across Darkest Dungeon consistently demonstrates that rage-quits are rarely triggered by grief over a dead hero—they are triggered by realizing it will take five tedious hours of leveling replacements just to retry the same boss13. Both Darkest Dungeon and XCOM sustain permadeath because the base hub persists ("you are the commander, not the soldier")75. In The Last Mile, whenever a Tier 2 or Tier 3 Specialist dies permanently, recover their Dog Tags automatically to refund 40%–50% of their invested Scrap upgrade cost (framed as salvaged gear) plus a one-time "Legacy Mentorship" recruitment discount—echoing XCOM's medal inheritance76 so loss stings emotionally without erasing hours of progression.
Second, never make Scarred a pure stat handicap. Battle Brothers players widely note that permanent injuries carrying pure penalties (such as -30% HP or -40% Defense) are "functionally equal to death," prompting optimal players to dismiss injured mercenaries immediately rather than keeping them15. By contrast, Wildermyth's Mortal Choice system makes surviving a fatal blow compelling by attaching distinct scars or transformations—and turns a hero's second fall into a guaranteed Final Moment where their death triggers a parting heroic effect for the squad17. Adapt this directly to The Last Mile: a Scarred Specialist enters FINAL CHANCE (cannot be medevacked again; next downing is permanent death), but gains "Veteran Grit" (+20% Damage and +20% Kill Scrap) alongside a visible portrait scar/bandage badge. Players now face an electric tactical dilemma before every hard stage—bench their lethal veteran to protect them, or gamble their life for Boss DPS and extra Scrap? If a FINAL CHANCE Specialist falls permanently, trigger a 150 ms visual hit-stop and a "LAST STAND" shockwave that wipes surrounding zombies and grants surviving squadmates 3 seconds of overdrive—capturing Into the Breach's celebrated "heroic sacrifice" feeling17.
Third, encourage gentle roster rotation without real-time clocks. XCOM 2: War of the Chosen eliminated the monotonous "A-Team" habit by applying mission-driven Fatigue (Tired below 67% Will; Shaken below 33% Will), forcing players to field B-teams and hybrid squads74. Because The Last Mile forbids real-time timers, test Run-Based Combat Strain: fielding the exact same Specialist on 3 consecutive runs marks them Strained (+25% downing/trauma risk; cleared completely by resting in the Sanctuary for 1 highway run). This nudges players to maintain a 4–5 Specialist roster so losing one veteran never stalls the campaign.
Fourth, memorialize the fallen cleanly in the Sanctuary. Give each recruit a short procedural callsign and trait tag ("Vega — Pack Rat", "Kowalski — Loud"). When a FINAL CHANCE Specialist dies, log their service record on a minimalist Sanctuary Memorial Plaque (VEGA • Tier 3 Sniper • 14 Stages • 612 Kills • Fell at Stage 18 Boss)—and in Phase 5, hang tiny dog tags on a camp post—delivering lasting narrative weight at near-zero art cost76.
Pillar C: Mobile Portrait (9:16) Design Language and Visual Readability
Grounded Stylized Visual Hierarchy and Value Budgeting
Keeping weathered 3D environments (muted asphalt, rusted wrecks, 3 shifting biomes) razor-sharp at 60 fps on 6-inch screens alongside arcade combat cues requires strict figure-ground budgeting. Perceptual art-direction pipelines—including Valve's Team Fortress 2 and Dota 2 guides and Riot Games' League of Legends clarity standards—establish a fixed sensory order: the eye detects Value (lightness contrast) first, Saturation second, and Hue last19.
Enforce four concrete rendering rules across 4E Greybox-Plus and Phase 5. First, compress background luminance and saturation: restrict road asphalt, guardrails, and roadside ruins to desaturated mid-values, avoiding pure black (0%) or pure white (100%) albedos19. In GameDev Superpowers' perceptual contrast demonstrations, tightening background lightness spread from 11 down to 8 pulls immediate visual focus onto gameplay actors19; as a practical starting target for Phase 4E, aim for environment saturation ≤30% and highway lightness within roughly CIELAB L* 35–55 (spread ≤8–10 L*), then validate in grayscale. Follow Valve's TF2 guidance by omitting high-frequency texture noise and minimizing repetitive roadside geometry (dense poles, narrow fence slats) that cause stroboscopic clutter at 60 fps, shifting shadows cool instead of pitch black and applying Half-Lambert diffuse falloff (0.5 * (N·L) + 0.5) so low-poly shadows preserve clean form20.
Second, enforce a minimum CIELAB lightness delta of ΔL ≥ 25* between gameplay actors (Specialists, Zombies, Bosses) and the median highway backdrop behind them—because a separation of only 11 L* lets entities dissolve into busy scenes19:
  

Pair this with Valve's Dota 2 bottom-to-top vertical value gradient on every character mesh: darkest at boots/legs (anchoring units cleanly onto ground contact shadows) rising to brightest values and sharpest contrast across upper torso, helmet/head, and weapon silhouette82.
Third, use Dedicated World-Space Upward Rim Lighting instead of heavy black cel outlines. Dark outlines clash with a grounded weathered aesthetic and thicken unattractively on small mobile silhouettes. Implement Team Fortress 2's dedicated upward rim term inside your URP character shader so every unit maintains silhouette separation even when passing through dark biome shadows20:
  

Here    is the surface normal,    is world-up,    is the view vector,    masks steep grazing edges,    is the per-material rim mask, and    samples sky/ambient bounce20.
Fourth, reserve high saturation and bloom strictly for focal gameplay signals. Follow Riot Games' VFX Scale of Importance (Idle/Ambient < Basic Shots < Utility Gates < Boss Telegraphs / Ultimates), keeping VFX value/saturation higher than characters yet below critical HUD alerts84. Lock post-processing bloom thresholds above environment and character diffuse peaks so bloom never smears background contrast; always verify every biome under final in-game color grading—never raw editor lighting—using grayscale and colorblind simulation filters19.
  

Silhouette Separation, Colorblind-Safe Coding, and Telegraph Psychophysics
Roughly 8% of men (1 in 12) and 0.5% of women (1 in 200) experience color vision deficiency, and outdoor screen glare degrades hue discrimination for everyone87. Because red and green frequently collapse to identical mid-grays19, standardize all gameplay signifiers on the Okabe-Ito Color Universal Design palette—which maintains minimum perceptual distance ΔE*ab ≥ 16.2–20.7 across protanopia, deuteranopia, and tritanopia (≥10 is colorblind-friendly)87. Crucially, published Okabe-Ito checks show its minimum greyscale luminance separation can drop as low as ΔE 0.7 between certain pairs92, which makes redundant structural shape and icon encoding mandatory:
* Shootable Power Gate: Sky Blue (#56B4E9) or Blue (#0072B2) + upright rectangular gantry + >> double chevron icon.
* Scrap Vault Gate: Amber Orange (#E69F00) + armored vault crate frame + gear/bolt emblem.
* Boss / Lane Danger Telegraph: Vermillion (#D55E00) + diagonal hazard chevrons + inward-contracting lane border.
* Heal / Stabilize Utility Gate: Bluish Green (#009E73) + chamfered medical arch + bold + cross silhouette.
* Zero-Detail Character Silhouettes: Differentiate Specialists and zombies in pure silhouette20—Sniper (tall narrow frame + long barrel + hood), Engineer (boxy backpack/mast + carbine), Grenadier (broad rounded shoulders + drum launcher); Swarmer (low hunched crouch), Standard (upright), Armored Brute (wide flat shoulder carapace), and Boss (towering asymmetric profile).
Telegraph windows on mobile must account for choice reaction time (Hick's Law) rather than single-stimulus lab tests. While simple visual detection averages 215–250 ms in community/developer reaction benchmarks, choosing whether and where to dodge between two lanes pushes average choice reaction time to roughly 425 ms (25.5 frames at 60 fps)93. Modeling an estimated ~80 ms mobile touch/display pipeline plus ~175 ms 2-lane squad traversal (verify against your exact lane-lerp duration) yields a 680 ms (~41 frames @ 60 fps) fair Boss/hazard telegraph target and a 555 ms (~33 frames) alert reactive dodge floor2. Structure every major attack as a two-stage telegraph: a readable ≥680 ms anticipation wind-up and lane-fill progress bar capped by a crisp 250–330 ms lock-in sparkle/flash immediately before strike94. Never compress telegraph durations in Hard Mode or high Heat; keep timing constant so player muscle memory transfers cleanly, and escalate difficulty through armor plates, wave density, and dual-threat patterns instead94.
  

Combat Juice vs. Visual Clutter, URP SRP Batcher Safety, and Muted-Play Clarity
Delivering tactile punch without blurring threats or altering deterministic combat math requires decoupling every feedback channel from simulation transforms96. Drive screen shake via decaying quadratic trauma (shake = trauma^2) applied strictly to a visual Camera offset—never to player or lane transforms—and implement hit-stop through unscaled real-time timers (WaitForSecondsRealtime) or frozen-visual frame skips so fixed-timestep simulation and your D3_30stage golden CSVs remain invariant97. Whenever multi-hit AoE (Grenadier shells) triggers overlapping hit-stops, arbitrate with Mathf.Max(current, requested) rather than summing freezes98. For collapsing gates, pair a 40–60 ms hit-stop and frame color/shape snap with a fast outward/downward collapse (<200 ms) so shattered panels immediately clear the lane sightline for zombies behind them. Suppress routine rifle-bullet damage text; render floating numbers only for Critical Hits, Gate Flips, and Batched Scrap Pickups, arcing laterally away from center lanes99.
Pay close attention to a subtle Unity 6.5 URP rendering trap: while older Built-in Render Pipeline guides recommend MaterialPropertyBlock (MPB) for per-enemy damage flashes100, official Unity URP documentation and testing confirm that setting a MaterialPropertyBlock disqualifies a renderer from the SRP Batcher, causing CPU draw-call spikes on mid-range mobile devices21. Instead, swap struck enemy meshes for 2–4 frames (33–67 ms) onto a single pre-authored shared Mat_HitFlash_White asset using the same SRP-compatible shader variant—delivering instant edge-of-screen hit clarity with zero runtime material clones and intact SRP batching21.
Finally, design for 100% muted-play legibility. Contrary to the myth that everyone plays silent, a December 2025 International Sound Directory survey (n = 541, ±4% margin of error) found that 58.5% of mobile gamers play with sound always or often (92.9% at home), while 41.5% play sometimes, rarely, or never with sound, muting primarily in public and transit (only 21.5% use audio in transit; 56% mute to avoid disturbing nearby people)104. Because roughly two in five mobile sessions happen muted, no gameplay cue may be audio-only89. Pair every critical sound with a synchronized visual signifier and optional haptic tick: Boss wind-up = ground lane fill + rim flare + light double-tap haptic; Gate flip = silhouette/color snap + expanding ground pulse + crisp single haptic; Low HP / Downed = persistent edge vignette with hysteresis threshold (preventing flicker) + overhead trauma icon106. Cap full-screen flashes at ≤3 per second (WCAG 2.3.1), avoid saturated red flashes covering ≥20% of the screen, and expose Settings toggles/sliders for Screen Shake, Reduced Flashes, and Haptics90.
Sanctuary Hub Design Language: Ergonomics and Alert Discipline
Steven Hoober's observational smartphone studies (1,333 observations) and Josh Clark's touch research found that 49% of mobile users hold devices one-handed, 36% cradle with one hand and tap with the other, and roughly 75% of all interactions are thumb-driven—with tap accuracy degrading sharply toward screen edges and top corners33. Anchor The Last Mile's primary Sanctuary actions (DEPLOY, Squad Strip, and contextual building upgrade drawer) inside the lower 35%–40% green thumb arc, using minimum 44 pt (iOS) / 48 dp (Android) touch targets separated by ≥8 px and inset cleanly from system edge-gesture zones33. Place low-frequency status indicators (Scrap total, Settings, Field Manual) in the top header and guard irreversible actions (Dismiss Specialist) behind confirmation prompts outside the primary thumb zone33. For short 1–3 word UI headers, gate numbers, and action buttons, use bold regular-width uppercase/tabular numerals (studies cited in mobile UX guides found lowercase took 26% longer and condensed fonts 11.2% longer to read accurately on glanceable labels), while keeping longer tooltips in readable sentence case with ≥4.5:1 WCAG AA contrast90.
To prevent "red-dot blindness"—where blanket notification pips train players to ignore genuine emergencies18—enforce a strict 3-Tier Sanctuary Alert Hierarchy. Reserve Tier 1 (Pulsing Vermillion #D55E00) exclusively for life-or-death medical urgency (FINAL CHANCE Specialist slotted for deployment or a 1-run Hospital bleed-out warning). Use Tier 2 (Warm Amber #E69F00 subtle glow / single upward chevron) on at most one building at a time—specifically the highest-priority affordable upgrade or the building tied to the player's pinned goal18. Restrict Tier 3 (Static Neutral White dot) to passive informational logs such as unread Field Manual unlocks or Memorial Plaque entries18.
Pillar D: Rewarded-Ad Economy and Difficulty Curve Alignment
Opt-in Rewarded Video aligns well with The Last Mile's player-first promise: a Tapjoy/IAB study cited in ad-tech benchmarks reports 79% of mobile gamers prefer rewarded ads over forced interstitials116, completion rates routinely exceed 90%116, and vendor benchmarks cite US RV eCPMs near $16.49 on Android and $19.63 on iOS (with Tier-1 averages spanning 40, though Tier-3 markets pay 4x–10x less)116. Treat dollar eCPM tables with caution, however: AdSpin's October 2026 audit warns that no independent public panel publishes verified 2026 dollar eCPMs or fill rates, and many widely circulated "2026" tables extrapolate from Q2 2024 figures5. On retention, November 2025 Unity AdQuality measurements reported interstitial D1 churn reaching 12.1%–22% on specific networks, whereas rewarded video held iOS D1 churn below 1%–2.5%5. Vendor summaries also report 20%–30% higher retention among RV-engaged cohorts, though this reflects self-selection by engaged players as much as causal lift118.
Two empirical constraints directly govern how The Last Mile must tune its three RV placements. First, AdSpin's October 2026 mediation data (measured on a live mobile game) found RV eCPM decaying 3.9% to 5.1% per consecutive within-session impression—falling 39% to 52.7% by impression 12, with high-value cohorts (200 starting eCPM) burning fastest at 5.1% per view5. Simultaneously, November 2025 Unity AdQuality telemetry showed Android RV creatives averaging over 60 seconds on several major networks5. Prompting 60-second ads after every 85-second stage erodes both player mood and marginal eCPM. Second, in a single-currency (Scrap) economy, an uncapped 2x Scrap button lets ad-watchers mint 2.00x the Scrap of non-ad players (1,200 vs. 600 across 6 daily runs)2. Tuning Sanctuary prices for non-ad players lets ad-watchers trivialize progression by Day 2, while tuning for ad-watchers turns non-ad play into an unethical grind wall119.
  

Calibrate The Last Mile's economy by anchoring all Stage 1–30 Sanctuary upgrade costs strictly to zero-ad sessions (asking "how many non-ad runs should Armory Rank 2 represent?" rather than pricing against ad-inflated balances)121, then applying tension-preserving trade-offs—inspired by Shattered Pixel Dungeon's unblessed Ankh122, Crossy Road's emotion-responsive CTAs124, and diminishing daily schedules119—across all three RV placements:


RV Placement
	Trigger Rule & Frequency Cap
	Tension-Preserving Trade-Off
	Offline / Non-Ad Fairness Parity
	Post-Run Scrap Multiplier (2x Scrap)
	Show only on triumph peaks (first stage clears, Boss clears, Daily Runs, Endless extractions). Cap at 2/session, 4/day on a tiered schedule (2 @ 2.0x, then 2 @ 1.5x). Display exact Scrap payout upfront (WATCH FOR +185 SCRAP lifts opt-in 10–20 pts per agency client data)116.
	Caps daily inflation lift at +50% while preserving 92.6%–94.3% average peak eCPM2. Never offered on routine repeat farming clears.
	Core campaign balanced to 1.0x non-ad baseline; non-ad players earn an unboosted +20% Clean Clear Scrap bonus when beating bosses without revives.
	Boss-Only Second Wind Revive
	Max 1 per Boss run; disabled completely when No Chopper Threat Directive is toggled on.
	Revives squad at 60% HP to finish the boss, but still marks the downed Lead Specialist as Scarred and forfeits the +20% Clean Clear bonus. Ad users experience clutch saves and enter the signature Scarred -> Hospital / FINAL CHANCE arc!
	Non-ad players can retry stages freely (zero energy bars) and retain their Clean Clear Scrap bonus upon mastering boss telegraphs.
	Emergency Medevac
	Strictly 1 per Specialist lifetime (moves downed unit to Scarred + 1-run Hospital stabilization).
	Once Scarred, the unit enters FINAL CHANCE where no Medevac ad prompt exists—making every subsequent deployment genuinely lethal.
	Offer a steep Scrap-paid alternative (e.g., 200 Scrap "Private Evac") so offline commuters126 and ad-averse players retain full strategic agency while ad-watchers clearly feel the Scrap value of a 30s view125.
	To absorb the +35%–50% Scrap surplus earned by ethical ad-watchers without introducing pay-to-win power creep, introduce non-power hard Scrap sinks that scale with committed play120: (1) Trait Re-Training at the Sanctuary Hospital/Barracks (spend Scrap to purge a negative quirk or lock a favorite synergy, like Darkest Dungeon's Sanitarium130), (2) Pre-Run Endless/Daily Supply Rerolls, and (3) Phase 5 Sanctuary Cosmetic Flourishes (convoy paint trims, camp banners, Memorial Wall upgrades). Finally, implement mediation with ≥3–4 bidding networks, preload ads immediately after completion, grant rewards strictly on verified completion callbacks, and hide any RV button whenever IsAdReady() returns false so offline or no-fill states never produce a broken tap116.
Pillar E: Pre-Soft-Launch Telemetry and Playtest Validation
Instrument one primary analytics SDK (GameAnalytics or Firebase Analytics free tier—never split metrics across two conflicting dashboards) paired with Firebase Crashlytics (target >99.5% crash-free sessions; <99.0% is critical per Firebase documentation) prior to external testing6. Roughly 20 deliberate events with rich parameters answer every balance, FTUE, economy, and monetization question without drowning a solo developer in noise133.


Diagnostic Question
	Core Events to Instrument
	Required Event Parameters
	Action Threshold / Kill Signal
	First 15 Min FTUE
	app_open, scene_loaded, tut_step, stage_complete, first_upgrade_bought, sanctuary_rank_up
	step_id, time_since_install_sec, device_tier, audio_muted
	Time-to-playable >60s; >10% drop at any single tutorial step; Stage 1–5 FTUE completion <75%3.
	Difficulty Walls & Sniper Meta
	stage_start, stage_complete, stage_fail
	stage_id, attempt_num, squad_comp, doctrines, progress_pct, fail_reason, revive_used
	Win rate below consulting bands (Tutorial <85%, Early <70%, Mid <55%, Boss <35% or >75%); Mono-Sniper pick rate >60% or win-rate gap >+15 pts vs. mixed comps6.
	Permadeath & Trauma Arc
	specialist_downed, medevac_resolved, specialist_permadeath, hospital_stabilized
	class, tier, outcome (ad/scrap/abandon), was_scarred, stages_survived
	<10% of D3+ players ever experiencing Scarred (confirms tension leak); spike in app exits within 60s of permadeath (confirms rebuild-grind despair).
	Single-Currency Scrap Health
	scrap_earned, scrap_spent
	amount, source (kills/vault/rv_2x/clean_clear), sink, balance_after, ad_segment
	Sink-to-faucet ratio persistently <0.75 for ad-watchers (inflation/hoarding) or non-ad balance unable to afford next upgrade for >4 consecutive runs (starvation)121.
	RV Placement & Yield
	ad_opportunity, ad_clicked, ad_completed, ad_reward_granted, ad_no_fill
	placement (2x_scrap/boss_revive/medevac), session_ad_index, daily_ad_index
	Opt-in rate <30% (weak reward/timing); completion <85% (creative length/quality defect); lower D1/D7 retention in ad-engaged cohort vs. non-engaged baseline118.
	D7–D30 Replay Depth
	daily_run_start, daily_run_end, endless_extract, threat_board_start, mastery_unlocked
	seed_date, heat_level, extract_window, mutators, ledger_id
	<20% of Stage 10+ players entering Daily Run; >80% of Endless extractions stopping at Window 1 (escalation multiplier too weak).
	Reconciling Your Deterministic Bot Swarm With Real Human Playtesting
King's Candy Crush AI Labs (GDC 2024) and user-research analyses underscore a vital boundary: deterministic bots validate math, while humans reveal comprehension and emotion138. Optimal agents outperform real players, mask easy-to-medium difficulty variance, and cannot detect four primary mobile churn drivers: confusion without failure, wrong mental models, emotional pacing fatigue, and negative sentiment toward ad prompts140.
Preserve SwarmOutput/D3_30stage untouched as your deterministic regression lock, and layer a three-step validation pipeline around it:
1. Parallel Human-Noised Bot Personas: Run a separate headless sweep with Bot_Novice (420 ms lane-reaction delay, 15% suboptimal gate choices, 0 RV) and Bot_MidAd (300 ms delay, capped RV usage) to confirm Stages 1–3 clear ≥85% for novices while Bosses organically trigger Scarred trauma on Bot_MidAd138.
2. Pre-Soft-Launch Human Playtests (6–10 Fresh Testers): Playtesting agencies show 6–10 fresh participants completing 45–60 minute unmoderated sessions on real smartphones (including at least one low-end Android device and one muted transit-style session) surface the vast majority of FTUE stoppers29. Run Celia Hodent's comprehension audit: after Stage 1 ask "Explain this game in two sentences", and show static screenshots of a Scrap Vault Gate, a Scarred badge, and a FINAL CHANCE alert asking "What is this, and what happens if you deploy them?"27.
3. Disciplined Two-Phase Soft Launch: Protect Tier-1 store ratings by testing in two gated stages144. Phase 1 runs 2–4 weeks in a low-CPI English-speaking Android market (such as the Philippines, where casual CPIs typically run ~0.40 per GameTactics estimates) strictly to pass Gate 1 (crash-free >99%, FTUE completion >80%, D1 within 5 points of genre target, D7 within 3 points)—changing only 1–2 variables per build cohort and waiting for statistically readable samples rather than reacting to 150 installs3. Phase 2 validates Tier-1 RV eCPM, opt-in rates, and ad-cohort retention in Canada or Australia (typical casual CPI ~4.50) before global launch144.
3. Explicit Avoid and Anti-Pattern List
A DiGRA 2026 empirical content analysis of the Top 50 US Google Play F2P grossing games (sampled June 2025) found that manipulative retention and monetization mechanics rarely operate alone—Psychological Manipulation, Intermediate Currencies, Play by Appointment, and Pay-to-Skip co-occur tightly (r = 0.83–0.99, p < 0.01)40. Avoid these tempting patterns that directly contradict The Last Mile's identity, ethics, or solo-dev scope:
   * Fake PvP Leagues & Simulated Base Raids (Mob Control / Pocket Champs Pattern): Fake leaderboards and bot-simulated raids lift short-term hypercasual metrics146, but The Last Mile's entire market positioning is anti-bait-and-switch honesty. Players spotting fake opponents will torpedo organic store reviews.
   * Energy Bars, Real-Time Heal Timers, or Punishing Daily Login Streaks: Present in >80% of top-grossing F2P titles40, these violate your hard zero-wait constraint and turn intrinsic Ovsiankina loops into resented obligations45.
   * Forced Interstitials and Rewarded Interstitials: Interstitials drove 12.1%–22% D1 churn on tested networks in 2025 Unity AdQuality data, and Google's beta Rewarded Interstitial lacks third-party mediation while undermining pure opt-in trust5.
   * Secondary Currencies, Specialist Shards, or Gacha Recruits: Intermediate currencies correlate at r = 0.992 with expendable dark-pattern spending40, multiply balancing complexity, and dilute Scrap's clean risk-reward clarity.
   * Uncapped 2x Scrap Ads or Unlimited Revives: Triggers +100% single-currency inflation, drives 39%–52.7% within-session eCPM decay, exposes players to 60-second Android ad fatigue, and completely destroys your permadeath stakes2.
   * Purely Negative Scarred Debuffs (Battle Brothers Dismissal Trap): Permanent injuries with zero combat upside incentivize players to immediately dismiss wounded Specialists rather than carrying scarred veterans into FINAL CHANCE stories15.
   * Blanket Red-Dot Badges Across Sanctuary Buildings: Marking affordable upgrades or codex entries with red dots induces banner/red-dot blindness and numbs players to life-or-death FINAL CHANCE medical warnings18.
   * Shortening Boss Telegraph Timings in Hard Mode: Dropping dodge windows below 555 ms invalidates muscle memory across difficulty tiers and feels unfair under mobile touch latency2.
   * Delaying Sniper Balance Fixes Until Post-Launch (Darkest Dungeon Corpse Lesson): Nerfing or countering a dominant meta after players bond with it risks severe community backlash; lock Swarm/Carapace counters and Formation synergies pre-launch13.
   * Using MaterialPropertyBlock for Hit Flashes on URP SRP-Batched Meshes: Silently disables Unity's SRP Batcher on affected enemy renderers, hurting 60 fps frame pacing on budget Android phones21.
4. Design Language Rulebook (Phase 4E and Phase 5 Technical Spec)
Use this 13-point rulebook as verifiable technical constraints for Claude Code when auditing URP shaders, prefabs, VFX controllers, and portrait UI across Phase 4E and Phase 5.
Visual Value, Palette, and Shader Constraints
   1. CIELAB Separation Floor: Measure gameplay actors (Specialists, Zombies, Bosses) against median highway asphalt luminance under final URP color grading; enforce |L*(actor) - L*(asphalt)| >= 25 across all 3 biomes19.
   2. Background Restraint Budget: Clamp environment, asphalt, and roadside prop materials to desaturated mid-values (starter target: saturation ≤30%, L* 35–55 with spread ≤8–10 L*), banning 0% pure black and 100% pure white environment albedos and minimizing high-frequency scrolling repetition19.
   3. Vertical Character Gradient & Upward Rim Light: Shade every character mesh darkest at boots/legs and brightest across upper torso/head/weapon82, using Half-Lambert diffuse (0.5 * NdotL + 0.5) plus a world-up Fresnel rim term (saturate(dot(N, up)) * pow(1 - NdotV, 4)) rather than heavy black cel-outlines20.
   4. Bloom & Post-Processing Guardrail: Set bloom threshold strictly above environment and character diffuse maximums so bloom activates only on Tier-3 VFX (muzzle cores, gate flips, boss lock-in sparkles)19.
   5. Colorblind + Grayscale Verification Gate: Every biome preset, gate prefab, and boss telegraph must pass both grayscale and protanopia/deuteranopia/tritanopia filters using Okabe-Ito focal hues (#56B4E9/#0072B2 Power, #E69F00 Scrap, #D55E00 Hazard, #009E73 Heal) backed by distinct silhouettes and icons19.
Telegraph Timing, Combat Juice, and Audio-Off Constraints
   6. Two-Stage Telegraph Timing Lock: Every dodgeable lane hazard and Boss strike must present a ≥680 ms (41f @ 60 fps) anticipation fill and posture wind-up (absolute floor 555 ms / 33f for reactive jabs), followed by a crisp 250–330 ms lock-in flash before impact2. Keep telegraph timing identical in Hard/Heat modes94.
   7. Simulation-Decoupled Proportional Juice Tiers: Apply camera shake exclusively via visual Camera offset (offset ~ trauma^2), drive hit-stop via unscaled real-time timers arbitrated by Mathf.Max (never stacked), and use SRP-Batcher-safe shared material swaps (Mat_HitFlash_White) rather than MaterialPropertyBlock21:


Combat Event Tier
	Hit-Stop (Unscaled)
	Hit Flash / Material
	Camera Trauma & VFX Budget
	Routine Gunfire
	0 ms
	None
	0 trauma; tight directional muzzle flash; suppress bullet damage text99.
	Standard Zombie Hit
	0 ms
	33–67 ms (2–4f) Mat_HitFlash_White swap21
	0 trauma; minimal directional knockback + small spark burst.
	Gate Flip / Collapse
	40–60 ms (2.5–3.5f)98
	Instant color/icon snap
	Trauma 0.20–0.25; panels clear lane sightline in <200 ms; lateral floating pop.
	Elite Kill / Armor Break
	80–120 ms (5–7f)98
	4f white flash + armor shards
	Trauma 0.35; Crit/Scrap floating text arcing away from center lanes99.
	Boss Kill / Final Stand Death
	150–200 ms (9–12f)98
	High-contrast impact frame
	Trauma 0.65 decaying over 300–500 ms; celebratory radial wave109.
	   8. Photosensitivity & Comfort Controls: Enforce WCAG 2.3.1 (≤3 flashes/sec), prohibit saturated red flashes covering ≥20% of screen area, and expose Settings toggles/sliders for Screen Shake, Reduced Flashes, and Haptics90.
   9. 100% Muted-Play Redundancy: Every audio event (gate flip, boss wind-up, Downed, extraction checkpoint) must pair with a distinct visual signifier and optional haptic pulse; pass a full Stage 1–30 audit at 0% volume89.
   10. Combat Text Restraint: Emit floating numbers only for Crits, Gate Flips, and Batched Scrap Pickups, offset laterally from squad sightlines with ease-out pop-and-fade curves99.
Portrait Ergonomics and Sanctuary Alert Constraints
   11. Typography & Contrast: Render gate numerals and short 1–3 word action labels in bold regular-width uppercase/tabular numerals (sentence case for longer tooltips) over dark semi-opaque backing plates meeting ≥4.5:1 normal contrast (≥3:1 large numerals), ≥14–16 pt equivalent on smallest supported phones90.
   12. One-Handed Thumb Arc: Keep active highway drag controls and primary Sanctuary actions (DEPLOY, Squad Strip, Building Drawer) inside the lower 35%–40% screen zone, with ≥44 pt / 48 dp touch targets, ≥8 px spacing, and safe-area edge insets33.
   13. 3-Tier Sanctuary Alert Discipline: Lock Pulsing Vermillion (#D55E00) exclusively to FINAL CHANCE / Hospital trauma alerts; limit Warm Amber (#E69F00) upgrade highlights to one priority building at a time; restrict neutral static white dots to passive Mastery/Memorial updates18.
5. Claude Code Triage Matrix
Use this matrix with Claude Code to audit every actionable recommendation against your repository, protect your SwarmOutput/D3_30stage golden CSVs, and sequence work cleanly across milestones.


Recommendation
	Target Retention Lever
	Art & Engineering Cost
	Touches Highway Determinism?
	Recommended Milestone
	Adopt / Test / Avoid
	Silent Playable Stage 1–5 FTUE Choreography (≤8 words/prompt, <15s to play)
	D1
	UI-Only + Config
	Yes — breaks golden CSVs (Stages 1–5 wave/gate tuning)
	D5 Tutorial
	Adopt — Highest multiplicative retention lever; directly builds D5 milestone while delivering viral runner fantasy immediately3.
	Endowed Progress 6-Node Milestone Strip Toward Sanctuary Rank 2 (1/6 pre-credited)
	D1
	UI-Only
	No — UI, Meta, or Cosmetic only
	D5 Tutorial
	Adopt — Zero-art behavioral lift (19%->34% completion in Nunes & Drèze field study) framing Stage 5 as already underway8.
	Minimal 20-Event Analytics SDK + Crashlytics + Muted-State Flag
	D1 / D7 / Monetization
	Moderate Code
	No — UI, Meta, or Cosmetic only
	D5 Tutorial
	Adopt — Must be verified before first human playtest to diagnose FTUE drops, Sniper dominance, and Scrap sink ratios133.
	Human-Noised Bot Personas (Bot_Novice, Bot_MidAd) Parallel Harness
	D1 / D7
	Moderate Code
	No — UI, Meta, or Cosmetic only (separate runner; keeps D3_30stage untouched)
	Post-D5 Balance
	Adopt — Surfaces reaction-delay friction and Scarred trigger rates that optimal bots hide138.
	Anti-Sniper Counters (Swarm Clusters + Hit-Cap Carapace Plates) & Engineer Gate Passive
	D7 / D30
	Zero-Art Data + Moderate Code
	Yes — breaks golden CSVs (re-baseline once pre-launch)
	Post-D5 Balance
	Adopt — Breaks solved Sniper meta before public release, preventing Darkest Dungeon-style post-launch backlash13.
	Cross-Class Squad Formation Synergies (Killbox, Shock & Awe, Artillery Spotter)
	D7 / D30
	Zero-Art Data + Moderate Code
	Yes — breaks golden CSVs
	Post-D5 Balance
	Adopt — Rewards mixed 2–3 Specialist rosters positively without harsh mono-class nerfs68.
	Scarred Veteran Grit (+20% DMG/+20% Scrap) + Heroic Final Stand Burst
	D7 / D30
	Zero-Art Data + UI-Only
	Yes — breaks golden CSVs
	Post-D5 Balance
	Adopt — Prevents Battle Brothers "dismiss wounded unit" optimization and turns FINAL CHANCE into an electric risk-reward hook15.
	Fallen Dog Tags (40%–50% Scrap Refund + Recruit Discount) & Sanctuary Memorial Plaque
	D7 / D30
	Zero-Art Data + UI-Only
	No — UI, Meta, or Cosmetic only
	Post-D5 Balance
	Adopt — Eliminates 5-hour re-grind rage-quits while deepening emotional attachment to fallen veterans75.
	2-Slot Sanctuary Workshop Doctrines (Swappable Binary Trade-Off Perks)
	D7 / D30
	Zero-Art Data + UI-Only
	Yes — breaks golden CSVs (when non-default Doctrines active)
	Post-D5 Balance
	Adopt — Replaces linear stat-bar monotony with pre-run boss-countering build decisions52.
	Expanded Risk/Reward Traits (10–12 Quirks) + Mid-Run Gate Mutations
	D7 / D30
	Zero-Art Data + Moderate Code
	Yes — breaks golden CSVs
	Post-D5 Balance
	Adopt — Scales your proven Loud + Pack Rat synergy and keeps lane choices fresh past Stage 1071.
	Zero-Art Specialist Field Bonds (3 Shared Clears -> +10% Cadence; Vengeful Surge on Death)
	D7 / D30
	Zero-Art Data + UI-Only
	Yes — breaks golden CSVs
	Post-D5 Balance
	Test — High emotional payoff per XCOM 2 Bondmate design; verify UI stays uncluttered on 9:16 portrait cards74.
	Run-Based Combat Strain (3 Consecutive Runs -> 1-Run Sanctuary Rest; Zero Real-Time Timers)
	D7
	Zero-Art Data + UI-Only
	No — UI, Meta, or Cosmetic only
	Post-D5 Balance
	Test — Proven XCOM 2 squad-rotation driver; playtest early stages to ensure small Stage 3–8 rosters never feel cramped74.
	Rotating Class "Priority Requisition" (+20% Scrap Bounty per Run)
	D7
	Zero-Art Data + UI-Only
	No — UI, Meta, or Cosmetic only
	Post-D5 Balance
	Adopt — Zero-art Hades Dark Thirst equivalent that nudges players off mono-Sniper autopilot51.
	Next-Run "Highway Dispatch" Hub Events + Lapsed-Player Welcome-Back Cache
	D7
	Zero-Art Data + UI-Only
	Yes (optional run buff; default campaign CSVs stay clean)
	Post-D5 Balance
	Test — Strong Darkest Dungeon anticipation and non-punitive comeback hook; keep copy ≤8 words49.
	Single Pinned Sanctuary Goal Bar (60%–90% Ovsiankina Framing)
	D1 / D7
	UI-Only
	No — UI, Meta, or Cosmetic only
	D5 Tutorial / 4E Visuals
	Adopt — Focuses open-loop resumption pull onto one finishable step without alert fatigue43.
	Endless Mode Loop Hero Extraction Escalation (100% @ 90s x Streak / 60% Abort / 30% Wipe)
	D30
	Zero-Art Data + UI-Only
	No — UI, Meta, or Cosmetic only
	Post-D5 Balance
	Adopt — Converts existing 90s Endless windows into gripping push-your-luck sessions at zero art cost12.
	Client-Side UTC-Seeded Daily Highway Run (3 Categorized Mutators, Unlocks Stage 10)
	D7 / D30
	Zero-Art Data + UI-Only
	No — UI, Meta, or Cosmetic only (isolated mode seed)
	Phase 5 (or Post-D5 Balance)
	Adopt — Zero-server daily habit directly bridging the Day 2–4 campaign exhaustion cliff11.
	Field Manual Mastery Ledger (30–40 Achievement-Gated Trait/Doctrine Unlocks)
	D30
	Zero-Art Data + UI-Only
	No — UI, Meta, or Cosmetic only
	Phase 5
	Adopt — Proven Vampire Survivors / Hoplite driver for weeks of self-selected run goals9.
	Modular Threat Board / Hazard Heat Ladder (7–8 Toggleable Directives, Champion Strains)
	D30
	Zero-Art Data + Phase 5 Art (tint/rim)
	Yes — breaks golden CSVs (separate Heat/Hard mode configs)
	Phase 5
	Adopt — Outperforms flat Hard Mode by letting players scale challenge alongside Sanctuary mastery10.
	Value-First Shaders (ΔL ≥ 25, Half-Lambert, Vertical Gradient, Upward Rim Light)*
	Readability
	Moderate Code (URP Shaders)
	No — UI, Meta, or Cosmetic only
	4E Visuals
	Adopt — Guarantees 60 fps figure-ground pop across 3 weathered biomes without muddy cel-outlines19.
	Okabe-Ito Color + Shape Gate & Telegraph System (≥680 ms Two-Stage Lock-In)
	Readability
	UI-Only + Phase 5 Art
	Yes (if any current Boss wind-up is <680 ms) / No otherwise
	4E Visuals
	Adopt — Essential for 8% colorblind male players, glare legibility, and fair 2-lane choice timing2.
	SRP-Safe Material-Swap Hit Flash + Decoupled Visual Hit-Stop/Trauma + Muted Haptics
	Readability / D1
	Moderate Code
	No — UI, Meta, or Cosmetic only
	4E Visuals
	Adopt — Delivers punchy arcade feel while protecting Unity 6.5 URP SRP Batcher performance and golden CSVs21.
	3-Tier Sanctuary Alert Discipline & Lower-Arc One-Handed Thumb Zone Layout
	Readability / D7
	UI-Only
	No — UI, Meta, or Cosmetic only
	4E Visuals / Phase 5
	Adopt — Eliminates red-dot blindness so FINAL CHANCE trauma retains maximum urgency18.
	Tension-Preserving Combat RVs (Boss Revive Marks Scarred; FINAL CHANCE No Ad; Scrap Evac Option)
	Monetization / D7
	Zero-Art Data + UI-Only
	No — UI, Meta, or Cosmetic only
	Phase 5
	Adopt — Closes the Permadeath Tension Leak while keeping RV offers compelling and offline-fair17.
	Tiered Per-Session/Daily 2x Scrap RV Cap (2@2x, 2@1.5x; Triumph Peaks Only) + Non-Power Sinks
	Monetization / D30
	Zero-Art Data + UI-Only
	No — UI, Meta, or Cosmetic only
	Phase 5
	Adopt — Halves Scrap inflation (+50% vs. +100%) while preserving 92.6%–94.3% average peak eCPM2.
	Reverse-Convoy "Ascension Return Leg" (Post-Stage 30 Scaled Rematch Run)
	D30
	Zero-Art Data
	No — UI, Meta, or Cosmetic only (separate endgame mode)
	Post-Launch
	Test — Strong Shattered Pixel Dungeon endgame twist148, but defer until Daily Run + Threat Board prove D14/D30 retention.
	Fake PvP, Interstitial Ads, Wait/Energy Timers, Secondary Currencies, Pure-Debuff Scars, Shortened Hard-Mode Telegraphs, MaterialPropertyBlock URP Hit Flashes
	All
	N/A
	N/A
	Never
	Avoid — Violate ethical/single-currency/zero-timer constraints, spike D1 churn, break muscle memory, or stall URP batching5.
	Works cited
   1. 2026 Mobile & PC Gaming Benchmarks - GameAnalytics, https://www.gameanalytics.com/reports/2026-mobile-pc-gaming-benchmarks
   2. unknown_url
   3. Mobile Game Retention: D1, D7 & D30 Benchmarks and Strategies, https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-retention-strategies-2026/
   4. Mobile Game Retention Benchmarks: Know Your Numbers - AppAgent, https://appagent.com/blog/mobile-game-retention-benchmarks/
   5. Rewarded Video vs Interstitials vs Native: The 2026 Format, https://adspin.com/blog/rewarded-video-vs-interstitials-vs-native-the-2026-format-showdown
   6. Game KPIs Guide: Metrics Every Publisher and Studio, https://galaxy4games.com/en/knowledgebase/blog/understanding-game-kpis-metrics-every-publisher-and-studio-should-track
   7. GDC 2012: 10 tutorial tips from Plants vs. Zombies creator George Fan, https://www.gamedeveloper.com/design/gdc-2012-10-tutorial-tips-from-i-plants-vs-zombies-i-creator-george-fan
   8. Endowed progress effect - Center for Behavioral Decisions, https://becisions.com/dictionary/terms/endowed-progress-effect
   9. Vampire Survivors Achievements: All 449 Unlocks Explained, https://rogueranker.com/vampire-survivors-achievements/
   10. The ascension system is bad :: Slay the Spire 2 General Discussions, https://steamcommunity.com/app/2868840/discussions/0/565919334593109033/
   11. I made a short guide with tips for the Spire daily run. : r/slaythespire, https://www.reddit.com/r/slaythespire/comments/k6rypv/i_made_a_short_guide_with_tips_for_the_spire/
   12. Risk Vs. Reward - Loop Hero Guide - IGN, https://www.ign.com/wikis/loop-hero/Risk_Vs._Reward
   13. Darkest Dungeon: A Design Post-Mortem - GDC Vault, https://media.gdcvault.com/gdc2016/Presentations/Sigman_Tyler_Darkest_Dungeon_a.pdf
   14. XCOM 2 Tips: Sharpshooter / Sniper Build & Equipment Guide (How, https://www.youtube.com/watch?v=_CfuTV8UR68
   15. Permanent Injuries :: Battle Brothers Gameplay Discussions, https://steamcommunity.com/app/365360/discussions/0/359547436742564786/?l=english&ctp=2
   16. How do you deal with large hordes as scout? : r/DeepRockGalactic, https://www.reddit.com/r/DeepRockGalactic/comments/167yezt/how_do_you_deal_with_large_hordes_as_scout/
   17. Mortal Choice - Wildermyth Wiki, https://wildermyth.com/wiki/Mortal_Choice
   18. Beware Red Dot Blindness: A Human-First Approaching to Badging, https://www.braze.com/resources/articles/beware-red-dot-badging
   19. Color and value hierarchy: Value first, then saturation, then hue, https://gamedevsuperpowers.com/lessons/color-value-hierarchy/
   20. https://steamcdn-a.akamaihd.net/apps/valve/2007/NPAR07_IllustrativeRenderingInTeamFortress2.pdf
   21. Scriptable Render Pipeline Batcher - Unity 6.7 User Manual, https://docs.unity3d.com/cn/2022.1/Manual/SRPBatcher.html
   22. Retention Benchmarks Publishers Expect (D1, D7, D30), https://asomehdi.com/retention-benchmarks/
   23. Mobile Game Retention Rate: 2026 Benchmarks & 5 Strategies, https://www.asohot.com/blog/mobile-game-retention-rate-strategies/
   24. Casual Mobile Game Design: Why Easy-to-Learn Games Are Hard, https://game-designers.net/casual-mobile-game-design
   25. Survivor.io: Will It Follow in Archero's Footsteps? - Naavik, https://naavik.co/deep-dives/survivorio-archeros-footsteps/
   26. Onboarding Decides Your D1: First-Session Design and the FTUE, https://blog.playio.co/mobile-game-onboarding-retention
   27. FTUE & Onboarding Whats in a name? - Mobile Game Doctor, https://mobilegamedoctor.com/2025/05/30/ftue-onboarding-whats-in-a-name/
   28. Do you know the difference between Onboarding, FTUE, and, https://questforux.beehiiv.com/p/do-you-know-the-difference-between-onboarding-ftue-and-tutorials
   29. First Time User Experience (FTUE) in Game Development - Antidote, https://antidote.gg/ftue-the-antidote-playbook/
   30. 10 Tips For A Great First Time User Experience (FTUE) In F2P Games, https://www.gameanalytics.com/blog/tips-for-a-great-first-time-user-experience-ftue-in-f2p-games
   31. The Gamer's Brain, Part 2: UX of Onboarding and Player, https://celiahodent.com/gamers-brain-ux-onboarding/
   32. The Gamer's Brain: How Neuroscience and UX Make You a Better, https://medium.com/design-bootcamp/the-gamers-brain-how-neuroscience-and-ux-make-you-a-better-game-researcher-d2b309ae03e7
   33. The Thumb Zone: A Practical Guide to Mobile UX/UI Design, https://parachutedesign.ca/blog/thumb-zone-ux/
   34. Kishōtenketsu In Level Design, https://gamedevelopment4newbies.wordpress.com/2017/03/20/kishotenketsu-in-level-design/
   35. How do you handle first-run onboarding in a fast-paced mobile, https://www.reddit.com/r/gamedev/comments/1x7fjgp/how_do_you_handle_firstrun_onboarding_in_a/
   36. First Time User Experience (FTUE): 2026 Guide - Chameleon.io, https://www.chameleon.io/blog/first-time-user-experience
   37. (PDF) The Endowed Progress Effect: How Artificial Advancement, https://www.researchgate.net/publication/23547282_The_Endowed_Progress_Effect_How_Artificial_Advancement_Increases_Effort
   38. Design perfect UX tasks: the Endowed Progress effect - Medium, https://medium.com/@davidteodorescu/design-perfect-ux-tasks-the-endowed-progress-effect-7461ca20076c
   39. Endowed Progress Effect - Coglode, https://www.coglode.com/nuggets/endowed-progress-effect
   40. The Prevalence and Co-occurrences of Dark Patterns in Popular, https://dl.digra.org/index.php/dl/article/download/3101/3085/3144
   41. Close Open Loops: The Zeigarnik Effect for Developers, https://devworkspacepro.com/guides/close-open-loops-zeigarnik-effect
   42. The Zeigarnik Effect: What Open Loops Really Do - The Brain Deck, https://www.thebraindeck.com/blog/zeigarnik-effect-open-loops
   43. What Is the Zeigarnik Effect? Open Loops - Aksa, https://aksaspace.com/updates/what-is-the-zeigarnik-effect
   44. Zeigarnik effect: what the research really says about unfinished tasks, https://wear.zone/blog/zeigarnik-effect
   45. Zeigarnik Effect in UX: How It Works - Nexfield Academy, https://nexfield.academy/en/knowledge/zeigarnik-effect/
   46. Zeigarnik Effect: Why Unfinished Tasks Stick in the Mind, https://www.ux-guidelines.com/zeigarnik-effect.html
   47. How Hades Creates a Responsive Underworld | by JoDoe | Medium, https://medium.com/@JoDoe/how-hades-creates-a-responsive-underworld-915715a7c2a
   48. Subway Surfers Game: How to Play, Controls & Tips - PixPulse, https://pixpulse.net/subway-surfers-game/
   49. Town Events - Darkest Dungeon Wiki - Fandom, https://darkestdungeon.fandom.com/wiki/Town_Events
   50. Guide :: Town Events - Darkest Dungeon®, https://steamcommunity.com/sharedfiles/filedetails/?l=german&id=691484901
   51. Dark Thirst : r/HadesTheGame - Reddit, https://www.reddit.com/r/HadesTheGame/comments/s0ay9b/dark_thirst/
   52. Nyx's Mirror achievement in Hades - TrueAchievements, https://www.trueachievements.com/a331002/nyxs-mirror-achievement
   53. Hades House Contractor: Best Works, Fishing and the Codex, https://gamesavelab.com/hades/guides/house-contractor/
   54. Notification UX: Best Practices & Examples | Foundey, https://foundey.com/blog/notification-ux
   55. Mobile UX Design: What Makes a Good Notification? | by Nick Babich, https://uxplanet.org/how-to-craft-mobile-notifications-that-users-actually-want-7b585e0e1fa1
   56. Mobile Game Onboarding: FTUE Best Practices for 2026 | PGP Studio, https://www.progamespoint.com/blog/mobile-game-onboarding-ftue-2026
   57. Daily Climb - Official Slay the Spire Wiki - Fandom, https://slaythespire-archive.fandom.com/wiki/Daily_Climb
   58. Hoplite Achievements - Google Play - Exophase.com, https://www.exophase.com/game/hoplite-android/achievements/
   59. Slay The Spire's daily runs are proper good now | Rock Paper Shotgun, https://www.rockpapershotgun.com/slay-the-spire-daily-runs
   60. Slay the Spire/Daily Challenge - NamuWiki, https://en.namu.wiki/w/Slay%20the%20Spire/%EC%9D%BC%EC%9D%BC%20%EB%8F%84%EC%A0%84
   61. Shattered PD - Challenges - Pixel Dungeon Wiki - Fandom, https://pixeldungeon.fandom.com/wiki/Shattered_Pixel_Dungeon/Challenges
   62. I dislike ascension systems, and don't understand their popularity., https://www.reddit.com/r/roguelites/comments/1she191/i_dislike_ascension_systems_and_dont_understand/
   63. Loop Hero tips for beginners - what you should know before you play, https://www.pcgamesn.com/loop-hero/beginners-guide-tips-tricks
   64. Loop Hero. What actually hooked you? (still thinking about it ... - Reddit, https://www.reddit.com/r/roguelites/comments/1vidbjp/loop_hero_what_actually_hooked_you_still_thinking/
   65. Treat it like a sniper and you'll realize it's one of the best single target, https://www.reddit.com/r/DeepRockGalactic/comments/x5z62g/treat_it_like_a_sniper_and_youll_realize_its_one/
   66. Designing a counter system players can read | Shards of Stone, https://www.shardsofstone.com/blog/rts-damage-and-armour-design
   67. Need opinions on armor per hit vs. Damage : r/gamedesign - Reddit, https://www.reddit.com/r/gamedesign/comments/1fcyu5w/need_opinions_on_armor_per_hit_vs_damage/
   68. Vampire Survivors' secrets hooked me, so I spent 3 years building a, https://www.reddit.com/r/survivorslikes/comments/1ypjco0/vampire_survivors_secrets_hooked_me_so_i_spent_3/
   69. Brotato Stats Guide 2026 – All Primary, DLC & Secondary Stats, https://brotato-builds.com/stats
   70. Stats - Brotato Wiki, https://brotato.wiki.spellsandguns.com/Stats
   71. Quirks - Darkest Dungeon Guide - IGN, https://www.ign.com/wikis/darkest-dungeon/Quirks
   72. Game Design Deep Dive: Darkest Dungeon's Affliction System, https://www.gamedeveloper.com/design/game-design-deep-dive-i-darkest-dungeon-s-i-affliction-system
   73. Downwell Design Analysis - Game Developer, https://www.gamedeveloper.com/design/downwell-design-analysis
   74. Fatigue - Vigaroe, https://vigaroe.com/Analyses/XCOM2/Fatigue
   75. ways to deal with permadeath? : r/darkestdungeon - Reddit, https://www.reddit.com/r/darkestdungeon/comments/1tnptw5/ways_to_deal_with_permadeath/
   76. In games with permadeath like X-Com and Darkest Dungeon, what, https://www.reddit.com/r/gamedesign/comments/5kr9f7/in_games_with_permadeath_like_xcom_and_darkest/
   77. Permadeath :: Darkest Dungeon® General Discussions, https://steamcommunity.com/app/262060/discussions/0/627456487052854601/
   78. Permanent Injuries | Battle Brothers Wiki - Fandom, https://battlebrothers.fandom.com/wiki/Permanent_Injuries
   79. Reversing Legacy Maimings/Themes? :: Wildermyth General, https://steamcommunity.com/app/763890/discussions/0/2574320091912465290/
   80. Into the Breach Design Postmortem - YouTube, https://www.youtube.com/watch?v=s_I07Iq_2XM
   81. XCOM 2 Fatigue system - How to deal with tired soldiers - Eurogamer, https://www.eurogamer.net/xcom-2-war-of-the-chosen-guide-tips-4029?page=5
   82. DOTA 2 - Character Art Guide - Polycount Wiki, http://wiki.polycount.com/w/images/1/1f/Dota2CharacterArtGuide.pdf
   83. Dota 2 Workshop - Character Art Guide - Steam Support, https://help.steampowered.com/en/faqs/view/0688-7692-4D5A-1935
   84. League of Legends VFX Style Guide | PDF | Color - Scribd, https://www.scribd.com/document/384307037/LoL-Guide
   85. Clarity in League, https://www.leagueoflegends.com/en-us/news/dev/clarity-in-league/
   86. How Style Guides Help Define The Look Of Your Game and FX, https://www.artstation.com/blogs/vfxapprentice/0l6e/how-style-guides-help-define-the-look-of-your-game-and-fx
   87. Okabe-Ito Palette Hex Codes for Python, R & CSS - ConceptViz, https://conceptviz.app/blog/okabe-ito-palette-hex-codes-complete-reference
   88. Okabe-Ito Color Palette: Hex Codes Reference, https://scifig.ai/blog/okabe-ito-color-palette-hex-codes
   89. XBOX Accessibility Guideline 103 - Microsoft Game Dev, https://learn.microsoft.com/en-us/xbox/accessibility/xbox-accessibility-guidelines/103
   90. Accessibility basics: How to make your game more accessible - Unity, https://unity.com/blog/video-game-accessibility-basics
   91. a practical guide to - Accessible Games, https://accessible.games/wp-content/uploads/2018/11/AbleGamers_Includification.pdf
   92. Okabe–Ito palette: hex codes, colour-blind check - LabCanvas, https://www.labcanvas.com/tools/palettes/okabe-ito
   93. Reaction Time Test and game design - TL.net, https://tl.net/forum/general/481761-reaction-time-test-and-game-design
   94. How can I avoid over-telegraphing attacks? : r/gamedesign - Reddit, https://www.reddit.com/r/gamedesign/comments/1cgrzpa/how_can_i_avoid_overtelegraphing_attacks/
   95. Reaction Games: Reaction Time Explained, Tips and Best Picks, https://www.mindboo.com/en/topics/reaction-games/
   96. Game Feel Skill: Shake, Hit-Stop and Responsive Feedback, https://open-design.ai/skills/game-feel/
   97. game-feel, an agent skill from gamedev-skills/awesome ... - Deska, https://deska.dev/skills/gamedev-skills/awesome-gamedev-agent-skills/game-feel
   98. Screen shake and game feel: trauma, hit stop and squash, https://comfyengine.org/blog/screen-shake-and-game-feel/
   99. What are things you found out about making good floating damage, https://www.reddit.com/r/gamedev/comments/18t0eet/what_are_things_you_found_out_about_making_good/
   100. Why You Should Stop Swapping Materials in Unity (And What to Do, https://medium.com/@MTCrypto_bros/why-you-should-stop-swapping-materials-in-unity-and-what-to-do-instead-acd3c3a89a1e
   101. URP and GPU instancing & MPB - Ming Wai Chan, https://cmwdexint.com/2020/07/13/urp-and-gpu-instancing-mpb/
   102. Fix: Unity SRP Batcher Incompatible After Material Property Block, https://bugnet.io/blog/fix-unity-srp-batcher-incompatible-after-material-property-block
   103. MaterialPropertyBlock and SRP batcher - Unity Discussions, https://discussions.unity.com/t/materialpropertyblock-and-srp-batcher/773754
   104. Do People Really Play Mobile Games Without Sound? Myth or Reality., https://www.international-sound-directory.com/2025/12/07/do-people-really-play-mobile-games-without-sound-myth-or-reality/
   105. Full list - Game Accessibility Guidelines, https://gameaccessibilityguidelines.com/full-list/
   106. Game Accessibility — Game Design skill for AI agents - SkillDB, https://skilldb.dev/skills/game-design-skills/game-accessibility
   107. Game Feel Made Simple: Screen Effects + Hit Stop + Impact Frames, https://www.youtube.com/watch?v=h04ctTuJqEo
   108. Game feel: screen shake and hitstop - N-hance Studio, https://nhancestudio.com/articles/game-feel-screen-shake-and-hitstop
   109. Game Feel: 20 Principles Explained with Animations and Godot Code, https://www.manuelsanchezdev.com/blog/game-feel-principles-animated-godot
   110. Thumb-Friendly Navigation & Word-Oriented Design for Mobile UX, https://www.monterail.com/blog/thumb-friendly-navigation-word-oriented-design
   111. Thumb Zone - UI Design Terms, https://uiuxjobsboard.com/terms/ui-design/thumb-zone
   112. One-Handed Design: How People Use Smartphones on the Move, https://dev.to/mosmox_studio/one-handed-design-how-people-use-smartphones-on-the-move-26ja
   113. UI readability in games: size, contrast and spacing | Merustack, https://www.merustack.com/en/blog/ui-readability-games
   114. How Do You Reduce Alert Fatigue Through UX Design?, https://www.theskinsfactory.com/uiux-design-questions-answers/how-do-you-reduce-alert-fatigue-through-ux-design
   115. The Design of “Little Red Dot” - Medium, https://medium.com/@2570719328/the-design-of-little-red-dot-82828d173509
   116. Rewarded Video Ads: How They Work & 2026 eCPMs - Coinis, https://coinis.com/glossary/rewarded-video
   117. Rewarded Ad Benchmarks for 2026: Know the Numbers, Know How, https://blog.playio.co/rewarded-ad-benchmarks-2026
   118. What Are Rewarded Video Ads? | Mobile Monetization - Layer AI, https://layer.ai/glossary/rewarded-video
   119. The Rise of Rewarded Ads on Web-Based Gaming Sites - Yolla Media, https://yollamedia.com/blog/rewarded-ads-web-gaming-sites
   120. Game Economy Design: IAP, Hybrid, and D2C - Unity, https://unity.com/resources/game-economy-design-guide
   121. Game Economy Design: Sinks, Faucets & Signs It's Broken, https://gamegrowthadvisor.com/blog/2026-07-14-game-economy-design-virtual-currency-balancing/
   122. Shattered - Ankh? I already read the wikia, but... : r/PixelDungeon, https://www.reddit.com/r/PixelDungeon/comments/vxx9tm/shattered_ankh_i_already_read_the_wikia_but/
   123. Ankh - Pixel Dungeon Wiki, https://pixeldungeon.wiki/Ankh
   124. $10 Million in 3 Months: the Crossy Road Phenomenon | Kenneth Ng, https://medium.com/kennethlng/10-million-in-3-months-the-crossy-road-phenomenon-db475e2dbf74
   125. Rewarded Ads Design: Placements Players Choose, https://aplusgamesstudio.com/blog/rewarded-ads-design
   126. Vampire Survivors studio says it couldn't find a 'non-predatory, https://www.pcgamer.com/vampire-survivors-studio-says-it-couldnt-find-a-non-predatory-mobile-developer-so-it-did-the-job-itself/
   127. Best Roguelite Android Games 2026 — The Complete Guide, https://www.mimigames.games/blog/best-roguelite-android-games-2026.html
   128. Mobile Game Monetization With Rewarded Video Ads - Vertoz, https://www.vertoz.com/blog/rewarded-video-ads-mobile-game-monetization/
   129. Designing Game Economies: Inflation, Resource Management, and, https://medium.com/@msahinn21/designing-game-economies-inflation-resource-management-and-balance-fa1e6c894670
   130. Darkest Dungeon and Permanent Death in Video Games, https://www.denofgeek.com/games/darkest-dungeon-and-permanent-death-in-video-games/
   131. Darkest Dungeon Best Quirks - YouTube, https://www.youtube.com/watch?v=NtjtAoDDiHE
   132. Hybrid Monetization in Mobile Games: Guide to Ads & IAP - CAS.AI, https://cas.ai/blog/hybrid-monetization-in-mobile-games-a-practical-guide/
   133. Game Analytics: The Events Every Mobile Game Should Track, https://aplusgamesstudio.com/blog/game-analytics-events-to-track
   134. How to integrate analytics into a game: SDK setup across Unity, https://www.gameanalytics.com/blog/how-to-integrate-analytics-into-a-game
   135. Game Analytics for Indie Developers: 2026 Guide - Immutable, https://www.immutable.com/guides/game-analytics-for-indie-developers
   136. Slay the Spire 2 Card Stats - Pick Rates & Win Rates | OP.GG, https://op.gg/slay-the-spire2/stats/cards
   137. Rewarded Video Ads: The Complete Guide to Mobile Game, https://adreact.com/blog/rewarded-video-ads-mobile-game-monetization/
   138. How King is using AI to speed up development of new Candy Crush, https://www.gamesindustry.biz/how-king-is-using-ai-to-speed-up-development-of-new-candy-crush-levels
   139. Artificial intelligence for testing in Candy Crush Saga - JUG Ru Group, https://squidex.jugru.team/api/assets/srm/7xDmPoc1WwKM2mgKEQCAsY/alexander-andelkovic-artificial-intelligence-for-testing-in-candy-crush-saga.pdf
   140. AI Bots Can't Break Your Game the Way Real Players Do | VGM Blog, https://vgm.co/blog/ai-bots-can-t-break-your-game-the-way-real-players-do
   141. Difficulty Modelling in Mobile Puzzle Games:An Empirical Study on, https://arxiv.org/html/2401.17436v1
   142. Tuning match-3 difficulty with bots instead of by hand - itch.io, https://itch.io/t/7798734/tuning-match-3-difficulty-with-bots-instead-of-by-hand-what-worked-for-756-levels
   143. Mobile Game Playtesting: The Complete Guide for Growth and, https://emhance.ai/blog/mobile-game-playtesting
   144. How to Soft Launch a Mobile Game (2026 Guide), https://www.gametactics.io/blog/how-to-soft-launch-a-mobile-game
   145. Soft Launch Checklist for Mobile Games, https://asomehdi.com/soft-launch-checklist/
   146. Deconstruction of Mob Control - Play Ducky, https://playducky.com/recentpress/deconstruction-of-mob-control
   147. The Evolution of Hybridcasual - Naavik, https://naavik.co/deep-dives/evolution-of-hybridcasual-deepdive/
   148. Ascension - Pixel Dungeon Wiki, https://pixeldungeon.wiki/Ascension
   149. Shattered PD - Ascension - Pixel Dungeon Wiki - Fandom, https://pixeldungeon.fandom.com/wiki/Shattered_Pixel_Dungeon/Ascension