using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // A separate group of shared, vertex-painted meshes. Never rebake the houses.
  internal static void Bake16(){
   const string path="Assets/Resources/Colares/Varandas16.asset";
   var meshes=new Dictionary<string,Mesh>();
   if(System.IO.File.Exists(path))
    foreach(var item in AssetDatabase.LoadAllAssetsAtPath(path))if(item is Mesh mesh)meshes.Add(mesh.name,mesh);
   void Write(string name,CastMesh model){
    if(!meshes.TryGetValue(name,out var mesh)){
     mesh=new Mesh{name=name};
     if(meshes.Count==0)AssetDatabase.CreateAsset(mesh,path);else AssetDatabase.AddObjectToAsset(mesh,path);
     meshes.Add(name,mesh);
    }else mesh.Clear();
    model.WriteMesh(mesh);EditorUtility.SetDirty(mesh);
   }
   var wood=C158("#77452F");var shade=C158("#493325");var cord=C158("#DAAF70");
   var sand=C158("#D3B685");var rust=C158("#9D4127");
   var colors=new[]{C158("#376C6A"),rust,C158("#466280")};
   for(int style=0;style<3;style++){
    var m=new CastMesh();
    var dye=colors[style];
    // Folded canvas on bamboo stretchers. The drip line clears the stair.
    float span=style==0?1.79f:style==1?1.92f:1.7f;
    Vector3 Rim(float x,float t)=>new(x,3.03f-.52f*t-.105f*Mathf.Sin(Mathf.PI*t)-.034f*Mathf.Sin(Mathf.PI*x*2.1f)*t,-4.93f-t*2.51f);
    for(int i=0;i<16;i++){
     float x=span*(i/8f-1),nx=x+span/8;
     var cloth=Color.Lerp(i%4 is 1 or 2?dye:sand,shade,.04f*(i%3));
     for(int j=0;j<5;j++){
      float t=j*.2f;
      var a=Rim(x,t);var b=Rim(nx,t);var c=Rim(nx,t+.2f);var d=Rim(x,t+.2f);
      m.Quad(cloth,a,b,c,d);m.Quad(cloth*.79f,d,c,b,a);
     }
     var v=Rim(x,1);var w=Rim(nx,1);
     var low=Vector3.down*(style==0?.17f:.124f);
     var edge=(v+w)*.5f+low+Vector3.down*(style==2?.067f:.022f);
     m.Quad(cloth,v,v+low,edge,(v+w)*.5f);m.Quad(cloth,(v+w)*.5f,edge,w+low,w);
     m.Rod(shade,v+low,edge,.009f,-1,4);m.Rod(shade,w+low,edge,.009f,-1,4);
    }
    for(int side=-1;side<=1;side+=2){
     var lip=Rim(span*side,1);
     var root=new Vector3(2.72f*side,2.17f,-5.12f);
     m.Rod(wood,root,lip,.041f,-1,6);
     m.Rod(cord,Rim(side*2.7f,0),lip,.012f,-1,5);
     m.Rod(wood,root,Rim(span*side,0),.045f,-1,6);
     m.Rod(shade,root,new(2.72f*side,2.78f,-5.12f),.056f,-1,6);
     for(int k=0;k<4;k++)m.Rod(cord,Vector3.Lerp(lip,root,.015f+k*.011f),Vector3.Lerp(lip,root,.022f+k*.011f),.052f,-1,7);
    }
    m.Rod(wood,Rim(-span,1),Rim(span,1),.037f,-1,8);
    m.Rod(shade,Rim(-span,0),Rim(span,0),.054f,-1,6);
    Write(style==0?"Varandas16":"Pano"+style,m);
   }
   // The two crosses are tied to the existing pile lines. Open sightline down the pier.
   var jetty=new CastMesh();
   for(int s=-1;s<=1;s+=2){
    for(int q=-1;q<=1;q+=2){
     Vector3 p=new(s*1.375f,0,q*1.51f);
     jetty.Rod(wood,p,p+Vector3.up*2.52f,.066f,-1,7);
     jetty.Rod(wood,p+Vector3.up*1.92f,p+new Vector3(-s*.52f,2.46f,0),.047f,-1,6);
     for(int k=0;k<4;k++)jetty.Rod(cord,p+Vector3.up*(1.07f+k*.032f),p+Vector3.up*(1.099f+k*.032f),.081f,-1,8);
    }
    jetty.Rod(shade,new(-1.52f,2.49f,s*1.51f),new(1.52f,2.49f,s*1.51f),.069f,-1,6);
    jetty.Rod(wood,new(1.375f*s,2.48f,-1.61f),new(1.375f*s,2.48f,1.61f),.052f,-1,6);
    jetty.Rod(wood,new(1.375f*s,2.47f,0),new(1.375f*s,3.1f,0),.061f,-1,7);
    for(int i=0;i<18;i++){
     var at=new Vector3(i*.18f-1.53f,2.81f+.008f*(i%3),s*.85f);
     jetty.Box(Color.Lerp(cord,shade,.33f+.06f*(i%4)),at,new(.181f,.054f,1.926f),Quaternion.Euler(20*s,0,0));
     jetty.Rod(wood,at+new Vector3(.078f,.355f,-s*.88f),at+new Vector3(.078f,-.287f,s*.94f),.021f,-1,5);
    }
   }
   jetty.Rod(shade,new(-1.69f,3.17f,0),new(1.69f,3.17f,0),.084f,-1,7);
   Write("Cais",jetty);

   // Short work seat, woven basket and a clay pot with split leaves.
   for(int style=0;style<3;style++){
    var m=new CastMesh();var paint=colors[style];
    for(int k=-1;k<2;k++)m.Box(k==0?wood:paint,new(k*.121f,.424f,0),new(.114f,.053f,1.04f));
    for(int s=-1;s<2;s+=2){
     m.Box(shade,new(0,.379f,.381f*s),new(.357f,.059f,.068f));
     for(int q=-1;q<2;q+=2)m.Rod(wood,new(.149f*q,.01f,.42f*s),new(.103f*q,.39f,.38f*s),.043f,-1,5);
    }
    m.Rod(shade,new(0,.21f,-.4f),new(0,.21f,.4f),.028f,-1,6);
    Vector3 pot=new(0,.45f,.267f);
    m.Rod(rust,pot,pot+Vector3.up*.223f,.091f,.153f,10);
    m.Rod(wood,pot+Vector3.up*.218f,pot+Vector3.up*.25f,.164f,-1,10);
    m.Rod(shade,pot+Vector3.up*.25f,pot+Vector3.up*.253f,.134f,-1,10);
    for(int i=0;i<13;i++){
     var rot=Quaternion.Euler(0,137*i+style*66,0);
     Vector3 a=pot+Vector3.up*.25f;
     Vector3 b=a+rot*new Vector3(0,.163f+.065f*(i%4),.12f);
     Vector3 c=b+rot*new Vector3(0,.137f-.064f*(i%5),.124f);
     var w=rot*Vector3.right*.072f;
     var green=C158(i%2==0?"#56764B":"#7D8D42");
     m.Quad(green,a,b-w,c,b+w);m.Quad(green*.75f,a,b+w,c,b-w);
     m.Rod(C158("#9C9D57"),a,c,.007f,-1,4);
    }
    Vector3 basket=new(0,.448f,-.211f);
    for(int k=0;k<9;k++)m.Rod(k%2==0?cord:wood,basket+Vector3.up*.024f*k,basket+Vector3.up*.024f*(k+1),.118f+k*.008f,.126f+k*.008f,12);
    m.Rod(shade,basket+Vector3.up*.216f,basket+Vector3.up*.218f,.169f,-1,12);
    for(int i=0;i<12;i++){
     var edge=Quaternion.Euler(0,i*30,0)*Vector3.forward;
     m.Rod(sand,basket+edge*.115f,basket+Vector3.up*.22f+edge*.189f,.009f,-1,4);
    }
    for(int i=0;i<6;i++)m.Ball(style==0?rust:style==1?cord:paint,basket+new Vector3(.058f*(i%3-1),.236f+.015f*(i%2),.043f*(i/3-.5f)),new(.083f,.069f,.075f),7,3);
    Write("Cesto"+style,m);
   }
   // Small lean-to over the stool outside the clinic. Lash it to the porch.
   var clinic=new CastMesh();
   Vector3 Eave(float x,float t)=>new(x,2.63f-.39f*t-.075f*Mathf.Sin(t*Mathf.PI),1.48f-2.46f*t);
   for(int i=0;i<12;i++){
    var color=i%6 is 0 or 5?colors[0]:sand;
    float x=i*.24f-1.44f;
    for(int j=0;j<4;j++){
     float t=j*.25f;
     var a=Eave(x,t);var b=Eave(x+.24f,t);var c=Eave(x+.24f,t+.25f);var d=Eave(x,t+.25f);
     clinic.Quad(color,a,b,c,d);clinic.Quad(color*.67f,d,c,b,a);
    }
   }
   for(int s=-1;s<=1;s+=2){
    var lip=Eave(1.44f*s,1);
    clinic.Rod(wood,Eave(1.44f*s,0),lip,.04f,-1,7);
    clinic.Rod(wood,new(1.44f*s,1.11f,1.1f),lip,.036f,-1,7);
    clinic.Rod(wood,new(1.44f*s,.09f,1.1f),Eave(1.44f*s,0),.045f,-1,7);
   }
   clinic.Rod(wood,Eave(-1.44f,1),Eave(1.44f,1),.044f,-1,8);
   Write("Posto",clinic);
   AssetDatabase.SaveAssets();
   Debug.Log($"RC16 malhas={meshes.Count}");
  }
 }
}
