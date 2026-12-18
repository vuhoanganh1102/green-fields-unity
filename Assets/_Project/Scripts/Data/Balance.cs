using System;
using UnityEngine;

namespace GreenFields.Core
{
    [Serializable]
    public sealed class Balance
    {
        [SerializeField] internal int coins, reward, tools, clearXp, slots, tutorialSeconds;
        [SerializeField] internal int visitorDelay, cancelDelay, buyerCount, orderCount;
        [SerializeField] internal int bakeryLevel, millLevel, truckLevel;
        [SerializeField] internal float retail, truck, truckXp;
        [SerializeField] internal int[] start, sell, cost, unlock, seconds, amount, xp, levels, plots, capacity, hens;
        [SerializeField] internal string[] names, features;
        [SerializeField] internal Recipe[] recipes;
        [SerializeField] internal Quest[] quests;
        [Serializable] internal class Recipe { [SerializeField] internal int[] inputs; }
        // kind: 0 collect item, 1 serve a walk-in buyer, 2 deliver a truck order, 3 clear with a tool, 4 feed a hen.
        // item -1 matches any item.
        [Serializable] internal class Quest
        {
            [SerializeField] internal int level, kind, item, count, coins;
            [SerializeField] internal string text;
        }
    }
}
