using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Local metres. Keep the beds, benches, documents and the sight lines down
  // the aisles at their original datums. One vertex-painted draw per interior.
  public static void Bake183(){
   const string path="Assets/Resources/Colares/Oficios183.asset";
   var library=new Dictionary<string,Mesh>();
   if(System.IO.File.Exists(path)){
    foreach(var obj in AssetDatabase.LoadAllAssetsAtPath(path))
     if(obj is Mesh mesh)library.Add(mesh.name,mesh);
    if(!library.ContainsKey("Oficios183"))throw new System.IO.InvalidDataException(path);
   }
   void Store(string label,CastMesh model){
    bool existing=library.TryGetValue(label,out var mesh);
    if(!existing)mesh=new Mesh{name=label};
    else mesh.Clear();
    model.WriteMesh(mesh);
    if(!existing){
     if(library.Count==0)AssetDatabase.CreateAsset(mesh,path);
     else AssetDatabase.AddObjectToAsset(mesh,path);
     library.Add(label,mesh);
    }
    EditorUtility.SetDirty(mesh);
   }
   for(int i=0;i<3;i++)Store(i==0?"Oficios183":"Ofícios • "+i,Retreat183(i));
   for(int i=0;i<4;i++)Store("Palha • "+i,Weave183(i));
   for(int i=0;i<3;i++)Store("Sapopema • "+i,Trunk183(i));
   Store("Mururé",Bank183());
   Store("Longarinas",Landing183());
   Store("Cabana da mata",Hide183());
   for(int i=0;i<3;i++)Store("Floreira • "+i,Sills183(i));
   AssetDatabase.SaveAssets();
   AssetDatabase.ImportAsset(path);
   Debug.Log("RC183 modelos "+library.Count);
  }
  static CastMesh Retreat183(int id){
   var m=new CastMesh();
   var X=Vector3.right;var Y=Vector3.up;var Z=Vector3.forward;
   var oak=C158("#915337");var dark=C158("#482C23");var gold=C158("#DAA651");
   var chalk=C158("#F1DEB0");var blue=C158("#275865");var clay=C158("#AE4933");
   var iron=C158("#3A4341");var cane=C158("#C6965D");
   var sides=new[]{-1,1};
   void Ring(Vector3 p,float radius,Color c,float width){
    Vector3 At(int i)=>p+radius*(X*Mathf.Cos(i*Mathf.PI/10)+Y*Mathf.Sin(i*Mathf.PI/10));
    for(int j=0;j<20;j++)m.Rod(c,At(j),At(j+1),width,-1,5);
   }
   void Pot(Vector3 p,float r,Color c){
    m.Rod(c,p,p+Y*r,.61f*r,r,10);
    m.Rod(c,p+Y*r,p+Y*1.51f*r,r,.54f*r,10);
    m.Rod(chalk,p+Y*1.51f*r,p+Y*1.72f*r,.54f*r,.61f*r,10);
    m.Rod(dark,p+Y*1.715f*r,p+Y*1.728f*r,.49f*r,-1,10);
   }
   // Jambs and sawn brackets. The surviving chapel has a pair of open doors.
   foreach(int s in sides){
    m.Rod(dark,new(2.89f*s,2.37f,-3.68f),new(2.33f*s,3.026f,-3.68f),.071f,-1,5);
    if(id==1){
     for(int j=0;j<7;j++)m.Box(j%3==0?oak:dark,new(s*(.96f+j*.119f),1.362f,-3.786f),new(.116f,2.22f,.085f));
     foreach(float y in new[]{.52f,1.98f}){
      m.Box(blue,new(s*1.31f,y,-3.844f),new(.862f,.16f,.06f));
      m.Box(iron,new(s*1.085f,y,-3.881f),new(.36f,.054f,.023f));
     }
     m.Rod(gold,new(1.58f*s,1.26f,-3.82f),new(1.58f*s,1.26f,-3.92f),.032f,.056f);
    }
   }
   if(id==0){
    // Patchwork folded over the surviving mattress, draping around the footboard.
    foreach(int s in sides){
     var foot=new Vector3(-1.8f+s*.459f,.24f,2.552f);
     m.Rod(dark,foot,foot+Y*1.06f,.058f,.048f);
     m.Ball(oak,foot+Y*1.075f,new(.137f,.146f,.137f));
    }
    for(int j=-3;j<=3;j++)m.Box(oak,new(-1.8f+j*.115f,.959f,2.554f),new(.091f,.541f,.047f));
    m.Box(dark,new(-1.8f,1.221f,2.554f),new(.943f,.084f,.081f));
    Vector3 Quilt(int a,int b){
     float ripple=.017f*Mathf.Sin(a*1.57f+b*.31f);
     return new(-2.27f+.094f*a,b<7?.855f+ripple:.855f-(b-6)*.109f,Mathf.Max(.55f,1.38f-.138f*b)+ripple);
    }
    for(int a=0;a<10;a++)for(int k=0;k<10;k++){
     var color=k==8||k==1?clay:(a+k)%3==0?chalk:blue;
     m.Quad(Shade171(color,.81f+.12f*(a%2)),Quilt(a,k),Quilt(a+1,k),Quilt(a+1,k+1),Quilt(a,k+1));
    }
    // Mosquito net bundled against the wall, coming off the truss at z=1.597.
    Vector3 Fold(int i,int j){
     float u=j*.125f;
     float width=.71f-.52f*Mathf.Exp(-48*(u-.6f)*(u-.6f));
     return new(-2.576f+.066f*Mathf.Sin(i*2.3f+u*1.1f),2.978f-2.5f*u+.031f*Mathf.Cos(i),1.597f+(i/14f-.5f)*width);
    }
    for(int i=0;i<14;i++)for(int j=0;j<8;j++)
     m.Quad(Shade171(chalk,.67f+.19f*Mathf.Cos(i*2)),Fold(i,j),Fold(i+1,j),Fold(i+1,j+1),Fold(i,j+1));
    m.Rod(clay,new(-2.576f,1.429f,1.597f),new(-2.576f,1.52f,1.597f),.148f);
    m.Box(oak,new(.75f,1.86f,3.282f),new(2.57f,.079f,.308f));
    foreach(int s in sides)m.Rod(dark,new(.75f+s,1.546f,3.422f),new(.75f+s,1.855f,3.17f),.033f);
    for(int j=0;j<4;j++)Pot(new(-.294f+.337f*j,1.9f,3.281f),.098f+.023f*(j%3),j==2?blue:clay);
    Pot(new(1.986f,1.1f,2.01f),.157f,clay);
    Ring(new(-1.553f,2.183f,3.386f),.362f,cane,.034f);
    for(int j=-4;j<=4;j++){
     float r=Mathf.Sqrt(.132f-j*j*.0049f);
     m.Rod(cane,new(-1.553f+j*.07f,2.183f-r,3.386f),new(-1.553f+j*.07f,2.183f+r,3.386f),.029f,-1,4);
    }
   }else if(id==1){
    // Retable, radiating wood inlay, blue columns and the frayed edge of the altar cloth.
    m.Box(blue,new(0,1.917f,3.42f),new(2.201f,2.152f,.031f));
    var sun=new Vector3(0,2.44f,3.26f);
    Ring(sun,.653f,gold,.019f);
    for(int j=0;j<32;j++){
     float a=j*Mathf.PI/16;
     var u=X*Mathf.Cos(a)+Y*Mathf.Sin(a);
     var v=Vector3.Cross(u,Z);
     if(j%8==0)continue;
     m.Tri(j%2==0?gold:cane,sun+u*.28f-v*.026f,sun+u*.28f+v*.026f,sun+u*(j%2==0?.912f:.636f));
    }
    // Dark relief in front of the painted wooden cross.
    m.Box(dark,new(0,2.102f,3.291f),new(.063f,1.61f,.074f));
    m.Box(dark,new(0,2.441f,3.291f),new(.957f,.06f,.075f));
    foreach(int s in sides){
     var root=new Vector3(s*1.126f,.24f,3.185f);
     m.Rod(blue,root,root+Y*2.742f,.141f,.113f,9);
     foreach(float h in new[]{.062f,.144f,.848f,2.53f,2.66f})m.Rod(gold,root+Y*h,root+Y*(h+.069f),.164f,.18f,9);
     m.Rod(dark,root+Y*2.733f,new(0,3.419f,3.19f),.095f,-1,6);
     m.Box(oak,new(1.69f*s,1.32f,3.23f),new(.668f,.116f,.407f));
     var vase=new Vector3(1.69f*s,1.378f,3.236f);
     Pot(vase,.148f,blue);
     for(int k=-2;k<=2;k++){
      var tip=vase+Y*(.79f-.078f*Mathf.Abs(k))+X*(.11f*k);
      m.Rod(C158("#4D5625"),vase+Y*.227f,tip,.016f,-1,5);
      for(int j=0;j<4;j++)m.Ball(k%2==0?clay:chalk,tip+Radial171(1.57f*j)*.038f,new(.064f,.113f,.064f),5,3);
     }
     // Painted quatrefoil over the western entrance.
     m.Box(blue,new(s*.64f,3.141f,-3.702f),new(.915f,.093f,.071f));
    }
    Ring(new(0,3.687f,-3.615f),.39f,blue,.075f);
    m.Rod(dark,new(0,3.687f,-3.55f),new(0,3.687f,-3.621f),.357f,-1,16);
    for(int j=0;j<4;j++)Ring(new(.143f*Mathf.Cos(j*1.571f),3.687f+.143f*Mathf.Sin(j*1.571f),-3.645f),.159f,gold,.019f);
    m.Box(chalk,new(0,.974f,2.238f),new(1.422f,.279f,.032f));
    for(int j=-5;j<=5;j++){
     float x=j*.127f;
     m.Tri(chalk,new(x-.064f,.842f,2.222f),new(x+.064f,.842f,2.222f),new(x,.745f,2.222f));
     m.Box(j%2==0?gold:blue,new(x,.921f,2.211f),new(.078f,.078f,.008f),Quaternion.Euler(0,0,45));
    }
   }else{
    var axis=new Vector3(2.13f,1.416f,-1.32f);
    // Brass collars, hood, objective, focus rack and counterbalanced pan head.
    void Lens(float a,float b,float r,float end,Color c)=>m.Rod(c,axis+a*Z,axis+b*Z,r,end,12);
    Lens(-.71f,-.43f,.164f,.148f,dark);Lens(-.718f,-.677f,.178f,.178f,gold);
    Lens(-.721f,-.719f,.142f,.142f,blue);Lens(-.724f,-.722f,.121f,.121f,iron);
    Lens(-.452f,-.397f,.157f,.157f,gold);Lens(-.21f,-.138f,.132f,.131f,gold);
    Lens(.291f,.349f,.084f,.084f,gold);Lens(.315f,.526f,.049f,.051f,iron);
    Lens(.5f,.543f,.071f,.07f,dark);
    m.Box(oak,axis-Y*.112f,new(.278f,.105f,.335f));
    m.Rod(gold,axis-Y*.182f,axis-Y*.145f,.152f,-1,11);
    m.Rod(iron,axis-Y*.117f,axis+new Vector3(-.273f,-.266f,.384f),.022f);
    m.Ball(dark,axis+new Vector3(-.273f,-.266f,.384f),new(.095f,.095f,.152f));
    for(int j=0;j<3;j++){
     Vector3 Leg(int k)=>axis+(Radial171(k*2.094f)*.497f-Y*1.176f)*.67f;
     m.Rod(iron,Leg(j),Leg((j+1)%3),.015f);
     m.Rod(gold,Leg(j),Leg(j)-Y*.05f,.049f);
    }
    // Field sketch to the left of the existing pinned notes.
    m.Box(chalk,new(-.234f,1.951f,3.324f),new(1.038f,.728f,.014f));
    Vector3 Bend(int k)=>new(-.686f+k*.075f,1.991f+.13f*Mathf.Sin(k*.62f)+.06f*Mathf.Cos(k*1.6f),3.309f);
    for(int k=0;k<12;k++){
     m.Rod(blue,Bend(k),Bend(k+1),.014f,-1,5);
     if(k%3==1){
      var pin=Bend(k)+Y*(k%2==0?.134f:-.111f);
      m.Rod(oak,Bend(k),pin,.006f);m.Ball(clay,pin,new(.053f,.05f,.046f),6,3);
     }
    }
    foreach(int s in sides)m.Box(dark,new(0,1.95f+.426f*s,3.31f),new(1.71f,.055f,.083f));
    Ring(new(-1.82f,1.84f,3.361f),.387f,iron,.03f);
    Ring(new(-1.82f,1.817f,3.303f),.355f,dark,.035f);
    m.Rod(iron,new(-1.82f,2.216f,3.44f),new(-1.82f,2.216f,3.21f),.039f);
    for(int j=0;j<4;j++){
     m.Box(j%2==0?blue:oak,new(-1.952f,.903f+j*.092f,2.473f),new(.525f,.092f,.334f),Quaternion.Euler(0,4*j,0));
     m.Box(chalk,new(-1.952f,.903f+j*.092f,2.467f),new(.488f,.057f,.362f),Quaternion.Euler(0,4*j,0));
    }
   }
   return m;
  }
  // Rear wall between the television and the sleeping nook. Keep the
  // switch, bed curtains and contents of each cabinet entirely independent.
  static CastMesh Weave183(int kind){
   var m=new CastMesh();
   var X=Vector3.right;var Y=Vector3.up;var Z=Vector3.forward;
   var fiber=C158("#DAAC62");var dark=C158("#513323");var wood=C158("#935832");
   var chalk=C158("#F4DFB3");var accent=C158(new[]{"#347279","#A03A2D","#476550","#A1592D"}[kind]);
   var origin=new Vector3(-3.114f,2.108f,-.849f);
   m.Box(wood,origin-X*.068f,new(.128f,.136f,1.93f));
   for(int j=-2;j<=2;j++){
    var p=origin+Z*(j*.398f);
    m.Rod(dark,p-X*.03f,p+X*.124f+Y*.013f,.028f,.035f);
    m.Ball(fiber,p+X*.125f+Y*.013f,new(.083f,.083f,.083f),6,3);
   }
   var hat=origin+Z*.397f+X*.057f-Y*.247f;
   m.Rod(fiber,hat,hat+X*.037f,.314f,.281f,16);
   m.Rod(wood,hat+X*.035f,hat+X*.078f,.179f,.165f,14);
   m.Rod(accent,hat+X*.074f,hat+X*.121f,.17f,.153f,14);
   m.Rod(fiber,hat+X*.119f,hat+X*.202f,.15f,.108f,14);
   for(int j=0;j<24;j++){
    var u=Y*Mathf.Cos(j*.2618f)+Z*Mathf.Sin(j*.2618f);
    m.Rod(j%3==0?wood:chalk,hat+X*.038f+u*.171f,hat+X*.038f+u*.286f,.005f,-1,3);
   }
   var o=origin+X*.055f-Z*.4f;
   if(kind==0){
    // Coiled line and cork floats.
    for(int j=0;j<4;j++){
     Vector3 Cord(int i)=>o+X*(.012f*j)+Z*(.228f*Mathf.Cos(i*.392699f)+.016f*j)+Y*((.254f+j*.011f)*(Mathf.Sin(i*.392699f)-1)+.041f);
     for(int i=0;i<16;i++){
      var c=Cord(i);m.Rod(j==1?accent:fiber,c,Cord(i+1),.012f,-1,4);
      if(j==3&&i>7&&i%2==1)m.Ball(i==11?chalk:wood,c,new(.086f,.101f,.066f),6,4);
     }
    }
   }else if(kind==1){
    // A pleated apron hangs from two pegs.
    for(int s=-1;s<=1;s+=2)m.Rod(chalk,o+Z*(s*.396f),o+Z*(s*.213f)-Y*.179f,.021f);
    Vector3 Pleat(int i,int j)=>o+X*(.028f*Mathf.Sin(i*1.24f))+Y*(-.172f-.091f*j+.019f*Mathf.Cos(i*1.14f))+Z*((i-6)*(.036f+.003f*j));
    for(int j=0;j<6;j++)for(int i=0;i<12;i++)
     m.Quad(j==4||i%5==0?chalk:Shade171(accent,.89f+.1f*(i%2)),Pleat(i,j),Pleat(i+1,j),Pleat(i+1,j+1),Pleat(i,j+1));
   }else{
    // Round sieves of two different gauges, interlaced dyed strips.
    for(int j=0;j<2;j++){
     float r=j==0?.251f:.164f;
     var hub=o+Z*(j==0?.086f:-.39f)-Y*(r-.007f);
     m.Rod(wood,hub-X*.057f,hub+X*.039f,r,r,14);
     for(int k=-6;k<=6;k++){
      float delta=k*r*.135f,edge=.92f*Mathf.Sqrt(r*r-delta*delta);
      var mid=hub+X*.041f+Y*delta;
      m.Box((k+kind)%3==0?accent:fiber,mid,new(.012f,.125f*r,edge*2));
      m.Box((k+j)%3==0?chalk:fiber,hub+X*.049f+Z*delta,new(.009f,edge*2,.029f*r));
     }
    }
   }
   return m;
  }
  static CastMesh Trunk183(int variant){
   // Match the original unit cylinder envelope at both ends. Keep the
   // transform, capsule, crown pivot and all previous tree exclusions intact.
   var m=new CastMesh();
   var bark=C158(new[]{"#75533D","#674836","#81644C"}[variant]);
   var moss=C158("#546034");
   int sides=8+variant;
   float[] levels={-1,-.879f,-.59f,.21f,.72f,1};
   float[] radii={.649f,.527f,.461f,.384f,.337f,.285f};
   Vector3 Point(int j,int i){
    i%=sides;
    float a=i*2*Mathf.PI/sides;
    var drift=Radial171(variant*2.25f+.68f*j)*(.215f*Mathf.Sin(j*.6283f));
    var u=Radial171(a+.047f*j);
    float r=radii[j]*(1+.083f*Mathf.Sin(i*7+variant));
    if(j==0&&i%2==0)r+=.63f;
    return drift+u*r+Vector3.up*levels[j];
   }
   for(int i=0;i<sides;i++){
    for(int j=0;j<5;j++){
     var tone=j<2&&(i+variant)%3==1?moss:bark;
     m.Quad(Shade171(tone,.73f+.047f*j+.163f*Mathf.Cos(i*7.45f)),Point(j,i),Point(j+1,i),Point(j+1,i+1),Point(j,i+1));
    }
    m.Tri(bark,Point(5,i+1),Point(5,i),Vector3.up);
    if(i%3!=0)continue;
    var basePt=Point(2,i);
    for(int k=-2;k<=2;k++){
     var u=Radial171(i*2*Mathf.PI/sides+.51f*k);
     var edge=Vector3.Cross(u,Vector3.up)*.115f;
     var mid=basePt+u*.419f+Vector3.up*.072f;
     var end=mid+u*.507f+Vector3.up*(k==0?.067f:-.05f);
     m.Tri(moss,basePt,mid-edge,mid+edge);
     m.Tri(C158("#798745"),mid+edge,mid-edge,end);
    }
   }
   return m;
  }
  static CastMesh Bank183(){
   var m=new CastMesh();
   for(int j=0;j<12;j++){
    var origin=new Vector3(.156f*Mathf.Sin(j*7),0,j*.187f-1.02f);
    for(int i=0;i<6;i++){
     var u=Radial171(j*2.39f+i*1.047f);
     var v=Vector3.Cross(u,Vector3.up);
     float length=.639f+.22f*Mathf.Sin(i*15.63f+j*12.1f);
     var c=C158(i%2==0?"#789845":"#466934");
     Vector3 Leaf(int k,int s){
      float t=k*.25f;
      return origin+length*(u*t+Vector3.up*(.94f*t+.357f*Mathf.Sin(3.9f*t))
       +(.173f*s*v-Vector3.up*.047f*Mathf.Abs(s))*Mathf.Sin(t*3.14159f));
     }
     for(int k=0;k<4;k++){
      m.Quad(c,Leaf(k,0),Leaf(k,1),Leaf(k+1,1),Leaf(k+1,0));
      m.Quad(Shade171(c,.72f),Leaf(k,-1),Leaf(k,0),Leaf(k+1,0),Leaf(k+1,-1));
     }
    }
    if(j%3!=1)continue;
    var head=origin+new Vector3(.13f,.83f,.09f);
    m.Rod(C158("#57822E"),origin,head,.022f,.009f,4);
    for(int i=0;i<7;i++)m.Ball(i%2==0?C158("#A293C1"):C158("#D2BCD5"),
     head+Radial171(i*2.4f)*.044f+Vector3.up*(i*.023f),new(.074f,.086f,.073f),5,3);
   }
   return m;
  }
  static CastMesh Sills183(int variant){
   var m=new CastMesh();
   var wood=C158("#774828");var dark=C158("#492C25");var brass=C158("#DEB16A");
   var accent=C158(new[]{"#416864","#AD4F32","#4C6581"}[variant]);
   // Open plank flower boxes on the gable ends. Both sides have an existing
   // shutter assembly. Leave a gap between the plants and the bottom rail.
   foreach(int side in new[]{-1,1}){
    Vector3 At(float x,float y,float z)=>new(side*(3.09f+x),y,z);
    void Board(Color dye,float x,float y,float z,float w,float h,float length)=>
     m.Box(dye,At(x,y,z),new(w,h,length));
    for(int j=-2;j<=2;j++){
     Board(accent,.32f,.817f+j*.063f,0,.055f,.054f,1.8f);
    }
    Board(dark,.174f,.888f,0,.283f,.06f,1.778f);
    for(int s=-1;s<=1;s+=2){
     Board(wood,.174f,.817f,s*.9f,.359f,.307f,.049f);
     Board(wood,.162f,.65f,s*.704f,.421f,.069f,.069f);
     m.Rod(wood,At(-.031f,.377f,s*.704f),At(.318f,.66f,s*.704f),.046f,-1,5);
     Board(brass,.356f,.827f,s*.703f,.037f,.389f,.047f);
    }
    for(int i=-4;i<=4;i++){
     var p=At(.18f,.91f,i*.184f);
     for(int j=0;j<7;j++){
      var u=Radial171(j*.8976f+i);
      var mid=p+u*.146f+Vector3.up*(.127f+.045f*Mathf.Cos(j*7+i));
      var v=Vector3.Cross(u,Vector3.up)*.072f;
      var top=mid+u*.15f+Vector3.up*(.075f*Mathf.Sin(i*2+j));
      m.Quad(C158(j%2==0?"#657C36":"#3F6226"),p,mid-v,top,mid+v);
     }
     if((i+variant)%3==0){
      var bud=p+Vector3.up*.204f;
      m.Rod(wood,p,bud,.012f,-1,4);
      m.Ball(variant==1?brass:C158("#D1592D"),bud,new(.114f,.103f,.115f),6,3);
     }
    }
   }
   return m;
  }
  static CastMesh Hide183(){
   var m=new CastMesh();
   var wood=C158("#85583B");var trim=C158("#543223");var rust=C158("#9F5332");
   var lime=C158("#AC966E");var green=C158("#435951");
   // The side facing the trail is solid. A storm shutter sits on the wall
   // and the gable ends close the triangular gaps beneath the tin roof.
   foreach(int s in new[]{-1,1}){
    for(int j=-15;j<15;j++){
     float x=(j+.5f)*.2f;
     float top=3.864f-.31f*Mathf.Abs(x);
     m.Box(j%4==0?trim:wood,new(x,(top+2.84f)*.5f,2.501f*s),new(.202f,top-2.84f,.118f));
    }
    m.Box(trim,new(0,2.882f,2.55f*s),new(6.236f,.122f,.164f));
    m.Rod(trim,new(0,3.908f,2.876f*s),new(3.31f,2.827f,2.876f*s),.087f,-1,5);
    m.Rod(trim,new(0,3.908f,2.876f*s),new(-3.31f,2.827f,2.876f*s),.087f,-1,5);
    foreach(float z in new[]{-2.22f,2.22f}){
     m.Box(trim,new(3.133f*s,1.427f,z),new(.125f,2.926f,.161f));
     m.Box(lime,new(3.204f*s,1.427f,z),new(.023f,2.927f,.035f));
    }
    m.Box(trim,new(3.09f*s,.338f,0),new(.095f,.196f,4.682f));
   }
   m.Rod(rust,new(0,3.863f,-2.981f),new(0,3.863f,2.981f),.126f,-1,6);
   for(int j=0;j<11;j++){
    float z=(j-5)*.129f;
    m.Box(j%4==1?wood:green,new(-3.117f,1.553f,z),new(.073f,1.255f,.123f));
    m.Box(j%3==2?trim:wood,new(-3.362f,2.287f,z*1.32f),new(.632f,.057f,.17f),Quaternion.Euler(0,0,18));
   }
   m.Rod(wood,new(-3.177f,1.12f,-.667f),new(-3.177f,1.992f,.667f),.068f,-1,5);
   foreach(float y in new[]{1.029f,2.083f})m.Box(wood,new(-3.19f,y,0),new(.078f,.128f,1.477f));
   m.Box(trim,new(-3.194f,.924f,0),new(.387f,.085f,1.65f));
   return m;
  }
  static CastMesh Landing183(){
   var m=new CastMesh();
   var iron=C158("#514231");var dark=C158("#67422D");var oak=C158("#855133");
   // Match the actual raised spur in LiftLanding, including its sloped deck.
   float Deck(float z)=>.08f+.50f*Mathf.Clamp01((z+30.63f)/4.6f);
   for(int i=0;i<18;i++){
    float z=-30.5f+i*.267f;
    foreach(int s in new[]{-1,1}){
     float x=-43.5f+s*.867f;
     float y=Deck(z);
     m.Rod(iron,new(x,y-.023f,z),new(x,y+.008f,z),.025f,-1,6);
     m.Box(dark,new(x,y-.126f,z),new(.186f,.128f,.276f),Quaternion.Euler(i>15?0:-6.15f,0,0));
     if(i%4==1)m.Rod(oak,new(x,-.49f,z),new(x,y-.098f,z),.085f,-1,6);
    }
   }
   // The overhang of the fish stall needs transverse bearers and angled braces.
   foreach(float z in new[]{-24.38f,-21,-17.62f}){
    m.Box(dark,new(-57.5f,.58f,z),new(6.17f,.218f,.207f));
    foreach(int s in new[]{-1,1}){
     float x=-57.5f+s*2.62f;
     m.Rod(oak,new(x,-.396f,z),new(x-s*1.066f,.56f,z),.099f,-1,6);
     m.Rod(iron,new(x,.346f,z),new(x,.435f,z),.172f,-1,9);
    }
   }
   foreach(int s in new[]{-1,1}){
    float x=-57.5f+s*3.012f;
    m.Box(oak,new(x,.579f,-21),new(.124f,.213f,8.199f));
    m.Rod(dark,new(x,-1.197f,-17.053f),new(x,.632f,-17.053f),.108f,.082f,8);
   }
   return m;
  }
 }
}
