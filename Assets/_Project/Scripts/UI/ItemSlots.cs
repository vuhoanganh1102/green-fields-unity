using UnityEngine;
using UnityEngine.UIElements;
using static GreenFields.Art;

namespace GreenFields
{
    public sealed partial class GameBootstrap
    {
        VisualElement ItemSlot(VisualElement row,int item)
        {
            var slot=Box(row,112,false,false);
            slot.name="item-"+item;
            slot.style.marginLeft=slot.style.marginRight=4;
            slot.style.paddingTop=slot.style.paddingBottom=6;
            RoundBox(slot,12);
            Fill(slot,"24594B");
            var icon=Box(slot,56,false,false);
            icon.style.height=56;
            icon.generateVisualContent+=ctx=>DrawItem(ctx.painter2D,item);
            Text(slot,B.names[item],14);
            var count=Text(slot,"× "+data.stock[item],16,Gold);
            count.style.unityFontStyleAndWeight=FontStyle.Bold;
            return slot;
        }

        static void DrawItem(Painter2D pen,int item)
        {
            // Seed packets carry a miniature of the corresponding crop.
            float scale=1, x=0, y=0;
            void Face(string color,params float[] points)
            {
                pen.fillColor=Tint(color);
                pen.BeginPath();
                pen.MoveTo(new Vector2(x+points[0]*scale,y+points[1]*scale));
                for(int i=2;i<points.Length;i+=2)
                    pen.LineTo(new Vector2(x+points[i]*scale,y+points[i+1]*scale));
                pen.ClosePath();
                pen.Fill();
            }
            const string leaf="8DCE58",shade="48944A", amber="E89634", cream="FFE4A5";
            if(item>=9)
            {
                Face(cream,8,3,48,3,48,53,8,53);
                Face("BE8048",8,3,48,3,48,10,8,10);
                Face("D49B56",8,48,48,48,48,53,8,53);
                scale=.72f; x=8; y=9;
                item-=9;
            }
            switch(item)
            {
                case 0:
                    Face(amber,26,16,30,16,30,54,26,54);
                    Face(Gold,28,1,34,10,28,19,22,10);
                    for(int h=0;h<3;h++)
                    {
                        int t=11+h*10;
                        Face("FFCA44",11,t,23,t+4,28,t+15,16,t+11);
                        Face("F5A328",45,t,33,t+4,28,t+15,40,t+11);
                    }
                    break;
                case 1:
                    Face(amber,13,20,20,6,29,2,39,8,44,24,36,46,16,42);
                    for(int i=0;i<4;i++)
                    for(int j=0;j<3;j++)
                    {
                        int a=17+j*8,b=10+i*8;
                        Face(j==0?cream:"FFDB41",a,b,a+6,b,a+6,b+6,a,b+6);
                    }
                    Face(shade,51,18,45,43,30,54,19,50);
                    Face(leaf,5,22,29,37,36,51,21,52,10,42);
                    break;
                case 2:
                    Face(shade,3,48,11,23,30,9,53,4,47,26,32,43,12,52);
                    Face(leaf,3,48,16,23,31,11,53,4,36,30,16,46);
                    for(int i=0;i<3;i++)
                    {
                        int a=15+i*11,b=37-i*10;
                        Face("E1ED8B",a-6,b,a-3,b-6,a+4,b-5,a+6,b+2,a,b+6,a-5,b+4);
                    }
                    break;
                case 3:
                    Face("DFAD81",9,33,15,15,25,4,33,5,44,21,48,37,41,48,29,53,16,49);
                    Face(Milk,9,33,15,15,25,4,33,5,40,22,36,38,22,46,13,42);
                    break;
                case 4:
                    Face("AD542E",3,32,12,18,36,7,48,11,54,25,48,35,19,49,7,45);
                    Face(amber,3,32,12,18,36,7,48,11,51,20,17,39,6,38);
                    for(int i=0;i<3;i++)
                        Face(cream,12+i*9,19-i*4,19+i*9,17-i*4,25+i*9,28-i*4);
                    break;
                case 5:
                    Face("CE895A",12,5,44,5,39,16,49,36,44,51,12,51,7,36,17,16);
                    Face(cream,12,5,35,5,32,17,40,38,34,51,12,51,7,36,17,16);
                    Face("A45A39",14,14,41,14,41,19,14,19);
                    Face(amber,16,34,26,25,36,34,26,44);
                    break;
                case 6:
                    Face(amber,5,20,50,14,50,39,25,52,5,44);
                    Face("F9C453",5,20,25,29,25,52,5,44);
                    Face(cream,5,20,28,6,50,14,25,29);
                    Face(amber,18,18,27,11,36,15,26,22);
                    break;
                case 7:
                    Face("D08B4B",6,47,35,6,41,11,12,53);
                    Face("D9EEF2",21,12,29,3,51,12,51,29,42,37,35,23);
                    Face("829BA8",21,12,29,3,51,12,42,25);
                    break;
                case 8:
                    Face("CD8649",12,13,18,8,40,36,34,40);
                    Face(cream,3,13,17,2,23,10,12,21);
                    Face(Ink,9,13,16,7,18,10,12,15);
                    Face("D9EEF2",21,39,39,23,51,36,52,53,33,51);
                    Face("829BA8",21,39,30,31,52,53,33,51);
                    break;
            }
        }
    }
}
