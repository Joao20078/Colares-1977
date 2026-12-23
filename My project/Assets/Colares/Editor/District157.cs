using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class Village151 {
  static Material Enamel(string label,Color baseTone,Color wear,float polish){
   var map=new Texture2D(64,64,TextureFormat.RGB24,true){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Repeat};
   var dice=new System.Random(157);
   for(int y=0;y<64;y++)for(int x=0;x<64;x++){
    float v=Mathf.PerlinNoise(x*.22f,y*.087f);
    float k=v*.35f+.12f*(float)dice.NextDouble();
    if(polish>.1f&&(v>.775f||x%31==0&&dice.NextDouble()<.35))k=.87f;
    map.SetPixel(x,y,Color.Lerp(baseTone,wear,k));
   }
   map.Apply();
   var shade=Shader.Find("Colares/Equipamento157");
   if(!shade||!shade.isSupported||ShaderUtil.ShaderHasError(shade))throw new InvalidDataException("Shader da lanterna");
   var m=new Material(shade){name=label+"157"};
   m.SetTexture("_BaseMap",Asset(map,label+"157Mapa"));
   m.SetFloat("_Polish",polish);
   return Asset(m,label+"157");
  }

  // A series of elliptical sections perpendicular to the battery axis.
  static void Turn(Joinery part,int faces,Vector3 origin,params Vector3[] sections){
   Vector3 Ring(Vector3 section,int n){
    float t=n*(Mathf.PI*2/faces);
    return origin+new Vector3(Mathf.Cos(t)*section.y,Mathf.Sin(t)*(section.z>0?section.z:section.y),section.x);
   }
   for(int i=0;i<faces;i++){
    for(int j=1;j<sections.Length;j++){
     var a=sections[j-1];var b=sections[j];
     part.Panel(Ring(a,i),Ring(a,i+1),Ring(b,i+1),Ring(b,i));
    }
   }
  }

  static void ReporterLamp(FoundationPlayer reporter){
   var pivot=new GameObject("Lanterna de duas pilhas").transform;
   pivot.SetParent(reporter.GetComponentInChildren<Camera>().transform,false);
   pivot.localPosition=new(.209f,-.175f,.431f);
   pivot.localRotation=Quaternion.Euler(-8,-14,-9);
   var paint=Enamel("Esmalte",new(.16f,.39f,.32f),new(.53f,.51f,.31f),.17f);
   var iron=Enamel("Niquel",new(.78f,.71f,.53f),new(.35f,.35f,.31f),.59f);
   var grip=Enamel("Baquelite",new(.076f,.081f,.062f),new(.28f,.22f,.142f),.08f);
   var red=Enamel("Vermelhao",new(.73f,.165f,.061f),new(.4f,.18f,.05f),.07f);
   var palm=Enamel("Pele",new(.68f,.433f,.28f),new(.52f,.272f,.18f),.023f);
   var cloth=Enamel("Punho",new(.398f,.307f,.186f),new(.197f,.137f,.111f),.017f);
   var barrel=new Joinery();var brass=new Joinery();var dark=new Joinery();var band=new Joinery();
   var fingers=new Joinery();var cuff=new Joinery();
   Transform Place(Joinery kit,string id,Material m){
    var t=kit.Mount(pivot,id+"157",m);
    var r=t.GetComponent<MeshRenderer>();
    r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
    return t;
   }
   var zero=Vector3.zero;
   Turn(barrel,16,zero,new(-.111f,.034f),new(-.103f,.036f),new(.079f,.036f),new(.089f,.039f),
        new(.116f,.058f),new(.132f,.063f),new(.159f,.064f));
   Turn(dark,16,zero,new(-.125f,0),new(-.125f,.028f),new(-.121f,.039f),new(-.108f,.039f));
   Turn(brass,16,zero,new(-.128f,0),new(-.128f,.012f),new(-.125f,.015f));
   for(int i=0;i<22;i++){
    float a=i*Mathf.PI/11;
    var normal=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
    dark.Rod(normal*.038f-Vector3.forward*.12f,normal*.038f-Vector3.forward*.109f,.0021f);
    if(i>=4&&i<=9)continue;
    barrel.Rod(normal*.0355f-Vector3.forward*.093f,normal*.0355f+Vector3.forward*.068f,.00135f);
   }
   void Ring(Joinery material,float z,float r,float width){
    Turn(material,16,zero,new(z,r-.0038f),new(z+.0016f,r),new(z+width-.0016f,r),new(z+width,r-.0038f));
   }
   Ring(brass,-.108f,.0385f,.007f);Ring(brass,.077f,.0405f,.006f);
   Ring(brass,.128f,.065f,.005f);Ring(band,.134f,.0647f,.012f);
   Ring(dark,.146f,.0658f,.007f);
   Turn(brass,20,zero,new(.151f,.064f),new(.157f,.067f),new(.172f,.067f),new(.176f,.062f),
      new(.176f,.054f),new(.161f,.052f),new(.145f,.017f),new(.145f,0));
   for(int i=0;i<30;i++){
    float t=(i+.5f)*Mathf.PI/15;
    var p=new Vector3(Mathf.Cos(t)*.065f,Mathf.Sin(t)*.065f,.156f);
    brass.Rod(p,p+Vector3.forward*.013f,.0019f);
   }
   // Switch track with two countersunk rivets. The traveller has its own pivot.
   dark.Box(new(0,.035f,.033f),new(.032f,.009f,.078f));
   brass.Box(new(0,.040f,.032f),new(.027f,.003f,.073f));
   dark.Box(new(0,.042f,.036f),new(.017f,.003f,.042f));
   foreach(float z in new[]{.001f,.064f})
    dark.Rod(new(0,.041f,z),new(0,.043f,z),.0024f);
   var key=new Joinery();key.Box(new(0,.046f,.025f),new(.022f,.007f,.022f));
   for(int j=0;j<5;j++)key.Box(new(0,.0505f,.0165f+j*.0041f),new(.021f,.003f,.0018f));
   var slider=Place(key,"Chave",red);
   // Stamped nickel plate on the visible flank with two small recessed screws.
   brass.Box(new(-.0365f,.004f,.047f),new(.002f,.017f,.042f));
   foreach(float z in new[]{.0307f,.0633f})dark.Rod(new(-.0365f,.004f,z),new(-.038f,.004f,z),.0017f);
   for(int k=0;k<3;k++)dark.Box(new(-.0378f,.008f-k*.0034f,.047f),new(.0009f,.0017f,.014f+k*.004f));

   // Wrist enters from below and right. Four phalange chains fold under the barrel.
   cuff.Rod(new(.144f,-.174f,-.23f),new(.073f,-.085f,-.111f),.077f,.054f,10);
   cuff.Rod(new(.079f,-.094f,-.119f),new(.059f,-.068f,-.091f),.063f,.059f,10);
   dark.Rod(new(.069f,-.082f,-.1f),new(.066f,-.078f,-.096f),.0605f,.061f,10);
   fingers.Rod(new(.064f,-.072f,-.10f),new(.047f,-.036f,-.043f),.044f,.046f,9);
   Turn(fingers,10,new(.045f,-.021f,0),new(-.087f,.019f,.028f),new(-.071f,.034f,.045f),
    new(-.014f,.036f,.047f),new(.019f,.027f,.039f),new(.027f,.008f,.018f),new(.028f,0));
   for(int k=0;k<4;k++){
    float z=.013f-k*.0233f;float s=k==3?.86f:1;
    var a=new Vector3(.045f,-.034f,z);var b=new Vector3(-.003f,-.047f,z);
    var c=new Vector3(-.037f,-.028f,z+.001f);var d=new Vector3(-.043f,.004f-(1-s)*.08f,z+.002f);
    var e=d+new Vector3(.006f,.009f,.0003f);
    fingers.Rod(a,b,.016f*s,.0135f*s,8);fingers.Rod(b,c,.014f*s,.0125f*s,8);
    fingers.Rod(c,d,.0138f*s,.011f*s,8);fingers.Rod(d,e,.0116f*s,.007f*s,8);
   }
   fingers.Rod(new(.044f,-.003f,-.063f),new(.029f,.033f,-.034f),.025f,.018f,8);
   fingers.Rod(new(.029f,.033f,-.034f),new(.0065f,.0485f,.002f),.019f,.014f,8);
   fingers.Rod(new(.0065f,.0485f,.002f),new(.003f,.047f,.011f),.014f,.008f,8);
   Turn(fingers,10,new(.029f,.032f,-.034f),new(-.022f,0),new(-.012f,.014f),new(0,.02f),new(.014f,.013f),new(.02f,0));
   for(int k=0;k<4;k++){
    float h=k==3?.84f:1;
    Turn(fingers,8,new(-.036f,-.027f,.014f-k*.0233f),new(-.012f,0),new(-.007f,.011f*h),new(0,.014f*h),new(.008f,.011f*h),new(.012f,0));
   }
   Place(barrel,"Tubo",paint);Place(brass,"Aro",iron);Place(dark,"Tampa",grip);
   Place(band,"Friso",red);Place(fingers,"Empunhadura",palm);Place(cuff,"Camisa",cloth);
   var lace=new Joinery();
   Vector3 Loop(int j){
    float t=Mathf.PI*2*j/18;
    return new(-Mathf.Sin(t)*.021f,.066f*(Mathf.Cos(t)-1),.018f*(Mathf.Cos(t)-1));
   }
   for(int j=0;j<18;j++)lace.Rod(Loop(j),Loop(j+1),.0032f);
   var cord=Place(lace,"Alca",grip);
   cord.localPosition=new(-.027f,-.015f,-.12f);
   var props=new SerializedObject(reporter);
   props.FindProperty("fieldLamp").objectReferenceValue=pivot;
   props.FindProperty("lampSlider").objectReferenceValue=slider;
   props.FindProperty("lampLoop").objectReferenceValue=cord;
   props.ApplyModifiedPropertiesWithoutUndo();
   pivot.gameObject.SetActive(false);
  }
  sealed class Kit157 {
   readonly Dictionary<Material,Joinery> parts=new();
   public Joinery this[Material mat]{
    get{
     if(!mat)throw new InvalidDataException("Acabamento da margem");
     if(!parts.TryGetValue(mat,out var boards))parts[mat]=boards=new Joinery();
     return boards;
    }
   }
   public void Install(Transform root,string name){
    foreach(var pair in parts)if(pair.Value.Count>0)pair.Value.Mount(root,name+"157-"+pair.Key.name,pair.Key);
   }
  }
  static Transform At157(Transform parent,string name,Vector3 pos){
   var t=new GameObject(name).transform;
   t.SetParent(parent,false);t.localPosition=pos;return t;
  }
  static void Cord(Joinery j,Vector3 a,Vector3 b,float drop,float radius,int count=10){
   Vector3 Along(float t)=>Vector3.Lerp(a,b,t)-Vector3.up*(drop*4*t*(1-t));
   for(int k=0;k<count;k++)j.Rod(Along(k/(float)count),Along((k+1)/(float)count),radius);
  }
  static void Igarape(Transform root){
   var bridge=At157(root,"Ponte do igarapé",new(194.5f,0,8));
   var deep=GameObject.Find("RC117 Deep Amazon").transform;
   foreach(Transform t in deep){
    if(t.name=="Bridge plank"||t.name=="Bridge rail"||t.name=="Bridge post")t.GetComponent<Renderer>().enabled=false;
   }
   var set=new Kit157();
   var wood=set[timber];var rail=set[rosewood];var binding=set[Finish156("Sisal156")];
   var clay=set[tile];
   for(int i=0;i<25;i++){
    float x=-4.2f+i*.35f;
    var joist=i%5==1?rail:wood;
    joist.Box(new(x,.078f,0),new(.344f,.181f,2.96f+.11f*Mathf.Cos(i*2.3f)));
    foreach(int side in new[]{-1,1})binding.Rod(new(x,.161f,side*1.07f),new(x,.177f,side*1.07f),.022f,.014f);
   }
   foreach(int s in new[]{-1,1}){
    rail.Box(new(0,-.115f,s*.96f),new(9.26f,.22f,.209f));
    for(int i=0;i<=4;i++){
     float x=-4.2f+i*2.1f;
     float z=s*1.346f;
     var y=i==0||i==4?2.973f:1.27f+.13f*Mathf.Sin(i*2f);
     rail.Rod(new(x,-1.37f,z),new(x,y,z),.129f,.094f,8);
     for(int l=0;l<4;l++)binding.Rod(new(x,.85f+.051f*l,z),new(x,.898f+.051f*l,z),.132f,.132f,8);
     if(i<4){
      Cord(binding,new(x,1.055f,z),new(x+2.1f,1.055f,z),.131f,.037f);
      wood.Timber(new(x,.32f,z),new(x+2.1f,.78f,z),.075f,.091f);
      wood.Timber(new(x,.78f,z+.041f),new(x+2.1f,.32f,z+.041f),.069f,.085f);
      rail.Timber(new(x,-.64f,z),new(x+1.06f,-.04f,z),.11f,.14f);
     }
     if(i==0||i==4){
      Solid(bridge,"Pé-direito da ponte",new(x,1.86f,z),new(.202f,1.91f,.202f));
      rail.Timber(new(x,1.92f,z),new(x,2.72f,s*.64f),.119f,.095f);
      rail.Box(new(x,2.752f,0),new(.172f,.162f,3.41f));
      rail.Box(new(x,3.399f,0),new(1.612f,.118f,.16f));
      for(int l=-4;l<=4;l++){
       float xx=x+l*.17f;
       var sheet=l%3==0?wood:clay;
       sheet.Timber(new(xx,3.4f,0),new(xx,2.63f,s*1.85f),.161f,.109f);
      }
     }
    }
   }
   set.Install(bridge,"Ponte");
   var bank=new Kit157();var mud=bank[Finish156("Humus155")];var clayBank=bank[earth];
   var rootWood=bank[rosewood];var palm=bank[green];var tips=bank[Finish156("Dossel156-2")];
   var rng=new System.Random(827);
   float Pick(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
   foreach(int side in new[]{-1,1}){
    Vector3 Edge(int i,int j){
     float z=i*1.6f;
     float wave=1.07f+Mathf.Sin(z*.45f)*.47f+.34f*Mathf.Sin(z*.84f+side*4);
     return new(side*(3.54f-wave*j/3),new[]{.041f,-.124f,-.405f,-.67f}[j],z);
    }
    for(int k=-30;k<30;k++){
     for(int j=0;j<3;j++){
      var part=j==1?clayBank:mud;
      part.Panel(Edge(k,j),Edge(k+1,j),Edge(k+1,j+1),Edge(k,j+1),side>0);
      if(j==0)part.Panel(Edge(k,0),Edge(k,0)+Vector3.right*side*.73f,Edge(k+1,0)+Vector3.right*side*.73f,Edge(k+1,0));
     }
     if(Mathf.Abs(k)<2||Pick(0,1)<.23f)continue;
     var basePoint=Edge(k,1);
     float scale=Pick(.54f,1.42f);
     for(int j=-2;j<3;j++){
      var knee=basePoint+new Vector3(-side*Pick(.08f,.452f),Pick(.21f,.68f),j*.183f);
      var end=knee+new Vector3(-side*Pick(.17f,.51f),-1.16f,j*.31f);
      rootWood.Rod(basePoint+new Vector3(side*.54f,.06f,0),knee,.107f,.078f);
      rootWood.Rod(knee,end,.08f,.035f);
     }
     for(int j=0;j<10;j++){
      var rot=Quaternion.Euler(0,j*137f+k*15,0);
      var up=basePoint+Vector3.up*scale*.4f;
      var mid=up+rot*new Vector3(0,scale*Pick(.07f,.67f),scale*.38f);
      var point=mid+rot*new Vector3(0,Pick(-.4f,.43f),scale*.582f);
      var left=rot*Vector3.left*scale*.139f;
      palm.Rod(basePoint,up,.016f);
      tips.Panel(up,mid+left,point,mid+Vector3.up*.076f);
      palm.Panel(up,mid+Vector3.up*.076f,point,mid-left);
     }
    }
   }
   bank.Install(bridge,"Barranco");
  }

  static void FieldHut(Transform root,SerializedObject film){
   var old=GameObject.Find("Abandoned cabin").transform;
   var hut=At157(root,"Barraco das fotografias",old.position);
   var set=new Kit157();var wood=set[timber];var dark=set[rosewood];var board=set[green];
   var silver=set[tin];var paper=set[cream];var rust=set[tile];var twine=set[Finish156("Sisal156")];
   foreach(Transform p in old){
    if(p.name.Contains("wall")||p.name=="Door lintel")Coat(p,timber);
    if(p.name=="Roof")Coat(p,tin);
    if(p.name=="Floor"||p.name=="Old table")Coat(p,rosewood);
   }
   foreach(int sign in new[]{-1,1}){
    for(int j=-10;j<=10;j++){
     float z=.264f*j;
     silver.Rod(new(0,3.942f,z),new(3.292f*sign,2.869f,z),.04f,.046f);
     if(Mathf.Abs(j)<10)dark.Box(new(3.093f*sign,1.44f,z),new(.051f,2.838f,.035f));
    }
    foreach(float z in new[]{-2.596f,2.596f}){
     dark.Timber(new(0,3.91f,z),new(3.293f*sign,2.832f,z),.147f,.157f);
     dark.Box(new(3*sign,1.49f,z),new(.183f,2.97f,.16f));
     dark.Box(new(0,2.904f,z),new(6.17f,.161f,.18f));
     for(int i=0;i<13;i++){
      float x=sign*(.121f+i*.232f),h=1.048f-Mathf.Abs(x)*.322f;
      wood.Box(new(x,2.848f+h*.5f,z*.967f),new(.235f,h,.156f));
     }
    }
    dark.Box(new(.932f*sign,1.34f,-2.599f),new(.143f,2.54f,.178f));
    for(int i=0;i<10;i++)wood.Box(new(sign*(1.035f+.2f*i),1.51f,-2.6f),new(.192f+.005f*Mathf.Sin(i),2.54f,.041f));
    dark.Box(new(2.724f*sign,1.305f,-4.059f),new(.141f,2.61f,.148f));
    Solid(hut,"Esteio do telheiro",new(2.72f*sign,1.31f,-4.054f),new(.167f,2.61f,.17f));
    dark.Timber(new(2.72f*sign,1.84f,-4.03f),new(2.72f*sign,2.737f,-3.23f),.12f,.114f);
    dark.Timber(new(2.72f*sign,1.9f,-4.03f),new(1.96f*sign,2.51f,-4.03f),.135f,.115f);
   }
   silver.Rod(new(0,3.906f,-2.96f),new(0,3.906f,2.96f),.142f,.142f,8);
   dark.Box(new(0,2.49f,-4.07f),new(6.42f,.16f,.15f));
   for(int j=0;j<29;j++){
    float x=-3.162f+j*.226f;
    var metal=j%6==2?rust:silver;
    float z=-4.42f+.053f*Mathf.Sin(j*18);
    metal.Panel(new(x,2.97f,-2.513f),new(x+.23f,2.97f,-2.513f),new(x+.23f,2.5f,z),new(x,2.5f,z));
    metal.Rod(new(x,2.965f,-2.515f),new(x,2.504f,z),.029f);
   }
   for(int j=0;j<9;j++)wood.Box(new(0,.065f,-2.68f-j*.21f),new(5.76f,.12f,.203f));
   Solid(hut,"Assoalho de entrada",new(0,.063f,-3.54f),new(5.76f,.125f,1.894f));
   // One detached door leaf leans against the facade. Preserve the open route to the logbook.
   for(int j=0;j<7;j++){
    float x=-2.488f+j*.186f;
    board.Timber(new(x,.123f,-3.12f),new(x+.155f,2.305f,-2.652f),.179f,.091f);
   }
   dark.Timber(new(-2.52f,.47f,-3.129f),new(-1.234f,1.99f,-2.775f),.089f,.109f);
   Solid(hut,"Folha encostada",new(-1.858f,1.205f,-2.912f),new(1.33f,2.15f,.528f));
   // Hanging negatives and contact prints, fixed with split bamboo pegs.
   Cord(twine,new(-2.88f,2.425f,1.96f),new(2.88f,2.29f,2.074f),.289f,.013f,18);
   for(int i=0;i<10;i++){
    float t=.045f+i*.1f;
    var p=new Vector3(Mathf.Lerp(-2.88f,2.88f,t),Mathf.Lerp(2.425f,2.29f,t)-.289f*4*t*(1-t),1.96f+.114f*t);
    float h=i%3==0?.359f:.271f;
    paper.Box(p-Vector3.up*h*.5f,new(.391f,h,.009f));
    dark.Box(p-Vector3.up*(h*.47f)-Vector3.forward*.007f,new(.336f,h-.069f,.007f));
    wood.Box(p,new(.026f,.093f,.034f),i-5);
    if(i==5||i==6)paper.Rod(p+new Vector3(.037f,-.095f,-.012f),p+new Vector3(.037f,-.095f,-.02f),.013f,.011f,8);
   }
   var filmBox=new Vector3(-1.64f,1.416f,.583f);
   dark.Box(filmBox,new(.378f,.264f,.29f));
   foreach(int s in new[]{-1,1})silver.Box(filmBox+new Vector3(.15f*s,0,0),new(.024f,.272f,.318f));
   for(int j=0;j<6;j++)board.Box(filmBox-Vector3.forward*(.17f+j*.036f),new(.272f,.217f,.023f));
   dark.Rod(filmBox-Vector3.forward*.342f,filmBox-Vector3.forward*.438f,.096f,.083f,12);
   silver.Rod(filmBox-Vector3.forward*.436f,filmBox-Vector3.forward*.45f,.087f,.086f,12);
   dark.Rod(filmBox-Vector3.forward*.448f,filmBox-Vector3.forward*.454f,.073f,.073f,12);
   for(int j=0;j<3;j++){
    var foot=filmBox-Vector3.up*1.26f+Quaternion.Euler(0,j*120,0)*Vector3.forward*.517f;
    wood.Timber(foot,filmBox-Vector3.up*.098f,.047f,.049f);
   }
   Solid(hut,"Tripé",filmBox-Vector3.up*.592f,new(.787f,1.34f,.8f));
   var negative=new Joinery();negative.Box(new(0,-.154f,0),new(.282f,.312f,.011f));
   var photo=negative.Mount(hut,"Prova157",cream);
   photo.localPosition=new(-.005f,2.07f,1.98f);
   film.FindProperty("hangingPrint").objectReferenceValue=photo;
   for(int i=0;i<5;i++){
    dark.Box(new(2.78f,.266f+i*.238f,-.8f),new(.231f,.162f,1.37f));
    wood.Box(new(2.661f,.26f+i*.238f,-.8f),new(.039f,.066f,1.32f));
   }
   Solid(hut,"Gaveteiro",new(2.79f,.732f,-.8f),new(.32f,1.136f,1.41f));
   set.Install(hut,"Revelacao");
  }
  static Material litWax;
  static void Parish(Transform root,SerializedObject film){
   var yard=At157(root,"Largo das promessas",new(0,0,183));
   var set=new Kit157();var beams=set[rosewood];var white=set[cream];var wax=set[litWax];var cord=set[Finish156("Sisal156")];
   var indigo=set[bluePaint];var red=set[tile];var ocher=set[ochre];var greenWall=set[green];var seat=set[timber];
   void Candle(Vector3 p,float h){
    white.Rod(p,p+Vector3.up*h,.036f,.032f,8);
    wax.Rod(p+Vector3.up*h,p+Vector3.up*(h+.068f),.018f,.001f,6);
   }
   // The ropes follow the approach without crossing the path at head height.
   foreach(int s in new[]{-1,1}){
    for(int i=0;i<=2;i++){
     float z=-16+i*4.52f;
     beams.Rod(new(s*4.92f,-.28f,z),new(s*4.92f,3.57f,z),.106f,.077f,7);
     Solid(yard,"Mourão do largo",new(s*4.92f,1.69f,z),new(.19f,3.47f,.19f));
     if(s<0)continue;
     Cord(cord,new(-4.92f,3.42f,z),new(4.92f,3.42f,z),.61f,.013f,24);
     for(int k=0;k<21;k++){
      float t=(k+.5f)/21;float across=9.84f*t-4.92f;
      var a=new Vector3(across,3.42f-2.44f*t*(1-t),z);
      if((k+i*3)%11==1)continue;
      var color=((k+2*i)%5) switch {0=>red,1=>white,2=>indigo,3=>ocher,_=>greenWall};
      Vector3 P(float u,float v)=>a+new Vector3(u,-v+u*(t-.5f)*.46f,.31f*v*Mathf.Sin(k*6.7f));
      color.Panel(P(-.163f,0),P(.163f,0),P(.163f,.318f),P(0,.196f));
      color.Panel(P(-.163f,0),P(0,.196f),P(-.163f,.318f),P(-.163f,.318f));
     }
    }
    for(int i=0;i<2;i++){
     float z=i==0?-9f:-18.93f;
     for(int k=0;k<3;k++)seat.Box(new(s*(4.24f+.136f*k),.497f,z),new(.128f,.086f,2.52f));
     foreach(int a in new[]{-1,1}){
      beams.Box(new(s*4.54f,.48f,z+a*.934f),new(.093f,1.055f,.114f));
      beams.Box(new(s*4.21f,.206f,z+a*.934f),new(.084f,.51f,.109f));
     }
     seat.Box(new(4.49f*s,.89f,z),new(.067f,.164f,2.49f));
     Solid(yard,"Banco do largo",new(s*4.38f,.41f,z),new(.58f,.843f,2.46f));
    }
    // Timber ribs and painted panels behind the actual altar.
    float x=2.24f*s;
    beams.Box(new(x,1.57f,4.78f),new(.189f,2.96f,.17f));
    indigo.Box(new(x*.52f,1.623f,4.894f),new(2.26f,2.75f,.077f));
    beams.Timber(new(x,1.86f,4.762f),new(x*.55f,3.012f,4.76f),.122f,.17f);
    white.Box(new(s*1.12f,.84f,4.73f),new(2.26f,.095f,.175f));
    for(int i=0;i<7;i++){
     float k=s*(.321f+.255f*i);
     ocher.Timber(new(k,1.77f,4.802f),new(k*.226f,2.92f,4.8f),.027f,.041f);
    }
    for(int i=0;i<3;i++){
     float z=-3.28f+i*3.67f;
     beams.Box(new(s*3.279f,1.642f,z),new(.158f,2.96f,.152f));
     beams.Timber(new(s*3.27f,2.07f,z),new(s*2.4f,3.013f,z),.124f,.136f);
     if(s>0)beams.Box(new(0,2.962f,z),new(6.67f,.124f,.145f));
    }
    seat.Box(new(2.626f*s,.899f,3.84f),new(.856f,.111f,.652f));
    foreach(int t in new[]{-1,1})beams.Box(new(2.626f*s+t*.307f,.581f,3.84f),new(.095f,.667f,.538f));
    Solid(yard,"Mesa de velas",new(2.626f*s,.603f,3.84f),new(.856f,.709f,.652f));
    for(int j=0;j<11;j++)Candle(new(2.626f*s+((j%4)-1.5f)*.146f,.952f,3.69f+j/4*.15f),.184f+.077f*Mathf.Cos(j*14f));
   }
   white.Box(new(0,2.11f,4.609f),new(.112f,1.198f,.123f));
   white.Box(new(0,2.348f,4.612f),new(.749f,.112f,.104f));
   var rope=new Joinery();rope.Rod(Vector3.zero,Vector3.down*1.81f,.019f);
   for(int j=0;j<4;j++)rope.Rod(Vector3.down*(1.71f+j*.036f),Vector3.down*(1.744f+j*.036f),.049f,.046f);
   var pull=rope.Mount(yard,"Cordao157",Finish156("Sisal156"));
   pull.localPosition=new(-1.21f,2.974f,-3.726f);
   film.FindProperty("bellPull").objectReferenceValue=pull;
   var flame=At157(yard,"Lampião do altar",new(-.4f,1.87f,3.48f)).gameObject.AddComponent<Light>();
   flame.color=new(1,.555f,.231f);flame.range=5.6f;flame.intensity=2.51f;
   set.Install(yard,"Largo");
  }
  static void Sales(Transform root,SerializedObject film){
   var kiosk=At157(root,"Rádio de plantão",new(-5.9f,0,114));
   var set=new Kit157();var dark=set[rosewood];var enamel=set[green];var face=set[cream];
   var metal=set[tin];var wire=set[Finish156("Sisal156")];var dial=set[litWax];
   // The station and its evidence stay in place. The new bezel sits over the old flat panel.
   dark.Box(new(-.35f,1.08f,-.213f),new(.651f,.323f,.033f));
   face.Box(new(-.222f,1.129f,-.234f),new(.324f,.113f,.012f));
   dial.Box(new(-.222f,1.123f,-.244f),new(.296f,.076f,.012f));
   for(int k=0;k<25;k++){
    float x=-.36f+.0115f*k;
    dark.Box(new(x,1.14f,-.254f),new(.0023f,k%4==0?.035f:.016f,.002f));
   }
   for(int k=0;k<13;k++)metal.Box(new(-.54f,.956f+.021f*k,-.238f),new(.185f,.009f,.014f));
   for(int j=0;j<3;j++){
    var p=new Vector3(-.33f+j*.11f,1,-.228f);
    metal.Rod(p,p-.031f*Vector3.forward,.044f,.041f,10);
    dark.Rod(p-.031f*Vector3.forward,p-.053f*Vector3.forward,.036f,.034f,10);
    face.Box(p-new Vector3(0,-.016f,.054f),new(.007f,.023f,.005f),j*35);
   }
   var needle=new Joinery();needle.Box(Vector3.zero,new(.008f,.074f,.005f));
   var index=needle.Mount(kiosk,"Ponteiro157",tile);index.localPosition=new(-.245f,1.122f,-.259f);
   film.FindProperty("dialIndex").objectReferenceValue=index;
   Cord(dark,new(-.676f,1.063f,0),new(-.94f,.78f,.26f),.36f,.009f);
   for(int i=0;i<9;i++){
    float y=2.67f+i*.465f;
    var a=new Vector3(1.255f,y,.65f);var b=a+new Vector3(.319f,.465f,.079f);
    metal.Rod(a,b,.018f);metal.Rod(b-Vector3.right*.319f,a+Vector3.right*.319f,.018f);
   }
   foreach(float x in new[]{1.255f,1.574f})metal.Rod(new(x,0,.682f),new(x,6.94f,.682f),.042f,.034f,8);
   metal.Box(new(1.4f,6.77f,.683f),new(2.127f,.048f,.045f));
   Cord(wire,new(.35f,6.76f,.683f),new(-4.21f,3.719f,.734f),.57f,.015f);
   // Public waiting area against the west side of the approach.
   for(int i=0;i<9;i++){
    float x=-10.81f+i*.408f;
    var canvas=i%3==0?face:enamel;
    canvas.Panel(new(x,2.88f,-2.02f),new(x+.413f,2.88f,-2.02f),new(x+.413f,2.38f,-4.84f),new(x,2.38f,-4.84f));
    canvas.Box(new(x+.206f,2.287f,-4.84f),new(.41f,.21f,.046f));
   }
   foreach(float x in new[]{-10.62f,-7.34f}){
    dark.Rod(new(x,-.18f,-4.754f),new(x,2.423f,-4.754f),.077f);
    Solid(kiosk,"Poste do abrigo",new(x,1.13f,-4.754f),new(.16f,2.36f,.16f));
   }
   dark.Box(new(-8.98f,2.34f,-4.74f),new(3.584f,.112f,.119f));
   set.Install(kiosk,"Plantao");

   var stall=At157(root,"Feira da farinha",new(11.6f,0,102.4f));
   var market=new Kit157();var wood=market[timber];var legs=market[rosewood];var dye=market[bluePaint];var burlap=market[Finish156("Sisal156")];
   var ripe=market[ochre];var flour=market[cream];var leaves=market[green];
   foreach(int s in new[]{-1,1}){
    float z=2.32f*s;
    foreach(float x in new[]{-1.34f,1.34f}){
     legs.Rod(new(x,-.15f,z),new(x,2.43f,z),.09f,.069f);
     Solid(stall,"Poste da barraca",new(x,1.24f,z),new(.19f,2.54f,.19f));
     legs.Timber(new(x,1.85f,z),new(x,2.44f,z-.572f*s),.095f,.099f);
    }
    legs.Box(new(0,2.41f,z),new(3.43f,.129f,.127f));
    for(int j=0;j<21;j++){
     float zz=-2.56f+j*.244f;
     var cloth=j%4>1?dye:flour;
     cloth.Panel(new(0,3.18f,zz),new(0,3.18f,zz+.245f),new(1.817f*s,2.26f,zz+.245f),new(s*1.817f,2.26f,zz));
     cloth.Box(new(1.815f*s,2.174f,zz+.123f),new(.03f,.188f,.248f));
    }
   }
   legs.Box(new(0,3.09f,0),new(.12f,.16f,5.36f));
   for(int k=0;k<5;k++)wood.Box(new(-1.221f+k*.186f,.834f,0),new(.182f,.086f,4.42f));
   Solid(stall,"Balcão da farinha",new(-.854f,.445f,0),new(.926f,.867f,4.45f));
   for(int n=0;n<6;n++){
    float z=-1.82f+.716f*n;
    legs.Box(new(-.877f,.43f,z),new(.732f,.862f,.093f));
    var a=new Vector3(-.893f,.879f,z);
    bool sack=n%3==0;
    float h=sack?.55f:.202f;
    burlap.Rod(a,a+Vector3.up*h,.216f,.288f,10);
    for(int k=0;k<3;k++)legs.Rod(a+Vector3.up*(h-k*.036f),a+Vector3.up*(h-k*.036f+.014f),.298f-k*.008f,.295f-k*.008f,10);
    if(sack)flour.Rod(a+Vector3.up*h,a+Vector3.up*(h+.105f),.263f,.057f,10);
    else for(int j=0;j<12;j++){
     float angle=2.4f*j;
     var fruit=a+new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle))*.063f*Mathf.Sqrt(j)+Vector3.up*(h+.083f-.006f*j);
     var color=n%2==0?leaves:ripe;
     color.Rod(fruit-Vector3.up*.045f,fruit+Vector3.up*.026f,.05f,.075f,7);
     color.Rod(fruit+Vector3.up*.026f,fruit+Vector3.up*.078f,.075f,.035f,7);
    }
   }
   market.Install(stall,"Farinha");
  }
  static void Dispatch(Transform root,SerializedObject film){
   var desk=At157(root,"Mesa de datilografia",new(-13.18f,.25f,117.56f));
   var kit=new Kit157();var wood=kit[timber];var dark=kit[rosewood];
   var body=kit[green];var steel=kit[tin];var ivory=kit[cream];var amber=kit[litWax];
   for(int k=0;k<5;k++)wood.Box(new(0,.757f,(k-2)*.187f),new(1.68f,.102f,.181f));
   foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})
    dark.Box(new(x*.718f,.375f,z*.35f),new(.096f,.756f,.088f));
   Solid(desk,"Mesa do posto",new(0,.4f,0),new(1.682f,.818f,.934f));
   dark.Box(new(0,.827f,0),new(.52f,.036f,.453f));
   body.Box(new(0,.902f,.083f),new(.501f,.136f,.273f));
   for(int j=0;j<4;j++){
    float h=.866f+j*.021f;float z=-.174f+j*.042f;
    dark.Box(new(0,h-.018f,z),new(.474f,.029f,.065f));
    for(int k=0;k<11;k++){
     var q=new Vector3((k-5)*.039f+(j%2==0?.009f:0),h,z);
     steel.Rod(q-Vector3.up*.018f,q,.0176f,.0176f,8);
     ivory.Rod(q,q+Vector3.up*.006f,.0147f,.0147f,8);
     dark.Box(q+Vector3.up*.0065f,new(.004f,.001f,.01f),k*7);
    }
   }
   dark.Box(new(0,.863f,-.216f),new(.263f,.018f,.02f));
   foreach(int s in new[]{1,-1}){
    body.Box(new(.241f*s,.874f,-.119f),new(.028f,.077f,.199f));
    dark.Rod(new(.144f*s,.956f,.043f),new(.144f*s,.977f,.043f),.069f,.065f,12);
    steel.Rod(new(.144f*s,.977f,.043f),new(.144f*s,.981f,.043f),.019f);
   }
   var carriage=At157(desk,"Carro da máquina",new(0,1.017f,.119f));
   var movable=new Kit157();
   var wheel=movable[rosewood];
   var page=movable[cream];
   wheel.Rod(new(-.26f,0,0),new(.26f,0,0),.042f,.042f,16);
   foreach(int i in new[]{-1,1})movable[tin].Rod(new(i*.227f,0,0),new(i*.268f,0,0),.047f,.047f,12);
   movable[tin].Rod(new(-.23f,.017f,.014f),new(-.34f,.118f,-.071f),.008f);
   wheel.Box(new(-.34f,.117f,-.086f),new(.047f,.015f,.044f));
   page.Box(new(0,.177f,.025f),new(.304f,.333f,.005f));
   for(int j=0;j<12;j++)for(int k=0;k<6;k++){
    if((j+k*2)%11==0)continue;
    float w=.031f+.009f*Mathf.Sin(j+k*45);
    wheel.Box(new(-.112f+.043f*k,.303f-.016f*j,.021f),new(w,.0026f,.0018f));
   }
   wheel.Box(new(-.061f,.083f,.021f),new(.142f,.014f,.002f));
   movable.Install(carriage,"Carro");
   film.FindProperty("carriage").objectReferenceValue=carriage;
   steel.Rod(new(-.534f,.819f,.182f),new(-.534f,.851f,.182f),.108f,.096f,12);
   steel.Rod(new(-.534f,.851f,.182f),new(-.534f,1.33f,.182f),.016f);
   steel.Rod(new(-.534f,1.33f,.182f),new(-.394f,1.562f,.076f),.013f);
   body.Rod(new(-.394f,1.562f,.076f),new(-.394f,1.421f,.076f),.066f,.198f,16);
   amber.Rod(new(-.394f,1.423f,.076f),new(-.394f,1.405f,.076f),.191f,.177f,16);
   for(int i=0;i<4;i++)ivory.Box(new(.53f,.818f+.02f*i,-.05f),new(.297f,.018f,.428f));
   wood.Box(new(.538f,.892f,-.05f),new(.233f,.009f,.017f));
   var lamp=At157(desk,"Luz de leitura",new(-.369f,1.321f,.076f)).gameObject.AddComponent<Light>();
   lamp.color=new(1,.69f,.452f);lamp.range=1.98f;lamp.intensity=.66f;
   kit.Install(desk,"Maquina");
  }
  static void Lanes(Transform root){
   for(int i=0;i<8;i++){
    var house=GameObject.Find("Residencia norte "+i).transform;
    var pad=At157(root,"Entrada "+i,house.position);
    pad.rotation=house.rotation;
    var lot=new Kit157();
    var rail=lot[rosewood];var slats=lot[(i%4) switch{0=>green,1=>cream,2=>bluePaint,_=>ochre}];
    var frame=lot[timber];var track=lot[earth];
    foreach(int s in new[]{-1,1}){
     // Angled braces and ventilated wooden shutters on the outer faces.
     rail.Timber(new(2.6f*s,2.21f,-4.038f),new(s*1.958f,2.925f,-4.038f),.122f,.117f);
     var center=new Vector3(1.77f*s,1.738f,-3.103f);
     rail.Box(center,new(1.338f,1.39f,.036f));
     frame.Box(center+new Vector3(0,-.701f,-.076f),new(1.55f,.102f,.167f));
     for(int k=-1;k<=1;k++)frame.Box(center+new Vector3(k*.635f,0,-.06f),new(.066f,1.364f,.102f));
     for(int k=0;k<11;k++)slats.Box(center+new Vector3(0,.581f-k*.116f,-.044f),new(1.21f,.081f,.081f));
     if((i+s+3)%3==0)continue;
     float z=-5.94f-i%3*.28f;
     for(int k=0;k<=9;k++){
      float x=s*(1.441f+k*.288f);
      float h=.77f+.14f*Mathf.Cos(i*.91f+k*9);
      frame.Box(new(x,h*.43f,z),new(.159f,h,.082f),Mathf.Sin(i+k)*4);
      if(i%2==0)slats.Box(new(x,h*.913f,z),new(.16f,.068f,.084f));
     }
     for(int j=0;j<2;j++)rail.Box(new(2.74f*s,.216f+.288f*j,z+.057f),new(2.78f,.069f,.075f));
     Solid(pad,"Cerca do lote",new(2.74f*s,.409f,z),new(2.78f,.811f,.118f));
    }
    for(int k=0;k<12;k++){
     float x=(k-5.5f)*.445f;
     if(i%3==0&&k%3==0)continue;
     slats.Box(new(x,2.772f,-4.663f),new(.437f,.211f+.127f*Mathf.Sin(k*2.88f+i),.049f));
    }
    Vector3 Edge(float t,int s){
     float x=Mathf.Sin(Mathf.PI*t)*(.72f*Mathf.Sin(i*2.6f)+Mathf.Sin(t*9+i)*.26f);
     return new(x+s*(.728f+.061f*Mathf.Cos(i+24*t)),.053f+i*.0004f,-4.46f-12.12f*t);
    }
    for(int n=0;n<24;n++){
     float t=n/24f,v=(n+1)/24f;
     track.Panel(Edge(t,-1),Edge(t,1),Edge(v,1),Edge(v,-1));
    }
    lot.Install(pad,"Lote"+i+"-");
   }
  }

  // Additional screens of foliage shorten the straight sightline along the old creek.
  static void Backwater(Transform bank){
   var brackish=new Kit157();
   var bark=brackish[rosewood];var dry=brackish[timber];var leaf=brackish[green];
   var shoots=brackish[Finish156("Dossel156-1")];var clayBank=brackish[earth];
   var rng=new System.Random(937);
   float Pick(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
   for(int k=0;k<7;k++){
    int sign=k%2==0?-1:1;
    float z0=k switch{0=>11,1=>17,2=>24,3=>31,4=>-8,5=>-14,_=>-21};
    float width=k==0?2.12f:3.16f;
    Vector3 Island(float t,float r){
     float tongue=Mathf.Sin(t*Mathf.PI);
     return new(sign*(3.58f-r*width*tongue),Mathf.Lerp(.01f,-.594f,r),z0+(t-.5f)*8.79f);
    }
    for(int i=0;i<12;i++){
     float a=i/12f,b=(i+1)/12f;
     clayBank.Panel(Island(a,0),Island(a,1),Island(b,1),Island(b,0));
    }
    var foot=Island(.5f,.57f);
    var elbow=foot+new Vector3(-sign*.43f,1.63f,.27f);
    var top=elbow+new Vector3(-sign*1.06f,3.62f,.52f);
    bark.Rod(foot-Vector3.up*.546f,elbow,.28f,.176f,8);
    bark.Rod(elbow,top,.177f,.118f,8);
    for(int j=0;j<9;j++){
     var q=Island(.07f+.106f*j,.78f);
     var knee=q+new Vector3(Pick(-.35f,.35f),Pick(.52f,.97f),Pick(-.3f,.3f));
     bark.Rod(q-Vector3.up*.226f,knee,.067f,.098f);
     bark.Rod(knee,elbow-Vector3.up*.47f,.099f,.055f);
     for(int i=0;i<4;i++){
      var p=q+new Vector3(Pick(-.33f,.33f),.056f,Pick(-.22f,.22f));
      var tip=p+new Vector3(Pick(-.3f,.3f),Pick(.61f,1.24f),Pick(-.391f,.391f));
      leaf.Panel(p-Vector3.right*.077f,p+Vector3.right*.077f,tip,tip);
     }
    }
    for(int j=0;j<16;j++){
     var spin=Quaternion.Euler(0,j*137.5f+k*13,0);
     var start=j%4==0?elbow+Vector3.up*.74f:top;
     float r=j%4==0?.68f:1;
     var high=start+spin*new Vector3(0,r*Pick(.75f,1.6f),1.4f*r);
     var end=start+spin*new Vector3(0,Pick(-1.86f,.42f),r*Pick(2.24f,3.54f));
     var w=spin*Vector3.right*.61f*r;
     dry.Rod(start,high,.031f,.012f);
     shoots.Panel(start,high-w,end,high+Vector3.up*.076f);
     leaf.Panel(start,high+Vector3.up*.076f,end,high+w);
    }
    // Low clusters of split leaves sit at the waterline away from the bridge.
    for(int j=0;j<9;j++){
     var origin=Island(Pick(.28f,.74f),1.1f);origin.y=-.391f+Pick(-.014f,.018f);
     float rad=Pick(.093f,.24f);
     Vector3 OnWater(int side)=>origin+Quaternion.Euler(0,j*44+side*36,0)*Vector3.right*rad;
     for(int s=0;s<9;s++)leaf.Panel(origin,OnWater(s),OnWater(s+1),origin);
    }
   }
   bark.Rod(new(-3.47f,-.24f,13),new(3.03f,.45f,17),.277f,.144f,9);
   dry.Rod(new(-.47f,.067f,14.85f),new(-1.16f,.84f,15.69f),.112f,.032f,8);
   brackish.Install(bank,"Curva");
  }

  static void Exposure(Transform cabin){
   var set=new Kit157();
   var sepia=set[Finish156("Sisal156")];var ink=set[rosewood];var glint=set[cream];
   // Small contact prints made of cut paper silhouettes. One print turns separately.
   for(int i=0;i<10;i++){
    float t=.045f+i*.1f;
    var p=new Vector3(Mathf.Lerp(-2.88f,2.88f,t),Mathf.Lerp(2.425f,2.29f,t)-.289f*4*t*(1-t)-.117f,1.96f+.114f*t-.017f);
    sepia.Box(p,new(.311f,.142f,.003f));
    ink.Box(p+new Vector3(0,-.039f,-.003f),new(.312f,.069f,.003f));
    for(int j=0;j<6;j++){
     var a=p+new Vector3(-.13f+.047f*j,-.012f,-.008f);
     float peak=.027f+.038f*Mathf.Abs(Mathf.Cos(j+3*i));
     ink.Panel(a-Vector3.right*.028f,a+Vector3.right*.035f,a+Vector3.up*peak,a+Vector3.up*peak);
    }
    if(i%3==2)glint.Rod(p+new Vector3(.081f,.042f,-.01f),p+new Vector3(.081f,.042f,-.014f),.009f,.009f,8);
    for(int j=0;j<3;j++)sepia.Box(p+new Vector3(.091f-j*.025f,-.028f-j*.017f,-.009f),new(.08f-.019f*j,.003f,.003f));
   }
   set.Install(cabin,"Contato");
   var moving=cabin.Find("Prova157");
   var shot=new Kit157();var back=shot[bluePaint];var tree=shot[rosewood];var moon=shot[litWax];
   back.Box(new(0,-.15f,-.008f),new(.244f,.258f,.006f));
   tree.Box(new(0,-.198f,-.014f),new(.244f,.021f,.006f));
   for(int j=0;j<11;j++){
    float x=-.11f+j*.022f;
    tree.Box(new(x,-.173f,-.015f),new(.023f,.02f+.046f*Mathf.Abs(Mathf.Sin(j*14)),.004f));
   }
   moon.Rod(new(.023f,-.092f,-.012f),new(.023f,-.092f,-.018f),.016f,.013f,8);
   for(int j=0;j<4;j++)moon.Box(new(.023f+.007f*Mathf.Sin(j),-.214f-.013f*j,-.016f),new(.034f-.006f*j,.004f,.003f));
   shot.Install(moving,"Mancha");
   var amber=At157(cabin,"Lampião da bancada",new(-.93f,2.47f,1.04f)).gameObject.AddComponent<Light>();
   amber.range=2.76f;amber.intensity=1.06f;amber.color=new(1,.572f,.31f);
   var fitting=new Kit157();
   fitting[tin].Rod(new(-.93f,3.61f,1.04f),new(-.93f,2.67f,1.04f),.011f);
   fitting[rosewood].Rod(new(-.93f,2.71f,1.04f),new(-.93f,2.58f,1.04f),.044f,.17f,10);
   fitting[litWax].Rod(new(-.93f,2.582f,1.04f),new(-.93f,2.516f,1.04f),.047f,.031f,10);
   fitting.Install(cabin,"LuzFoto");
  }

  // The camera on the road was inside one leaf. Keep its stem and scale the matching fork together.
  static void ClearPost157(){
   var ray=new Ray(new(-1,1.64f,105),new Vector3(-8.4f,.36f,9).normalized);
   var bank=GameObject.Find("Ribeira 156").transform;
   foreach(Transform crown in bank){
    if(crown.name!="Copa de várzea")continue;
    var r=crown.GetComponent<MeshRenderer>();
    if(!r||r.bounds.size.x<10||!r.bounds.IntersectRay(ray,out float d)||d>=5)continue;
    var scale=Vector3.Scale(crown.localScale,new Vector3(.52f,.85f,.52f));
    foreach(Transform fork in bank)
     if(fork.name=="Bifurcação"&&fork.localPosition==crown.localPosition)fork.localScale=scale;
    crown.localScale=scale;
    Debug.Log("RC157 copa podada junto ao posto "+crown.position);
   }
  }
  public static void Trim157(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(!GameObject.Find("Caminhos 157"))throw new InvalidDataException("Cena anterior");
   ClearPost157();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
  }
  static void Polish157(Transform root){
   if(root.Find("Curva do igarapé"))throw new InvalidDataException("Curva já existente");
   Backwater(At157(root,"Curva do igarapé",new(194.5f,0,8)));
   Exposure(root.Find("Barraco das fotografias"));
   ClearPost157();
   var post=new Bounds(new(-2.26f,1.39f,106.5f),new(3.22f,2.51f,3.6f));
   foreach(var r in Object.FindObjectsByType<MeshRenderer>()){
    if(!r.enabled||!post.Intersects(r.bounds)||r.bounds.size.y>4||r.GetComponent<Collider>())continue;
    if(r.name=="Capoeira"||r.name=="Folhagem de margem"||r.name=="Tropical cluster"){
     Debug.Log($"RC157 recuo junto ao posto {r.name} {r.transform.position:F2}");
     r.enabled=false;
    }
   }
  }
  // Built in the coordinates of the old floor and shutters. All trim stays off the doorway.
  static void Households157(Transform root){
   int count=0;
   foreach(Transform house in GameObject.Find("Village homes").transform){
    var room=house.Find("RC06 Interior");
    if(!room)continue;
    int id=int.Parse(house.name.Substring(5));
    var pad=At157(root,"Casa de família "+id,room.position);
    pad.rotation=room.rotation;
    var lot=new Kit157();
    var wood=lot[rosewood];var bone=lot[cream];
    var tone=lot[(id%4) switch{0=>tile,1=>bluePaint,2=>green,_=>ochre}];
    var linen=lot[Finish156("Sisal156")];
    // Two tucked panels per window. The lower edge flares out from a narrow waist.
    for(int s=-1;s<=1;s+=2){
     float center=s*2.10f;
     wood.Rod(new(center-.91f,2.31f,-2.795f),new(center+.91f,2.31f,-2.795f),.029f);
     for(int side=-1;side<=1;side+=2){
      Vector3 Fold(int i,float v){
       float a=i/10f,k=Mathf.Abs(v-.64f);
       float length=.13f+k*(id%3==1?.57f:.78f);
       return new(center+side*(.719f-a*length),2.305f-v*(1.34f+.085f*Mathf.Cos(i*1.87f)*v),
        -2.799f+.032f*(i%2)+.068f*k);
      }
      for(int i=0;i<10;i++)for(int j=0;j<5;j++){
       float a=j*.2f,b=a+.2f;
       var fabric=j==4||i==9?tone:id%3==2?bone:linen;
       fabric.Panel(Fold(i,a),Fold(i+1,a),Fold(i+1,b),Fold(i,b));
      }
      tone.Box(new(center+side*.634f,1.494f,-2.729f),new(.218f,.075f,.074f));
     }
    }
    // A plate rail, hooks, hung enamel pans and a tile splashback above the stove.
    for(int i=0;i<7;i++)for(int j=0;j<4;j++){
     var p=new Vector3(-.065f+i*.187f,.993f+j*.187f,2.774f);
     bone.Box(p,new(.179f,.18f,.032f));
     if((i+j+id)%3==0)tone.Box(p-Vector3.forward*.023f,new(.083f,.083f,.024f),45);
    }
    wood.Box(new(.52f,1.816f,2.697f),new(1.317f,.077f,.104f));
    for(int i=0;i<3;i++){
     var p=new Vector3(.11f+i*.426f,1.385f+.042f*((i+id)%3),2.603f);
     wood.Rod(new(p.x,1.815f,2.702f),new(p.x,1.815f,2.531f),.024f);
     float rad=i==0?.141f:i==1?.119f:.16f;
     wood.Box(p+Vector3.up*((1.84f-p.y)*.5f),new(.047f,1.84f-p.y,.023f));
     tone.Rod(p,p-Vector3.forward*.071f,rad,rad*.76f,12);
     bone.Rod(p,p-Vector3.forward*.013f,rad*1.05f,-1,12);
    }
    // A short valance and carved brackets on the house front, outside the roof line.
    Vector3 Front(float x,float y,float z)=>room.InverseTransformPoint(house.TransformPoint(x,y,z));
    for(int s=-1;s<=1;s+=2){
     for(int i=0;i<9;i++){
      float x=s*(1.082f+.218f*i),h=.1f+.17f*(.5f+.5f*Mathf.Cos(i*(id%3+1)*.713f));
      bone.Box(Front(x,3.002f-h*.5f,-4.985f),new(.195f,h,.061f));
      if((i+id)%2==0)tone.Box(Front(x,3.002f-h,-4.985f),new(.13f,.13f,.067f),45);
     }
     for(int k=0;k<5;k++){
      float t=k*.2f;
      var a=Front(s*(3.054f-.572f*t),2.25f+.68f*t,-4.991f);
      var b=Front(s*(3.054f-.572f*(t+.19f)),2.25f+.68f*(t+.19f),-4.991f);
      tone.Timber(a,b,.15f,.106f);
      bone.Box(a,new(.074f,.074f,.12f),45);
     }
    }
    lot.Install(pad,"Morada"+id+"-");
    foreach(Transform mesh in pad)mesh.gameObject.layer=LayerMask.NameToLayer("Detalhes da vila");
    count++;
   }
   if(count!=13)throw new InvalidDataException("Casas atendidas "+count);
  }

  // Alternating scallops in the verge and irregular patches of split banana leaves.
  static void ForestPath157(Transform root){
   var homes=GameObject.Find("Village homes").transform.Cast<Transform>().ToArray();
   var humus=Finish156("Humus155");
   var frond=Finish156("Dossel156-1");var under=Finish156("Dossel156-3");
   var clay=Grain("Terracota157",new(.695f,.529f,.318f),new(.264f,.178f,.11f),3);
   var seed=new System.Random(11157);
   float N(float a,float b)=>Mathf.Lerp(a,b,(float)seed.NextDouble());
   for(int group=0;group<12;group++){
    bool road=group<5;
    float start=road?-78+group*22:29+(group-5)*22;
    Vector3 Along(float t,float x,float h)=>road?new(x,h,start+t):new(start+t,h,x);
    var patch=At157(root,road?"Picada da rua":"Borda de mata",Along(0,0,0));
    var lot=new Kit157();
    var stem=lot[humus];var gold=lot[clay];var blade=lot[frond];var tips=lot[under];var flower=lot[tile];
    Vector3 At(float t,float x,float h)=>Along(t,x,h)-patch.position;
    for(int s=-1;s<=1;s+=2){
     for(int i=0;i<(road?3:6);i++){
      float t=N(1,21);
      float lateral=s*(road?N(3.87f,5.06f):N(2.31f,5.47f));
      var p=At(t,lateral,-.063f);
      if(road&&(Mathf.Abs(start+t+32)<4||Mathf.Abs(start+t)<4||
        Mathf.Abs(Mathf.Repeat(start+t+65+6.75f,13.5f)-6.75f)<1.8f))continue;
      if(Physics.CheckSphere(patch.position+p+Vector3.up*.62f,.48f,~0,QueryTriggerInteraction.Ignore))continue;
      float size=road?N(.46f,1.03f):N(.6f,1.49f);
      if(road&&homes.Any(h=>Doorstep169.Reserved(h,patch.position+p,size*2.43f)))continue;
      var heart=p+new Vector3(N(-.16f,.16f),size*N(.53f,1.8f),N(-.16f,.16f));
      stem.Rod(p,heart,.116f*size,.062f*size,7);
      for(int l=0;l<9;l++){
       var spin=Quaternion.Euler(0,137.5f*l+i*38,0);
       float bend=N(1.37f,2.29f)*size;
       float h=N(1.33f,2.84f);
       Vector3 Spine(float u)=>heart+spin*new Vector3(0,size*(h*u-u*u*1.91f),u*bend);
       for(int k=0;k<6;k++){
        float a=k/6f,b=a+1/6f;
        Vector3 A=Spine(a),B=Spine(b);
        if(k%2==0)gold.Timber(A,Spine(b+1/6f),.019f,.018f);
        for(int j=-1;j<=1;j+=2){
         Vector3 Edge(float u,float cut)=>Spine(u)+spin*(new Vector3(j*.315f,-.148f,.083f+cut)*size*Mathf.Sin(u*3.14159f));
         var leaf=(l+j+k/3)%3==0?tips:blade;
         leaf.Panel(A,Edge(a,k%2*.051f),Edge(b,0),B);
        }
       }
      }
      if(i%2==0){
       var stalk=heart+new Vector3(.32f,.53f,.14f);
       stem.Rod(heart,stalk,.018f);
       for(int k=0;k<6;k++){
        var a=stalk+Vector3.up*.086f*k;
        var b=a+new Vector3(k%2==0?.126f:-.126f,.116f,0);
        flower.Rod(a,b,.055f,.006f,5);
       }
      }
     }
     // Broken wheel tracks. Bevel each strip down at both ends instead of a straight ribbon.
     for(int i=0;i<7;i++){
      float t=N(.1f,18.2f),r=N(.85f,3.68f);
      float center=road?s*1.032f:s*N(1.2f,2.14f);
      float width=road?N(.14f,.292f):N(.22f,.56f);
      Vector3 Side(float v,int edge){
       float y=road?.056f:.042f;
       return At(t+v*r,center+edge*width*Mathf.Sin(v*3.14f)+.419f*Mathf.Sin((t+start+v*r)*.181f),y+i*.0011f);
      }
      for(int n=0;n<6;n++){
       float a=n/6f,b=(n+1)/6f;
       gold.Panel(Side(a,-1),Side(a,1),Side(b,1),Side(b,-1));
      }
     }
     for(int k=0;k<(road?54:140);k++){
      float t=N(0,22),d=s*N(road?2.4f:1.18f,road?4.82f:4.05f);
      var p=At(t,d,N(.057f,.068f));
      var r=Quaternion.Euler(0,N(0,360),0);
      var axis=r*Vector3.forward*N(.072f,.214f);
      var half=r*Vector3.right*N(.03f,.076f);
      (k%4==0?flower:k%4==1?gold:stem).Panel(p-axis,p-half,p+axis+Vector3.up*N(.013f,.074f),p+half);
     }
    }
    lot.Install(patch,"Picada"+group+"-");
    foreach(Transform mesh in patch)mesh.gameObject.layer=LayerMask.NameToLayer("Detalhes da vila");
   }
  }

  // Let the player examine the same sheet, print and dial that appeared on camera.
  static void Margins157(Transform root){
   var archive=Object.FindAnyObjectByType<OptionalArchive68>();
   if(!archive||archive.documents.Length!=5)throw new InvalidDataException("Conferir os registros opcionais");
   void Bind(string parent,string title,Vector3 offset,Vector3 size,string body){
    var near=root.Find(parent);
    if(!near)throw new InvalidDataException(parent);
    var focus=At157(near,title,offset);
    focus.gameObject.AddComponent<BoxCollider>().size=size;
    archive.documents=archive.documents.Append(focus).ToArray();
    archive.titles=archive.titles.Append(title).ToArray();
    archive.notes=archive.notes.Append(body).ToArray();
   }
   Bind("Barraco das fotografias/Prova157","Prova de contato",new(0,-.154f,-.01f),new(.281f,.303f,.039f),
    "Cabana da clareira   /   No verso do papel ainda úmido, a lápis\n\n“Não cortar as bordas. A luz também está entre uma fotografia e a outra.”\n\nAmpliei a tira contra a janela. O risco atravessa dois quadros, bem na altura da água. A emenda do filme fica antes deles.");
   Bind("Rádio de plantão","Marca no mostrador",new(-.324f,1.082f,-.259f),new(.66f,.308f,.057f),
    "Abrigo do posto   /   A grafite, na lateral do rádio\n\n“Três batidas. Desliguei a chave e esperei. Veio mais uma, na madeira.”\n\nO vidro tem uma marca de unha onde o ponteiro parou. Raimundo não quis que eu limpasse.");
   Bind("Mesa de datilografia/Carro da máquina","Folha de carbono",new(0,.176f,.024f),new(.306f,.334f,.042f),
    "Mesa do posto   /   Segunda via, sem assinatura\n\n“Às ____ horas, o rapaz da canoa ouviu...”\n\nNa cópia dá para ler o nome que cobri na primeira via. Dobrei a folha com a tinta para dentro. Para o jornal, só vai a pergunta.");
   EditorUtility.SetDirty(archive);
  }

  static void Streets157(Transform root){
   int before=0,after=0,small=0;
   int detail=LayerMask.NameToLayer("Detalhes da vila");
   if(detail<0)throw new InvalidDataException("Camada de detalhes");
   // Preserve original colliders and interactive objects. Combine only rigid timber of one home
   // with the same material, lighting flags and distance cutoff. Keep both faces at doorways.
   var boards=new HashSet<string>{"Vertical timber seam","Raised roof seam","Side board",
    "Front board","Rear board","Corner board","Gable board","Horizontal trim","Vertical timber",
    "Porch plank","Porch deck surface","Floorboard","Porch baluster","Front lintel","Window sill wall",
    "Curtain pleat","Shutter slat","Exposed rafter end","Window frame upright","Window frame crosspiece",
    "Fascia","Timber rail","Gable board seam","Roof support"};
   foreach(Transform house in GameObject.Find("Village homes").transform){
    if(!house.Find("RC06 Interior"))continue;
    var groups=house.GetComponentsInChildren<MeshRenderer>().Where(r=>r.enabled&&boards.Contains(r.name)
     &&r.sharedMaterials.Length==1&&r.sharedMaterial&&r.sharedMaterial.shader.name=="Universal Render Pipeline/Lit"
     &&!r.HasPropertyBlock()&&!r.GetComponentInParent<InteractiveProp17>()&&!r.GetComponentInParent<HouseDoor91>()
     &&!r.GetComponentInParent<LODGroup>()&&r.GetComponent<MeshFilter>()?.sharedMesh is {isReadable:true,subMeshCount:1}
     &&r.transform.localToWorldMatrix.determinant>0)
     .GroupBy(r=>(r.sharedMaterial,r.gameObject.layer,r.shadowCastingMode,r.receiveShadows))
     .Where(g=>g.Count()>=4).ToArray();
    int i=0;
    foreach(var group in groups){
     var parts=group.Select(r=>new CombineInstance{mesh=r.GetComponent<MeshFilter>().sharedMesh,
        transform=house.worldToLocalMatrix*r.localToWorldMatrix}).ToArray();
     if(parts.Sum(item=>item.mesh.vertexCount)>65000)continue;
     string key="Tabuado157-"+house.name.Substring(5)+"-"+i++;
     var mesh=new Mesh{name=key};
     mesh.CombineMeshes(parts,true,true);mesh.RecalculateBounds();
     var placed=Piece(house,key,Asset(mesh,key),group.Key.sharedMaterial,Vector3.zero,Vector3.one);
     placed.gameObject.layer=group.Key.layer;
     var joined=placed.GetComponent<MeshRenderer>();
     joined.shadowCastingMode=group.Key.shadowCastingMode;
     joined.receiveShadows=group.Key.receiveShadows;
     foreach(var r in group){r.enabled=false;before++;}
     after++;
    }
   }
   var detailNames=new HashSet<string>{"Roadside stone","Village fern","Exposed rafter end","Gunwale segment",
    "Curtain pleat","Control knob","Burner","Frame side","Frame horizontal","Fern cluster","Forest fern",
    "Samambaia","Understory","Bank stone","Door board seam","Net vertical cord","Net horizontal cord",
    "Shutter board","Porch baluster","Pacova","Leg","Folhas","Tropical cluster"};
   Vector3 cameraPoint=new(-1,1.64f,105);
   var ray=new Ray(cameraPoint,(new Vector3(-9.4f,2,114)-cameraPoint).normalized);
   foreach(var r in Object.FindObjectsByType<MeshRenderer>()){
    if(!r.enabled)continue;
    if(r.bounds.IntersectRay(ray,out float distance)&&distance<5){
     Debug.Log($"RC157 visada posto {r.transform.parent?.name}/{r.name} {r.bounds.center:F1} {r.bounds.size:F1}");
     if(!r.GetComponent<Collider>()&&r.bounds.size.sqrMagnitude<180&&
       (r.sharedMaterial&&r.sharedMaterial.shader.name=="Colares/Folhagem151"||
        r.name=="Tropical cluster"||r.name=="Near foliage"||r.name=="Far foliage"||r.name=="Pacova"||r.name=="Bananeira")){
        r.enabled=false;continue;
     }
    }
    if(!detailNames.Contains(r.name)||r.GetComponent<Collider>()||r.bounds.size.sqrMagnitude>38||
       r.GetComponentInParent<VillageResident10>()||r.GetComponentInParent<FoundationPlayer>())continue;
    r.gameObject.layer=detail;small++;
   }
   Debug.Log($"RC157 tábuas {before} renderizadores em {after} conjuntos, corte adicional {small}");
  }

  public static void Register157(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   var root=GameObject.Find("Caminhos 157").transform;
   Margins157(root);Streets157(root);
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
  public static void District157(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(GameObject.Find("Caminhos 157"))throw new InvalidDataException("Intervenção já existente na cena");
   var root=new GameObject("Caminhos 157").transform;
   timber=Finish156("Cedro155");rosewood=Finish156("Ipe155");tin=Finish156("Zinco155");cream=Finish156("Cal155");
   green=Finish156("Verde155");tile=Finish156("Telha155");bluePaint=Finish156("Anil155");ochre=Finish156("Acafrao155");earth=Finish156("Barro155");
   var glow=new Material(Shader.Find("Universal Render Pipeline/Unlit")){color=new Color(1,.715f,.276f)};
   glow.name="Lume157";
   litWax=Asset(glow,"Lume157");
   var film=new SerializedObject(Object.FindAnyObjectByType<Cinematic15>());
   ReporterLamp(Object.FindAnyObjectByType<FoundationPlayer>());
   Igarape(root);FieldHut(root,film);Parish(root,film);Sales(root,film);Dispatch(root,film);Lanes(root);Polish157(root);
   Households157(root);ForestPath157(root);River157(root);
   Margins157(root);Streets157(root);
   film.ApplyModifiedPropertiesWithoutUndo();
   Debug.Log($"RC157 novas malhas no mapa={root.GetComponentsInChildren<MeshFilter>().Length}");
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
 }
}
