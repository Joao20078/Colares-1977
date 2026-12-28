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
   // A chain of elliptical cross sections follows the centre of each digit.
   // The shared rings keep knuckles connected, with a darker plane under the hand.
   Color shade=C158("#80503B"),ridge=C158("#C5825B"),seam=C158("#9B885D");
   void Form(Color paint,float flat,params (Vector3 p,float radius)[] path){
    const int count=9;
    var last=new Vector3[count];var ring=new Vector3[count];
    var side=Vector3.zero;
    for(int j=0;j<path.Length;j++){
     var tangent=(path[Math.Min(path.Length-1,j+1)].p-path[Math.Max(j-1,0)].p).normalized;
     if(j==0)side=Vector3.Cross(tangent,Mathf.Abs(tangent.y)<.88f?y:x).normalized;
     else side=Vector3.ProjectOnPlane(side,tangent).normalized;
     var up=Vector3.Cross(tangent,side);
     for(int i=0;i<count;i++){
      float a=i*Mathf.PI*2/count;
      ring[i]=path[j].p+path[j].radius*(side*Mathf.Cos(a)+up*(flat*Mathf.Sin(a)));
     }
     for(int i=0;i<count;i++){
      int k=(i+1)%count;
      var c=Color.Lerp(paint,Color.black,Mathf.Max(0,(path[j].p-ring[i]).normalized.y)*.20f);
      if(j==0)m.Tri(c,path[j].p,ring[k],ring[i]);
      else m.Quad(c,last[i],last[k],ring[k],ring[i]);
      if(j==path.Length-1)m.Tri(c,path[j].p,ring[i],ring[k]);
     }
     (last,ring)=(ring,last);
    }
   }
   void Sleeve(Vector3 arm,Vector3 cuff,Vector3 wrist,float sign){
    Vector3 axis=(wrist-arm).normalized;
    Form(cloth,.87f,(arm,.072f),(Vector3.Lerp(arm,cuff,.54f),.061f),(cuff-axis*.03f,.067f),(cuff,.052f));
    Form(C158("#877653"),.89f,(cuff-axis*.024f,.063f),(cuff-axis*.016f,.065f),(cuff+axis*.017f,.054f));
    Form(leather,.9f,(cuff+axis*.014f,.055f),(cuff+axis*.018f,.055f));
    Form(skin,.86f,(cuff,.044f),(wrist,.035f),(wrist+axis*.022f,.033f));
    var button=cuff+new Vector3(-sign*.041f,.03f,-.015f);
    m.Rod(seam,button,button+y*.004f,.0065f);
   }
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
   // A folded film carton in the reminder slot and a knurled rewind dial.
   m.Box(steel,new(-.009f,-.008f,-.046f),new(.059f,.042f,.003f));
   m.Box(C158("#A53B24"),new(-.009f,-.008f,-.048f),new(.054f,.036f,.002f));
   m.Box(C158("#E4AB44"),new(-.009f,-.001f,-.05f),new(.053f,.019f,.001f));
   for(int j=0;j<4;j++)m.Box(black,new(-.029f+.003f*j,-.005f,-.051f),new(.0012f,.009f,.0008f));
   for(int j=0;j<2;j++)m.Box(inlay,new(-.004f,-.014f-.005f*j,-.05f),new(.035f-.01f*j,.002f,.001f));
   var wheel=new Vector3(.041f,-.007f,-.046f);
   m.Rod(steel,wheel,wheel-z*.006f,.018f,-1,14);
   m.Rod(black,wheel-z*.006f,wheel-z*.008f,.015f,-1,14);
   for(int i=0;i<12;i++){
    var a=Quaternion.Euler(0,0,30*i);
    m.Box(i==0?brass:inlay,wheel-z*.009f+a*y*.012f,new(.0014f,.004f,.001f),a);
   }
   m.Box(brass,wheel-z*.009f,new(.013f,.0025f,.001f),Quaternion.Euler(0,0,-35));
   // Rubber gasket, reflected sky and the shoe contact behind the pentaprism.
   for(int i=-1;i<=1;i+=2){
    m.Box(black,new(0,.063f+i*.015f,-.062f),new(.058f,.006f,.009f));
    m.Box(black,new(.026f*i,.063f,-.062f),new(.006f,.03f,.009f));
    m.Box(steel,new(.067f*i,-.006f,-.043f),new(.003f,.088f,.004f));
   }
   m.Box(brass,new(0,.1f,.005f),new(.012f,.002f,.014f));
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
    var palm=new Vector3(.122f*s,-.019f,.002f);
    Sleeve(palm+new Vector3(.104f*s,-.116f,-.215f),palm+new Vector3(.049f*s,-.065f,-.103f),
     palm+new Vector3(.022f*s,-.038f,-.05f),s);
    Form(skin,.88f,(palm+new Vector3(.021f*s,-.043f,-.066f),.033f),
     (palm+new Vector3(.012f*s,-.024f,-.03f),.042f),(palm,.045f),(palm+y*.024f+z*.02f,.032f));
    // Thenar pad and thumb lie against the back without covering the viewfinder.
    Form(skin,.78f,(palm-z*.014f,.031f),(palm-y*.005f-z*.035f,.026f),
     (palm+new Vector3(-.014f*s,.014f,-.054f),.019f),
     (palm+new Vector3(-.036f*s,.032f,-.059f),.015f),
     (palm+new Vector3(-.045f*s,.037f,-.058f),.009f));
    m.Ball(nail,palm+new Vector3(-.036f*s,.034f,-.07f),new(.018f,.014f,.004f),7,3,Quaternion.Euler(0,0,-s*31));
    for(int i=s==1?1:0;i<4;i++){
     var knuckle=palm+y*(.045f-.022f*i)+z*.02f;
     Form(skin,.92f,(knuckle-z*.03f,.016f),(knuckle,.014f),(knuckle+z*.028f-x*s*.006f,.012f),
      (knuckle+z*.035f-x*s*.026f,.011f),(knuckle+z*.028f-x*s*.047f,.008f));
    }
    // Steel strap lug and a short piece of stitched leather.
    m.Rod(steel,new(.113f*s,.037f,0),new(.139f*s,.037f,0),.006f);
    m.Rod(leather,new(.139f*s,.037f,0),new(.173f*s,-.148f,-.043f),.006f);
   }
   m.Rod(brass,new(.098f,.063f,.021f),new(.098f,.069f,.021f),.009f);
   // Flared rubber eyecup, brass retaining ring and a recessed counter on the rewind side.
   for(int i=0;i<20;i++){
    Vector3 Rim(int step,float span,float rise,float depth){
     float t=step*Mathf.PI*.1f;
     return new Vector3(Mathf.Cos(t)*span,.063f+Mathf.Sin(t)*rise,depth);
    }
    void Band(Color c,float a,float h,float d,float a2,float h2,float d2){
     m.Quad(c,Rim(i,a,h,d),Rim(i+1,a,h,d),Rim(i+1,a2,h2,d2),Rim(i,a2,h2,d2));
    }
    Band(black,.017f,.009f,-.062f,.022f,.014f,-.079f);
    Band(i<10?C158("#514A40"):leather,.022f,.014f,-.079f,.029f,.021f,-.079f);
    Band(black,.029f,.021f,-.079f,.026f,.017f,-.066f);
    Band(brass,.026f,.017f,-.066f,.023f,.014f,-.066f);
   }
   var counter=new Vector3(-.076f,.052f,-.041f);
   m.Rod(black,counter,counter-z*.006f,.017f,-1,18);
   m.Rod(inlay,counter-z*.006f,counter-z*.007f,.013f,-1,18);
   for(int i=0;i<12;i++){
    var a=Quaternion.Euler(0,0,30*i);
    m.Box(i==0?C158("#AE2714"):black,counter-z*.0077f+a*y*.0095f,new(.0015f,.004f,.0009f),a);
   }
   // Guard the glass on both sides of the brass film counter.
   for(int i=-1;i<=1;i+=2)
    m.Box(steel,counter+x*i*.017f-z*.005f,new(.003f,.03f,.006f));
   for(int side=-1;side<=1;side+=2){
    m.Box(steel,new(side*.018f,.102f,.007f),new(.01f,.003f,.035f));
    m.Rod(brass,new(side*.094f,.034f,-.04f),new(side*.094f,.034f,-.044f),.0033f,-1,8);
   }
   // Small late-seventies cable flash on the left accessory bracket.
   // The offset keeps the ocular, rewind crank and frame line unobstructed.
   var flash=new Vector3(-.146f,.059f,.012f);
   Color enamel=C158("#523D2F"),nickel=C158("#96917C"),ivory=C158("#FFF0CB");
   m.Box(steel,new(-.107f,-.065f,.008f),new(.114f,.006f,.039f));
   m.Rod(black,new(-.146f,-.064f,.012f),flash-y*.021f,.014f,-1,10);
   m.Rod(nickel,flash-y*.034f,flash-y*.021f,.016f,-1,12);
   m.Box(enamel,flash,new(.078f,.052f,.041f));
   m.Box(black,flash+z*.02f,new(.081f,.056f,.008f));
   m.Box(inlay,flash+z*.025f,new(.071f,.045f,.004f));
   for(int i=-4;i<5;i++)m.Box(i%2==0?ivory:steel,flash+z*.028f+y*(i*.0047f),new(.067f,.0017f,.002f));
   m.Box(nickel,flash-z*.021f,new(.064f,.037f,.002f));
   m.Box(black,flash-z*.023f,new(.061f,.034f,.002f));
   for(int i=0;i<9;i++){
    m.Box(i==5?C158("#CF592A"):inlay,flash+new Vector3(-.024f+i*.004f,.006f,-.0248f),
     new(.0019f,i%2==0?.012f:.006f,.001f));
   }
   m.Box(brass,flash+new Vector3(-.008f,-.007f,-.025f),new(.033f,.003f,.002f));
   m.Rod(steel,flash+new Vector3(.02f,0,-.024f),flash+new Vector3(.02f,0,-.028f),.008f,-1,10);
   m.Rod(C158("#CA5124"),flash+new Vector3(.02f,0,-.028f),flash+new Vector3(.02f,0,-.031f),.005f,-1,8);
   // PC sync cord in a shallow arc across the front of the left shoulder.
   Vector3 Cord(float t)=>Vector3.Lerp(flash+new Vector3(.036f,.013f,.014f),new(-.039f,.063f,.037f),t)
     +new Vector3(0,.026f,.024f)*Mathf.Sin(Mathf.PI*t);
   for(int i=0;i<9;i++)m.Rod(black,Cord(i/9f),Cord((i+1)/9f),.002f,-1,5);
   // Serrated focusing helicoid, front hood and recessed coated glass.
   m.Rod(black,z*.065f,z*.09f,.047f,-1,24);
   for(int i=0;i<32;i++){
    var rot=Quaternion.Euler(0,0,i*11.25f);
    m.Box(i==0?brass:leather,rot*x*.0475f+z*.078f,new(.003f,.0034f,.019f),rot);
   }
   m.Rod(steel,z*.091f,z*.094f,.045f,-1,24);
   m.Rod(black,z*.105f,z*.108f,.043f,-1,24);
   m.Rod(C158("#1B3B40"),z*.108f,z*.109f,.034f,-1,20);
   for(int i=0;i<20;i++){
    Vector3 Ray(int k)=>Quaternion.Euler(0,0,k*18)*x;
    var a=Ray(i);var b=Ray(i+1);
    m.Quad(leather,a*.041f+z*.105f,b*.041f+z*.105f,b*.051f+z*.14f,a*.051f+z*.14f);
    m.Quad(black,b*.038f+z*.106f,a*.038f+z*.106f,a*.048f+z*.14f,b*.048f+z*.14f);
    m.Quad(nickel,a*.051f+z*.14f,b*.051f+z*.14f,b*.048f+z*.14f,a*.048f+z*.14f);
   }
   // Thumb creases and a half-moon nail bed. The hands keep a continuous silhouette.
   foreach(int side in new[]{-1,1}){
    var thumb=new Vector3(.086f*side,.015f,-.068f);
    var roll=Quaternion.Euler(0,0,-side*31);
    m.Ball(C158("#E7B086"),thumb+roll*new Vector3(.005f*side,.002f,-.002f),new(.007f,.011f,.003f),7,3,roll);
    for(int i=0;i<2;i++){
     var joint=thumb+roll*new Vector3(side*(.015f+.004f*i),-.004f,-.002f);
     m.Rod(shadow,joint-roll*y*.006f,joint+roll*y*.004f,.0009f,-1,4);
    }
   }
   Save("Reportagem165",m);
   m=new CastMesh();
   Form(skin,.96f,(Vector3.zero,.016f),(new(-.004f,.027f,.009f),.014f),
    (new(-.015f,.043f,.014f),.013f),(new(-.033f,.047f,.012f),.012f),(new(-.04f,.043f,.01f),.008f));
   m.Ball(nail,new(-.031f,.057f,.012f),new(.015f,.004f,.013f),7,3);
   m.Ball(C158("#E9AC80"),new(-.036f,.058f,.012f),new(.006f,.003f,.011f),6,3);
   m.Rod(shade,new(-.014f,.053f,.006f),new(-.014f,.053f,.021f),.001f,-1,5);
   Save("Disparador",m);
   m=new CastMesh();m.Rod(brass,Vector3.zero,y*.004f,.007f);
   m.Box(steel,new(.012f,0,-.021f),new(.012f,.004f,.049f),Quaternion.Euler(0,-29,0));
   m.Box(black,new(.027f,.001f,-.043f),new(.025f,.007f,.012f),Quaternion.Euler(0,-16,0));
   Save("Avanço",m);
   m=new CastMesh();
   m.Box(C158("#992A1A"),y*.005f,new(.002f,.014f,.0012f));
   m.Rod(brass,z*.001f,-z*.002f,.003f,-1,10);
   Save("Contador15",m);
   m=new CastMesh();
   m.Rod(steel,Vector3.zero,y*.003f,.012f,-1,14);
   m.Box(black,new(.007f,.004f,0),new(.028f,.003f,.006f));
   m.Rod(steel,x*.018f+y*.005f,x*.018f+y*.013f,.004f,-1,8);
   Save("Manivela15",m);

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
   m.Rod(brass,wrist+x*.021f+y*.004f,wrist+x*.026f+y*.004f,.003f);
   for(int i=0;i<5;i++)m.Box(seam,new(-.036f,-.004f,-.145f-.01f*i),new(.002f,.002f,.006f));
   for(int i=0;i<12;i++){
    var a=Quaternion.Euler(0,30*i,0);
    m.Box(inlay,wrist+y*.011f+a*z*.016f,new(.0018f,.001f,.003f),a);
   }
   m.Rod(inlay,wrist+y*.012f,wrist+y*.012f+new Vector3(-.01f,0,.007f),.001f);
   m.Rod(inlay,wrist+y*.013f,wrist+y*.013f+new Vector3(.006f,0,.004f),.0013f);
   Form(skin,.60f,(new(0,0,-.022f),.032f),(new(0,0,.008f),.038f),
    (new(0,0,.035f),.048f),(new(0,.001f,.056f),.043f),(new(0,.001f,.064f),.034f));
   Form(skin,.88f,(new(.018f,-.006f,.009f),.022f),(new(.046f,-.006f,.032f),.018f),
    (new(.061f,-.019f,.051f),.014f),(new(.069f,-.024f,.07f),.009f));
   m.Ball(nail,new(.066f,-.012f,.063f),new(.013f,.005f,.016f),7,4,Quaternion.Euler(24,22,0));
   for(int i=0;i<4;i++){
    var knuckle=new Vector3((i-1.5f)*.021f,.004f,.058f);
    m.Ball(skin,knuckle,new(.023f,.032f,.029f),7,4);
    m.Rod(ridge,knuckle+y*.015f,knuckle*.53f+y*.021f,.0017f,.001f);
   }
   Save("Pulso",m);
   m=new CastMesh();
   for(int i=0;i<4;i++){
    float length=new[]{.065f,.083f,.092f,.085f}[i];
    var basePoint=new Vector3((i-1.5f)*.021f,0,0);
    var joint=basePoint+new Vector3((i-1.5f)*.004f,.002f,length*.46f);
    var mid=joint+new Vector3((i-1.5f)*.002f,-.008f,length*.29f);
    var tip=mid+new Vector3(0,-.011f,length*.20f);
    Form(skin,.86f,(basePoint-z*.006f,.0118f),(joint-z*.009f,.0098f),(joint,.0109f),
     (joint+z*.007f,.0097f),(mid,.0096f),(tip-z*.004f,.0082f),(tip+z*.003f,.0054f));
    m.Rod(shade,joint+y*.0096f-x*.005f,joint+y*.0096f+x*.005f,.00084f);
    m.Ball(nail,tip+new Vector3(0,.007f,-.003f),new(.011f,.005f,.013f),7,3,Quaternion.Euler(24,0,0));
   }
   Save("Falanges",m);
   m=new CastMesh();
   // Right hand: the fingers wrap underneath the two-cell enamel cylinder.
   Sleeve(new(.163f,-.183f,-.263f),new(.086f,-.088f,-.134f),new(.061f,-.054f,-.079f),1);
   Form(skin,1.14f,(new(.061f,-.062f,-.105f),.033f),(new(.054f,-.046f,-.074f),.038f),
    (new(.052f,-.026f,-.039f),.043f),(new(.052f,-.022f,.005f),.037f),(new(.048f,-.025f,.024f),.022f));
   for(int i=0;i<4;i++){
    float a=.014f-.0233f*i,h=i==3?.84f:1;
    var top=new Vector3(-.042f,.009f-(1-h)*.074f,a);
    Form(skin,.94f,(new(.049f,-.026f,a),.016f*h),(new(.024f,-.044f,a),.014f*h),
     (new(-.004f,-.048f,a),.013f*h),(new(-.026f,-.04f,a),.012f*h),
     (new(-.04f,-.023f,a),.0133f*h),(top-y*.013f,.0118f*h),(top,.0104f*h),(top+y*.006f,.007f*h));
    m.Rod(ridge,new(-.052f,-.021f,a-.005f),new(-.052f,-.021f,a+.004f),.0013f);
    var pad=new Vector3(-.052f,.006f-(i==3?.011f:0),.014f-.0233f*i);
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
   // Recessed tail contact, castellated fastening and a punched brass lanyard eye.
   m.Rod(steel,-z*.127f,-z*.13f,.026f,-1,16);
   m.Rod(black,-z*.13f,-z*.132f,.021f,-1,16);
   m.Rod(brass,-z*.132f,-z*.134f,.014f,-1,12);
   m.Box(shadow,-z*.1343f,new(.021f,.003f,.001f),Quaternion.Euler(0,0,27));
   for(int j=0;j<14;j++){
    float a=2*Mathf.PI*j/14;
    m.Rod(brass,new(-.027f+.009f*Mathf.Cos(a),-.015f+.009f*Mathf.Sin(a),-.129f),
     new(-.027f+.009f*Mathf.Cos(a+.45f),-.015f+.009f*Mathf.Sin(a+.45f),-.129f),.0024f);
   }
   for(float d=.065f;d<.124f;d+=.0075f){
    float radius=.038f+Mathf.Max(0,d-.086f)*.61f;
    for(int i=0;i<14;i++){
     var r=Quaternion.Euler(0,0,i*360f/14);
     m.Box(i%2==0?steel:leather,z*d+r*y*radius,new(.004f,.003f,.0029f),r);
    }
   }
   Save("Gravação",m);
   m=new CastMesh();
   Form(skin,.93f,(Vector3.zero,.026f),(new(-.004f,.026f,.012f),.023f),
    (new(-.018f,.047f,.03f),.02f),(new(-.037f,.056f,.049f),.016f),(new(-.047f,.055f,.061f),.011f));
   m.Ball(nail,new(-.04f,.069f,.053f),new(.018f,.005f,.021f),7,4,Quaternion.Euler(-7,-30,6));
   Save("Polegar",m);
   Save("Mangue",Mangrove165());
   Save("Taboa",Marsh165());
   AssetDatabase.SaveAssets();
   Debug.Log("RC167 equipamento e vegetação, triângulos "+tris);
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
