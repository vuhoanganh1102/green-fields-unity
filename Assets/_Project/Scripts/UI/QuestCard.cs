using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static GreenFields.Art;

namespace GreenFields
{
    // Bright quest card on the left of the HUD: tutorial steps first, then the quests of each level.
    public sealed partial class GameBootstrap
    {
        const string Paper="FFF8E3", Bark="5B3A1E", Orange="F7931E", Leafy="5DBB46", Sky="38A9E8", Straw="EBD9A8";
        VisualElement questBody;
        string questKey;
        bool folded=PlayerPrefs.GetInt("QuestsFolded")==1;

        static void Sunny(VisualElement v,string color,string edge,float radius=16)
        {
            Fill(v,color);
            RoundBox(v,radius);
            v.style.borderLeftWidth=v.style.borderRightWidth=v.style.borderTopWidth=2;
            v.style.borderBottomWidth=4;
            v.style.borderLeftColor=v.style.borderRightColor=v.style.borderTopColor=v.style.borderBottomColor=Tint(edge);
        }
        static Label Bold(VisualElement parent,string str,float size,string color)
        {
            var label=Text(parent,str,size,color);
            label.style.unityFontStyleAndWeight=FontStyle.Bold;
            return label;
        }
        static VisualElement Meter(VisualElement parent,float value,string color,float height=8)
        {
            var track=Box(parent,0,false,false);
            track.style.height=height;
            track.style.alignSelf=Align.Stretch;
            track.style.alignItems=Align.FlexStart;
            track.style.marginTop=3;
            RoundBox(track,height/2);
            Fill(track,"F2E4BE");
            var bar=Box(track,0,false,false);
            bar.style.height=height;
            bar.style.width=Length.Percent(100*Mathf.Clamp01(value));
            RoundBox(bar,height/2);
            Fill(bar,color);
            return track;
        }

        void QuestCard()
        {
            guide=Box(root,340,false,false);
            guide.style.position=Position.Absolute;guide.style.top=112;guide.style.left=22;
            guide.style.alignItems=Align.Stretch;
            guide.style.overflow=Overflow.Hidden;
            Sunny(guide,Paper,"F2B53A",18);
            questBody=Box(guide,0,false,false);
            questBody.style.alignItems=Align.Stretch;
            compass=Bold(guide,"",16,"1F6E9C");
            Fill(compass,"DDF2FF");
            compass.style.marginTop=compass.style.marginBottom=0;
            compass.style.paddingTop=compass.style.paddingBottom=6;
        }

        VisualElement Ribbon(string title,string badge)
        {
            var head=Box(questBody,0,true,false);
            head.style.justifyContent=Justify.SpaceBetween;
            head.style.paddingLeft=head.style.paddingRight=14;
            head.style.paddingTop=6; head.style.paddingBottom=6;
            Fill(head,Orange);
            head.style.borderBottomWidth=4;
            head.style.borderBottomColor=Tint("D9700B");
            Bold(head,"★  "+title,19,"FFFFFF");
            var right=Box(head,0,true,false);
            var chip=Bold(right,badge,14,Bark);
            Fill(chip,"FFE27A");RoundBox(chip,10);
            chip.style.paddingLeft=chip.style.paddingRight=8;
            var arrow=Bold(right,folded?"▸":"▾",20,"FFFFFF");
            arrow.style.width=arrow.style.height=26;
            arrow.style.marginLeft=8;
            RoundBox(arrow,13);
            Fill(arrow,"D9700B");
            // Click the ribbon to fold the card down to its title.
            head.tooltip=folded?"Mở nhiệm vụ":"Thu gọn nhiệm vụ";
            head.RegisterCallback<ClickEvent>(_=>{
                ignoreUntil=Time.frameCount+2;
                folded=!folded;
                PlayerPrefs.SetInt("QuestsFolded",folded?1:0);
                questKey=null;
                UpdateHud();
            });
            head.RegisterCallback<PointerEnterEvent>(_=>Fill(head,"FFA53A"));
            head.RegisterCallback<PointerLeaveEvent>(_=>Fill(head,Orange));
            if(folded) head.style.borderBottomWidth=0;
            var body=Box(questBody,0,false,false);
            body.style.display=folded?DisplayStyle.None:DisplayStyle.Flex;
            body.style.alignItems=Align.Stretch;
            body.style.paddingLeft=body.style.paddingRight=10;
            body.style.paddingTop=8; body.style.paddingBottom=6;
            return body;
        }

        void Row(VisualElement body,string badge,string text,int have,int need,int coins,bool done,bool current)
        {
            var row=Box(body,0,true,false);
            row.style.justifyContent=Justify.FlexStart;
            row.style.marginBottom=6;
            row.style.paddingLeft=row.style.paddingRight=8;
            row.style.paddingTop=row.style.paddingBottom=6;
            Sunny(row,done?"E6F7D9":current?"FFFFFF":"FFFDF6",done?"9BD67E":current?Orange:Straw,12);
            var dot=Bold(row,done?"✓":badge,15,done||current?"FFFFFF":Bark);
            dot.style.width=dot.style.height=28;
            dot.style.flexShrink=0;
            RoundBox(dot,14);
            Fill(dot,done?Leafy:current?Orange:Straw);
            dot.style.marginRight=8;
            var col=Box(row,0,false,false);
            col.style.flexGrow=1;
            col.style.flexShrink=1;
            col.style.alignItems=Align.Stretch;
            var line=Box(col,0,true,false);
            line.style.justifyContent=Justify.SpaceBetween;
            var label=Text(line,text,15,done?"3E8A2A":Bark);
            label.style.unityTextAlign=TextAnchor.MiddleLeft;
            label.style.whiteSpace=WhiteSpace.Normal;
            label.style.flexShrink=1;
            if(current) label.style.unityFontStyleAndWeight=FontStyle.Bold;
            Bold(line,$"{have}/{need}",14,done?"3E8A2A":"B5651D").style.marginLeft=6;
            if(need>1 || !done) Meter(col,need==0?1:(float)have/need,done?Leafy:Orange);
            if(coins>0)
            {
                var chip=Bold(row,"+"+coins+" xu",13,"7A4A00");
                Fill(chip,"FFD84D");RoundBox(chip,9);
                chip.style.flexShrink=0;
                chip.style.marginLeft=8;
                chip.style.paddingLeft=chip.style.paddingRight=7;
                if(done) chip.style.opacity=.45f;
            }
        }

        void UpdateQuests(bool max)
        {
            var list=farm.Quests.ToList();
            string key=$"{data.step}/{data.count}/{data.level}/{data.xp}/"+string.Join(",",list.Select(i=>data.quests[i]));
            if(key==questKey) return;
            questKey=key;
            questBody.Clear();
            if(data.step<9)
            {
                var body=Ribbon("Hướng dẫn",$"{data.step+1}/9");
                int need=data.step>=1&&data.step<=4?2:1;
                Row(body,(data.step+1).ToString(),tips[data.step],need>1?data.count:0,need,0,false,true);
                var skip=Btn(body,"Bỏ qua hướng dẫn",()=>{data.step=9;Result("Tự do khám phá");});
                skip.style.height=34;skip.style.fontSize=14;
                Fill(skip,"F2B53A");skip.style.color=Tint(Bark);
                return;
            }
            int current=farm.Quest;
            var card=Ribbon("Nhiệm vụ",folded?$"Cấp {data.level}  ·  {list.Count(farm.Done)}/{list.Count}":$"Cấp {data.level}");
            for(int k=0;k<list.Count;k++)
            {
                var q=B.quests[list[k]];
                Row(card,(k+1).ToString(),q.text,data.quests[list[k]],q.count,q.coins,farm.Done(list[k]),list[k]==current);
            }
            var foot=Box(card,0,false,false);
            foot.style.alignItems=Align.Stretch;
            foot.style.marginTop=2;
            if(max)
            {
                Bold(foot,current<0?"★  Đã hoàn thành mọi nhiệm vụ!":"Cấp tối đa · hoàn thành nhiệm vụ để chốt nông trại",15,"3E8A2A");
                return;
            }
            int from=B.levels[data.level-1], to=B.levels[data.level];
            var line=Box(foot,0,true,false);
            line.style.justifyContent=Justify.SpaceBetween;
            Bold(line,$"Lên cấp {data.level+1}",15,"1F6E9C");
            Bold(line,$"{data.xp} / {to} XP",14,"1F6E9C");
            Meter(foot,(data.xp-from)/(float)(to-from),Sky,10);
        }
    }
}
