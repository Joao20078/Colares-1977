using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // The arrival uses the village's flat-colour meshes. No primitive objects per
  // plank, letter, root or knot. Only the topsoil and the ramp need triangle collision.
  [MenuItem("Colares/Cenário/Preparar desembarque sul")]
  public static void BakeLanding178(){
   const string path="Assets/Resources/Colares/Desembarque178.asset";
   var existing=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().ToDictionary(m=>m.name);
   int triangles=0;
   void Store(string key,CastMesh data){
    if(!existing.TryGetValue(key,out var shape)){
     shape=new Mesh{name=key};
     if(!AssetDatabase.LoadMainAssetAtPath(path))AssetDatabase.CreateAsset(shape,path);
     else AssetDatabase.AddObjectToAsset(shape,path);
    }
    shape.Clear(false);data.WriteMesh(shape);EditorUtility.SetDirty(shape);
    triangles+=data.Count/3;
   }
   var rng=new System.Random(19771017);
   float R(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
   Color bark=C158("#462E22"),sap=C158("#93603B"),grain=C158("#AF8052"),nail=C158("#30241F"),
    line=C158("#CEA465"),paint=C158("#185052"),white=C158("#FFE39C");
   var dock=new CastMesh();
   for(int i=0;i<45;i++){
    float z=-97.85f+i*.30f;
    float w=R(2.91f,3.01f);
    var wood=Color.Lerp(sap,grain,R(.03f,.84f));
    dock.Box(wood,new(R(-.03f,.03f),.268f,z),new(w,.125f,.289f),Quaternion.Euler(0,R(-.32f,.32f),0));
    foreach(int side in new[]{-1,1}){
     dock.Box(nail,new(1.09f*side,.333f,z),new(.034f,.008f,.035f));
     float x=R(.12f,1.22f)*side,d=R(-.118f,.118f);
     dock.Tri(wood*.7f,new(x-.28f,.332f,z+d),new(x,.332f,z+d+.019f),new(x+.18f,.332f,z+d));
    }
   }
   foreach(int side in new[]{-1,1}){
    float x=side*1.42f;
    dock.Box(bark,new(side*1.09f,.128f,-91.25f),new(.22f,.19f,13.5f));
    dock.Box(sap,new(x,.391f,-91.25f),new(.13f,.14f,13.5f));
    for(int i=0;i<=5;i++){
     float z=-97.83f+2.62f*i,h=i==2?1.16f:R(.76f,1.06f);
     var foot=new Vector3(x,-.87f,z);
     dock.Rod(bark,foot,new(x,h,z),.139f,.108f,8);
     dock.Rod(grain,new(x,h,z),new(x,h+.012f,z),.099f,-1,8);
     for(int j=1;j<=3;j++)
      dock.Rod(j==2?grain:line,new(x,h-.22f+j*.044f,z),new(x,h-.182f+j*.044f,z),.125f,-1,9);
     if(i>0)dock.Rod(sap,foot+Vector3.up*.57f,new(side*1.08f,.13f,z-1),.079f,-1,6);
    }
   }
   dock.Box(sap,new(0,.42f,-97.93f),new(2.76f,.21f,.15f));
   // A tapering, cleated gangway lands flush with the worn path.
   for(int i=0;i<13;i++){
    float t=(i+.5f)/13;
    dock.Box(Color.Lerp(bark,grain,R(.39f,.88f)),new(0,.269f-.29f*t,-84.5f+3.9f*t),
     new(2.95f+.48f*t,.12f,.291f),Quaternion.Euler(4.25f,0,0));
    if(i%3==1)dock.Box(grain,new(0,.344f-.29f*t,-84.5f+3.9f*t),new(2.48f,.038f,.058f));
   }
   var earth=new CastMesh();
   var tracks=new CastMesh();
   var wet=new CastMesh();
   var plants=new CastMesh();
   // Cover the abrupt southern edge (z=-90) before descending through the
   // waterline. The far shore curves independently and has no walkable floor.
   float Lip(float x)=>-90.28f-(.5f+.5f*Mathf.Sin(x*.51f-1.76f))*(1.75f+.68f*Mathf.Sin(x*.82f));
   foreach(bool back in new[]{false,true}){
    Vector3 Sample(int i,int j){
     float x=i*.75f;
     float z=back?-99.76f+1.76f*Mathf.Sin(.27f*x-.91f)+.54f*Mathf.Sin(.86f*x):Lip(x);
     float hill=.53f+.42f*Mathf.Sin(.77f*x+.9f)+.13f*Mathf.Cos(x*2.14f);
     if(back)return j switch{
      0=>new(x,-.19f,-104),1=>new(x,.47f*hill,-101.75f),2=>new(x,.21f*hill,-100),
      3=>new(x,.015f,z-.28f),_=>new(x,-.49f,z+.75f)};
     hill*=Mathf.SmoothStep(0,1,(Mathf.Abs(x)-1.4f)/3);
     return j switch{
      0=>new(x,-.078f,-76+Mathf.Sin(x)),1=>new(x,.024f+.16f*hill,-81+.62f*Mathf.Sin(x*.39f)),
      2=>new(x,.062f+.49f*hill,-86+1.4f*Mathf.Cos(.51f*x)),3=>new(x,.018f+.25f*hill,-89.97f),
      4=>new(x,-.097f,z),_=>new(x,-.57f,z-.72f)};
    }
    for(int i=-73;i<73;i++){
     for(int j=0;j<(back?4:5);j++){
      var a=Sample(i,j);var b=Sample(i+1,j);var c=Sample(i+1,j+1);var d=Sample(i,j+1);
      var col=Color.Lerp(j>=3?C158("#433127"):C158("#654727"),j>=3?sap:C158("#615925"),R(.08f,.82f));
      if(back)plants.Quad(col,a,d,c,b);else earth.Quad(col,a,b,c,d);
     }
     if((i%2!=0&&i%5!=1)||(!back&&Mathf.Abs(i)<6))continue;
     var root=Sample(i,2);
     var toe=Sample(i,3);
     // Grass breaks up the eroded profile. Roots radiate from one buried stump.
     var tuft=Vector3.Lerp(root,toe,R(.41f,.96f));
     int shoots=rng.Next(9,28);
     for(int n=0;n<shoots;n++){
      var basePoint=tuft+new Vector3(R(-.43f,.43f),-.16f,R(-.29f,.29f));
      var end=basePoint+new Vector3(R(-.41f,.41f),R(.29f,.91f),R(-.32f,.32f));
      var width=new Vector3(R(.027f,.093f),0,R(-.055f,.055f));
      var green=Color.Lerp(C158("#20401E"),C158("#999043"),R(.05f,.86f));
      plants.Tri(green,basePoint-width,end,basePoint+width);
      plants.Tri(green,basePoint+width,end,basePoint-width);
     }
     if(i%5==0||i%7==2){
      var knot=tuft+Vector3.up*R(.14f,.33f);
      plants.Rod(bark,tuft-Vector3.up*.23f,knot,.24f,.097f,7);
      for(int k=0;k<3;k++){
       var fork=knot+new Vector3(R(-.56f,.63f),-.081f,back?.32f:-.33f);
       var end=toe+new Vector3(R(-.86f,.86f),-.24f,back?.35f:-.74f);
       plants.Rod(bark,knot,fork,.094f,.061f,5);
       plants.Rod(sap*.71f,fork,end,.062f,.017f,5);
      }
     }else if(i%3==0)plants.Ball(Color.Lerp(nail,C158("#73664D"),R(.26f,.78f)),tuft,new(R(.28f,.71f),.32f,.43f),6,3);
    }
   }
   // A single ribbon fans into the two wheel tracks at the end of Main street.
   Vector3 Road(int i,int j){
    float u=i/18f;
    float x=.53f*Mathf.Sin(u*4.8f)*Mathf.Sin(u*Mathf.PI);
    float w=1.81f+u*1.78f+.21f*Mathf.Sin(i*1.9f);
    float dx=j/4f;
    return new(x+w*dx,.041f+.05f*u+.013f*Mathf.Sin(i*.81f+j)-.12f*Mathf.Pow(Mathf.Abs(dx),8),
      -81.12f+u*6.58f+.19f*Mathf.Sin(j*3.7f+i));
   }
   for(int i=0;i<18;i++)for(int j=-4;j<4;j++){
    var c=Color.Lerp(C158("#674528"),C158("#99734A"),R(.11f,.75f));
    if(j==-2||j==1)c*=.73f;
    earth.Quad(c,Road(i,j),Road(i+1,j),Road(i+1,j+1),Road(i,j+1));
   }
   for(int i=0;i<24;i++){
    var p=new Vector3((i%2==1?-.15f:.15f)+.32f*Mathf.Sin(i*.49f),.081f+.051f*i/24,-81+i*.248f);
    tracks.Box(bark,p,new(.096f,.004f,.158f),Quaternion.Euler(0,i%2==0?15:-8,0));
    tracks.Box(bark,p-Vector3.forward*.116f,new(.081f,.004f,.047f));
   }
   for(int i=0;i<5;i++){
    float z=-80+i*1.06f;
    var p=new Vector3(i%2==1?1.13f:-1.03f,.079f+i*.008f,z);
    Vector3 Edge(int k){float a=k*Mathf.PI/7;return p+new Vector3(.32f*Mathf.Sin(a),0,.61f*Mathf.Cos(a))*(1+.17f*Mathf.Sin(3*a));}
    for(int k=0;k<14;k++)wet.Tri(white,p,Edge(k),Edge(k+1));
   }
   Store("Desembarque178",dock);
   Store("Barranco",earth);
   Store("Raízes",plants);
   Store("Pegadas",tracks);
   Store("Marcas de chuva",wet);
   // Slatted fish boxes, coiled sisal and a suspended cast net with cork floats.
   var kit=new CastMesh();
   void Crate(float x,float y,float z,float angle){
    var rot=Quaternion.Euler(0,angle,0);
    Vector3 P(float u,float v,float w)=>new Vector3(x,y,z)+rot*new Vector3(u,v,w);
    void Slat(float a,float h,float c,float width,float thick,float depth,Color tone)=>
     kit.Box(tone,P(a,h,c),new(width,thick,depth),rot);
    Slat(0,.034f,0,.83f,.066f,.53f,bark);
    foreach(int side in new[]{-1,1}){
     foreach(int k in new[]{-1,1})Slat(.36f*k,.25f,side*.217f,.071f,.5f,.071f,sap);
     for(int i=0;i<4;i++){
      var col=Color.Lerp(sap,grain,R(.08f,.93f));
      Slat(0,.085f+i*.118f,.258f*side,.826f,.102f,.041f,col);
      Slat(.41f*side,.085f+i*.118f,0,.045f,.102f,.554f,col*.89f);
     }
    }
    foreach(int side in new[]{-1,1}){
     kit.Box(sap,P(.438f*side,.267f,0),new(.036f,.065f,.628f),rot*Quaternion.Euler(37,0,0));
     foreach(int edge in new[]{-1,1}){
      Slat(.45f*side,.27f,.207f*edge,.021f,.46f,.052f,sap);
      foreach(float h in new[]{.092f,.423f})Slat(.464f*side,h,.213f*edge,.009f,.021f,.021f,nail);
     }
    }
    for(int n=-2;n<=2;n++)Slat(n*.162f,.507f,0,.154f,.04f,.546f,grain);
   }
   Crate(-1.035f,.33f,-92.03f,86);Crate(-1.022f,.858f,-92.05f,96);
   Crate(-1.02f,.33f,-91.04f,101);Crate(2.34f,.056f,-81.18f,17);
   Crate(2.78f,.096f,-80.45f,-14);
   Vector3 Coil(float t)=>new(-1.026f+Mathf.Sin(t)*.2f,.88f+t*.0028f,-91.04f+Mathf.Cos(t)*.24f);
   for(int i=0;i<72;i++)kit.Rod(i%3==0?line*.83f:line,Coil(i*.52f),Coil((i+1)*.52f),.021f,-1,4);
   foreach(float z in new[]{-91.67f,-87.94f}){
    kit.Rod(sap,new(1.39f,.16f,z),new(1.39f,2.63f,z),.084f,.058f,7);
    kit.Rod(bark,new(1.39f,1.72f,z),new(1.39f,2.34f,z+Mathf.Sign(-90-z)*.53f),.04f,-1,6);
   }
   kit.Rod(bark,new(1.39f,2.38f,-91.93f),new(1.39f,2.38f,-87.65f),.062f,-1,7);
   Vector3 MeshKnot(int i,int j){
    float a=i/26f;
    return new(1.37f+.045f*Mathf.Sin(i*1.32f+j*.43f),2.39f-.27f*Mathf.Sin(a*Mathf.PI)-j*(.119f+.046f*Mathf.Sin(5*a)), -91.64f+3.68f*a);
   }
   for(int i=0;i<26;i++){
    var p=MeshKnot(i,0);var q=MeshKnot(i+1,0);
    if(i%3==0)kit.Rod(i%2==0?white:C158("#C35327"),p,q,.055f,.058f,7);
    kit.Rod(line,p,q,.019f,-1,5);
    for(int j=0;j<10;j++){
     bool up=(j+i)%2==0;
     kit.Rod(line*.84f,MeshKnot(i,up?j:j+1),MeshKnot(i+1,up?j+1:j),.0085f,-1,3);
    }
    kit.Rod(bark,MeshKnot(i,10),MeshKnot(i+1,10),.016f,-1,4);
   }
   kit.Rod(bark,new(-1.38f,.14f,-88.64f),new(-1.38f,2.94f,-88.64f),.097f,.072f,7);
   kit.Rod(sap,new(-1.64f,2.78f,-88.64f),new(-.74f,2.78f,-88.64f),.055f,-1,6);
   kit.Rod(line,new(-.81f,2.77f,-88.64f),new(-.81f,2.49f,-88.64f),.016f,-1,5);
   Store("Malhadeira",kit);
   var signs=new CastMesh();
   void Board(float x,float floor,float z,string text,bool left){
    float height=floor+1.55f;
    float w=.292f*text.Length+.61f;
    signs.Rod(bark,new(x,floor-.25f,z),new(x,height+.44f,z),.091f,.075f,6);
    signs.Box(sap,new(x,height,z-.098f),new(w,.584f,.104f));
    signs.Box(paint,new(x,height,z-.154f),new(w-.07f,.497f,.02f));
    void Stencil(string word,bool rear){
    for(int i=0;i<word.Length;i++){
     int[] rows=word[i] switch{
      'V'=>new[]{5,5,5,5,2},'I'=>new[]{7,2,2,2,7},'L'=>new[]{4,4,4,4,7},
      'A'=>new[]{2,5,7,5,5},'P'=>new[]{6,5,6,4,4},'O'=>new[]{2,5,5,5,2},
      'R'=>new[]{6,5,6,5,5},'T'=>new[]{7,2,2,2,2},'U'=>new[]{5,5,5,5,7},'S'=>new[]{7,4,7,1,7},_=>throw new ArgumentException(text)};
     for(int j=0;j<5;j++)for(int k=0;k<3;k++)if((rows[j]&(4>>k))!=0){
      var p=new Vector3(x-w*.5f+.62f+i*.292f+k*.072f,height+(2-j)*.074f,z-.188f);
      if(rear){
       p.x=x+.67f-i*.292f-k*.072f;p.z=z+.162f;
       signs.Quad(white,p+new Vector3(.036f,-.037f,0),p+new Vector3(.036f,.037f,0),
        p+new Vector3(-.036f,.037f,0),p+new Vector3(-.036f,-.037f,0));
       continue;
      }
      signs.Quad(white,p+new Vector3(-.036f,-.037f,0),p+new Vector3(-.036f,.037f,0),
       p+new Vector3(.036f,.037f,0),p+new Vector3(.036f,-.037f,0));
     }
    }
    }
    Stencil(text,false);
    if(!left){
     signs.Box(paint,new(x,height,z+.118f),new(w-.15f,.489f,.04f));
     Stencil("PORTO",true);
    }
    var a=new Vector3(x-w*.5f+.303f,height,z-.196f);
    var dir=left?Vector3.left:Vector3.up;
    signs.Rod(white,a-dir*.15f,a+dir*.15f,.021f,-1,4);
    foreach(int side in new[]{-1,1})signs.Rod(white,a+dir*.15f,a+Vector3.Cross(dir,Vector3.forward)*(.116f*side),.023f,-1,4);
   }
   Board(-3.35f,.16f,-83.26f,"VILA",false);
   Board(-2.64f,.05f,-68.22f,"POUSO",true);
   Store("Tábuas pintadas",signs);
   AssetDatabase.SaveAssets();
   Debug.Log($"RC178 madeira, margem e marcas do desembarque {triangles} triângulos");
  }
 }
}
