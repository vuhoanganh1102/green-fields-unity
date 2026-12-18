using System;
using System.Collections.Generic;
using UnityEngine;

namespace GreenFields.Core
{
    [Serializable]
    public sealed class SaveData
    {
        [SerializeField] internal int version = 1, level = 1, coins, xp, step, count;
        [SerializeField] internal string characterId, farmName;
        [SerializeField] internal int[] stock, quests;
        [SerializeField] internal long savedAtUnix, nextVisitor;
        [SerializeField] internal List<Plot> plots = new List<Plot>();
        [SerializeField] internal List<long> hens = new List<long>();
        [SerializeField] internal List<Job> oven = new List<Job>(), mill = new List<Job>();
        [SerializeField] internal List<Order> buyers = new List<Order>(), orders = new List<Order>();

        [Serializable] internal class Plot
        {
            // obstacle is zero for free soil, -1 for grass or a tool index.
            [SerializeField] internal int obstacle, crop = -1;
            [SerializeField] internal long ready;
            [SerializeField] internal int duration;
        }
        [Serializable] internal class Job
        {
            [SerializeField] internal int product;
            [SerializeField] internal long ready;
        }
        [Serializable] internal class Order
        {
            [SerializeField] internal int[] needs;
            [SerializeField] internal long refresh;
            [SerializeField] internal int price, xp;
        }
    }
}
