using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Author each rigid piece once. The player only moves pivots and shares the imported meshes.
  internal static void Bake165(){
   if(Application.productName!="ControlsQA159"&&!Application.isBatchMode)throw new InvalidOperationException();
   const string path="Assets/Colares/Resources/Reportagem165.asset";
   var old=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().ToDictionary(m=>m.name);
   int tris=0;
   void Save(string id,CastMesh source){
    if(!old.TryGetValue(id,out var mesh)){
     mesh=new Mesh{name=id};
     if(!AssetDatabase.LoadMainAssetAtPath(path))AssetDatabase.CreateAsset(mesh,path);
     else AssetDatabase.AddObjectToAsset(mesh,path);
    }
    mesh.Clear(false);source.WriteMesh(mesh);
    EditorUtility.SetDirty(mesh);tris+=mesh.vertexCount/3;
   }
   var m=new CastMesh();
   Color leather=C158("#332D27"),black=C158("#191C1C"),brass=C158("#C6904F"),steel=C158("#A8AAA1"),inlay=C158("#DAD0AF");
   Color skin=C158("#AA6848"),nail=C158("#D2906D"),shadow=C158("#74432E"),cloth=C158("#666549");
   var x=Vector3.right;var y=Vector3.up;var z=Vector3.forward;
   // Chamfered case with a raised pentaprism, rear eyepiece, pressure plate and reminder window.
   void Case(Color c,float width,float depth,float lo,float hi,float chamfer){
    Vector3[] edge={new(-width+chamfer,0,-depth),new(width-chamfer,0,-depth),
     new(width,0,-depth+chamfer),new(width,0,depth-chamfer),new(width-chamfer,0,depth),
     new(-width+chamfer,0,depth),new(-width,0,depth-chamfer),new(-width,0,-depth+chamfer)};
    for(int i=0;i<8;i++){
     var a=edge[i];var b=edge[(i+1)%8];
     m.Quad(c,a+y*lo,a+y*hi,b+y*hi,b+y*lo);
     m.Tri(c,y*hi,b+y*hi,a+y*hi);m.Tri(c,y*lo,a+y*lo,b+y*lo);
    }
   }
   Case(leather,.113f,.039f,-.059f,.047f,.012f);
   Case(black,.1136f,.04f,.031f,.04f,.011f);
   Case(steel,.114f,.04f,.04f,.063f,.011f);
   Case(steel,.113f,.04f,-.063f,-.055f,.012f);
   Case(black,.048f,.039f,.063f,.068f,.006f);
   for(int s=-1;s<2;s+=2){
    var a=new Vector3(.046f*s,.068f,0);var d=new Vector3(.022f*s,.097f,0);
    m.Quad(steel,a-z*.038f,d-z*.025f,d+z*.035f,a+z*.038f);
    m.Quad(steel,a-z*.038f,d-z*.025f,y*.097f-z*.025f,y*.068f-z*.038f);
    m.Quad(steel,a+z*.038f,d+z*.035f,y*.097f+z*.035f,y*.068f+z*.038f);
    m.Box(black,new(.016f*s,.099f,.007f),new(.004f,.004f,.036f));
   }
   m.Box(steel,new(0,.095f,.005f),new(.044f,.005f,.06f));
   m.Box(black,new(0,.063f,-.045f),new(.066f,.044f,.022f));
   m.Box(leather,new(0,.063f,-.057f),new(.054f,.032f,.004f));
   m.Box(C158("#416764"),new(0,.063f,-.06f),new(.039f,.022f,.003f));
   m.Box(C158("#8FB4A4"),new(-.012f,.069f,-.062f),new(.013f,.004f,.002f));
   m.Box(black,new(0,-.009f,-.04f),new(.126f,.068f,.004f));
   m.Box(leather,new(0,-.009f,-.043f),new(.118f,.059f,.003f));
   m.Box(steel,new(0,-.006f,-.046f),new(.048f,.038f,.003f));
   m.Box(C158("#B65A28"),new(0,-.006f,-.048f),new(.042f,.032f,.002f));
   for(int i=0;i<3;i++)m.Box(inlay,new(-.003f,-.002f-i*.006f,-.05f),new(.027f-i*.005f,.002f,.001f));
   for(int i=0;i<3;i++)m.Rod(i==1?steel:black,z*(.037f+.022f*i),z*(.059f+.022f*i),.044f,.043f,16);
   m.Rod(C158("#335252"),z*.104f,z*.107f,.036f,-1,14);
   for(int s=-1;s<2;s+=2){
    var dial=new Vector3(s*.076f,.063f,.003f);
    m.Rod(black,dial,dial+y*.016f,.022f,-1,16);
    m.Rod(steel,dial+y*.016f,dial+y*.018f,.019f,-1,16);
    m.Rod(black,dial+y*.018f,dial+y*.02f,.014f,-1,12);
    for(int j=0;j<16;j++){
     var a=Quaternion.Euler(0,22.5f*j,0);
     m.Box(steel,dial+y*.008f+a*z*.022f,new(.002f,.012f,.002f),a);
     if(j%2==0)m.Box(j==0?brass:inlay,dial+y*.0205f+a*z*.01f,new(.002f,.001f,.004f),a);
    }
    m.Rod(black,new(.101f*s,.052f,-.04f),new(.101f*s,.052f,-.042f),.004f);
    // Broad palm below each chrome shoulder. Thumbs wrap around the back.
    var hand=new Vector3(.124f*s,-.017f,0);
    m.Rod(cloth,hand+new Vector3(.09f*s,-.13f,-.18f),hand+new Vector3(.032f*s,-.061f,-.07f),.067f,.046f,10);
    m.Rod(skin,hand+new Vector3(.032f*s,-.061f,-.07f),hand,.041f,.039f,9);
    m.Ball(skin,hand,new(.064f,.103f,.09f));
    m.Rod(skin,hand-z*.029f,new(.086f*s,.015f,-.054f),.021f,.017f);
    m.Ball(skin,new(.086f*s,.015f,-.054f),new(.035f,.033f,.033f));
    m.Ball(nail,new(.084f*s,.018f,-.069f),new(.015f,.014f,.004f),6,3);
    for(int i=0;i<4;i++){
     var knuckle=hand+y*(.043f-.022f*i)+z*.022f;
     var joint=knuckle+z*.03f-x*s*.009f;
     m.Rod(skin,knuckle,joint,.014f,.012f);m.Rod(skin,joint,joint-x*s*.027f,.012f,.009f);
    }
   }
   m.Rod(skin,new(.131f,.022f,.016f),new(.126f,.073f,.024f),.014f,.012f);
   m.Rod(skin,new(.126f,.073f,.024f),new(.097f,.076f,.021f),.013f,.01f);
   m.Rod(brass,new(.098f,.063f,.021f),new(.098f,.069f,.021f),.009f);
   Save("Reportagem165",m);
   m=new CastMesh();m.Rod(brass,Vector3.zero,y*.004f,.007f);
   m.Box(steel,new(.012f,0,-.021f),new(.012f,.004f,.049f),Quaternion.Euler(0,-29,0));
   m.Box(black,new(.027f,.001f,-.043f),new(.025f,.007f,.012f),Quaternion.Euler(0,-16,0));
   Save("Avanço",m);

   // Miguel reaches with his left hand. The forearm stays below the edge of the frame.
   m=new CastMesh();
   m.Rod(cloth,new(-.129f,-.109f,-.39f),new(-.016f,-.013f,-.077f),.081f,.052f,10);
   m.Rod(C158("#817F60"),new(-.035f,-.025f,-.128f),new(-.013f,-.012f,-.069f),.059f,.053f,10);
   m.Rod(leather,new(-.014f,-.013f,-.075f),new(-.011f,-.01f,-.065f),.053f,-1,10);
   m.Rod(skin,new(-.016f,-.011f,-.078f),new(0,0,.003f),.04f,.031f,9);
   var wrist=new Vector3(-.006f,.032f,-.044f);
   m.Rod(leather,new(-.009f,-.005f,-.057f),new(-.005f,-.003f,-.03f),.041f,.04f,10);
   m.Rod(brass,wrist,wrist+y*.009f,.023f,-1,12);
   m.Rod(black,wrist+y*.009f,wrist+y*.011f,.019f,-1,12);
   for(int i=0;i<12;i++){
    var a=Quaternion.Euler(0,30*i,0);
    m.Box(inlay,wrist+y*.011f+a*z*.016f,new(.0018f,.001f,.003f),a);
   }
   m.Rod(inlay,wrist+y*.012f,wrist+y*.012f+new Vector3(-.01f,0,.007f),.001f);
   m.Rod(inlay,wrist+y*.013f,wrist+y*.013f+new Vector3(.006f,0,.004f),.0013f);
   m.Ball(skin,new(0,-.003f,.025f),new(.095f,.053f,.113f),10,6);
   m.Rod(skin,new(.025f,-.004f,.009f),new(.055f,-.011f,.042f),.022f,.017f);
   m.Rod(skin,new(.055f,-.011f,.042f),new(.077f,-.025f,.068f),.018f,.011f);
   m.Ball(nail,new(.073f,-.015f,.065f),new(.013f,.005f,.016f));
   for(int i=0;i<4;i++)m.Ball(skin,new((i-1.5f)*.021f,.004f,.058f),new(.025f,.033f,.031f),7,4);
   Save("Pulso",m);
   m=new CastMesh();
   for(int i=0;i<4;i++){
    float length=new[]{.065f,.083f,.092f,.085f}[i];
    var basePoint=new Vector3((i-1.5f)*.021f,0,0);
    var joint=basePoint+new Vector3((i-1.5f)*.004f,.002f,length*.46f);
    var mid=joint+new Vector3((i-1.5f)*.002f,-.008f,length*.29f);
    var tip=mid+new Vector3(0,-.011f,length*.20f);
    m.Rod(skin,basePoint-z*.006f,joint,.012f,.0106f);
    m.Rod(shadow,joint,joint+z*.0025f,.0106f);
    m.Rod(skin,joint+z*.002f,mid,.011f,.009f);
    m.Rod(skin,mid,tip,.0094f,.007f);
    m.Ball(skin,tip,new(.014f,.014f,.016f),7,4);
    m.Ball(nail,tip+new Vector3(0,.007f,-.003f),new(.011f,.005f,.013f),7,3,Quaternion.Euler(24,0,0));
   }
   Save("Falanges",m);
   m=new CastMesh();
   for(int i=0;i<4;i++){
    var pad=new Vector3(-.049f,.006f-(i==3?.011f:0),.014f-.0233f*i);
    m.Ball(nail,pad,new(.005f,.014f,.013f),7,3);
   }
   for(int i=0;i<3;i++){
    float a=.92f+i*.08f;
    var line=Quaternion.Euler(0,0,a*Mathf.Rad2Deg)*y;
    m.Rod(brass,line*.0365f-z*.094f,line*.0365f+z*.069f,.0013f);
   }
   m.Rod(brass,new(-.024f,-.014f,-.119f),new(-.024f,-.014f,-.132f),.006f,.005f);
   for(int i=0;i<16;i++){
    var a=Quaternion.Euler(0,0,i*22.5f);
    m.Box(i%4==0?brass:steel,a*y*.032f-z*.124f,new(.0017f,.005f,.004f),a);
   }
   Save("Gravação",m);
   Save("Mangue",Mangrove165());
   Save("Taboa",Marsh165());
   AssetDatabase.SaveAssets();
   Debug.Log("RC165 sete malhas, triângulos "+tris);
  }
  // Shore dressing shared by several different arrangements. No collision on leaves.
  static CastMesh Mangrove165(){
   var m=new CastMesh();var bark=C158("#503222");var high=C158("#816146");var up=Vector3.up;
   Vector3 elbow=new(.26f,1.71f,-.1f);
   m.Rod(bark,new(0,.28f,0),elbow,.246f,.16f,9);
   for(int i=0;i<10;i++){
    float turn=i*137.508f;
    Vector3 d=Quaternion.Euler(0,turn,0)*Vector3.forward;
    var joint=d*(.46f+.075f*(i%4))+up*(.58f+i%3*.23f);
    var toe=d*(1.2f+.18f*(i%3))+Vector3.down*.26f;
    m.Rod(i%3==0?high:bark,new(0,.78f+i%4*.19f,0),joint,.113f,.078f,6);
    m.Rod(bark,joint,toe,.086f,.033f,6);
    m.Rod(bark,joint,toe*.69f+d*.22f+Vector3.left*.42f,.054f,.027f,5);
    if(i>=7)continue;
    var crown=elbow+d*(1.26f+.32f*(i%3))+up*(1.45f+.56f*(i%4));
    var branch=Vector3.Lerp(elbow,crown,.62f)+up*.13f;
    m.Rod(bark,elbow,branch,.126f,.071f);
    m.Rod(high,branch,crown,.076f,.034f,6);
    m.Ball(C158(i%2==0?"#244729":"#34502C"),crown,new(2.47f,1.35f,2.24f),7,4);
    for(int j=0;j<10;j++){
     var rim=Quaternion.Euler(0,j*36,0)*Vector3.forward;
     var face=Vector3.Cross(up,rim)*.38f;
     var edge=crown+rim*(1.24f+.21f*(j%3));
     var shade=C158(j%2==0?"#4C6D31":"#3A602F");
     m.Tri(shade,crown+up*.54f,edge+face,edge-face);
     m.Tri(C158("#234225"),edge+face,edge+rim*.18f-up*(.53f+.14f*(j%3)),edge-face);
    }
   }
   return m;
  }
  static CastMesh Marsh165(){
   var m=new CastMesh();var seed=new System.Random(1977);
   float Roll()=>(float)seed.NextDouble();
   for(int i=0;i<46;i++){
    var point=new Vector3((Roll()-.5f)*2.45f,-.16f,(Roll()-.5f)*1.24f);
    var right=Quaternion.Euler(0,Roll()*360,0)*Vector3.right;
    var lean=Vector3.Cross(Vector3.up,right)*(.18f+Roll()*.43f);
    var bend=point+Vector3.up*(.24f+.48f*Roll())+lean*.29f;
    var color=C158(i%2==0?"#627337":"#41603C");
    m.Quad(color,point-right*.046f,point+right*.046f,bend+right*.029f,bend-right*.029f);
    m.Tri(C158("#839449"),bend+right*.029f,bend+Vector3.up*.36f+lean,bend-right*.029f);
    if(i%8==0){
     var tip=point+Vector3.up*(1+Roll()*.44f)+lean*.32f;
     m.Rod(color,point,tip,.014f,.011f,4);
     m.Rod(C158("#7B4929"),tip,tip+Vector3.up*.18f,.028f,.022f,5);
    }
   }
   return m;
  }
 }
}
