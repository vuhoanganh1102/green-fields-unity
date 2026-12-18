using UnityEngine;
using static GreenFields.Art;

namespace GreenFields
{
    internal sealed partial class FarmView
    {
        const string Red="C73227", Roof="384354", Iron="59616C", Straw="F1C563", Rubber="272934";

        void Barn()
        {
            var t=Group(land,"Nhà kho",-2.4f,0,10.9f);
            a.Part(t,Red,0,1.46f,0,5.4f,2.92f,2.1f,solid:true);
            a.Part(t,"A32D25",0,3.3f,0,4.55f,.84f,2.1f);
            a.Part(t,Red,0,3.96f,0,3.16f,.53f,2.1f);
            a.Part(t,Red,0,4.39f,0,1.32f,.42f,2.1f);
            for(int i=-8;i<=8;i++)
                a.Part(t,i%3==0?"CE4031":"BA302A",i*.31f,1.45f,-1.065f,.293f,2.9f,.065f);
            foreach(int s in new[]{-1,1})
            {
                a.Part(t,Roof,s*2.37f,3.48f,0,1.85f,.23f,2.71f).Rotate(0,0,-s*54);
                a.Part(t,Roof,s*.95f,4.48f,0,2.2f,.23f,2.71f).Rotate(0,0,-s*21);
                a.Part(t,Cream,s*2.64f,1.46f,-1.11f,.15f,2.92f,.17f);
                a.Part(t,"872B25",s*.65f,1.18f,-1.15f,1.27f,2.36f,.14f);
                a.Part(t,Cream,s*1.32f,1.24f,-1.25f,.13f,2.48f,.1f);
                a.Beam(t,Cream,new Vector3(0,.08f,-1.24f),new Vector3(s*1.26f,2.31f,-1.24f),.1f,.07f);
                a.Part(t,Cream,s*1.98f,1.8f,-1.13f,.87f,.96f,.13f);
                a.Part(t,Roof,s*1.98f,1.8f,-1.21f,.69f,.76f,.06f);
                a.Part(t,Cream,s*1.98f,1.8f,-1.25f,.055f,.76f,.05f);
            }
            a.Part(t,Cream,0,1.2f,-1.26f,.1f,2.4f,.09f);
            a.Part(t,Cream,0,2.45f,-1.23f,3,.16f,.13f);
            a.Part(t,Cream,0,2.92f,-1.12f,5.3f,.12f,.12f);
            a.Part(t,Cream,0,3.63f,-1.1f,1.04f,1.04f,.1f);
            a.Part(t,Roof,0,3.63f,-1.17f,.86f,.86f,.08f);
            for(int i=-2;i<=2;i++) a.Part(t,Iron,0,3.63f+i*.15f,-1.23f,.85f,.065f,.06f);
        }

        void Silo()
        {
            var t=Group(land,"Silo",2.35f,0,10.7f);
            a.Round(t,"DFE5DE",0,2.65f,0,2.42f,5.3f,2.42f);
            var wall=t.gameObject.AddComponent<CapsuleCollider>();
            wall.center=Vector3.up*2.65f;
            wall.radius=1.2f; wall.height=5.3f; t.gameObject.layer=8;
            for(int j=0;j<5;j++) a.Round(t,Iron,0,.18f+j*1.25f,0,2.48f,.085f,2.48f);
            a.Cone(t,"D53C2C",0,5.89f,0,2.8f,1.24f,2.8f);
            foreach(int s in new[]{-1,1}) a.Part(t,Iron,s*.23f,2.68f,-1.25f,.05f,5.29f,.06f);
            for(int i=1;i<=17;i++) a.Part(t,Iron,0,i*.3f,-1.25f,.46f,.046f,.06f);
        }

        void Tractor()
        {
            var t=Group(land,"Máy kéo",-8.8f,0,.45f);
            t.Rotate(0,-29,0);
            a.Part(t,Iron,0,.62f,0,1.34f,.45f,2.95f,solid:true);
            a.Part(t,Red,0,1.12f,-.65f,1.16f,.76f,1.87f,solid:true);
            a.Part(t,"DA4931",0,1.49f,-.65f,1.21f,.12f,1.9f);
            a.Part(t,Rubber,0,1.1f,-1.605f,.93f,.61f,.08f);
            for(int i=-3;i<=3;i++) a.Part(t,Iron,i*.11f,1.07f,-1.66f,.05f,.46f,.05f);
            a.Part(t,Roof,0,.58f,-1.67f,1.68f,.19f,.25f);
            a.Round(t,Iron,-.38f,1.98f,-.69f,.123f,1,.123f);
            a.Round(t,Rubber,-.38f,2.46f,-.69f,.18f,.17f,.18f);
            a.Part(t,Rubber,0,1.22f,.81f,.77f,.17f,.68f);
            a.Part(t,Rubber,0,1.54f,1.1f,.77f,.66f,.14f).Rotate(9,0,0);
            a.Part(t,Cream,0,2.45f,.7f,1.88f,.14f,1.56f);
            foreach(int s in new[]{-1,1})
            {
                a.Part(t,Iron,s*.64f,1.68f,1.15f,.09f,1.53f,.09f);
                a.Part(t,Red,s*.9f,1.61f,.9f,.66f,.12f,1.66f);
                a.Part(t,"FFE89D",s*.49f,1.38f,-1.675f,.23f,.18f,.1f);
                for(int i=0;i<2;i++)
                {
                    float r=i==0?.48f:.75f,z=i==0?-1.02f:.93f;
                    var wheel=Group(t,"Bánh xe",s*.9f,r,z);
                    a.Round(wheel,Rubber,0,0,0,2*r,.48f,2*r).Rotate(0,0,90);
                    a.Round(wheel,Straw,s*.25f,0,0,r,.06f,r).Rotate(0,0,90);
                    a.Round(wheel,Iron,s*.295f,0,0,r*.48f,.06f,r*.48f).Rotate(0,0,90);
                    for(int j=0;j<12;j++)
                    {
                        float angle=j*Mathf.PI/6;
                        a.Part(wheel,"38383C",0,r*Mathf.Cos(angle),r*Mathf.Sin(angle),.51f,.065f,.22f).Rotate(j*30,0,0);
                    }
                }
            }
        }

        void WindPump()
        {
            var t=Group(land,"Bơm gió",-9.2f,0,8.5f);
            t.Rotate(0,-26,0);
            foreach(int s in new[]{-1,1})
            foreach(int k in new[]{-1,1})
                a.Beam(t,Iron,new Vector3(s,0,k),new Vector3(.16f*s,5.7f,.16f*k),.088f,.088f);
            for(int i=1;i<=4;i++)
            {
                float width=1-i*.16f;
                foreach(int s in new[]{-1,1})
                {
                    a.Part(t,Iron,0,i*1.08f,width*s,width*2,.062f,.06f);
                    a.Part(t,Iron,width*s,i*1.08f,0,.06f,.062f,width*2);
                }
            }
            a.Part(t,Iron,0,5.7f,.38f,.12f,.12f,2.1f);
            a.Part(t,Red,0,5.8f,1.46f,.12f,.92f,.68f);
            for(int i=0;i<12;i++)
            {
                float angle=i*Mathf.PI/6;
                a.Part(t,"F1F0DF",.93f*Mathf.Sin(angle),5.7f+.93f*Mathf.Cos(angle),-.57f,.29f,1.39f,.09f).Rotate(0,16,-i*30);
            }
            a.Round(t,Red,0,5.7f,-.64f,.56f,.27f,.56f).Rotate(90,0,0);
        }

        void Orchard()
        {
            foreach(int s in new[]{-1,1})
            {
                var t=Group(land,"Táo",s*9.4f,0,-6.5f);
                a.Part(t,Wood,0,1.34f,0,.44f,2.68f,.42f,solid:true);
                a.Oval(t,"639A39",0,3,0,3.6f,2.96f,3.33f);
                a.Oval(t,"94BE41",s*.8f,3.53f,0,2.29f,2.12f,2.45f);
                for(int i=0;i<11;i++)
                    a.Oval(t,Red,1.46f*Mathf.Sin(i*2.4f),2.52f+i%3*.35f,1.45f*Mathf.Cos(i*2.4f),.31f,.35f,.3f);
                var bale=Group(land,"Rơm",s*6.35f,0,10);
                var collider=bale.gameObject.AddComponent<BoxCollider>();
                collider.center=Vector3.up*.9f;
                collider.size=new Vector3(1.68f,1.8f,1.8f);
                bale.gameObject.layer=8;
                a.Round(bale,Straw,0,.91f,0,1.87f,1.8f,1.87f).Rotate(90,0,0);
                a.Round(bale,"D7A745",0,.91f,-.92f,1.36f,.05f,1.36f).Rotate(90,0,0);
                a.Round(bale,Straw,0,.91f,-.96f,.8f,.05f,.8f).Rotate(90,0,0);
                a.Part(bale,"F2CF72",s*1.92f,.48f,0,1.85f,.96f,1.18f,solid:true);
                for(int i=0;i<2;i++) a.Part(bale,"B07B42",s*(1.48f+i*.88f),.49f,0,.09f,1,1.22f);
            }
        }

        void Scarecrow()
        {
            var t=Group(land,"Bù nhìn",-3.15f,0,5.5f);
            t.Rotate(0,-24,0);
            a.Part(t,Wood,0,1,0,.13f,2,.13f,solid:true);
            a.Part(t,Wood,0,1.45f,0,2.16f,.11f,.11f);
            a.Part(t,"4585A7",0,1.26f,0,.79f,.87f,.41f);
            a.Part(t,"336785",0,.89f,0,.83f,.11f,.44f);
            a.Oval(t,"F6C881",0,1.98f,0,.63f,.68f,.57f);
            a.Round(t,"D59B45",0,2.18f,0,1.09f,.09f,1.09f);
            a.Round(t,"C78939",0,2.34f,0,.66f,.29f,.66f);
            a.Round(t,"9B4C2C",0,2.27f,0,.68f,.1f,.68f);
            a.Part(t,Red,0,1.68f,0,.64f,.15f,.5f);
            foreach(int s in new[]{-1,1})
            {
                a.Part(t,"478AAF",s*.61f,1.44f,0,.53f,.31f,.33f).Rotate(0,0,-s*8);
                a.Part(t,Roof,s*.12f,2,-.258f,.052f,.08f,.034f);
            }
        }

        void Grow(Transform t,float x,float z,int crop,int stage)
        {
            bool ripe=stage==3;
            float height=stage*(crop==1?.4f:crop==2?.17f:.24f);
            string stalk=ripe && crop==0?"D7A638":Leaf;
            a.Part(t,stalk,x,.22f+height/2,z,.05f,height,.05f);
            foreach(int side in new[]{-1,1})
            {
                float y=.22f+height*(side<0?.47f:.69f);
                a.Oval(t,ripe && crop==0?Straw:"80B645",x+side*.108f,y,z,.35f,.085f,crop==2?.29f:.12f).Rotate(0,0,side*33);
            }
            if(!ripe) return;
            if(crop==0)
            {
                a.Oval(t,"FFCB45",x,.31f+height,z,.165f,.44f,.16f);
                a.Cone(t,"FFDC71",x,.57f+height,z,.1f,.21f,.1f);
            }
            else if(crop==1)
            {
                a.Oval(t,"FFC233",x+.092f,.17f+height,z,.17f,.44f,.19f).Rotate(0,0,-19);
                a.Cone(t,Straw,x,.35f+height,z,.1f,.29f,.1f);
            }
            else
                a.Oval(t,"BFD953",x,.21f+height,z,.36f,.21f,.3f);
        }
    }
}
