using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Author in metres. One washable set of cloth silhouettes and three porch arrangements.
  static CastMesh Laundry159(int index){
   var m=new CastMesh();
   int style=index%4;
   var dye=C158(new[]{"#A24833","#325378","#D6AB60","#538779","#B2B895","#64453B","#E2D1B7","#8B4644"}[index]);
   var piping=C158(index==6?"#33515C":"#E8CC93");
   float length=new[]{.56f,.74f,.69f,.795f}[style];
   Vector3 Cloth(float t,float v){
    float half=style==0?Mathf.Lerp(.26f,.176f,Mathf.SmoothStep(0,1,Mathf.Clamp01((v-.16f)*7))):
      style==1?.19f:style==2?.217f:.151f+.079f*v;
    float crease=.014f*Mathf.Sin(10*t+v+index)+.008f*Mathf.Cos(6*t-v*3);
    float neck=style==0?.07f*Mathf.Max(0,1-3*Mathf.Abs(t))*(1-v):0;
    return new(t*half+v*.014f*Mathf.Sin(index+2*v),-length*v-neck-v*v*crease-.01f*(1-t*t),
     crease+v*.062f*Mathf.Sin(index*4+v)+v*v*.018f);
   }
   for(int i=0;i<12;i++)for(int j=0;j<12;j++){
    if(style==1&&j>3&&(i==5||i==6))continue;
    if(style==0&&j>3&&(i==0||i==11))continue;
    float t=i/6f-1,v=j/12f;
    bool trim=style==2?j==1||j==10||j==8:style==1?j==0||j==11:style==3?j==10||i%3==1&&j==8:j==1&&index==4||j==11;
    Color c=Dye158(trim?piping:dye,.92f+.08f*Mathf.Cos(i*1.56f+v+index));
    m.Quad(c,Cloth(t,v),Cloth(t+1/6f,v),Cloth(t+1/6f,v+1/12f),Cloth(t,v+1/12f));
   }
   foreach(int side in new[]{-1,1}){
    var clip=Cloth(side*.74f,0);
    m.Box(C158("#9A693F"),clip+Vector3.up*.016f,new(.022f,.088f,.047f),Quaternion.Euler(0,0,side*10));
    if(style==0)m.Quad(piping,Cloth(0,.11f),Cloth(side*.36f,0),Cloth(side*.36f,.115f),Cloth(side*.13f,.208f));
   }
   return m;
  }
  static CastMesh Porch159(int mode){
   var m=new CastMesh();var wood=C158("#744326");var oak=C158("#AB7946");var straw=C158("#CE9E5C");
   var iron=C158("#3D3D37");var rim=C158("#2F5868");var enamel=C158("#D5CDB1");
   void Hoop(Vector3 center,float r,float thick,Color color){
    Vector3 P(int i)=>center+Quaternion.Euler(0,i*22.5f,0)*Vector3.forward*r;
    for(int i=0;i<16;i++)m.Rod(color,P(i),P(i+1),thick,-1,4);
   }
   if(mode==0){
    // Conical matapi trap. Cane laths tied at three heights, with a recessed mouth.
    var p=new Vector3(-.26f,0,0);
    for(int j=0;j<20;j++){
     var axis=Quaternion.Euler(0,j*18,0)*Vector3.forward;
     m.Rod(j%3==0?oak:straw,p+axis*.183f,p+axis*.137f+Vector3.up*.626f,.013f,.009f,4);
     m.Rod(wood,p+axis*.136f+Vector3.up*.626f,p+axis*.052f+Vector3.up*.457f,.009f,.005f,4);
    }
    for(int i=0;i<3;i++)Hoop(p+Vector3.up*(.045f+.273f*i),.19f-.021f*i,.014f,wood);
    for(int i=0;i<5;i++)Hoop(new Vector3(.174f,i*.025f+.016f,.016f),.164f-.003f*i,.014f,i%2==0?straw:oak);
    // Cork floats, a green hand net and a paddle laid against the rail.
    m.Rod(wood,new(.326f,0,-.155f),new(.553f,1.42f,-.343f),.021f,.017f);
    m.Box(oak,new(.367f,.231f,-.178f),new(.141f,.42f,.04f),Quaternion.Euler(-8,0,-9));
    m.Rod(oak,new(.493f,1.42f,-.343f),new(.613f,1.42f,-.343f),.026f);
    for(int i=0;i<8;i++){
     float x=i*.091f-.341f;
     float y=.572f-.113f*Mathf.Sin(i*.449f);
     var a=new Vector3(x,y,-.405f);
     m.Ball(straw,a,new(.08f,.056f,.056f),6,3);
     m.Rod(rim,a,a+new Vector3(.12f,-.39f,.066f),.005f,-1,4);
     m.Rod(rim,a,a+new Vector3(-.12f,-.39f,.066f),.005f,-1,4);
    }
    return m;
   }
   for(int s=-1;s<=1;s+=2){
    for(int z=-1;z<=1;z+=2)m.Rod(wood,new(.457f*s,0,z*.196f),new(.42f*s,.538f,z*.157f),.033f,.047f);
    m.Box(oak,new(.439f*s,.163f,0),new(.048f,.064f,.39f));
   }
   m.Box(wood,new(0,.172f,0),new(.9f,.065f,.047f));
   for(int j=-1;j<=1;j++)m.Box(j==0?wood:oak,new(0,.535f,.157f*j),new(1.06f,.053f,.151f));
   if(mode==1){
    // Enameled coffee pot, spout, handle, two cups and a cloth runner.
    m.Box(rim,new(-.07f,.565f,0),new(.43f,.008f,.469f));
    m.Box(rim,new(-.07f,.446f,-.239f),new(.43f,.24f,.009f));
    m.Box(enamel,new(-.07f,.365f,-.245f),new(.432f,.013f,.009f));
    var p=new Vector3(-.205f,.572f,.013f);
    m.Rod(enamel,p,p+Vector3.up*.238f,.12f,.087f,12);
    m.Rod(rim,p+Vector3.up*.237f,p+Vector3.up*.267f,.098f,.044f,12);
    m.Ball(iron,p+Vector3.up*.277f,Vector3.one*.04f);
    m.Rod(enamel,p+new Vector3(.076f,.087f,0),p+new Vector3(.178f,.213f,0),.046f,.021f);
    for(int i=0;i<7;i++){
     Vector3 Handle(int n)=>p+new Vector3(-.082f-.105f*Mathf.Sin(n*Mathf.PI/7),.139f+.072f*Mathf.Cos(n*Mathf.PI/7),0);
     m.Rod(iron,Handle(i),Handle(i+1),.012f);
    }
    for(int i=0;i<2;i++){
     var a=new Vector3(.17f+i*.165f,.566f,.083f-i*.173f);
     m.Rod(enamel,a,a+Vector3.up*.103f,.049f,.06f,10);
     Hoop(a+Vector3.up*.101f,.058f,.007f,rim);
     m.Rod(wood,a+Vector3.up*.103f,a+Vector3.up*.105f,.052f);
    }
   }else{
    var p=new Vector3(.135f,.582f,0);
    m.Rod(straw,p,p+Vector3.up*.16f,.158f,.235f,14);
    for(int i=0;i<3;i++)Hoop(p+Vector3.up*(i*.065f+.017f),.171f+.031f*i,.014f,oak);
    for(int i=0;i<10;i++){
     var a=p+Quaternion.Euler(0,137*i,0)*Vector3.forward*(i<7?.154f:.063f)+Vector3.up*(i<7?.182f:.239f);
     m.Ball(i%3==2?C158("#BEC265"):C158("#DA862D"),a,Vector3.one*.112f,7,4);
     m.Rod(wood,a,a+new Vector3(.015f,.079f,0),.007f);
    }
    var jar=new Vector3(-.291f,.562f,0);
    m.Ball(C158("#B15C37"),jar+Vector3.up*.176f,new(.306f,.364f,.306f),11,7);
    m.Rod(wood,jar+Vector3.up*.315f,jar+Vector3.up*.403f,.085f,.065f,10);
    Hoop(jar+Vector3.up*.404f,.065f,.014f,oak);
   }
   return m;
  }
  static CastMesh Lantern159(){
   var m=new CastMesh();var tin=C158("#44362B");var gold=C158("#BA8348");
   m.Loft(tin,12,new(-.179f,.112f,.112f,0),new(-.12f,.098f,.098f,0),new(-.087f,.065f,.065f,0));
   m.Loft(gold,12,new(.08f,.092f,.092f,0),new(.117f,.059f,.059f,0),new(.146f,.043f,.043f,0));
   foreach(int s in new[]{-1,1}){
    m.Rod(tin,new(s*.087f,-.136f,0),new(s*.084f,.119f,0),.013f);
    m.Rod(gold,new(s*.079f,.114f,0),new(0,.24f,0),.007f);
   }
   m.Rod(tin,new(0,.226f,0),new(0,.89f,0),.008f);
   return m;
  }
  static CastMesh Record159(){
   var m=new CastMesh();var ink=C158("#5C493E");
   m.Box(C158("#AC7340"),Vector3.zero,new(.333f,.02f,.222f));
   m.Box(C158("#E8CC94"),new(0,.012f,0),new(.314f,.009f,.214f));
   for(int k=0;k<7;k++)m.Box(ink,new(.058f,.018f,.071f-.02f*k),new(.11f-.024f*Mathf.Sin(k*3.66f),.002f,.005f));
   m.Box(ink,new(-.087f,.018f,.008f),new(.102f,.005f,.146f));
   m.Box(C158("#B99C7D"),new(-.087f,.021f,.034f),new(.098f,.004f,.083f));
   m.Ball(C158("#F4DCAE"),new(-.101f,.025f,.03f),new(.02f,.005f,.02f));
   return m;
  }
  static CastMesh ForestSample(){
   var m=new CastMesh();
   Vector3 twig=new(.07f,.33f,.04f);
   m.Rod(C158("#745329"),new(-.03f,-.095f,0),twig,.006f,.002f);
   for(int i=0;i<7;i++){
    float side=i%2==0?1:-1;
    Vector3 p=twig*(.15f+.132f*i);
    Vector3 tip=p+new Vector3(side*(.158f-.013f*i),.07f+.006f*i,.032f*Mathf.Sin(4*i));
    Vector3 fold=(p+tip)*.5f+Vector3.forward*.023f;
    var wing=new Vector3(-side*.015f,.029f,.009f);
    var a=C158(i%3==0?"#91A950":"#5C843C");var b=C158("#40652F");
    foreach(int k in new[]{1,-1}){
     var q=fold+k*wing-Vector3.forward*.016f;
     m.Quad(k<0?a:b,p,q,tip,fold);m.Quad(k<0?b:a,p,fold,tip,q);
    }
    m.Rod(C158("#BAAD5C"),p,fold,.0018f,.001f,4);
   }
   return m;
  }
  static CastMesh Parcel(){
   var m=new CastMesh();var twine=C158("#F1D598");var fold=C158("#9C5D34");
   m.Box(C158("#C58A4B"),Vector3.zero,new(.262f,.142f,.18f));
   m.Box(fold,new(0,.072f,.01f),new(.259f,.003f,.046f));
   for(int side=-1;side<=1;side+=2){
    float x=.132f*side;
    var mid=new Vector3(x,-.01f,0);
    for(int k=-1;k<=1;k+=2)m.Rod(fold,new(x,.07f,k*.09f),mid,.003f);
    m.Box(twine,new(x,0,0),new(.004f,.148f,.006f));
    m.Box(twine,new(0,0,side*.091f),new(.006f,.148f,.004f));
    m.Box(twine,new(0,side*.074f,0),new(.267f,.004f,.006f));
    m.Box(twine,new(0,side*.074f,0),new(.006f,.004f,.184f));
    var loop=new Vector3(side*.043f,.094f,.008f);
    m.Rod(twine,Vector3.up*.076f,loop,.003f);
    m.Rod(twine,loop,new(side*.032f,.077f,.019f),.003f);
    m.Rod(twine,new(side*.032f,.077f,.019f),Vector3.up*.076f,.003f);
   }
   m.Box(C158("#EFE0B9"),new(.072f,.019f,.093f),new(.077f,.046f,.004f));
   for(int j=0;j<3;j++)m.Box(fold,new(.066f,.03f-j*.011f,.096f),new(j==2?.03f:.055f,.003f,.002f));
   return m;
  }
  static CastMesh SurveyCompass(){
   var m=new CastMesh();var brass=C158("#C3944A");var ink=C158("#2D2620");
   void Disk(Color c,float y,float top,float r)=>m.Rod(c,Vector3.up*y,Vector3.up*top,r,-1,18);
   Disk(ink,-.025f,0,.069f);Disk(brass,0,.015f,.07f);Disk(C158("#E9D8A6"),.015f,.017f,.061f);
   for(int j=0;j<24;j++){
    var q=Quaternion.Euler(0,15*j,0);
    m.Box(ink,q*new Vector3(0,.018f,.053f),new(.003f,.002f,j%6==0?.015f:.006f),q);
   }
   for(int side=-1;side<=1;side+=2){
    var c=side>0?C158("#AC3022"):ink;
    Vector3 a=new(.012f,.021f,0),p=new(-.012f,.021f,0),t=new(.017f*side,.021f,.05f*side);
    m.Tri(c,a,p,t);m.Tri(c,p,a,t);
   }
   Disk(brass,.022f,.029f,.006f);
   m.Rod(brass,new(-.023f,0,-.072f),new(.023f,0,-.072f),.009f);
   return m;
  }
  public static void Bake159(){
   if(!Application.isBatchMode)throw new InvalidOperationException();
   const string path="Assets/Resources/Colares/Quintais159.asset";
   var kit=AssetDatabase.LoadAssetAtPath<VillageSet159>(path);
   if(!kit){kit=ScriptableObject.CreateInstance<VillageSet159>();AssetDatabase.CreateAsset(kit,path);}
   var saved=AssetDatabase.LoadAllAssetsAtPath(path);
   Mesh Bake(string label,CastMesh model){
    var mesh=saved.OfType<Mesh>().FirstOrDefault(x=>x.name==label);
    if(!mesh){mesh=new Mesh{name=label};AssetDatabase.AddObjectToAsset(mesh,kit);}
    mesh.Clear(false);model.WriteMesh(mesh);EditorUtility.SetDirty(mesh);return mesh;
   }
   kit.paint=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Pigmento158.asset");
   if(!kit.paint)throw new InvalidOperationException("Pigmento");
   kit.clothes=Enumerable.Range(0,8).Select(i=>Bake("Roupa "+i,Laundry159(i))).ToArray();
   kit.tables=Enumerable.Range(0,3).Select(i=>Bake("Ofício "+i,Porch159(i))).ToArray();
   kit.sprig=Bake("Ramo da trilha",ForestSample());
   kit.package=Bake("Embrulho da venda",Parcel());
   kit.compass=Bake("Bússola de campo",SurveyCompass());
   kit.frame=Bake("Lampião",Lantern159());kit.record=Bake("Caderneta",Record159());
   var glass=new CastMesh();glass.Ball(Color.white,Vector3.zero,new(.148f,.211f,.148f),10,6);
   kit.glass=Bake("Manga de vidro",glass);
   kit.glow=saved.OfType<Material>().FirstOrDefault();
   if(!kit.glow){
    kit.glow=new Material(Shader.Find("Universal Render Pipeline/Unlit")){name="Vidro de querosene"};
    AssetDatabase.AddObjectToAsset(kit.glow,kit);
   }
   EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();
   Debug.Log("RC159 gravados 17 modelos");
  }
 }
}
