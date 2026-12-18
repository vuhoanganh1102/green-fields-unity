using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using GreenFields.Core;
using static GreenFields.Art;

namespace GreenFields
{
    public sealed partial class GameBootstrap
    {
        const string Ink="153D35", Gold="FFD065", Milk="FFF5DA", Mint="297960";
        readonly Dictionary<Label,long> counters=new Dictionary<Label,long>();
        static void RoundBox(VisualElement v,float r)
        {
            v.style.borderTopLeftRadius=v.style.borderBottomLeftRadius=r;
            v.style.borderTopRightRadius=v.style.borderBottomRightRadius=r;
        }
        static void Fill(VisualElement v,string hex,float alpha=1)
        {
            var c=Tint(hex); c.a=alpha; v.style.backgroundColor=c;
        }
        static VisualElement Box(VisualElement parent,float width=0,bool row=false,bool bg=true)
        {
            var v=new VisualElement();
            parent.Add(v);
            if(width>0) v.style.width=width;
            if(row) v.style.flexDirection=FlexDirection.Row;
            v.style.alignItems=Align.Center;
            v.style.justifyContent=Justify.Center;
            if(bg)
            {
                Fill(v,Ink,.95f);
                RoundBox(v,18);
                v.style.paddingLeft=v.style.paddingRight=13;
                v.style.paddingTop=v.style.paddingBottom=10;
            }
            return v;
        }
        static Label Text(VisualElement parent,string str,float size=18,string color=Milk)
        {
            var label=new Label(str);
            parent.Add(label);
            label.style.fontSize=size;
            label.style.color=Tint(color);
            label.style.unityTextAlign=TextAnchor.MiddleCenter;
            label.style.marginTop=label.style.marginBottom=3;
            label.pickingMode=PickingMode.Ignore;
            return label;
        }
        Button Btn(VisualElement parent,string str,Action click,bool primary=false,int width=0,bool enabled=true)
        {
            var b=new Button(()=>{ignoreUntil=Time.frameCount+2;click();}){ text=str };
            parent.Add(b);
            b.style.height=42;
            if(width>0) b.style.width=width;
            b.style.fontSize=17;
            b.style.unityFontDefinition=FontDefinition.FromFont(config.Font);
            b.style.unityFontStyleAndWeight=FontStyle.Bold;
            b.style.color=Tint(primary?Ink:Milk);
            b.style.marginTop=b.style.marginBottom=4;
            b.style.marginLeft=b.style.marginRight=4;
            b.style.paddingLeft=b.style.paddingRight=16;
            b.style.borderLeftWidth=b.style.borderRightWidth=b.style.borderTopWidth=b.style.borderBottomWidth=0;
            RoundBox(b,12);
            Fill(b,primary?Gold:Mint);
            b.RegisterCallback<PointerEnterEvent>(_=>Fill(b,primary?"FFEA94":"40A57C"));
            b.RegisterCallback<PointerLeaveEvent>(_=>Fill(b,primary?Gold:Mint));
            b.SetEnabled(enabled);
            b.focusable=false;
            return b;
        }
        void MainMenu(bool confirm=false)
        {
            root.Clear();
            var card=Box(root,440);
            card.style.marginRight=Length.Percent(39);
            card.style.paddingTop=card.style.paddingBottom=32;
            Text(card,"N Ô N G   T R Ạ I",16,Gold);
            var name=Text(card,"Đồng Xanh",52);
            name.style.unityFontStyleAndWeight=FontStyle.Bold;
            name.style.marginBottom=24;
            if(confirm)
            {
                Text(card,"Ghi đè tiến trình khi bắt đầu game mới?",17);
                Btn(card,"Chọn nhân vật",()=>Go("CharacterSelect"),true,305);
                Btn(card,"Quay lại",()=>MainMenu(),false,305);
                return;
            }
            if(data!=null)
            {
                Text(card,data.farmName+"   ·   Cấp "+data.level,18,Gold);
                Btn(card,"Tiếp tục",()=>Go("Farm"),true,305);
            }
            if(message!="") Text(card,message);
            Btn(card,"Game mới",()=>{if(data!=null) MainMenu(true); else Go("CharacterSelect");},data==null,305);
#if !UNITY_WEBGL || UNITY_EDITOR
            Btn(card,"Thoát",Application.Quit,false,305);
#endif
        }
        void Select()
        {
            var h=Box(root,430);
            h.style.position=Position.Absolute; h.style.top=32;
            Text(h,"Chọn người làm vườn",29,Gold);
            var bottom=Box(root,560);
            bottom.style.position=Position.Absolute; bottom.style.bottom=24;
            var row=Box(bottom,0,true,false);
            chosen="male";
            Button male=null,female=null;
            void Pick(string id)
            {
                chosen=id;
                male.text=id=="male"?"•  Nam  •":"Nam";
                female.text=id=="female"?"•  Nữ  •":"Nữ";
            }
            male=Btn(row,"Nam",()=>Pick("male"),false,249);
            female=Btn(row,"Nữ",()=>Pick("female"),false,249);
            Pick(chosen);
            title=new TextField("Tên nông trại"){value="Đồng Xanh",maxLength=22};
            title.style.width=500; title.style.height=37;
            title.style.fontSize=18; title.labelElement.style.color=Tint(Milk);
            title.style.marginTop=9;
            var field=title.Q<VisualElement>(className:"unity-text-field__input");
            if(field!=null) field.style.color=Tint(Ink);
            bottom.Add(title);
            var actions=Box(bottom,0,true,false);
            Btn(actions,"Quay lại",()=>Go("MainMenu"),false,160);
            Btn(actions,"Bắt đầu",()=>{
                var game=new Farm(B,new SystemClock());
                game.S.characterId=chosen;
                game.S.farmName=string.IsNullOrWhiteSpace(title.value)?"Đồng Xanh":title.value.Trim();
                saves.Write(game);
                Go("Farm");
            },true,340);
        }
        string TimeLeft(long end) => end<=farm.Now?"Sẵn sàng":$"{(end-farm.Now)/60:00}:{(end-farm.Now)%60:00}";
        void Timer(VisualElement parent,long end) => counters.Add(Text(parent,TimeLeft(end),17,Gold),end);
        string Items(int[] list) => string.Join("  +  ",list.Select((n,i)=>n>0?n+" "+B.names[i]:null).Where(x=>x!=null));

        void Panel(string name,FarmView.Spot plot=null)
        {
            overlay?.RemoveFromHierarchy();
            overlay=null;
            counters.Clear();
            modal=name;
            if(name=="") return;
            overlay=Box(root,0,false,false);
            overlay.style.position=Position.Absolute;
            overlay.style.left=overlay.style.top=overlay.style.right=overlay.style.bottom=0;
            Fill(overlay,"092024",.44f);
            var card=Box(overlay,630);
            Text(card,name,29,Gold);
            if(plot!=null)
            {
                var row=Box(card,0,true,false);
                for(int i=0;i<seeds.Length;i++)
                {
                    int crop=i;
                    var slot=ItemSlot(row,i+9);
                    bool open=farm.Open(i);
                    bool available=open && data.stock[i+9]>0 && (data.step!=2 || i==0);
                    string caption=!open?"Cấp "+B.unlock[i]:data.stock[i+9]==0?"Hết hạt":available?"Gieo":"Chưa dùng";
                    Btn(slot,caption,()=>{
                        Panel("");
                        seed=crop;
                        Use(plot);
                    },true,104,available);
                }
                Text(card,"Chọn một loại hạt để gieo vào ô đang sáng.",16);
            }
            else if(name=="Kho")
            {
                var tabs=Box(card,0,true,false);
                Btn(tabs,"Nông sản",()=>{crops=true;Panel(name);},crops);
                Btn(tabs,"Sản phẩm",()=>{crops=false;Panel(name);},!crops);
                Text(card,$"{farm.Used(crops)} / {farm.Capacity}",20,Gold);
                var goods=Box(card,0,true,false);
                for(int i=crops?0:3;i<(crops?3:7);i++) ItemSlot(goods,i);
                Text(card,"Hạt và dụng cụ",17,Gold);
                var extras=Box(card,0,true,false);
                for(int i=7;i<data.stock.Length;i++) if(farm.Open(i)) ItemSlot(extras,i);
            }
            else if(name=="Cài đặt")
            {
                var volume=new Slider("Âm lượng",0,1){value=AudioListener.volume};
                var look=new Slider("Độ nhạy chuột",.2f,3){value=sensitivity};
                foreach(var v in new[]{volume,look})
                {
                    card.Add(v);
                    v.labelElement.style.color=Tint(Milk);
                    v.style.width=440; v.style.height=44;
                }
                volume.RegisterValueChangedCallback(e=>{AudioListener.volume=e.newValue;PlayerPrefs.SetFloat("Volume",e.newValue);});
                look.RegisterValueChangedCallback(e=>{sensitivity=e.newValue;PlayerPrefs.SetFloat("Sensitivity",e.newValue);});
                Btn(card,"Đổi nhân vật",()=>{data.characterId=data.characterId=="male"?"female":"male";Go("Farm");});
                Btn(card,"Bảng mở khoá",()=>Panel("Mở khoá"));
                Btn(card,"Lưu và về menu",()=>Go("MainMenu"));
            }
            else if(name=="Mở khoá" || name=="Lên cấp!")
            {
                Text(card,"Cấp "+data.level,23);
                for(int i=0;i<B.levels.Length;i++)
                    Text(card,$"Cấp {i+1}   /   {B.levels[i]} XP     {B.features[i]}",16,i<data.level?Gold:Milk);
            }
            else if(name=="Thùng bán" || name=="Hạt giống")
            {
                bool shop=name=="Hạt giống";
                Text(card,data.coins+" xu",20);
                foreach(int i in shop?new[]{9,10,11,5,7,8}:Enumerable.Range(0,7).ToArray())
                {
                    if(!farm.Open(i)) { Text(card,B.names[i]+"   ·   Mở ở cấp "+B.unlock[i],17); continue; }
                    string verb=shop?"Mua":"Bán";
                    int price=shop?B.cost[i]:B.sell[i];
                    Btn(card,$"{verb} 1 {B.names[i]}    •    {price} xu    |    Có {data.stock[i]}",
                        ()=>Result(shop?farm.Buy(i):farm.Sell(i)),false,490,shop?data.coins>=price:data.stock[i]>0);
                }
            }
            else if(name=="Lò bánh mì" || name=="Máy xay")
            {
                bool mill=name=="Máy xay";
                var q=mill?data.mill:data.oven;
                foreach(int i in mill?new[]{5}:new[]{4,6})
                {
                    var recipe=B.recipes[i-4].inputs;
                    Text(card,Items(recipe),17,farm.Has(recipe)?Milk:"FF9C87");
                    Btn(card,farm.Open(i)?$"Làm {B.amount[i]} {B.names[i]}   ·   {B.seconds[i]} giây":"Mở ở cấp "+B.unlock[i],
                        ()=>Result(farm.Produce(i)),false,420,farm.Open(i)&&farm.Has(recipe)&&q.Count<B.slots);
                }
                for(int i=0;i<B.slots;i++)
                {
                    var row=Box(card,0,true,false);
                    Text(row,(i+1)+"   "+(i<q.Count?B.names[q[i].product]:"Trống"),17);
                    if(i<q.Count) Timer(row,q[i].ready);
                }
                if(q.Count>0) Btn(card,"Nhận thành phẩm",()=>Result(farm.Take(mill)),true);
            }
            else if(name=="Xe tải" || name=="Khách")
            {
                bool truck=name=="Xe tải";
                if(!truck && data.buyers.Count==0) {Text(card,"Khách tiếp theo");Timer(card,data.nextVisitor);}
                foreach(var o in truck?data.orders:data.buyers)
                {
                    if(o.refresh>0) {Timer(card,o.refresh);continue;}
                    Text(card,Items(o.needs),18);
                    Text(card,$"{o.price} xu   +{o.xp} XP",17,Gold);
                    var actions=Box(card,0,true,false);
                    Btn(actions,truck?"Giao":"Bán",()=>Result(farm.Trade(o,false)),true,150,farm.Has(o.needs));
                    Btn(actions,truck?"Huỷ":"Từ chối",()=>Result(farm.Trade(o,true)),false,150);
                }
            }
            if(Time.unscaledTime<toastEnd) Text(card,message,16,Gold);
            Btn(card,"Đóng",()=>Panel(""),false,210);
        }
    }
}
