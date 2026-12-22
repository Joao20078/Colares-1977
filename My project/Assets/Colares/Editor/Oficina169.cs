using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class Village151 {
  const string Workshop="Assets/Resources/Colares/Oficina169.asset";
  static bool workshop169;
  static Mesh Store169(Mesh mesh){
   AssetDatabase.AddObjectToAsset(mesh,Workshop);
   return mesh;
  }
  // Run once on copies of the two old armatures. No overrides, scene regeneration or new prefabs.
  public static void Bake169(){
   if(File.Exists(Workshop))throw new IOException("Oficina já exportada. Preserve o recurso anterior.");
   var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Colares/Portrait158.shader");
   var portraits=JsonUtility.FromJson<Portraits158>(File.ReadAllText("Tools/Rostos158.json")).heads;
   var prior=cotton158;
   var people=Object.FindObjectsByType<VillageResident10>();
   try{
    workshop169=true;
    cotton158=new Material(shader){name="Oficina169",enableInstancing=true};
    AssetDatabase.CreateAsset(cotton158,Workshop);
    foreach(int id in new[]{6,7}){
     var person=people.Single(p=>Objectives1201.ResidentIndex(p.residentName)==id);
     var actor=Object.Instantiate(person);
     try{
      var shape=portraits[id==6?3:2];
      var baseColor=Skin158(id==6?3:2);var color=Skin158(id);
      for(int j=0;j<shape.v.Length;j++){
       var p=shape.v[j];
       float jaw=Mathf.InverseLerp(.001f,-.086f,p.y);
       float nose=Mathf.Clamp01((.029f-Mathf.Abs(p.x))*33)*Mathf.InverseLerp(.073f,.113f,p.z);
       p.x*=id==6?1.022f+.044f*jaw:1.012f-.107f*jaw;
       p.z+=nose*(id==6?-.004f:.005f)+jaw*(id==6?.0027f:-.0014f);
       shape.v[j]=p;
       shape.c[j]*=new Color(color.r/baseColor.r,color.g/baseColor.g,color.b/baseColor.b);
      }
      Tailor169.Shoulders(actor,id);
      Costume158(actor,id);Limbs158(actor,id);Stitch158(actor,id);
      Portrait158(actor,id,shape);Hair158(actor,id);
     }finally{Object.DestroyImmediate(actor.gameObject);}
    }
    for(int i=0;i<3;i++)Carpentry169(i);
    AssetDatabase.SaveAssets();
    AssetDatabase.ImportAsset(Workshop,ImportAssetOptions.ForceSynchronousImport);
    var meshes=AssetDatabase.LoadAllAssetsAtPath(Workshop).OfType<Mesh>().ToArray();
    Debug.Log("RC169 oficina "+string.Join(", ",meshes.Select(x=>x.name+" "+x.vertexCount)));
    if(meshes.Length!=31||meshes.Any(m=>m.vertexCount==0))throw new InvalidDataException("Peças incompletas");
   }finally{cotton158=prior;workshop169=false;}
  }

  static void Carpentry169(int style){
   var m=new CastMesh();
   void Save(string key){
    var model=new Mesh{name=key+"-"+style};
    m.WriteMesh(model);Store169(model);m=new CastMesh();
   }
   Color paint=C158(new[]{"#5B887D","#9A5741","#496883"}[style]);
   Color trim=C158(new[]{"#E6BB78","#D5BB90","#C4A264"}[style]);
   Color iron=C158("#44382D"),brass=C158("#C89851"),wood=C158("#855133");
   var x=Vector3.right;var y=Vector3.up;var z=Vector3.forward;
   // Two recessed fields on both faces, each with separately tapered bevels.
   foreach(int side in new[]{-1,1}){
    var normal=z*side;
    Vector3 P(float a,float b,float d)=>new(a,b,side*d);
    for(int i=0;i<9;i++){
     float at=.155f+.155f*i;
     var color=Dye158(paint,.67f+.041f*((i*13+style)%7));
     m.Box(color,P(at,1.081f,.074f),new(.152f,2.094f,.023f));
     for(int k=0;k<2;k++){
      var a=P(at+Mathf.Sin(16*i+37*k)*.058f,.14f+Mathf.Repeat(i*1.41f+.87f*k,1.56f),.086f);
      m.Tri(Dye158(color,1.28f),a,a+y*.281f+x*.009f,a+x*.012f);
     }
    }
    foreach(float a in new[]{.152f,1.397f})m.Box(paint,P(a,1.08f,.092f),new(.151f,2.104f,.036f));
    foreach(float h in new[]{.113f,1.014f,2.046f})m.Box(paint,P(.775f,h,.092f),new(1.12f,.145f,.042f));
    foreach(float h in new[]{.561f,1.528f}){
     float top=h>1?.417f:.349f;
     void Edge(float w,float r,float d,int s,out Vector3 a,out Vector3 b){
      a=P(.775f-w,h+r*s,d);b=P(.775f+w,h+r*s,d);
     }
     foreach(int s in new[]{-1,1}){
      Edge(.545f,top,.115f,s,out var a,out var b);
      Edge(.501f,top-.043f,.087f,s,out var c,out var d);
      m.Quad(Dye158(trim,s<0?.87f:.62f),a,b,d,c);
      Edge(.545f,top,.115f,-s,out var e,out var f);
      Edge(.501f,top-.043f,.087f,-s,out var g,out var j);
      if(s<0)m.Quad(Dye158(trim,.72f),a,e,g,c);
      else m.Quad(Dye158(trim,.81f),b,f,j,d);
     }
     if(style==1){
      for(int i=0;i<3;i++)m.Box(paint,P(.464f+i*.311f,h,.095f),new(.258f,2*top-.16f,.024f));
     }else if(style==2&&h>1){
      for(int i=0;i<7;i++)m.Box(Dye158(paint,1.14f),P(.775f,h-.274f+.091f*i,.099f),new(.971f,.097f,.022f),Quaternion.Euler(-24*side,0,0));
     }else{
      for(int i=0;i<2;i++){
       var c=P(.775f,h,.091f+.005f*i);
       m.Quad(i==0?trim:paint,c-x*(.349f-.058f*i),c+y*(.225f-.044f*i),c+x*(.349f-.058f*i),c-y*(.225f-.044f*i));
      }
     }
    }
    foreach(float h in new[]{.243f,1.93f}){
     m.Box(iron,P(.18f,h,.122f),new(.272f,.065f,.022f));
     m.Rod(iron,P(.072f,h-.092f,.129f),P(.072f,h+.092f,.129f),.023f);
     foreach(float a in new[]{.128f,.269f})m.Ball(brass,P(a,h,.137f),new(.018f,.018f,.009f),5,3);
    }
    m.Box(iron,P(1.397f,1.004f,.119f),new(.092f,.209f,.025f));
    var grip=P(1.398f,1.048f,.191f);
    m.Rod(brass,grip-normal*.064f,grip,.037f,.019f);
    m.Rod(brass,grip,grip-x*.148f,.019f,.014f);
    m.Ball(wood,grip-x*.134f,new(.107f,.04f,.037f));
    m.Ball(brass,P(1.398f,.959f,.14f),new(.022f,.031f,.013f));
   }
   Save("Folha");
   m.Box(wood,new(0,0,-.055f),new(1.65f,.068f,.32f),Quaternion.Euler(-5,0,0));
   m.Box(trim,new(0,1.452f,-.056f),new(1.68f,.093f,.23f));
   for(int s=-1;s<=1;s+=2){
    float a=s*.652f;
    m.Box(paint,new(a,.734f,-.081f),new(.102f,1.422f,.108f));
    m.Box(trim,new(a,.761f,-.14f),new(.021f,1.372f,.014f));
    m.Rod(wood,new(a,-.246f,.021f),new(a,-.025f,-.177f),.037f,.046f,5);
    m.Ball(trim,new(a,1.372f,-.153f),new(.067f,.067f,.033f),6,4);
   }
   Save("Peitoril");
   // Pierced timber lace below the veranda roof. Keep the centre clear.
   m.Box(paint,new(0,3.104f,-5.094f),new(6.574f,.088f,.094f));
   for(int i=-10;i<=10;i++){
    float u=i*.304f;
    float drop=style==1?.094f+.078f*Mathf.Abs(i%2):.137f+.076f*Mathf.Cos(i*1.0472f);
    var a=new Vector3(u,3.087f,-5.14f);var tip=a-y*drop;
    foreach(int s in new[]{-1,1}){
     var b=a+x*(.148f*s);var c=tip+x*(.036f*s);
     m.Tri(trim,b,b-x*.084f*s,c);
     m.Rod(trim,b,c,.018f,.011f,4);
    }
    m.Ball(style==2?trim:paint,tip,new(.087f,.087f,.045f),6,3);
   }
   Save("Beiral");
   // A towel folded over the rail, with a woven border, sag and knotted fringe.
   var cloth=C158(new[]{"#A94A32","#426F72","#CF9E4F"}[style]);
   var linen=C158("#E7D1A1");
   Vector3 Fold(int i,int j){
    float u=i/16f-.5f;
    return new Vector3(u*.736f,(j==0?-.261f:j<3?.064f:-.015f-(j-3)*.057f)+.027f*u+.012f*Mathf.Cos(i*.78f),
     (j<2?.094f:-.112f)-.026f*Mathf.Sin(i*1.73f));
   }
   for(int i=0;i<16;i++){
    for(int j=0;j<11;j++){
     var c=(j==8||j==10||i==1||i==14)?linen:Dye158(cloth,.9f+.09f*Mathf.Cos(i*1.73f));
     m.Quad(c,Fold(i,j),Fold(i+1,j),Fold(i+1,j+1),Fold(i,j+1));
    }
    var end=Fold(i,11);
    m.Rod(linen,end,end-y*(.045f+.019f*(i%2)),.006f,.003f,4);
   }
   Save("Pano");
   // Rounded aprons and pegged stretchers sit inside the existing table footprint.
   // Keep the work surface completely free for the radio, documents and pottery.
   foreach(int s in new[]{-1,1}){
    m.Box(wood,new(0,.657f,s*.32f),new(1.205f,.126f,.043f));
    m.Box(wood,new(s*.62f,.661f,0),new(.053f,.121f,.60f));
    m.Rod(wood,new(s*.62f,.216f,-.32f),new(s*.62f,.216f,.32f),.036f,.036f,8);
    m.Box(Dye158(wood,1.17f),new(0,.587f,s*.324f),new(1.17f,.022f,.059f));
    for(int j=-1;j<=1;j++){
     float u=j*.366f;
     m.Box(Dye158(paint,.8f),new(u,.648f,s*.354f),new(.337f,.104f,.026f));
     m.Box(paint,new(u,.648f,s*.37f),new(.287f,.08f,.019f));
     m.Rod(iron,new(u,.65f,s*.372f),new(u,.65f,s*.397f),.014f);
     m.Ball(brass,new(u,.65f,s*.40f),new(.052f,.04f,.036f),7,4);
    }
   }
   m.Rod(wood,new(-.62f,.213f,0),new(.62f,.213f,0),.031f,.031f,7);
   Save("Mesa");
   // Hand-whittled caps, a painted band and several turns of sisal on each fence post.
   float high=.86f+style*.11f;
   for(int i=0;i<4;i++){
    var origin=x*(i*1.06f-1.59f)+y*high;
    m.Rod(paint,origin+y*.075f,origin+y*.226f,.082f,.075f,7);
    m.Rod(Dye158(wood,1.35f),origin+y*.226f,origin+y*.303f,.09f,.019f,7);
    m.Rod(trim,origin+y*.105f,origin+y*.13f,.085f,.085f,7);
    var knot=origin+y*(.686f-high);
    for(int j=0;j<18;j++){
     Vector3 Coil(int k)=>knot+Quaternion.Euler(0,k*60,0)*z*.091f+y*(.0038f*k-.035f);
     m.Rod(Dye158(trim,.72f),Coil(j),Coil(j+1),.011f,-1,4);
    }
   }
   Save("Mourões");
  }
 }
}
