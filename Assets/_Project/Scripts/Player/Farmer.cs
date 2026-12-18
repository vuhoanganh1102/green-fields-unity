using UnityEngine;
using static GreenFields.Art;

namespace GreenFields
{
    public sealed class Farmer : MonoBehaviour
    {
        [SerializeField] private bool braid;
        readonly Transform[] legs = new Transform[2], arms = new Transform[2];
        Transform body, can;
        float phase;
        Animator animator;
        string state;
        float speed, action;
        bool water;
        internal void Dress(Art a)
        {
            const string skin="F2AB79", hair="512F29", denim="365982", hat="FFCF62";
            string shirt=braid?"EF6050":"41BAA1";
            animator=GetComponent<Animator>();
            body=transform.Find("Hips");
            a.Oval(body,shirt,0,.24f,0,.65f,.68f,.45f);
            a.Oval(body,denim,0,.04f,0,.66f,.45f,.47f);
            a.Part(body,denim,0,.24f,.2f,.36f,.25f,.08f);
            a.Oval(body,skin,0,.85f,0,.81f,.79f,.77f);
            a.Oval(body,hair,0,.94f,-.095f,.89f,.85f,.71f);
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                var side=i==0?"Left":"Right";
                legs[i]=body.Find(side+"UpperLeg");
                a.Round(legs[i],denim,0,-.23f,0,.245f,.47f,.24f);
                a.Oval(legs[i],"683F32",0,-.53f,.045f,.28f,.25f,.39f);
                arms[i]=body.Find("Spine/Chest/"+side+"UpperArm");
                a.Round(arms[i],shirt,0,-.13f,0,.205f,.32f,.21f);
                a.Oval(arms[i],skin,0,-.36f,0,.206f,.27f,.21f);
                a.Oval(body,skin,s*.39f,.80f,0,.13f,.19f,.15f);
                a.Oval(body,"302235",s*.156f,.83f,.355f,.066f,.113f,.04f);
                a.Oval(body,"FF8272",s*.23f,.75f,.302f,.095f,.05f,.05f);
                a.Part(body,denim,s*.153f,.395f,0,.081f,.258f,.407f);
                a.Round(body,hat,s*.15f,.316f,.243f,.055f,.035f,.055f).Rotate(90,0,0);
                if (braid)
                    for (int j=0;j<3;j++) a.Oval(body,hair,s*.36f,.76f-.15f*j,-.24f,.199f,.227f,.215f);
            }
            a.Oval(body,hair,-.14f,1.12f,.23f,.51f,.25f,.32f).Rotate(0,0,14);
            a.Round(body,hat,0,1.204f,0,1.27f,.068f,1.27f);
            a.Round(body,hat,0,1.35f,0,.839f,.28f,.839f);
            a.Round(body,"CC542C",0,1.28f,0,.857f,.09f,.857f);
            can = Group(arms[1],"Bình tưới",0,-.53f,.04f);
            a.Round(can,"57BCCD",0,0,0,.29f,.36f,.29f);
            a.Round(can,"56ADBF",0,-.22f,.02f,.09f,.38f,.09f).Rotate(30,0,0);
            can.gameObject.SetActive(false);
        }
        internal void Pose(float speed,float action,bool water)
        {
            this.speed=speed;
            this.action=action;
            this.water=water;
            string next=action>0?(water?"Water":"Interact"):speed>4?"Run":speed>0?"Walk":"Idle";
            if(state!=next)
            {
                state=next;
                animator.CrossFadeInFixedTime("Base Layer."+state,.1f);
            }
        }
        void LateUpdate()
        {
            if (!body) return;
            phase += Time.deltaTime*speed*3;
            float wave=Mathf.Sin(phase)*Mathf.Min(1,speed)*33;

            body.localPosition=Vector3.up*(.68f+.012f*Mathf.Sin(Time.time*3)+Mathf.Abs(wave)*.0018f);
            body.localRotation=Quaternion.Euler(action*34,0,0);
            can.gameObject.SetActive(action>0 && water);
            for(int i=0;i<2;i++)
            {
                float swing=i==0?wave:-wave;
                legs[i].localRotation=Quaternion.Euler(swing-action*34,0,0);
                arms[i].localRotation=Quaternion.Euler(-swing-action*100,0,(i==0?-1:1)*9);
            }
        }
    }
}
