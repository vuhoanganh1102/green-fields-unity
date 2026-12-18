using UnityEngine;
using System.Collections.Generic;

namespace GreenFields
{
    // Dimensions are full extents, including the height of cylinders.
    internal class Art
    {
        readonly Shader shader;
        readonly Dictionary<string,Material> paints = new Dictionary<string,Material>();
        readonly Mesh oval=Facets("Crown",7,true,(0,-.5f),(.44f,-.26f),(.49f,.15f),(.31f,.39f),(0,.5f));
        readonly Mesh drum=Facets("Drum",12,false,(0,-.5f),(.5f,-.5f),(.5f,.5f),(0,.5f));
        readonly Mesh cap=Facets("Cap",12,false,(0,-.5f),(.5f,-.5f),(0,.5f));

        // Separate vertices per triangle keep hard edges without a custom shader.
        static Mesh Facets(string name,int sides,bool stagger,params (float radius,float height)[] profile)
        {
            var points=new List<Vector3>();
            Vector3 Point(int row,int i)
            {
                var (r,h)=profile[row];
                float angle=2*Mathf.PI*(i+(stagger && row%2==0 ? .5f : 0))/sides;
                return new Vector3(r*Mathf.Cos(angle),h,r*Mathf.Sin(angle));
            }
            for(int row=1;row<profile.Length;row++)
            for(int i=0;i<sides;i++)
            {
                var a=Point(row-1,i);
                var b=Point(row,i);
                var c=Point(row,i+1);
                var d=Point(row-1,i+1);
                if(b!=c) { points.Add(a); points.Add(b); points.Add(c); }
                if(a!=d) { points.Add(a); points.Add(c); points.Add(d); }
            }
            var indices=new int[points.Count];
            for(int i=0;i<indices.Length;i++) indices[i]=i;
            var mesh=new Mesh{name=name};
            mesh.SetVertices(points);
            mesh.triangles=indices;
            mesh.RecalculateNormals();
            return mesh;
        }

        internal Art(Shader lit) => shader = lit;
        internal static Color Tint(string hex)
        {
            ColorUtility.TryParseHtmlString("#"+hex, out var c);
            return c;
        }
        internal Material Paint(string hex)
        {
            if (paints.TryGetValue(hex,out var mat)) return mat;
            mat = new Material(shader) { color=Tint(hex), name=hex, enableInstancing=true };
            mat.SetFloat("_Smoothness",.08f);
            paints.Add(hex,mat);
            return mat;
        }
        internal static Transform Group(Transform parent,string name,float x=0,float y=0,float z=0)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent,false);
            t.localPosition = new Vector3(x,y,z);
            return t;
        }
        internal Transform Part(Transform parent,string color,float x,float y,float z,float w,float h,float d,
                                PrimitiveType shape=PrimitiveType.Cube,bool solid=false)
        {
            GameObject g = GameObject.CreatePrimitive(shape);
            g.name = color;
            g.transform.SetParent(parent,false);
            g.transform.localPosition = new Vector3(x,y,z);
            g.transform.localScale = new Vector3(w,shape == PrimitiveType.Cylinder ? h*.5f : h,d);
            g.GetComponent<Renderer>().sharedMaterial = Paint(color);
            g.GetComponent<Collider>().enabled = solid;
            if (solid) g.layer=8;
            return g.transform;
        }
        Transform Shape(Mesh mesh,Transform t,string c,float x,float y,float z,float w,float h,float d)
        {
            var part=Group(t,mesh.name,x,y,z);
            part.localScale=new Vector3(w,h,d);
            part.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(c);
            return part;
        }
        internal Transform Oval(Transform t,string c,float x,float y,float z,float w,float h,float d)
            => Shape(oval,t,c,x,y,z,w,h,d);
        internal Transform Round(Transform t,string c,float x,float y,float z,float w,float h,float d)
            => Shape(drum,t,c,x,y,z,w,h,d);
        internal Transform Cone(Transform t,string c,float x,float y,float z,float w,float h,float d)
            => Shape(cap,t,c,x,y,z,w,h,d);
        internal void Beam(Transform t,string color,Vector3 from,Vector3 to,float width,float depth)
        {
            var mid=(from+to)*.5f;
            var part=Part(t,color,mid.x,mid.y,mid.z,width,(to-from).magnitude,depth);
            part.localRotation=Quaternion.FromToRotation(Vector3.up,to-from);
        }
        internal void Dispose()
        {
            Object.Destroy(oval); Object.Destroy(drum); Object.Destroy(cap);
            foreach(var m in paints.Values) Object.Destroy(m);
        }
    }
}
