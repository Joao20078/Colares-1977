using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Bake only the shared pieces used by this pass. No generator touches the scene.
  internal static void BakeEstuary(){
   if(!Application.isBatchMode)throw new InvalidOperationException("Gerar em lote");
   const string path="Assets/Resources/Colares/Estuario161.asset";
   var old=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().ToDictionary(m=>m.name);
   int count=0,tris=0;
   void Save(string id,CastMesh source){
    if(!old.TryGetValue(id,out var mesh)){
     mesh=new Mesh{name=id};
     if(!AssetDatabase.LoadMainAssetAtPath(path))AssetDatabase.CreateAsset(mesh,path);
     else AssetDatabase.AddObjectToAsset(mesh,path);
    }
    mesh.Clear(false);source.WriteMesh(mesh);
    if(id=="Ramal"||id=="Sulcos")
     mesh.uv=Array.ConvertAll(mesh.vertices,p=>new Vector2(p.x,p.z+73)*.41f);
    EditorUtility.SetDirty(mesh);count++;tris+=mesh.vertexCount/3;
   }
   // Unity renames the main mesh to the file stem on import.
   Save("Estuario161",Bracket161());
   Save("Fiação",Wire161());
   Save("Promessa",Gate161());
   Save("Várzea",Palm161());
   Save("Helicônia",Bed161(true));
   Save("Samambaia",Bed161(false));
   Save("Cordame",Rope161());
   Save("Cipó",Vines161());
   Save("Pescaria",Traps161());
   Save("Pouso",Shelter161());
   Save("Ramal",Trail161(false));
   Save("Sulcos",Trail161(true));
   AssetDatabase.SaveAssets();
   Debug.Log($"RC159 estuário {count} malhas {tris} triângulos compartilhados");
  }
  static CastMesh Bracket161(){
   var m=new CastMesh();
   Color tar=C158("#422A20"),wood=C158("#865132"),iron=C158("#302D28"),salt=C158("#C0AB86");
   m.Rod(wood,new(0,3.55f,0),new(0,4.88f,0),.127f,.091f,7);
   m.Box(tar,new(0,4.79f,0),new(1.32f,.112f,.123f));
   foreach(int side in new[]{-1,1}){
    m.Rod(iron,new(0,4.37f,0),new(.46f*side,4.78f,0),.025f);
    m.Rod(iron,new(.55f*side,4.84f,0),new(.55f*side,5.04f,0),.021f);
    for(int i=0;i<3;i++)m.Rod(salt,new(.55f*side,4.87f+i*.054f,0),new(.55f*side,4.91f+i*.054f,0),.083f,.054f);
   }
   m.Rod(wood,new(.08f,4.24f,0),new(-.99f,4.24f,0),.068f,.042f);
   m.Rod(tar,new(0,3.52f,0),new(-.533f,4.24f,0),.055f);
   for(int i=0;i<3;i++)m.Rod(iron,new(0,3.62f+i*.32f,0),new(0,3.69f+i*.32f,0),.129f);
   m.Rod(C158("#704534"),new(-.83f,3.63f,0),new(-.83f,3.76f,0),.298f,.066f,12);
   m.Rod(iron,new(-.83f,3.61f,0),new(-.83f,3.63f,0),.302f,-1,12);
   return m;
  }
  static CastMesh Wire161(){
   var m=new CastMesh();
   foreach(int side in new[]{-1,1}){
    Vector3 P(int i)=>new(.55f*side,5.026f-(.51f+side*.117f)*Mathf.Sin(i*Mathf.PI/12),i*20/12f);
    for(int i=0;i<12;i++)m.Rod(C158("#251F18"),P(i),P(i+1),.013f,-1,4);
   }
   return m;
  }
  static CastMesh Gate161(){
   var m=new CastMesh();
   Color lime=C158("#E8D1A1"),blue=C158("#42716F"),clay=C158("#B45232"),wood=C158("#653928");
   m.Box(lime,new(0,1.1f,0),new(.435f,2.26f,.435f));
   m.Box(blue,new(0,.24f,0),new(.593f,.54f,.593f));
   m.Box(lime,new(0,.53f,0),new(.62f,.073f,.62f));
   m.Box(blue,new(0,2.11f,0),new(.5f,.12f,.5f));
   m.Box(lime,new(0,2.23f,0),new(.612f,.12f,.612f));
   m.Rod(clay,new(0,2.28f,0),new(0,2.57f,0),.51f,.083f,8);
   m.Rod(wood,new(0,2.51f,0),new(0,3.21f,0),.043f,-1,5);
   m.Rod(wood,new(-.212f,2.986f,0),new(.212f,2.986f,0),.041f,-1,5);
   m.Box(blue,new(0,1.53f,-.221f),new(.29f,.63f,.021f));
   m.Box(lime,new(0,1.53f,-.235f),new(.225f,.56f,.021f));
   m.Rod(wood,new(0,1.492f,-.223f),new(0,1.492f,-.62f),.043f);
   m.Rod(wood,new(0,1.231f,-.223f),new(0,1.492f,-.481f),.027f);
   // Small cotton ribbons tied to the bracket, each cut to a different length.
   for(int i=0;i<7;i++){
    float x=(i-3)*.042f;
    m.Quad(i%2==0?clay:blue,new(x,1.466f,-.285f),new(x+.033f,1.466f,-.285f),
     new(x+.058f,1.18f-.035f*(i%3),-.32f),new(x+.025f,1.21f-.035f*(i%3),-.32f));
   }
   return m;
  }
  static CastMesh Palm161(){
   var m=new CastMesh();
   Color bark=C158("#655136"),ring=C158("#A18652");
   for(int j=0;j<3;j++){
    float side=j-1,height=j==0?5.42f:j==1?7.3f:4.32f;
    Vector3 Stem(float u)=>new(side*(.14f+1.34f*u*u),height*u-.16f,.53f*(j==1?-1:1)*u+.2f*side);
    for(int k=0;k<8;k++){
     float u=k/8f;
     m.Rod(k>5?C158("#627237"):bark,Stem(u),Stem(u+.125f),.121f-.053f*u,.111f-.053f*u,6);
     m.Rod(ring,Stem(u+.11f),Stem(u+.12f),.122f-.053f*u,-1,6);
    }
    for(int i=0;i<9;i++){
     var angle=Quaternion.Euler(0,137.5f*i+j*33,0);
     float reach=1.99f+.232f*(i%3);
     Vector3 P(float u)=>Stem(1)+angle*new Vector3(0,u*(1.7f+.17f*(i%4))-u*u*(1.6f+.32f*(i%5)),u*reach);
     Color baseTone=C158(i%3==0?"#476E30":i%3==1?"#315932":"#697C36");
     for(int s=0;s<9;s++){
      float t=s/9f;
      var ribEdge=angle*Vector3.right*(.037f*(1-t));
      m.Quad(baseTone,P(t)-ribEdge,P(t)+ribEdge,P(t+.113f)+ribEdge*.78f,P(t+.113f)-ribEdge*.78f);
      foreach(int sign in new[]{-1,1}){
       float width=.136f+.38f*Mathf.Sin(t*3.14f);
       var tip=P(t)+angle*new Vector3(sign*width,-width*(.86f+.22f*Mathf.Sin(i+s)),.48f);
       var edge=P(t+.1f);
       var rib=Vector3.Lerp(P(t),tip,.64f)+Vector3.up*.109f;
       m.Tri(baseTone*.75f,P(t),rib,edge);m.Tri(baseTone,rib,tip,edge);
      }
     }
    }
    for(int k=0;k<5;k++){
     var p=Stem(1)+Quaternion.Euler(0,72*k,0)*new Vector3(.21f,-.29f-.05f*(k%3),0);
     m.Rod(C158("#483043"),p,p+Vector3.down*.412f,.107f,.028f,5);
    }
   }
   return m;
  }
  static CastMesh Bed161(bool red){
   var m=new CastMesh();
   var rng=new System.Random(red?389:321);
   for(int root=0;root<4;root++){
    var foot=new Vector3(.267f*root-.41f,-.071f,.39f*Mathf.Sin(root*2.2f));
    for(int i=0;i<(red?7:10);i++){
     var turn=Quaternion.Euler(0,137*i+51*root,0);
     float height=(red?.97f:.39f)*(1+.54f*(float)rng.NextDouble());
     Color c=C158(i%3==0?"#52792E":i%3==1?"#345F32":"#75913B");
     Vector3 P(float u)=>foot+turn*new Vector3(0,height*u*(1.84f-u*(1+.19f*(i%4))),(.46f+.081f*(i%5))*u);
     int pieces=red?6:9;
     for(int j=0;j<pieces;j++){
      float t=j/(float)pieces,step=1f/pieces;
      float W(float k)=>.008f+(red?.138f:.093f)*Mathf.Sin(k*3.14159f);
      foreach(int sign in new[]{-1,1}){
       Vector3 side(float k)=>turn*new Vector3(sign*W(k),-W(k)*.56f,0);
       var tone=c*(sign==1?.98f:.72f)*(1-.48f*(1-t));
       if(red)m.Quad(tone,P(t),P(t)+side(t),P(t+step)+side(t+step),P(t+step));
       else m.Tri(tone,P(t),P(t)+side(t)+turn*Vector3.forward*.14f,P(t+step));
      }
      if(!red){
       var edge=turn*Vector3.right*.012f;
       m.Quad(c,P(t)-edge,P(t)+edge,P(t+step)+edge,P(t+step)-edge);
      }
     }
    }
    if(!red||root==2)continue;
    var tip=foot+new Vector3(.09f,1.24f+root*.086f,.014f);
    m.Rod(C158("#64732D"),foot,tip,.017f,-1,4);
    for(int i=0;i<6;i++){
     var a=tip-Vector3.up*(i*.059f);
     var end=a+new Vector3((i%2==0?-1:1)*(.093f+i*.016f),.087f,.023f);
     m.Rod(C158(i%2==0?"#C13612":"#E55620"),a,end,.057f,.012f,5);
     m.Rod(C158("#F3B62A"),end,end+Vector3.up*.038f,.016f,.004f,4);
    }
   }
   return m;
  }
  static CastMesh Rope161(){
   var m=new CastMesh();
   Color rope=C158("#CEA359"),wood=C158("#774026");
   m.Rod(wood,new(0,-.1f,0),new(0,1.53f,0),.121f,.088f,7);
   for(int j=0;j<6;j++)m.Rod(j==0||j==5?wood:rope,new(0,1.13f+j*.041f,0),new(0,1.17f+j*.041f,0),.142f,-1,8);
   m.Rod(wood,new(2.75f,1.19f,0),new(2.75f,1.27f,0),.121f,-1,7);
   for(int i=0;i<12;i++){
    Vector3 P(float t)=>new(t*2.75f,1.23f-.29f*Mathf.Sin(t*Mathf.PI),0);
    float u=i/12f;
    m.Rod(rope,P(u),P(u+1/12f),.025f,-1,4);
    if(i%2==0){
     var a=P(u);m.Rod(rope,a,a+Vector3.down*.14f,.011f);
     m.Ball(i%4==0?C158("#AC4825"):C158("#DAB881"),a+Vector3.down*.208f,new(.122f,.198f,.123f),6,4);
    }
   }
   return m;
  }
  static CastMesh Vines161(){
   var m=new CastMesh();
   var rng=new System.Random(417);
   for(int i=0;i<18;i++){
    float side=i%2==0?-1:1;
    float x=(float)rng.NextDouble()*7.9f;
    float len=.4f+1.76f*(float)rng.NextDouble();
    Vector3 P(int j)=>new(x+.11f*Mathf.Sin(j*.72f+i),3.42f-j*len/8,side*(1.42f+.11f*Mathf.Sin(j*.9f)));
    for(int j=0;j<8;j++){
     m.Rod(C158("#625B2E"),P(j),P(j+1),.015f,-1,3);
     var end=P(j)+new Vector3(j%2==0?.22f:-.22f,-.256f,.11f*side);
     var mid=Vector3.Lerp(P(j),end,.42f);
     m.Quad(C158(j%3==0?"#6D8823":"#445A22"),P(j),mid+Vector3.right*.141f,end,mid-Vector3.right*.07f);
    }
   }
   return m;
  }
  // A roadside rest with a low bench, hand-split ridge and overlapping thatch.
  static CastMesh Shelter161(){
   var m=new CastMesh();var beam=C158("#764329");var plank=C158("#AA723D");
   var rope=C158("#BE965D");var baseWood=C158("#482B21");
   for(int s=-1;s<=1;s+=2){
    foreach(int side in new[]{-1,1}){
     float x=s*1.81f,z=side*.987f;
     m.Rod(beam,new(x,-.17f,z),new(x,2.43f,z),.092f,.081f,7);
     m.Rod(baseWood,new(x,-.12f,z),new(x,.44f,z),.119f,.102f,6);
     m.Rod(beam,new(x,1.73f,z),new(x*.72f,2.33f,z),.054f,-1,5);
     m.Rod(beam,new(x,1.84f,z),new(x,2.31f,z*.47f),.058f,-1,5);
     for(int i=0;i<3;i++)m.Rod(rope,new(x,2.19f+i*.04f,z),new(x,2.224f+i*.04f,z),.094f);
    }
    m.Box(beam,new(0,2.37f,s*.986f),new(4.38f,.127f,.132f));
    m.Box(baseWood,new(s*1.81f,2.35f,0),new(.144f,.134f,2.66f));
    m.Box(beam,new(0,.83f,s>0?.987f:.913f),new(3.64f,.158f,.048f));
    for(int k=-2;k<=2;k++)
     m.Rod(beam,new(k*.91f,3.27f,0),new(k*.91f,2.13f,s*1.43f),.067f,-1,5);
    for(int j=0;j<5;j++){
     var start=new Vector3(0,3.38f-.209f*j,s*.259f*j);
     var end=start+new Vector3(0,-.388f,s*.49f);
     for(int i=0;i<34;i++){
      var a=start+Vector3.right*(-2.24f+i*.132f);
      var b=end+Vector3.right*(-2.241f+i*.132f)+Vector3.down*(.03f+.038f*Mathf.Sin(13.2f*i+j));
      var dx=Vector3.right*.144f;
      var shade=Color.Lerp(C158("#73502B"),C158("#A88A51"),.5f+.42f*Mathf.Sin(i*4.61f+j));
      m.Quad(shade,a,a+dx,b+dx,b);
      m.Tri(shade*.73f,b,b+dx,b+new Vector3(.063f,-.088f,.054f*s));
     }
    }
    m.Box(baseWood,new(1.51f*s,.245f,.61f),new(.15f,.47f,.619f));
   }
   for(int i=0;i<3;i++)m.Box(plank,new(0,.521f,.41f+i*.187f),new(3.55f,.079f,.18f));
   m.Rod(baseWood,new(-2.31f,3.38f,0),new(2.31f,3.38f,0),.103f,-1,7);
   return m;
  }
  static CastMesh Trail161(bool tracks){
   // Match the last cross sections and the world-space UVs of World155.Ribbon.
   // The baked road and its collision remain intact. Only the north run is added.
   var m=new CastMesh();
   foreach(float lane in tracks?new[]{-.935f,.935f}:new[]{0f}){
    Vector3 left=default,right=default;
    for(float z=tracks?73:75;z<=99;z+=.5f){
     float fade=Mathf.SmoothStep(0,1,Mathf.InverseLerp(75,89,z));
     float noise=Mathf.PerlinNoise(z*.29f+58,12+lane);
     float span=tracks?.046f+noise*noise*.63f:2.95f+noise*.67f;
     float bend=.53f*Mathf.Sin(z*.145f)+.34f*Mathf.Sin(z*.31f);
     float width=tracks?span*(1-Mathf.InverseLerp(75,85+lane*3,z)):Mathf.Lerp(span,1.03f+.35f*noise,fade);
     float x=bend+lane*(1-.4f*fade)+.079f*Mathf.Sin(2.52f*z+lane);
     float y=(tracks?.085f:.066f)-.025f*fade;
     Vector3 Edge(int side)=>new(x+side*width,y-.12f*Mathf.InverseLerp(92+side*2,99,z),z-73);
     var a=Edge(-1);var c=Edge(1);
     if(z>(tracks?73:75))m.Quad(Color.white,left,a,c,right);
     if(width<=0)break;
     left=a;right=c;
    }
   }
   return m;
  }
  static CastMesh Traps161(){
   var m=new CastMesh();
   foreach(int side in new[]{-1,1}){
    float angle=side*.18f;
    Vector3 Pt(float t,float y)=>new(.34f*side+.35f*Mathf.Cos(t),y,.29f*Mathf.Sin(t)+angle*y);
    for(int i=0;i<16;i++){
     float t=i*Mathf.PI/8;
     m.Rod(C158("#AD743B"),Pt(t,0),Pt(t,.771f),.035f,.023f,4);
     m.Rod(C158("#C0924F"),Pt(t,.771f),Pt(t,.77f)+new Vector3(-.1f*Mathf.Cos(t),.113f,-.09f*Mathf.Sin(t)),.028f,.014f,4);
     foreach(float y in new[]{.09f,.23f,.627f,.767f})m.Rod(C158("#653F27"),Pt(t,y),Pt(t+Mathf.PI/8,y),.028f,-1,4);
    }
   }
   return m;
  }
 }
}
