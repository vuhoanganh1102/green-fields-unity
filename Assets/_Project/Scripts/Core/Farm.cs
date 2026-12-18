using System;
using System.Collections.Generic;
using System.Linq;
using static GreenFields.Core.SaveData;

namespace GreenFields.Core
{
    internal sealed class Farm
    {
        internal readonly Balance B;
        internal readonly SaveData S;
        readonly IClock clock;
        readonly Random random = new Random();
        internal event Action LevelUp;
        internal event Action<Balance.Quest> QuestDone;
        internal const int Gather = 0, Buyer = 1, Truck = 2, Clear = 3, Feed = 4;
        internal long Now => clock.Now;
        internal int Capacity => B.capacity[S.level-1];
        internal int Used(bool crops) => crops ? S.stock.Take(3).Sum() : S.stock.Skip(3).Take(4).Sum();
        internal bool Has(int[] needs) => needs.Select((n,i) => S.stock[i] >= n).All(x => x);
        internal bool Open(int item) => S.level >= B.unlock[item];

        internal Farm(Balance b, IClock time, SaveData data = null)
        {
            B = b;
            clock = time;
            S = data ?? new SaveData { stock = (int[])b.start.Clone(), coins = b.coins };
            B.quests ??= new Balance.Quest[0];
            if (S.quests == null || S.quests.Length != B.quests.Length) Array.Resize(ref S.quests, B.quests.Length);
            Expand();
            Refresh();
        }

        void Expand()
        {
            while (S.plots.Count < B.plots[S.level-1])
            {
                int i = S.plots.Count;
                S.plots.Add(new Plot { obstacle = i < 2 ? -1 : i < B.plots[B.plots.Length-2] ? 0 : 7 + i%2 });
            }
            while (S.hens.Count < B.hens[S.level-1]) S.hens.Add(0);
            if (S.level >= B.bakeryLevel && S.nextVisitor == 0) S.nextVisitor = Now + B.visitorDelay;
        }

        internal void Gain(int xp)
        {
            S.xp += xp;
            while (S.level < B.levels.Length && S.xp >= B.levels[S.level])
            {
                S.coins += ++S.level * B.reward;
                if (S.level == B.levels.Length) { S.stock[7] += B.tools; S.stock[8] += B.tools; }
                else S.stock[9]++;
                Expand();
                Refresh();
                LevelUp?.Invoke();
            }
        }

        internal void Lesson(int step)
        {
            if (S.step != step) return;
            if (++S.count < (step >= 1 && step <= 4 ? 2 : 1)) return;
            S.count = 0;
            if (++S.step == 9) Gain(Math.Max(0, B.levels[1] - S.xp));
        }

        // Quests start once the tutorial is over and only the current level's list counts.
        internal IEnumerable<int> Quests =>
            S.step >= 9 ? Enumerable.Range(0, B.quests.Length).Where(i => B.quests[i].level == S.level) : Enumerable.Empty<int>();
        internal bool Done(int quest) => S.quests[quest] >= B.quests[quest].count;
        internal int Quest => Quests.Where(i => !Done(i)).DefaultIfEmpty(-1).First();

        void Note(int kind, int item = -1, int amount = 1)
        {
            foreach (int i in Quests.ToList())
            {
                var q = B.quests[i];
                if (q.kind != kind || (q.item >= 0 && q.item != item) || Done(i)) continue;
                S.quests[i] = Math.Min(q.count, S.quests[i] + amount);
                if (!Done(i)) continue;
                S.coins += q.coins;
                QuestDone?.Invoke(q);
            }
        }

        bool Fits(int item) => Used(item < 3) + B.amount[item] <= Capacity;
        void Collect(int item)
        {
            S.stock[item] += B.amount[item];
            Note(Gather, item, B.amount[item]);
            Gain(B.xp[item]);
        }

        internal string Tend(int index, int seed)
        {
            var p = S.plots[index];
            if (p.obstacle != 0)
            {
                int tool = p.obstacle;
                if (tool > 0 && S.stock[tool] == 0) return "Cần mua " + B.names[tool];
                p.obstacle = 0;
                if (tool > 0) { S.stock[tool]--; Note(Clear, tool); Gain(B.clearXp); }
                else Lesson(1);
                return "Đã dọn đất";
            }
            if (p.crop < 0)
            {
                if (!Open(seed) || S.stock[9+seed] == 0) return "Hết hạt • Ghé cửa hàng";
                S.stock[9+seed]--;
                p.crop = seed;
                if (seed == 0) Lesson(2);
                return "Đã gieo " + B.names[seed];
            }
            if (p.ready == 0)
            {
                p.duration = S.step == 3 ? B.tutorialSeconds : B.seconds[p.crop];
                p.ready = Now + p.duration;
                Lesson(3);
                return "Đã tưới";
            }
            if (p.ready > Now) return "Còn " + (p.ready - Now) + " giây";
            int crop = p.crop;
            if (!Fits(crop)) return "Kho đầy";
            p.crop = -1;
            p.ready = 0;
            Collect(crop);
            Lesson(4);
            return "+" + B.amount[crop] + " " + B.names[crop];
        }

        internal string Chicken(int i)
        {
            if (S.hens[i] == 0)
            {
                if (S.stock[5] == 0) return "Cần cám gà";
                S.stock[5]--;
                S.hens[i] = Now + B.seconds[3];
                Note(Feed);
                Lesson(5);
                return "Đã cho gà ăn";
            }
            if (S.hens[i] > Now) return "Gà đang ấp trứng";
            if (!Fits(3)) return "Kho đầy";
            S.hens[i] = 0;
            Collect(3);
            Lesson(6);
            return "+1 Trứng";
        }

        internal string Buy(int i)
        {
            if (!Open(i) || B.cost[i] == 0) return "Chưa mở khoá";
            if (S.coins < B.cost[i]) return "Thiếu xu";
            if (i == 5 && Used(false) >= Capacity) return "Kho đầy";
            S.coins -= B.cost[i];
            S.stock[i]++;
            if (i >= 9) Lesson(8);
            return "+1 " + B.names[i];
        }

        internal string Sell(int i)
        {
            if (S.stock[i] == 0 || B.sell[i] == 0) return "Không có hàng";
            S.stock[i]--;
            S.coins += B.sell[i];
            if (i == 3) Lesson(7);
            return "+" + B.sell[i] + " xu";
        }

        internal string Produce(int i)
        {
            var q = i == 5 ? S.mill : S.oven;
            if (!Open(i) || (i == 5 && S.level < B.millLevel)) return "Chưa mở khoá";
            if (q.Count >= B.slots) return "Hàng chờ đầy";
            var recipe = B.recipes[i-4].inputs;
            if (!Has(recipe)) return "Thiếu nguyên liệu";
            for (int k=0;k<recipe.Length;k++) S.stock[k] -= recipe[k];
            long start = q.Count == 0 ? Now : Math.Max(Now, q.Last().ready);
            q.Add(new Job { product=i, ready=start+B.seconds[i] });
            return "Đã xếp hàng";
        }

        internal string Take(bool mill)
        {
            var q = mill ? S.mill : S.oven;
            if (q.Count == 0 || q[0].ready > Now) return "Chưa xong";
            int i = q[0].product;
            if (!Fits(i)) return "Kho đầy";
            q.RemoveAt(0);
            Collect(i);
            return "+" + B.amount[i] + " " + B.names[i];
        }

        Order Generate(bool truck)
        {
            var o = new Order { needs = new int[B.amount.Length] };
            var choices = Enumerable.Range(0,o.needs.Length).Where(Open).OrderBy(_ => random.Next());
            int total = 0;
            foreach (int i in choices.Take(truck ? random.Next(2,4) : 1))
            {
                o.needs[i] = truck ? random.Next(2,5) : random.Next(1,4);
                total += B.sell[i]*o.needs[i];
            }
            o.price = (int)Math.Round(total * (truck ? B.truck : B.retail), MidpointRounding.AwayFromZero);
            o.xp = truck ? (int)Math.Ceiling(total * B.truckXp) : o.needs.Sum();
            return o;
        }

        internal void Refresh()
        {
            if (S.level < B.bakeryLevel) return;
            while (S.nextVisitor <= Now && S.buyers.Count < B.buyerCount)
            {
                S.buyers.Add(Generate(false));
                S.nextVisitor += B.visitorDelay;
            }
            if (S.buyers.Count == B.buyerCount && S.nextVisitor <= Now)
                S.nextVisitor = Now+B.visitorDelay;
            if (S.level < B.truckLevel) return;
            while (S.orders.Count < B.orderCount) S.orders.Add(Generate(true));
            for (int i=0;i<S.orders.Count;i++)
                if (S.orders[i].refresh > 0 && S.orders[i].refresh <= Now) S.orders[i] = Generate(true);
        }

        internal string Trade(Order o, bool cancel)
        {
            bool truck = S.orders.Contains(o);
            if ((!truck && !S.buyers.Contains(o)) || o.refresh > 0) return "Đơn đã đóng";
            if (!cancel && !Has(o.needs)) return "Thiếu hàng";
            if (!truck) S.buyers.Remove(o);
            else if (cancel) o.refresh = Now+B.cancelDelay;
            else S.orders[S.orders.IndexOf(o)] = Generate(true);
            if (cancel) return "Đã huỷ";
            for (int i=0;i<o.needs.Length;i++) S.stock[i] -= o.needs[i];
            S.coins += o.price;
            Note(truck ? Truck : Buyer);
            Gain(o.xp);
            return $"+{o.price} xu   +{o.xp} XP";
        }
    }
}
