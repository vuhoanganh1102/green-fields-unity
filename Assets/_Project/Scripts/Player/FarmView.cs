using System.Collections.Generic;
using UnityEngine;
using GreenFields.Core;
using static GreenFields.Art;

namespace GreenFields
{
    internal sealed partial class FarmView
    {
        internal sealed class Spot
        {
            internal string name, state;
            internal Transform root, model, glow;
            internal int index;
            internal long end;
            internal int duration;
            internal Vector3 Position => root.position;
        }
        readonly Transform land;
        readonly Art a;
        readonly Farm farm;
        readonly Transform[] visitors=new Transform[2];
        internal readonly List<Spot> spots=new List<Spot>();
        internal readonly Transform[] previews=new Transform[2];
        internal PlayerMotor Motor { get; private set; }
        internal Camera Cam { get; }
        internal Spot Target { get; private set; }
        const string Wood="A05936", Cream="FFF1C4", Leaf="469453";
        internal FarmView(FarmConfig config,Farm f,bool select)
        {
            a=new Art(config.Shader);
            farm=f;
            land=Group(null,"Đồng Xanh");
            Cam=Group(land,"Camera").gameObject.AddComponent<Camera>();
            Cam.tag="MainCamera";
            Cam.gameObject.AddComponent<AudioListener>();
            Cam.clearFlags=CameraClearFlags.SolidColor;
            Cam.backgroundColor=Tint("94D9FF");
            Cam.fieldOfView=45;
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=Tint("878595");
            RenderSettings.fog=true;
            RenderSettings.fogColor=Cam.backgroundColor;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogStartDistance=25;
            RenderSettings.fogEndDistance=56;
            var sun=Group(land,"Sun").gameObject.AddComponent<Light>();
            sun.type=LightType.Directional;
            sun.color=Tint("FFF2D8");
            sun.intensity=.69f;
            sun.shadows=LightShadows.Soft;
            sun.transform.rotation=Quaternion.Euler(48,-35,0);
            Scenery();
            if(select)
            {
                Cam.transform.SetPositionAndRotation(new Vector3(0,2.1f,-8),Quaternion.Euler(9,0,0));
                for(int i=0;i<2;i++)
                {
                    float x=(2*i-1)*1.46f;
                    a.Round(land,Wood,x,.1f,0,2.3f,.36f,2.3f);
                    a.Round(land,"ABD955",x,.3f,0,2.33f,.13f,2.33f);
                    previews[i]=Spawn(config,i,x,.36f,0).transform;
                }
                return;
            }
            Yard();
            Station("Hạt giống",-5,-3,"338B82");
            Station("Thùng bán",5,-3,"E39A35");
            Station("Lò bánh mì",-6,3,"C35036");
            Station("Máy xay",-6,7,"418B9E");
            Station("Xe tải",6,7,"C24734");
            Station("Khách",0,-10,"844780");
            Refresh();
            if(f==null)
            {
                Cam.transform.SetPositionAndRotation(new Vector3(7,6,-9),Quaternion.Euler(25,-33,0));
                return;
            }
            var player=Group(land,"Player",-.9f,.05f,-4);
            player.tag="Player";
            var avatar=Spawn(config,f.S.characterId=="male"?0:1,0,0,0,player);
            Motor=player.gameObject.AddComponent<PlayerMotor>();
            Motor.Init(Cam,avatar);
        }
        Farmer Spawn(FarmConfig cfg,int i,float x,float y,float z,Transform parent=null)
        {
            var avatar=Object.Instantiate(cfg.Farmers[i],parent??land).GetComponent<Farmer>();
            avatar.transform.localPosition=new Vector3(x,y,z);
            avatar.Dress(a);
            return avatar;
        }
        void Scenery()
        {
            a.Part(land,"A5BF75",0,-.18f,0,80,.36f,80,solid:true);
            a.Part(land,"DCC08D",0,.01f,-3,21,.02f,2);
            a.Part(land,"DCC08D",0,.01f,-6.5f,2,.02f,7);
            foreach(int s in new[]{-1,1})
            {
                a.Part(land,"DCC08D",s*4,.01f,2,1.5f,.02f,10);
                for(int side=0;side<2;side++)
                {
                    var fence=Group(land,"Fence");
                    fence.Rotate(0,side*90,0);
                    for(int j=-12;j<=12;j+=2)
                        a.Part(fence,Wood,j,.55f,s*12,.24f,1.1f,.24f);
                    foreach(float h in new[]{.32f,.78f})
                        a.Part(fence,"EDD4A2",0,h,s*12,24,.18f,.12f,solid:true);
                }
            }
            var rand=new System.Random(52);
            for(int i=0;i<52;i++)
            {
                float angle=i*2.4f;
                float x=Mathf.Sin(angle),z=Mathf.Cos(angle);
                float r=14+rand.Next(8);
                if(i%4==0) a.Oval(land,"64B87E",x*30,0,z*30,24,rand.Next(10,20),23);
                var t=Group(land,"Tree",x*r,0,z*r);
                t.Rotate(0,i*83,0);
                a.Round(t,Wood,0,1,0,.54f,3,.54f);
                a.Oval(t,i%2==0?"599E46":Leaf,0,2.8f,0,3.6f,3.7f,3.4f);
                a.Oval(t,"84BC45",.57f,3.76f,0,2.65f,2.63f,2.7f);
                if(i%5==0) a.Oval(land,"FFFEEC",x*28,8+i%4,z*28,10,3,5);
            }
            for(int j=0;j<80;j++)
            {
                float x=(j%2==0?1:-1)*(7.4f+(float)rand.NextDouble()*4);
                float z=(float)rand.NextDouble()*22-11;
                if(Mathf.Abs(z)<4 || x>0 && z>0 || x<0 && z>6) continue;
                a.Oval(land,Leaf,x,.1f,z,.48f,.41f,.41f);
                a.Oval(land,j%3==0?"FF9148":Cream,x,.34f,z,.24f,.21f,.2f);
            }
        }
        void Yard()
        {
            Barn();
            Silo();
            Tractor();
            WindPump();
            Orchard();
            Scarecrow();
            var coop=Group(land,"Chuồng gà",8.6f,0,3);
            a.Part(coop,"C53D2D",0,1,0,2.9f,2,3.8f,solid:true);
            a.Part(coop,Cream,-1.46f,.8f,0,.1f,1.6f,1.4f);
            a.Part(coop,"5F3632",-1.52f,.7f,0,.1f,1.4f,1.1f);
            foreach(int side in new[]{-1,1})
            {
                a.Part(coop,"385667",side*.84f,2.38f,0,2.13f,.19f,4.4f).Rotate(0,0,-side*30);
                a.Part(coop,Cream,-1.43f,1,side*1.84f,.21f,2,.21f);
                a.Part(coop,Cream,0,1,side*1.92f,1.12f,1.12f,.06f);
                a.Part(coop,"75BABC",0,1,side*1.97f,.93f,.93f,.05f);
                a.Part(coop,Cream,0,1,side*2,.075f,1,.08f);
            }
            a.Part(coop,Wood,-1.91f,.21f,0,1.24f,.1f,.78f).Rotate(0,0,20);
            for(int i=0;i<5;i++) a.Part(coop,"D79654",-2.4f+i*.23f,.09f+i*.084f,0,.07f,.05f,.78f);
            var truck=Group(land,"Xe giao hàng",8.8f,0,7);
            a.Part(truck,"2D6568",0,.69f,0,1.8f,.63f,3.66f,solid:true);
            a.Part(truck,"51A8AC",0,1.3f,-1,1.75f,1.3f,1.49f,solid:true);
            a.Part(truck,"C7EEEB",0,1.59f,-1,1.79f,.58f,1.54f);
            a.Part(truck,Cream,0,1.98f,-1,1.95f,.16f,1.7f);
            for(int j=0;j<3;j++) a.Part(truck,Wood,0,1.05f+j*.2f,.77f,1.79f,.165f,2);
            foreach(int side in new[]{-1,1})
            {
                a.Part(truck,"FFDD71",side*.62f,.84f,-1.86f,.29f,.24f,.1f);
                foreach(int end in new[]{-1,1})
                {
                    a.Round(truck,"2B333A",side*.9f,.405f,end*1.2f,.81f,.29f,.81f).Rotate(0,0,90);
                    a.Round(truck,Cream,side*1.06f,.405f,end*1.2f,.39f,.05f,.39f).Rotate(0,0,90);
                }
            }
            for(int i=0;i<visitors.Length;i++)
            {
                var v=visitors[i]=Group(land,"Khách",i*1.2f-.6f,0,-10.27f);
                a.Oval(v,i==0?"8669BB":"F28333",0,1.21f,0,.71f,.9f,.61f);
                a.Oval(v,"DB935E",0,1.78f,0,.69f,.71f,.69f);
                a.Oval(v,"553332",0,2.01f,-.07f,.74f,.36f,.69f);
                for(int s=-1;s<=1;s+=2) a.Oval(v,"452831",s*.13f,1.78f,.33f,.055f,.09f,.055f);
            }
        }

        Spot Add(string name,int index,float x,float z,float size)
        {
            var t=Group(land,name,x,0,z);
            var s=new Spot {name=name,index=index,root=t};
            s.glow=a.Part(t,"FFE64E",0,.056f,0,size,.07f,size);
            s.glow.gameObject.SetActive(false);
            spots.Add(s);
            return s;
        }
        void Station(string name,float x,float z,string color)
        {
            var t=Add(name,0,x,z,2.4f).root;
            t.Rotate(0,x<0?90:x>0?-90:0,0);
            a.Part(t,Wood,0,.51f,0,2,1,1.2f,solid:true);
            for(int i=-2;i<=2;i++) a.Part(t,"D38B51",i*.39f,.54f,.61f,.35f,.85f,.08f);
            a.Part(t,Cream,0,1,0,2.2f,.14f,1.35f);
            if(name=="Thùng bán")
            {
                for(int j=-2;j<=2;j++) a.Oval(t,color,j*.34f,1.14f,0,.45f,.4f,.46f);
                return;
            }
            for(int s=-1;s<=1;s+=2)
            {
                a.Part(t,Wood,s*.88f,1.6f,0,.14f,1.23f,.14f);
                a.Part(t,color,0,2.35f,s*.48f,2.69f,.18f,1.18f).Rotate(s*24,0,0);
                a.Part(t,Cream,0,2.08f,s*.99f,2.72f,.15f,.12f);
            }
            if(name=="Máy xay")
                for(int k=0;k<4;k++) a.Part(t,Cream,0,2.65f,1.05f,.25f,2.1f,.12f).Rotate(0,0,k*45);
            if(name=="Lò bánh mì")
                a.Part(t,"984E38",.72f,2.67f,0,.42f,1.16f,.44f);
            if(name=="Khách" || name=="Xe tải")
                a.Part(t,Cream,0,1.59f,0,1.59f,.93f,.13f);
            else for(int i=-1;i<=1;i++) a.Oval(t,i==0?"FFA532":"E2BC52",i*.44f,1.2f,.3f,.46f,.4f,.53f);
        }

        internal void Refresh()
        {
            for(int i=0;i<visitors.Length;i++) visitors[i].gameObject.SetActive(farm!=null && i<farm.S.buyers.Count);
            int n=0;
            for(int i=0;i<(farm?.S.plots.Count??6);i++)
            {
                if(6+n>=spots.Count || spots[6+n].name!="Đất")
                {
                    var added=Add("Đất",i,(i%3-1)*2,i/3*2,1.99f);
                    a.Part(added.root,"985A38",0,.09f,0,1.82f,.18f,1.82f);
                    spots.Remove(added);
                    spots.Insert(6+n,added);
                }
                var s=spots[6+n++];
                var p=farm?.S.plots[i];
                int stage=p==null?3:p.crop<0?0:p.ready==0?1:p.ready>farm.Now?2:3;
                string state=$"{p?.obstacle}/{p?.crop}/{stage}";
                if(s.state==state) continue;
                s.state=state;
                s.end=p?.ready??0;
                s.duration=p?.duration??1;
                if(s.model) Object.Destroy(s.model.gameObject);
                var t=s.model=Group(s.root,"Crop");
                if (p?.obstacle==7) a.Round(t,Wood,0,.5f,0,1,.8f,1);
                else if(p?.obstacle==8) a.Oval(t,"899394",0,.45f,0,1.31f,1.14f,1.03f);
                else for(int j=-1;j<=1;j++)
                {
                    a.Part(t,stage>=2?"70412B":"B67449",j*.55f,.19f,0,.42f,.09f,1.6f);
                    for(int k=-1;k<=1;k++)
                    {
                        float x=j*.51f,z=k*.5f;
                        if(p?.obstacle==-1) a.Oval(t,Leaf,x,.42f,z,.69f,.75f,.71f);
                        else if(stage>0)
                        {
                            Grow(t,x,z,p?.crop??(i%3),stage);
                        }
                    }
                }
            }
            for(int i=0;i<(farm?.S.hens.Count??1);i++)
            {
                if(6+n+i>=spots.Count)
                {
                    var t=Add("Gà",i,6,1+i*1.9f,1.74f).root;
                    a.Round(t,"E1B355",0,.06f,0,1.56f,.14f,1.56f);
                    a.Oval(t,Cream,0,.53f,0,.84f,.8f,.72f);
                    a.Oval(t,Cream,-.31f,.88f,0,.53f,.54f,.54f);
                    a.Oval(t,"DA3D29",-.32f,1.14f,0,.29f,.21f,.12f);
                    a.Part(t,"FF9E25",-.6f,.87f,0,.23f,.12f,.13f);
                    foreach(int sign in new[]{-1,1}) a.Oval(t,"462B24",-.41f,.92f,.24f*sign,.08f,.08f,.08f);
                }
                spots[6+n+i].end=farm?.S.hens[i]??0;
                spots[6+n+i].duration=farm?.B.seconds[3]??1;
            }
            if(farm==null) return;
            foreach(var s in spots)
            {
                if(s.name!="Máy xay" && s.name!="Lò bánh mì") continue;
                var q=s.name=="Máy xay"?farm.S.mill:farm.S.oven;
                s.end=q.Count>0?q[0].ready:0;
                s.duration=q.Count>0?farm.B.seconds[q[0].product]:1;
            }
        }

        internal float Distance(Spot s) => Vector3.Distance(Motor.transform.position,s.Position);
        internal Spot PointedPlot(Vector2 pointer)
        {
            var ray=Cam.ScreenPointToRay(pointer);
            var soil=new Plane(Vector3.up,Vector3.up*.18f);
            if(!soil.Raycast(ray,out float distance)) return null;
            var hit=ray.GetPoint(distance);
            foreach(var spot in spots)
            {
                if(spot.name!="Đất") continue;
                var offset=hit-spot.Position;
                if(Mathf.Abs(offset.x)<=.91f && Mathf.Abs(offset.z)<=.91f) return spot;
            }
            return null;
        }
        internal void Aim(Spot pointed)
        {
            Spot best=null;
            float min=float.MaxValue;
            foreach(var s in spots)
            {
                var delta=s.Position-Motor.transform.position;
                float dot=Vector3.Dot(Motor.transform.forward,delta.normalized);
                float score=delta.magnitude-dot*.45f;
                if(delta.magnitude>2 || (dot<-.25f && delta.magnitude>.8f) || score>=min) continue;
                min=score;
                best=s;
            }
            if(pointed!=null) best=Distance(pointed)<=2?pointed:null;
            if(Target==best) return;
            if(Target!=null) Target.glow.gameObject.SetActive(false);
            Target=best;
            if(best!=null) best.glow.gameObject.SetActive(true);
        }
        internal void Close()
        {
            if(land)
            {
                land.gameObject.SetActive(false);
                Object.Destroy(land.gameObject);
            }
            a.Dispose();
        }
    }
}
