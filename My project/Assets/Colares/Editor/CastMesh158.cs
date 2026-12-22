using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  static Color C158(string value){
   if(!ColorUtility.TryParseHtmlString(value,out var c))throw new InvalidDataException(value);
   return c;
  }
  static Color Skin158(int id)=>C158(id switch{
   0=>"#985E42",1=>"#BE825E",2=>"#AC7050",3=>"#CD8F69",4=>"#875239",6=>"#91583D",7=>"#B47751",_=>"#AA664E"
  });
  static Material cotton158;
  // Edit the persistent Mesh directly. CopySerialized can retain the old native
  // vertex streams while replacing the submesh index count and bind poses.
  static Mesh Prepare158(string label,bool save){
   if(workshop169)return new Mesh{name=label};
   var m=save?AssetDatabase.LoadAssetAtPath<Mesh>(Folder+label+".asset"):null;
   if(m)m.Clear(false);
   else m=new Mesh{name=label};
   return m;
  }
  static Mesh Save158(Mesh mesh){
   if(workshop169)return Store169(mesh);
   if(!EditorUtility.IsPersistent(mesh))AssetDatabase.CreateAsset(mesh,Folder+mesh.name+".asset");
   EditorUtility.SetDirty(mesh);
   return mesh;
  }
  sealed class CastMesh {
   readonly List<Vector3> v=new();
   readonly List<Color32> color=new();
   readonly List<int> triangles=new();
   readonly List<Vector3> normals=new();
   public int Count=>v.Count;
   public void Face(Vector3 a,Vector3 b,Vector3 c,Color ca,Color cb,Color cc,Vector3 na,Vector3 nb,Vector3 nc){
    if(Vector3.Cross(b-a,c-a).sqrMagnitude<1e-19f)return;
    var k=v.Count;
    v.Add(a);v.Add(b);v.Add(c);color.Add(ca);color.Add(cb);color.Add(cc);
    normals.Add(na);normals.Add(nb);normals.Add(nc);
    triangles.Add(k);triangles.Add(k+1);triangles.Add(k+2);
   }
   public void Tri(Color c,Vector3 a,Vector3 b,Vector3 end){
    var n=Vector3.Cross(b-a,end-a);
    if(n.sqrMagnitude<1e-19f)return;
    n/=n.magnitude;
    Face(a,b,end,c,c,c,n,n,n);
   }
   public void Quad(Color c,Vector3 a,Vector3 b,Vector3 d,Vector3 e){
    Tri(c,a,b,d);Tri(c,a,d,e);
   }
   public void Box(Color c,Vector3 center,Vector3 size,Quaternion rotation=default){
    if(rotation.Equals(default(Quaternion)))rotation=Quaternion.identity;
    var x=rotation*Vector3.right*size.x*.5f;var y=rotation*Vector3.up*size.y*.5f;
    var z=rotation*Vector3.forward*size.z*.5f;
    void Sides(Vector3 a,Vector3 b,Vector3 h){
     Quad(c,center-a-b+h,center+a-b+h,center+a+b+h,center-a+b+h);
     Quad(c,center-a-b-h,center-a+b-h,center+a+b-h,center+a-b-h);
    }
    Sides(x,y,z);Sides(y,z,x);Sides(z,x,y);
   }
   public void Rod(Color c,Vector3 a,Vector3 b,float r,float end=-1,int sides=7){
    if(end<0)end=r;
    var up=(b-a).normalized;
    Vector3 x=Vector3.Cross(up,Mathf.Abs(up.y)<.97f?Vector3.up:Vector3.right).normalized;
    Vector3 z=Vector3.Cross(up,x);
    Vector3 P(int j)=>x*Mathf.Cos(j*2*Mathf.PI/sides)+z*Mathf.Sin(j*2*Mathf.PI/sides);
    for(int i=0;i<sides;i++){
     var left=P(i);var right=P(i+1);
     Quad(c,a+left*r,a+right*r,b+right*end,b+left*end);
     Tri(c,a,a+right*r,a+left*r);Tri(c,b,b+left*end,b+right*end);
    }
   }
   public void Ball(Color c,Vector3 center,Vector3 fullSize,int sides=8,int bands=5,Quaternion rotation=default){
    if(rotation.Equals(default(Quaternion)))rotation=Quaternion.identity;
    Vector3 P(int i,int j){
     float a=i*2*Mathf.PI/sides,b=(j/(float)bands-.5f)*Mathf.PI;
     return center+rotation*Vector3.Scale(new Vector3(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Cos(a)*Mathf.Cos(b)),fullSize*.5f);
    }
    for(int i=0;i<sides;i++)for(int j=0;j<bands;j++)Quad(c,P(i,j),P(i+1,j),P(i+1,j+1),P(i,j+1));
   }
   public void Loft(Color c,int sides,params Vector4[] rings){
    Vector3 P(int i,Vector4 ring){
     float a=2*Mathf.PI*i/sides;
     return new(Mathf.Sin(a)*ring.y,ring.x,ring.w+Mathf.Cos(a)*ring.z);
    }
    for(int i=0;i<sides;i++){
     for(int j=1;j<rings.Length;j++)
      Quad(c,P(i,rings[j-1]),P(i+1,rings[j-1]),P(i+1,rings[j]),P(i,rings[j]));
     Tri(c,new(0,rings[0].x,rings[0].w),P(i+1,rings[0]),P(i,rings[0]));
     var top=rings[rings.Length-1];Tri(c,new(0,top.x,top.w),P(i,top),P(i+1,top));
    }
   }
   public void WriteMesh(Mesh mesh){
    if(v.Count>=65535)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
    mesh.SetVertices(v);mesh.SetTriangles(triangles,0);mesh.SetColors(color);mesh.SetNormals(normals);
    mesh.RecalculateBounds();
    mesh.SetUVs(0,v.ConvertAll(p=>new Vector2(p.x+p.z*.61f,p.y+p.z*.36f)));
   }
   public Transform Mount(Transform parent,string label){
    if(v.Count==0||!cotton158||!parent||!label.Contains("158"))throw new InvalidDataException(label);
    bool separate=label.StartsWith("Saia158-")||label.StartsWith("Oficio158-")||parent.name=="Head joint";
    var mesh=Prepare158(label,separate);
    WriteMesh(mesh);
    var mounted=separate?Save158(mesh):mesh;
    return Piece(parent,label,mounted,cotton158,Vector3.zero,Vector3.one);
   }
  }
 }
}
