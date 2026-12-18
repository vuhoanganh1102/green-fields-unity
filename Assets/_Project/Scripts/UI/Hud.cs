using System.Linq;
using GreenFields.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static GreenFields.Art;

namespace GreenFields
{
    public sealed partial class GameBootstrap
    {
        Label money,level,prompt,toast,compass;
        VisualElement fill,guide;
        readonly Label[] tags=new Label[24];
        readonly Button[] seeds=new Button[3];
        readonly string[] tips={"WASD • Đi tới ruộng","Dọn hai bụi cỏ","Gieo lúa mì trên hai ô","Tưới hai ô lúa","Chờ lúa chín và thu cả hai ô",
            "Cho gà ăn","Đợi gà đẻ rồi lấy trứng","Bán một trứng ở thùng bán","Mua hạt ở cửa hàng"};
        void Hud()
        {
            var top=Box(root,0,true,false);
            top.style.position=Position.Absolute;
            top.style.top=18; top.style.left=22;
            var stats=Box(top,280);
            Sunny(stats,Paper,Sky);
            level=Text(stats,"",17,Bark);
            level.style.unityFontStyleAndWeight=FontStyle.Bold;
            var track=Box(stats,245,false,false);
            track.style.height=10;track.style.alignItems=Align.FlexStart;
            RoundBox(track,5);Fill(track,"DCEFFA");
            fill=Box(track,0,false,false);
            fill.style.height=10;RoundBox(fill,5);Fill(fill,Sky);
            var purse=Box(top,130);
            Sunny(purse,"FFD84D","E0A21B");
            purse.style.marginLeft=8;
            money=Text(purse,"",21,Bark);
            money.style.unityFontStyleAndWeight=FontStyle.Bold;
            var tools=Box(root,0,true,false);
            tools.style.position=Position.Absolute;tools.style.top=20;tools.style.right=20;
            Btn(tools,"Kho  [I]",()=>Panel("Kho"));
            Btn(tools,"Cài đặt",()=>Panel("Cài đặt"));
            QuestCard();
            var bar=Box(root,0,true);
            bar.style.position=Position.Absolute;bar.style.bottom=18;
            for(int i=0;i<3;i++)
            {
                int k=i;
                seeds[i]=Btn(bar,"",()=>{seed=k;UpdateHud();},false,180);
            }
            var help=Text(root,"Chuột trái  •  Tương tác\nWASD  •  Shift chạy\nChuột phải xoay  •  Cuộn zoom",15);
            help.style.position=Position.Absolute;help.style.bottom=25;help.style.left=20;
            Fill(help,Ink,.86f);RoundBox(help,9);
            help.style.paddingLeft=help.style.paddingRight=10;
            prompt=Text(root,"",19,Gold);
            prompt.style.position=Position.Absolute;prompt.style.bottom=100;
            Fill(prompt,Ink);RoundBox(prompt,11);
            toast=Text(root,"",19);
            toast.style.position=Position.Absolute;toast.style.top=25;
            Sunny(toast,Paper,Orange);
            toast.style.color=Tint(Bark);
            foreach(var t in new[]{prompt,toast})
            {
                t.style.paddingTop=t.style.paddingBottom=7;
                t.style.paddingLeft=t.style.paddingRight=17;
            }
            for(int i=0;i<tags.Length;i++)
            {
                var label=tags[i]=Text(root,"",15);
                label.style.position=Position.Absolute;
                label.style.translate=new Translate(Length.Percent(-50),Length.Percent(-100));
                label.style.paddingLeft=label.style.paddingRight=8;
                RoundBox(label,7);
            }
            UpdateHud();
        }
        void UpdateHud()
        {
            bool max=data.level>=B.levels.Length;
            int cap=max?B.levels.Last():B.levels[data.level];
            level.text=$"Cấp {data.level}    ·    {data.xp} / {cap} XP";
            fill.style.width=Length.Percent(Mathf.Min(100,100f*data.xp/cap));
            money.text=data.coins+" xu";
            UpdateQuests(max);
            for(int i=0;i<3;i++)
            {
                seeds[i].text=B.names[i]+(farm.Open(i)?"  × "+data.stock[i+9]:"  · Cấp "+B.unlock[i]);
                seeds[i].SetEnabled(farm.Open(i));
                seeds[i].style.color=Tint(seed==i?Ink:Milk);
                Fill(seeds[i],seed==i?Gold:Mint);
            }
            if(data.step==0 && view.spots.Skip(6).Any(s=>view.Distance(s)<=2)) farm.Lesson(0);
            toast.style.display=toastEnd>Time.unscaledTime?DisplayStyle.Flex:DisplayStyle.None;
            toast.text=message;
        }
        // The station that moves the current quest forward, or null when it is done on the plots.
        string QuestStation(Balance.Quest q)
        {
            switch(q.kind)
            {
                case Farm.Buyer: return "Khách";
                case Farm.Truck: return "Xe tải";
                case Farm.Feed: return data.stock[5]>0?"Gà":data.level>=B.millLevel?"Máy xay":"Hạt giống";
                case Farm.Clear: return data.plots.Any(p=>p.obstacle>0 && data.stock[p.obstacle]>0)?null:"Hạt giống";
            }
            if(q.item==3) return "Gà";
            if(q.item==5) return "Máy xay";
            if(q.item>=4) return "Lò bánh mì";
            return data.plots.Any(p=>p.crop==q.item) || data.stock[9+q.item]>0?null:"Hạt giống";
        }
        string Verb(FarmView.Spot s)
        {
            if(s.name=="Gà") return s.end==0?"Cho gà ăn":s.end>farm.Now?"Đang ấp trứng":"Nhặt trứng";
            if(s.name!="Đất") return s.name;
            var p=data.plots[s.index];
            if(p.obstacle!=0) return p.obstacle==-1?"Dọn cỏ":"Dọn bằng "+B.names[p.obstacle];
            if(p.crop<0) return "Chọn hạt giống";
            if(p.ready==0) return "Tưới "+B.names[p.crop];
            return p.ready>farm.Now?TimeLeft(p.ready):"Thu hoạch "+B.names[p.crop];
        }
        bool Goal(FarmView.Spot s)
        {
            if(data.step>=9)
            {
                int i=farm.Quest;
                if(i<0) return false;
                var q=B.quests[i];
                var station=QuestStation(q);
                if(station!=null) return s.name==station;
                if(s.name!="Đất") return false;
                var plot=data.plots[s.index];
                if(q.kind==Farm.Clear) return plot.obstacle>0 && data.stock[plot.obstacle]>0;
                return data.plots.Any(p=>p.crop==q.item)?plot.crop==q.item:plot.obstacle==0 && plot.crop<0;
            }
            if(data.step>=5) return s.name==(data.step==7?"Thùng bán":data.step==8?"Hạt giống":"Gà");
            if(s.name!="Đất") return false;
            var p=data.plots[s.index];
            return data.step<2?p.obstacle!=0:data.step==2?p.crop<0:data.step==3?p.crop>=0&&p.ready==0:p.ready!=0;
        }
        void Labels()
        {
            var target=view.Target;
            prompt.style.display=target!=null && modal==""?DisplayStyle.Flex:DisplayStyle.None;
            if(target!=null)
            {
                var verb=Verb(target);
                prompt.text=verb=="Chọn hạt giống"
                    ? $"Chuột trái  •  {verb}      E  •  Gieo {B.names[seed]}"
                    : "Chuột trái hoặc E  •  "+verb;
            }
            FarmView.Spot nearest=null;
            int n=0;
            foreach(var s in view.spots)
            {
                bool goal=Goal(s);
                if(goal && (nearest==null || view.Distance(s)<view.Distance(nearest))) nearest=s;
                bool timed=s.end>0 && view.Distance(s)<=8;
                if(modal!="" || (!goal && !timed && (s.name=="Đất" || s.name=="Gà"))) continue;
                var pos=view.Cam.WorldToScreenPoint(s.Position+Vector3.up*(s.name=="Đất"?1.1f:s.name=="Gà"?1.55f:2.9f));
                if(pos.z<=0) continue;
                var pt=RuntimePanelUtils.ScreenToPanel(root.panel,new Vector2(pos.x,Screen.height-pos.y));
                if(pt.y<35 || pt.y>root.resolvedStyle.height-90 ||
                    (pt.x<460 && pt.y<110) || guide.worldBound.Contains(pt) ||
                    (pt.x>root.resolvedStyle.width-290 && pt.y<100)) continue;
                var tag=tags[n++];
                tag.style.display=DisplayStyle.Flex;
                tag.style.left=pt.x; tag.style.top=pt.y;
                tag.style.color=Tint(goal?Ink:Milk);
                Fill(tag,goal?Gold:Ink,.9f);
                string str=s.name;
                if(s.name=="Khách" && data.buyers.Count>0) str=Items(data.buyers[0].needs);
                if(timed)
                {
                    int bars=Mathf.Clamp((int)(7*(1f-(s.end-farm.Now)/(float)s.duration)),0,7);
                    str=TimeLeft(s.end)+(s.end>farm.Now?"\n"+new string('━',bars)+new string('─',7-bars):"");
                }
                tag.text=(goal?"▼  ":"")+str;
            }
            if(nearest!=null)
            {
                var direction=nearest.Position-view.Motor.transform.position;
                var local=Quaternion.Euler(0,-view.Cam.transform.eulerAngles.y,0)*direction;
                int sector=(Mathf.RoundToInt(Mathf.Atan2(local.x,local.z)*4/Mathf.PI)+8)%8;
                compass.text="↑↗→↘↓↙←↖"[sector]+"   Đến "+nearest.name+"  ·  "+direction.magnitude.ToString("0.0")+" m";
            }
            else compass.text="";
            compass.style.display=compass.text==""?DisplayStyle.None:DisplayStyle.Flex;
            while(n<tags.Length) tags[n++].style.display=DisplayStyle.None;
        }
    }
}
