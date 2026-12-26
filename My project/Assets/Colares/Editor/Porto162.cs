using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  public static void BakeLanding(){
   if(!Application.isBatchMode)throw new InvalidOperationException();
   const string path="Assets/Resources/Colares/Porto162.asset";
   var meshes=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().ToDictionary(m=>m.name);
   int triangles=0;
   void Save(string id,CastMesh model){
    if(!meshes.TryGetValue(id,out var mesh)){
     mesh=new Mesh{name=id};
     if(!AssetDatabase.LoadMainAssetAtPath(path))AssetDatabase.CreateAsset(mesh,path);
     else AssetDatabase.AddObjectToAsset(mesh,path);
    }
    mesh.Clear(false);model.WriteMesh(mesh);EditorUtility.SetDirty(mesh);triangles+=model.Count/3;
   }
   Save("Porto162",Stall(true));Save("Pesca",Stall(false));Save("Rede",Hanging());
   Save("Beira",Shoulder(false));Save("Chuva",Shoulder(true));
   AssetDatabase.SaveAssets();
   Debug.Log("RC162 porto 5 malhas, triângulos "+triangles);
  }
  internal static void ReplantLanding16(){
   var edge=AssetDatabase.LoadAllAssetsAtPath("Assets/Resources/Colares/Porto162.asset")
    .OfType<Mesh>().Single(m=>m.name=="Beira");
   edge.Clear(false);
   Shoulder(false).WriteMesh(edge);
   EditorUtility.SetDirty(edge);
   AssetDatabase.SaveAssetIfDirty(edge);
  }
  static CastMesh Stall(bool shop){
   var m=shop?new CastMesh():Shelter161();
   Color dark=C158("#492E22"),cedar=C158("#854127"),timber=C158("#AB7545"),paint=C158("#18524B"),
    cream=C158("#F3D18A"),iron=C158("#423F32"),husk=C158("#D49A52"),leaf=C158("#53732A");
   void Bar(Color c,float x,float y,float z,float w,float h,float d)=>m.Box(c,new(x,y,z),new(w,h,d));
   if(shop){
    for(int j=0;j<14;j++)Bar(j%3==0?timber:cedar,0,.096f,-1.4f+.21f*j,4.23f,.16f,.20f);
    for(int i=0;i<23;i++){
     float x=(i-11)*.18f;
     var tone=Color.Lerp(paint,dark,.17f+.23f*Mathf.Sin(2.072f*i));
     Bar(tone,x,1.37f,1.36f,.181f,2.57f,.135f);
     Bar(i%5==2?timber:cedar,x,.52f,-1.02f,.178f,.89f,.104f);
     Bar(dark,x,2.67f,1.36f,.179f,.35f,.105f);
    }
    foreach(int side in new[]{-1,1}){
     foreach(float z in new[]{1.32f,-1.36f}){
      Bar(dark,side*1.99f,1.19f,z,.167f,2.62f,.16f);
      m.Rod(timber,new(1.98f*side,1.68f,z),new(1.33f*side,2.36f,z),.071f,-1,5);
     }
     for(int i=0;i<13;i++){
      float z=1.25f-i*.21f;
      Bar(i%4==0?cedar:paint,side*2,1.19f,z,.124f,2.43f,.206f);
      Bar(cedar,side*2,2.39f,z,.115f,1.28f*(1-Mathf.Abs(z)*.74f),.211f);
     }
     for(int i=0;i<27;i++){
      float x=-2.29f+i*.176f;
      var c=Color.Lerp(C158("#636A65"),C158("#75351C"),.27f+.19f*Mathf.Sin(i*1.71f));
      m.Box(c,new(x,2.712f,side*.925f),new(.181f,.069f,2.17f),Quaternion.Euler(side*24,0,0));
      m.Rod(iron,new(x-.079f,3.19f,0),new(x-.079f,2.302f,side*1.98f),.023f,-1,5);
     }
     Bar(cedar,0,2.28f,1.95f*side,4.81f,.145f,.123f);
     Bar(timber,0,2.305f,1.956f*side,4.83f,.029f,.135f);
    }
    m.Rod(dark,new(-2.43f,3.186f,0),new(2.43f,3.186f,0),.105f,-1,8);
    for(int j=0;j<3;j++){
     float y=.83f+j*.49f;Bar(timber,0,y,.978f,3.86f,.09f,.63f);
     for(int i=0;i<11;i++){
      Vector3 p=new(-1.66f+.325f*i,y+.05f,.923f);
      var enamel=i%3==0?husk:i%3==1?C158("#BFB28B"):C158("#60311E");
      if(j==2&&i%2==0)continue;
      m.Rod(enamel,p,p+Vector3.up*.235f,.112f,.107f,9);
      m.Rod(iron,p+Vector3.up*.229f,p+Vector3.up*.253f,.117f,-1,9);
      m.Rod(paint,p+Vector3.up*.072f,p+Vector3.up*.134f,.113f,-1,9);
     }
    }
    Bar(dark,0,1,-1.03f,4.25f,.107f,.627f);
    Bar(paint,0,.87f,-1.143f,4.08f,.147f,.061f);
    // The scale and enamel pans are built around one suspended beam.
    m.Rod(iron,new(-.21f,1.04f,-1),new(-.21f,1.68f,-1),.034f);
    Bar(iron,-.21f,1.65f,-1,.765f,.033f,.052f);
    foreach(int side in new[]{-1,1}){
     var p=new Vector3(-.21f+side*.34f,1.22f,-1);
     m.Rod(husk,p,p+Vector3.up*.073f,.103f,.187f,10);
     for(int j=0;j<3;j++)m.Rod(dark,p+Vector3.up*.43f,p+Quaternion.Euler(0,j*120,0)*new Vector3(.18f,.071f,0),.009f,-1,4);
    }
    for(int i=0;i<3;i++){
     var x=.58f+i*.42f;
     m.Rod(cream,new(x,1.048f,-1.06f),new(x,1.428f,-1.06f),.157f,.181f,9);
     m.Rod(husk,new(x,1.408f,-1.06f),new(x,1.476f,-1.06f),.196f,.183f,9);
     m.Ball(i==0?dark:i==1?cream:leaf,new(x,1.471f,-1.06f),new(.34f,.16f,.34f));
    }
   }else{
    // Two paddles, each with a carved blade, a loose coil and a fish trap.
    for(int i=0;i<2;i++){
     Vector3 p=new(-1.81f+.38f*i,0,-1.25f),axis=new(.245f,1,.13f);
     m.Rod(cedar,p+axis*.15f,p+axis*1.91f,.034f,.029f);
     m.Ball(timber,p+axis*.389f,new(.19f,.77f,.065f),7,5,Quaternion.Euler(7,0,-14));
     m.Rod(cream,p+axis*1.9f-Vector3.right*.076f,p+axis*1.9f+Vector3.right*.076f,.031f);
    }
    for(int turn=0;turn<4;turn++)for(int k=0;k<14;k++){
     Vector3 P(int j)=>new(1.17f+.34f*Mathf.Cos(j*Mathf.PI/7),.58f+turn*.036f,.603f+.175f*Mathf.Sin(j*Mathf.PI/7));
     m.Rod(husk,P(k),P(k+1),.024f,-1,5);
    }
   }
   float sx=shop?-1.31f:1.11f;
   for(int side=-1;side<=1;side+=2){
    for(int j=0;j<3;j++){
     Bar(timber,sx,.113f+j*.174f,-1.72f+side*.31f,.92f,.14f,.05f);
     Bar(cedar,sx+side*.433f,.113f+j*.174f,-1.72f,.051f,.14f,.65f);
    }
    foreach(int z in new[]{-1,1})Bar(dark,sx+side*.392f,.24f,-1.72f+z*.25f,.066f,.57f,.069f);
   }
   Bar(dark,sx,.396f,-1.72f,.83f,.063f,.56f);
   for(int j=0;j<8;j++){
    var p=new Vector3(sx-.32f+j%4*.207f,.501f+.029f*Mathf.Sin(j*3),-1.86f+j/4*.265f);
    if(shop)m.Ball(j%3==1?leaf:husk,p,new(.19f,.172f,.211f),6,4);
    else{
     var fish=C158("#88988F");
     m.Ball(fish,p,new(.103f,.12f,.30f),6,4);
     m.Tri(fish,p+Vector3.forward*.1f,p+new Vector3(.053f,0,.209f),p+new Vector3(-.052f,0,.213f));
    }
   }
   // Painted timber signs, with letters cut from a five-row stencil.
   float zSign=shop?-2.036f:-1.631f;
   var alphabet=new[]{"V11116","E74747","N57775","D65556","A25755","P65644","S74217","C34443"};
   string word=shop?"VENDA":"PESCA";
   Bar(dark,0,2.062f,zSign,2.19f,.56f,.106f);
   Bar(shop?paint:cedar,0,2.062f,zSign-.059f,2.09f,.471f,.037f);
   for(int i=0;i<5;i++){
    var code=Array.Find(alphabet,a=>a[0]==word[i]);
    for(int j=0;j<5;j++)for(int k=0;k<3;k++){
     int bits=word[i]=='V'?(j==4?2:5):code[j+1]-'0';
     if((bits&(4>>k))!=0)Bar(cream,(i-2)*.38f+(k-1)*.076f,2.062f+(2-j)*.073f,zSign-.087f,.075f,.074f,.022f);
    }
   }
   return m;
  }
  static CastMesh Hanging(){
   var m=new CastMesh();
   Vector3 Pt(int i,int j){
    float x=(i-8)*.188f;
    return new Vector3(x,.06f*j*(1.1f-.17f*x*x)+.17f*x*x,-.14f*Mathf.Cos(x*3)-j*.006f);
   }
   for(int i=0;i<=16;i++){
    if(i<16)m.Rod(C158("#49281B"),Pt(i,13),Pt(i+1,13),.026f,-1,5);
    if(i%2==0)m.Ball(i%4==0?C158("#CA7134"):C158("#D5B68A"),Pt(i,13),new(.147f,.16f,.113f),6,4);
    for(int j=0;j<13;j++){
     int other=i+((i+j)%2==0?1:-1);
     if(other<0||other>16)continue;
     m.Rod(C158("#B08E5C"),Pt(i,j),Pt(other,j+1),.008f,-1,3);
    }
   }
   return m;
  }
  static CastMesh Shoulder(bool water){
   var m=new CastMesh();
   var random=new System.Random(4317);
   float Next()=>(float)random.NextDouble();
   for(int i=0;i<(water?4:17);i++){
    float side=i%2==0?1:-1;
    float x=side*(water?1.15f+1.36f*Next():3.23f+Next()*1.25f);
    float z=water?-73.54f+i*1.55f:-75.6f+i*.515f+Next()*.48f;
    float w=water?.18f+.17f*Next():.48f+Next()*.71f;
    float length=.41f+Next()*.65f;
    float y=water?.098f:.071f+.075f*Next();
    var c=Color.Lerp(C158("#483524"),C158("#604527"),Next());
    Vector3 Point(int n){
     float a=n*Mathf.PI/7;
     return new(x+w*Mathf.Sin(a)*(1+.16f*Mathf.Cos(3*a)),water?y:-.05f,z+length*Mathf.Cos(a));
    }
    for(int j=0;j<14;j++)m.Tri(c,new(x,y,z),Point(j),Point(j+1));
   }
   if(!water)Verge(m,random);
   return m;
  }
  // This stretch used to have wild banana plants growing across both stalls.
  // Keep the two wheel tracks and group heliconias around the ends of the roofs.
  static void Verge(CastMesh m,System.Random seed){
   float N(float a,float b)=>Mathf.Lerp(a,b,(float)seed.NextDouble());
   var stem=C158("#597132");var baseLeaf=C158("#1A4632");var rim=C158("#72903B");
   var rut=C158("#634628");var rust=C158("#B76632");
   foreach(int side in new[]{-1,1}){
    for(int i=0;i<9;i++){
     float z=-78+i*2.37f+N(.08f,.44f),span=N(1.12f,2.29f),w=N(.06f,.19f);
     Vector3 Track(int k,int edge){
      float t=k/6f,d=z+t*span;
      return new(side*1.04f+Mathf.Sin(d*.18f)*.39f+edge*w*Mathf.Sin(t*3.14f),.061f,d);
     }
     for(int k=0;k<6;k++){
      m.Tri(rut,Track(k,-1),Track(k+1,-1),Track(k+1,1));
      m.Tri(rut,Track(k,-1),Track(k+1,1),Track(k,1));
     }
    }
    for(int i=0;i<24;i++){
     float z=i<5?N(-77.35f,-75.04f):i<16?N(-67.17f,-64.66f):N(-61.91f,-56.69f);
     float size=i%4==0?N(.71f,1.23f):N(.19f,.53f);
     // This combined verge is added after Doorstep169. Leave both sightlines
     // at z=-65 open, including the spread of the blades above the path.
     // Do not consume extra random samples or displace the tracks and stalls.
     if(i>=5&&i<16){
      if(i%4==0)z=-62.02f+.34f*(i-8)+side*.15f;
      else if(z> -66.91f)size=Mathf.Min(.23f,size*.55f);
     }
     var p=new Vector3(side*N(3.77f,5.09f),.016f,z);
     var heart=p+new Vector3(N(-.1f,.1f),size*.54f,N(-.1f,.1f));
     m.Rod(stem,p,heart,.044f*size,-1,5);
     for(int j=0;j<8;j++){
      var spin=Quaternion.Euler(0,137.51f*j+i*47,0);
      float height=N(1.38f,2.82f),length=N(.67f,1.27f);
      Vector3 Leaf(float t,int edge)=>heart+spin*new Vector3(edge*size*.196f*Mathf.Sin(3.14f*t),
       size*(height*t-1.55f*t*t-Mathf.Abs(edge)*.09f*Mathf.Sin(3.14f*t)),size*t*length);
      var tone=Color.Lerp(baseLeaf,rim,N(.02f,.64f));
      for(int k=0;k<4;k++)foreach(int edge in new[]{-1,1}){
       float t=k*.25f,u=t+.25f;
       var a=Leaf(t,0);var b=Leaf(t,edge);var c=Leaf(u,edge);var d=Leaf(u,0);
       var col=edge>0?tone:Color.Lerp(tone,baseLeaf,.37f);
       if(k>0){m.Tri(col,a,b,c);m.Tri(col,a,c,b);}
       if(k<3){m.Tri(col,a,c,d);m.Tri(col,a,d,c);}
      }
     }
     if(i%4==0){
      m.Rod(stem,heart,heart+Vector3.up*size,.015f,-1,5);
      for(int k=0;k<5;k++){
       var a=heart+Vector3.up*(size*(.61f+.084f*k));
       m.Rod(k%2==0?rust:C158("#BA4420"),a,a+new Vector3(k%2==0?.16f:-.16f,.13f,0),.061f,.008f,5);
      }
     }
    }
   }
  }
 }
}
