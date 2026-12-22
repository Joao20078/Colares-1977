using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Local +Z is the face seen on approach. One painted mesh per stop.
  internal static void Bake168(){
   if(Application.productName!="ControlsQA159")throw new InvalidOperationException();
   const string path="Assets/Colares/Resources/Ramos168.asset";
   var old=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().ToDictionary(o=>o.name);
   var m=new CastMesh();
   int tris=0;
   void Save(string id){
    if(!old.TryGetValue(id,out var mesh)){
     mesh=new Mesh{name=id};
     if(!AssetDatabase.LoadMainAssetAtPath(path))AssetDatabase.CreateAsset(mesh,path);
     else AssetDatabase.AddObjectToAsset(mesh,path);
    }
    mesh.Clear(false);m.WriteMesh(mesh);EditorUtility.SetDirty(mesh);
    tris+=mesh.vertexCount/3;m=new CastMesh();
   }
   var y=Vector3.up;var x=Vector3.right;var z=Vector3.forward;
   var oak=C158("#7A513A");var bark=C158("#392A24");var sun=C158("#B98050");
   var rope=C158("#C5A266");var ash=C158("#483D30");var flax=C158("#E5CF94");
   var red=C158("#A63521");var teal=C158("#357877");var leaf=C158("#587031");
   var tin=C158("#72817D");var bright=C158("#E2DAC3");
   void Post(float a,float h,float b,float r=.056f){
    m.Rod(oak,new(a,-.25f,b),new(a,h,b),r*1.3f,r);
    for(int i=0;i<3;i++)m.Rod(i==1?sun:rope,new(a,h-.13f+i*.023f,b),new(a,h-.108f+i*.023f,b),r+.013f);
   }
   void Board(float a,float b,float h,float w,float d,int n){
    for(int i=0;i<n;i++){
     var c=i%3==0?oak:i%3==1?sun:Color.Lerp(oak,sun,.43f);
     m.Box(c,new(a,h,b-d*.5f+(i+.5f)*d/n),new(w,.054f,d/n-.006f));
    }
   }
   void Jug(Vector3 p,float scale,Color c){
    // Earthenware pot, flared lip and a dark interior.
    Vector3 h=y*scale;
    m.Rod(c,p,p+h*.16f,.093f*scale,.144f*scale,9);
    m.Rod(c,p+h*.16f,p+h*.245f,.144f*scale,.072f*scale,9);
    m.Rod(c,p+h*.245f,p+h*.31f,.072f*scale,.087f*scale,9);
    m.Rod(sun,p+h*.3f,p+h*.32f,.093f*scale,.093f*scale,9);
    m.Rod(bark,p+h*.32f,p+h*.322f,.072f*scale,.073f*scale,9);
    m.Rod(flax,p+h*.17f,p+h*.197f,.14f*scale,.119f*scale,9);
   }
   void Blade(Vector3 a,Vector3 b,Color stripe){
    m.Rod(sun,a,b,.016f,.025f);
    m.Rod(bark,a-x*.067f,a+x*.067f,.028f);
    var v=(b-a).normalized;
    var q=Quaternion.FromToRotation(y,v);
    m.Ball(oak,b-v*.236f,new(.193f,.544f,.04f),7,5,q);
    m.Box(stripe,b-v*.138f,new(.156f,.069f,.04f),q);
    m.Box(sun,b-v*.28f,new(.023f,.421f,.048f),q);
   }
   // Tended fish dryer. Several empty lengths of twine break up the row.
   foreach(int sign in new[]{-1,1})Post(sign*1.06f,1.95f,0);
   m.Rod(sun,new(-1.23f,1.77f,.058f),new(1.23f,1.81f,.058f),.052f,.033f);
   for(int i=0;i<7;i++){
    float at=-.91f+i*.259f;
    var p=new Vector3(at,1.56f-.15f*Mathf.Sin(i*4f),.076f);
    m.Rod(rope,p,new(at,1.79f+at*.02f,.066f),.007f);
    if(i==2||i==5)continue;
    float size=.235f+.028f*(i%3);
    var q=Quaternion.Euler(0,i*37-42,9*Mathf.Sin(i*12));
    var tail=q*x*.111f;
    m.Ball(i%2==0?tin:rope,p-y*size,new(.17f,size*2,.074f),7,5,q);
    m.Rod(bright,p-y*(size*1.91f),p-y*(size*2.47f),.016f,.076f,4);
    for(int k=0;k<3;k++)m.Rod(flax,p-tail*.6f+z*.041f-y*(size*.83f+.047f*k),p+tail*.47f+z*.041f-y*(size*.61f+.047f*k),.007f);
    m.Ball(bark,p-y*.084f+z*.034f,Vector3.one*.024f,5,3);
   }
   foreach(float a in new[]{-.9f,.9f})foreach(float b in new[]{.26f,-.13f})Post(a,.62f,b);
   Board(0,.057f,.644f,2.17f,.56f,5);
   Jug(new(-.84f,.673f,.18f),.76f,red);
   Blade(new(.67f,2.06f,.19f),new(1.21f,.026f,.514f),teal);
   Save("Ramos168");

   // The wind test. Hollow bamboo clappers hang from a bowed sapling.
   Post(-.53f,2.25f,0,.078f);
   m.Rod(sun,new(-.55f,2.1f,0),new(.59f,1.96f,0),.054f,.028f);
   m.Rod(oak,new(-.53f,1.55f,0),new(-.079f,2.038f,0),.026f);
   for(int i=0;i<5;i++){
    float a=-.089f+.126f*i;
    var p=new Vector3(a,1.77f-.025f*i,.01f);
    m.Rod(rope,new(a,2.042f-a*.125f,0),p,.006f);
    float len=.34f+.073f*(i*7%5);
    m.Rod(i%2==0?rope:sun,p,p-y*len,.038f,.049f);
    m.Rod(bark,p-y*len,p-y*(len+.006f),.037f);
    m.Rod(ash,p-y*.077f,p-y*.053f,.043f);
   }
   Save("Taquaras");
   m.Rod(rope,Vector3.zero,-y*.86f,.006f);
   m.Ball(ash,-y*.398f,new(.12f,.081f,.115f));
   m.Box(red,-y*.98f,new(.12f,.282f,.011f),Quaternion.Euler(0,-22,-6));
   m.Box(flax,-y*1.028f,new(.119f,.039f,.014f),Quaternion.Euler(0,-22,-6));
   Save("Fita de vento");

   // Street market. Sewn awning sags towards the customer, scalloped selvedge.
   foreach(float a in new[]{-1.27f,1.27f}){
    foreach(float b in new[]{-.545f,.53f})Post(a,b>0?2.18f:2.53f,b);
    m.Rod(sun,new(a,2.46f,-.66f),new(a,2.078f,.72f),.04f);
    m.Rod(oak,new(a,1.69f,.54f),new(a,2.24f,.073f),.042f);
   }
   for(int i=0;i<11;i++){
    float a=(i-5)*.271f;
    var c=i%2==0?red:flax;
    var l=x*.1355f;
    Vector3 Fold(float t)=>new(a,2.52f-.42f*t-.116f*Mathf.Sin(t*Mathf.PI)-.04f*(1-a*a*.47f),-.75f+1.605f*t);
    for(int j=0;j<5;j++){
     var u=Fold(j*.2f);var v=Fold(j*.2f+.2f);
     m.Quad(c,u-l,v-l,v+l,u+l);m.Quad(c,u+l,v+l,v-l,u-l);
    }
    var hem=Fold(1);
    m.Box(c,hem-y*.07f,new(.271f,.141f,.016f));
    m.Tri(c,hem-l-y*.13f,hem-y*.201f,hem+l-y*.13f);
    m.Box(oak,new(a,.388f,.54f),new(.265f,.85f,.045f));
   }
   Board(0,.17f,.827f,2.98f,.94f,7);
   m.Box(teal,new(0,.76f,.584f),new(2.98f,.112f,.042f));
   m.Box(teal,new(0,.16f,.584f),new(2.98f,.081f,.042f));
   Board(0,-.51f,1.25f,2.76f,.247f,2);
   for(int i=0;i<4;i++)Jug(new(-.93f+i*.37f,1.28f,-.52f),.74f+.22f*(i%2),i%2==0?teal:red);
   for(int i=0;i<2;i++){
    float a=i==0?-.78f:.02f;
    for(int side=-1;side<=1;side+=2){
     m.Box(sun,new(a,.919f,.232f+side*.292f),new(.763f,.13f,.023f));
     m.Box(oak,new(a+side*.369f,.916f,.23f),new(.026f,.14f,.568f));
    }
    for(int j=0;j<19;j++){
     var p=new Vector3(a+(j%4-1.5f)*.161f,.951f+.117f*(j/12),.047f+j%12/4*.158f);
     if(j>=12)p+=x*.041f+z*.031f;
     m.Ball(i==1?Color.Lerp(leaf,rope,j%5*.19f):Color.Lerp(red,C158("#F0AA28"),j%4*.26f),p,new(.16f,.158f,.165f),6,4);
     m.Rod(leaf,p+y*.067f,p+y*.108f+x*.043f,.014f,.003f);
    }
   }
   // Two-pan balance with a brass beam.
   m.Rod(ash,new(.8f,.85f,.24f),new(.8f,1.535f,.24f),.024f);
   m.Rod(rope,new(.455f,1.41f,.24f),new(1.15f,1.48f,.24f),.02f);
   for(int side=-1;side<=1;side+=2){
    var p=new Vector3(.8f+.301f*side,1.031f+.031f*side,.24f);
    m.Rod(tin,p,p+y*.049f,.076f,.144f,10);
    for(int k=0;k<3;k++)m.Rod(flax,p+y*.414f,p+y*.049f+Quaternion.Euler(0,k*120,0)*x*.144f,.006f);
   }
   Save("Balança");

   // Folded petitions in a shaded box outside the chapel.
   for(int k=-1;k<=1;k+=2){
    Post(.407f*k,1.7f,-.164f);
    m.Box(red,new(k*.289f,1.954f,0),new(.732f,.08f,.812f),Quaternion.Euler(0,0,-k*31));
    m.Box(flax,new(k*.287f,1.91f,.411f),new(.726f,.067f,.041f),Quaternion.Euler(0,0,-k*31));
    m.Box(teal,new(.408f*k,1.258f,.05f),new(.06f,.94f,.46f));
   }
   for(int k=0;k<6;k++)m.Box(oak,new((k-2.5f)*.156f,1.28f,-.19f),new(.152f,.944f,.06f));
   m.Box(sun,new(0,1.28f,-.147f),new(.066f,.63f,.05f));
   m.Box(sun,new(0,1.394f,-.144f),new(.353f,.066f,.05f));
   Board(0,.108f,.811f,.964f,.704f,5);
   m.Box(teal,new(0,.67f,.086f),new(.888f,.265f,.514f));
   m.Box(bark,new(0,.688f,.347f),new(.42f,.029f,.014f));
   for(int i=0;i<4;i++)
    m.Box(i==0?sun:bright,new(-.146f,.841f+.009f*i,.234f),new(.256f,.012f,.17f),Quaternion.Euler(0,i*17,0));
   Jug(new(.244f,.84f,.216f),.86f,red);
   for(int j=-2;j<=2;j++){
    Vector3 u=new(.243f,1.056f,.213f),v=u+y*(.32f-.053f*Mathf.Abs(j))+x*(.088f*j);
    m.Rod(leaf,u,v,.009f);
    m.Ball(j%2==0?flax:red,v,new(.103f,.084f,.104f),6,4);
    m.Ball(sun,v+z*.042f,Vector3.one*.042f);
   }
   Save("Pedidos");

   // Water gauge and a second, older high-water mark scratched on a paddle.
   Post(.21f,2.024f,-.18f,.088f);
   m.Box(flax,new(.21f,.944f,-.031f),new(.152f,1.99f,.061f));
   for(int j=0;j<20;j++)m.Box(j%5==0?red:bark,new(j%5==0?.21f:.17f,.09f*j+.12f,.006f),new(j%5==0?.149f:.075f,j%5==0?.056f:.015f,.017f));
   Blade(new(.18f,1.804f,.1f),new(-.68f,.01f,.266f),red);
   for(int j=0;j<4;j++){
    var o=new Vector3(-.32f,.035f+.032f*j,.048f);
    Vector3 Cord(int k)=>o+.214f*new Vector3(Mathf.Cos(k*Mathf.PI/6),0,Mathf.Sin(k*Mathf.PI/6));
    for(int k=0;k<12;k++)m.Rod(rope,Cord(k),Cord(k+1),.02f,.02f,5);
   }
   Save("Cheia");

   // Darkroom outside the cabin. Pinched prints and a shallow enamel bath.
   for(int k=-1;k<=1;k+=2){
    Post(k*1.233f,2.065f,0);Post(k*.718f,.794f,.358f);
    Post(k*.718f,.794f,-.176f);
   }
   Board(0,.079f,.815f,1.647f,.72f,6);
   Vector3 Wire(float a)=>new(a,1.756f+.118f*a*a,0);
   for(int j=0;j<12;j++)m.Rod(ash,Wire(-1.23f+j*.205f),Wire(-1.23f+(j+1)*.205f),.008f);
   for(int j=0;j<6;j++){
    var a=Wire(-.966f+j*.345f);var q=Quaternion.Euler(j%2==0?-6:8,0,a.x*10);
    m.Box(bright,a-q*y*.145f,new(.218f,.29f,.006f),q);
    m.Box(ash,a-q*y*.133f,new(.193f,.246f,.01f),q);
    m.Box(tin,a+q*(z*.007f-y*.086f),new(.19f,.147f,.005f),q);
    m.Ball(j==4?bright:ash,a+q*(z*.012f-y*.107f+x*.018f*j-x*.05f),new(.036f,.045f,.009f),6,4,q);
    m.Box(sun,a+z*.013f,new(.023f,.087f,.029f),q);
   }
   m.Box(bright,new(-.263f,.879f,.127f),new(.71f,.074f,.411f));
   m.Box(ash,new(-.263f,.919f,.127f),new(.672f,.008f,.376f));
   m.Box(flax,new(-.212f,.928f,.17f),new(.259f,.006f,.201f),Quaternion.Euler(0,11,0));
   Jug(new(.55f,.848f,.058f),1.18f,teal);
   Save("Revelação");
   AssetDatabase.SaveAssets();
   Debug.Log($"RC168 paradas 7 malhas, {tris} triângulos");
  }
 }
}
