using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static CampChatter;

/// <summary>Writes the first draft of the talks at the fire. Never touches a list that exists, because it is edited by hand.</summary>
public static class CampChatterDraft
{
    private const string PATH = "Assets/Resources/CampChatter.asset";

    [MenuItem("The Last Mile/Camp/Create Chatter Draft")]
    public static void Create()
    {
        if (AssetDatabase.LoadAssetAtPath<CampChatter>(PATH) != null)
        {
            Debug.Log(PATH + " exists and was left alone.");
            return;
        }
        var list = ScriptableObject.CreateInstance<CampChatter>();
        list.exchanges = new List<Exchange>
        {
            Any("Smells like beans again.", "It's always beans.", "Good. I like beans."),
            Any("Did you hear that?", "That was my stomach."),
            Any("You ever sleep through a whole night?", "Once. Before."),
            Any("What would you give for a hot coffee?", "Your boots."),
            Any("You're staring at the fire again.", "Best show in town."),
            Any("I tried counting the stars last night.", "And?", "Fell asleep at forty."),
            Any("My socks are finally dry.", "Don't say it out loud. It'll rain."),
            Any("Cards later?", "You still owe me two cans of peaches."),
            Any("I dreamed about a supermarket.", "Full or empty?", "Full. I woke up angry."),
            Any("Who's on watch tonight?", "Not me. I did yours yesterday."),
            On(1, 1, "That wall won't stop much.", "It stops the wind. That's a start."),
            On(1, 1, "We should fix that gate.", "With what?", "I'm still working on that part."),
            On(2, 2, "Look at that. Real walls.", "I sharpened half of those logs."),
            On(2, 4, "The plants are coming up.", "Don't tell anyone. They'll be gone by morning."),
            On(3, 3, "Steel walls. Clean beds. Fancy.", "Give it a week. We'll complain about the food again."),
            On(4, 4, "Did you see what someone painted over the gate?", "Yeah.", "They're right, you know."),
            On(4, 4, "I stopped checking the exits at night.", "Me too. When did that happen?"),
            If(When.SomebodyRecovers, "How's {name}?", "Asking for seconds. So, better."),
            If(When.SomebodyRecovers, "Somebody should sit with {name} tonight.", "I'll go. You snore."),
            If(When.SeatIsEmpty, "That's {name}'s spot.", "I know. I was only moving the bag."),
            If(When.SeatIsEmpty, "It's quiet without {name}.", "Then let's go and get help. Come on."),
            If(When.Crowded, "It's getting hard to find a seat.", "Best problem we've had all year."),
            If(When.SpeakerIsScarred, "One more like that and I'm done, they say.", "Then don't do one more like that."),
            If(When.SpeakerIsSniper, "From up there you can see the whole road.", "Anything good?", "Road."),
            If(When.SpeakerIsEngineer, "I can fix that radio.", "You said that last week.", "Last week I had fewer parts left over."),
            If(When.SpeakerIsGrenadier, "Relax. It's perfectly safe.", "You're polishing a grenade next to a fire.", "Perfectly safe.")
        }.ToArray();
        AssetDatabase.CreateAsset(list, PATH);
        AssetDatabase.SaveAssets();
    }

    private static Exchange Any(params string[] lines) => On(1, 4, lines);

    private static Exchange On(int firstRank, int lastRank, params string[] lines) => new Exchange { when = When.Always, firstRank = firstRank, lastRank = lastRank, lines = lines };

    private static Exchange If(When when, params string[] lines) => new Exchange { when = when, firstRank = 1, lastRank = 4, lines = lines };
}
