using GreenFields.Core;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace GreenFields.Tests
{
    public sealed class FarmTests : IClock
    {
        public long Now {get; private set;}
        Farm game;
        Balance rules;
        SaveData save;
        [SetUp] public void Setup()
        {
            Now=1000000;
            rules=JsonUtility.FromJson<Balance>(File.ReadAllText("Assets/_Project/Data/Balance.json"));
            game=new Farm(rules,this);
            save=game.S;
        }
        [Test] public void TutorialUnlocksCorn()
        {
            game.Lesson(0);
            for(int pass=0;pass<3;pass++)
                for(int i=0;i<2;i++) game.Tend(i,0);
            Assert.AreEqual(4,save.step);
            Now+=10;
            for(int i=0;i<2;i++) game.Tend(i,0);
            Assert.AreEqual(8,save.stock[0]);
            game.Chicken(0);
            Now+=60;
            game.Chicken(0);
            game.Sell(3);
            game.Buy(9);
            Assert.AreEqual(9,save.step);
            Assert.AreEqual(2,save.level);
            Assert.AreEqual(77,save.coins);
            Assert.IsTrue(game.Open(1));
        }
        [Test] public void EveryLevelHasQuests()
        {
            for(int level=1;level<=rules.levels.Length;level++)
                Assert.IsTrue(rules.quests.Any(q=>q.level==level),"Level "+level);
            foreach(var q in rules.quests)
            {
                Assert.That(q.kind,Is.InRange(0,4));
                Assert.Greater(q.count,0);
                Assert.IsFalse(string.IsNullOrEmpty(q.text));
                if(q.kind==Farm.Gather) Assert.That(q.item,Is.InRange(0,6));
            }
        }
        [Test] public void QuestsContinueAfterTutorial()
        {
            game.Lesson(0);
            for(int i=0;i<2;i++) game.Tend(i,0);
            Assert.IsEmpty(game.Quests,"Tutorial hides quests");
            TutorialUnlocksCornFrom(save.step);
            Assert.AreEqual(2,save.level);
            var quests=game.Quests.ToList();
            Assert.IsNotEmpty(quests);
            Assert.IsTrue(quests.All(i=>rules.quests[i].level==2));
            Assert.AreEqual(quests[0],game.Quest);

            string done=null;
            game.QuestDone+=q=>done=q.text;
            int coins=save.coins;
            save.stock[10]=1;
            game.Tend(2,1);
            game.Tend(2,1);
            Now+=120;
            game.Tend(2,1);
            Assert.AreEqual(rules.quests[quests[0]].text,done);
            Assert.AreEqual(coins+rules.quests[quests[0]].coins,save.coins);
            Assert.AreEqual(quests[1],game.Quest);

            save.stock[0]=3;
            game.Produce(4);
            Now+=60;
            game.Take(false);
            Assert.IsTrue(game.Done(quests[1]));

            Now+=rules.visitorDelay*2;
            game.Refresh();
            for(int k=0;k<2;k++)
            {
                var buyer=save.buyers[0];
                for(int i=0;i<buyer.needs.Length;i++) save.stock[i]+=buyer.needs[i];
                game.Trade(buyer,false);
            }
            Assert.AreEqual(-1,game.Quest);
        }
        [Test] public void QuestsReachLevelFiveAndSurviveSave()
        {
            save.step=9;
            game.Gain(110);
            Assert.AreEqual(4,save.level);
            int truck=game.Quests.First(i=>rules.quests[i].kind==Farm.Truck);
            var order=save.orders[0];
            for(int i=0;i<order.needs.Length;i++) save.stock[i]=order.needs[i];
            game.Trade(order,false);
            Assert.AreEqual(1,save.quests[truck]);

            if(save.level<5) game.Gain(200-save.xp);
            Assert.AreEqual(5,save.level);
            int clear=game.Quests.First(i=>rules.quests[i].kind==Farm.Clear);
            save.stock[7]=save.stock[8]=3;
            for(int i=9;i<15;i++) game.Tend(i,0);
            Assert.IsTrue(game.Done(clear));

            var loaded=new Farm(rules,this,JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(save)));
            Assert.AreEqual(save.quests,loaded.S.quests);
            Assert.AreEqual(game.Quest,loaded.Quest);
            Assert.AreEqual(1,loaded.S.quests[truck],"Old level progress is kept");
        }
        [Test] public void OldSaveWithoutQuestsLoads()
        {
            save.step=9;
            save.level=2;
            var json=JsonUtility.ToJson(save).Replace("\"quests\"","\"removed\"");
            var loaded=new Farm(rules,this,JsonUtility.FromJson<SaveData>(json));
            Assert.AreEqual(rules.quests.Length,loaded.S.quests.Length);
            Assert.AreEqual(game.Quests.First(),loaded.Quest);
        }
        void TutorialUnlocksCornFrom(int step)
        {
            Assert.AreEqual(2,step);
            for(int pass=0;pass<2;pass++)
                for(int i=0;i<2;i++) game.Tend(i,0);
            Now+=10;
            for(int i=0;i<2;i++) game.Tend(i,0);
            game.Chicken(0);
            Now+=60;
            game.Chicken(0);
            game.Sell(3);
            game.Buy(9);
        }
        [Test] public void ReachLevelFiveByFarmingWithoutGrantingXp()
        {
            TutorialUnlocksCorn();
            int rounds=0;
            while(save.level<5 && ++rounds<=30)
            {
                int plots=save.plots.Count;
                for(int i=0;i<plots;i++)
                {
                    game.Buy(9);
                    game.Tend(i,0);
                    game.Tend(i,0);
                }
                Now+=30;
                game.Refresh();
                for(int i=0;i<plots;i++)
                {
                    game.Tend(i,0);
                    game.Sell(0);
                    game.Sell(0);
                }
            }
            Assert.AreEqual(5,save.level);
            Assert.Greater(save.coins,0);
            Assert.AreEqual(15,save.plots.Count);
            game.Buy(11);
            game.Tend(0,2);
            game.Tend(0,2);
            Assert.AreEqual(Now+300,save.plots[0].ready);
        }
        [Test] public void FullSiloPreservesCrop()
        {
            game.Tend(2,0);
            Now+=300;
            Assert.Zero(save.plots[2].ready);
            game.Tend(2,0);
            save.stock[0]=49;
            Now+=30;
            Assert.AreEqual("Kho đầy",game.Tend(2,0));
            game.Sell(0);
            game.Tend(2,0);
            Assert.AreEqual(50,save.stock[0]);
            Assert.AreEqual(-1,save.plots[2].crop);
        }
        [Test] public void SerialQueueConsumesOnceAndRespectsCapacity()
        {
            game.Gain(50);
            save.stock[0]=12;
            for(int i=0;i<4;i++) game.Produce(4);
            Assert.AreEqual(3,save.stock[0]);
            Assert.AreEqual(Now+180,save.oven.Last().ready);
            Now+=61;
            game.Take(false);
            game.Take(false);
            Assert.AreEqual(1,save.stock[4]);
            Assert.AreEqual("Thiếu nguyên liệu",game.Produce(5));
            save.stock[1]++;
            game.Produce(5);
            Now+=60;
            save.stock[3]=46;
            Assert.AreEqual("Kho đầy",game.Take(true));
            Assert.AreEqual(1,save.mill.Count);
        }
        [Test] public void OrdersPayExactlyOnce()
        {
            game.Gain(110);
            Assert.AreEqual(75,game.Capacity);
            Assert.AreEqual(3,save.orders.Count);
            var order=save.orders[0];
            Assert.AreEqual(0,order.needs[2]+order.needs[6]);
            for(int i=0;i<order.needs.Length;i++) save.stock[i]=order.needs[i];
            int coins=save.coins;
            game.Trade(order,false);
            game.Trade(order,false);
            Assert.AreEqual(coins+order.price,save.coins);
            Assert.AreEqual(110+order.xp,save.xp);
            order=save.orders[1];
            game.Trade(order,true);
            Now+=59;
            game.Refresh();
            Assert.AreSame(order,save.orders[1]);
            Now++;
            game.Refresh();
            Assert.AreNotSame(order,save.orders[1]);
            Now+=5000;
            game.Refresh();
            Assert.AreEqual(2,save.buyers.Count);
        }
        [Test] public void EndgameExpansionAndCornBread()
        {
            game.Gain(50);
            Assert.AreEqual(9,save.plots.Count);
            Assert.AreEqual(3,save.hens.Count);
            game.Gain(150);
            Assert.AreEqual(15,save.plots.Count);
            game.Buy(7);
            game.Buy(8);
            for(int i=9;i<15;i++) game.Tend(i,0);
            Assert.AreEqual(206,save.xp);
            save.stock[1]=2;
            save.stock[3]=1;
            game.Produce(6);
            Now+=180;
            game.Take(false);
            Assert.AreEqual(1,save.stock[6]);
        }
        [Test] public void SaveRoundTripAndOfflineGrowth()
        {
            string dir=Path.Combine(Path.GetTempPath(),System.Guid.NewGuid().ToString());
            Directory.CreateDirectory(dir);
            try
            {
                var file=new SaveService(dir);
                game.Gain(110);
                save.characterId="female";
                save.farmName="Đồng Xanh";
                game.Tend(2,0);
                game.Tend(2,0);
                game.Chicken(0);
                game.Produce(4);
                file.Write(game);
                game.Sell(0);
                file.Write(game);
                Now+=120;
                var loaded=new Farm(rules,this,file.Read());
                Assert.AreEqual(save.coins,loaded.S.coins);
                Assert.AreEqual(save.xp,loaded.S.xp);
                Assert.AreEqual("female",loaded.S.characterId);
                Assert.AreEqual(save.orders[0].needs,loaded.S.orders[0].needs);
                loaded.Tend(2,0);
                loaded.Chicken(0);
                loaded.Take(false);
                Assert.AreEqual(2,loaded.S.stock[0]);
                Assert.AreEqual(1,loaded.S.stock[3]);
                Assert.AreEqual(1,loaded.S.stock[4]);
            }
            finally {Directory.Delete(dir,true);}
        }
    }
}
