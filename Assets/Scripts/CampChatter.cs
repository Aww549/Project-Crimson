using System;
using UnityEngine;

/// <summary>
/// Everything the crew says at the fire. Edit it in Assets/Resources/CampChatter. Small talk only: the story has its own
/// place. {name} stands for whoever is in the Hospital or missing.
/// </summary>
[CreateAssetMenu(menuName = "The Last Mile/Camp Chatter")]
public class CampChatter : ScriptableObject
{
    public enum When { Always, SomebodyRecovers, SeatIsEmpty, Crowded, SpeakerIsScarred, SpeakerIsSniper, SpeakerIsEngineer, SpeakerIsGrenadier }

    [Serializable]
    public struct Exchange
    {
        public When when;
        [Tooltip("The Ranks it fits. 1 to 4 is all of them.")]
        public int firstRank, lastRank;
        [Tooltip("The first person says the first line, the second one answers, and so on.")]
        [TextArea(1, 2)] public string[] lines;
    }

    public Exchange[] exchanges = new Exchange[0];
}
