using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // The northern lots use the village's own hand-painted tiles, timber and canvas.
  // Bake in isolation. Never rebuild the scene or regenerate the campaign archive.
  public static void Bake171(){
   const string file="Assets/Resources/Colares/Ramal171.asset";
   if(File.Exists(file))throw new IOException(file+" já existe");
   var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Colares/Canopy171.shader");
   var paint=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Colares/Portrait158.shader");
   if(!shader||!paint)throw new InvalidDataException("Materiais do ramal");
   var kit=ScriptableObject.CreateInstance<Parish171>();
   kit.name="Ramal171";AssetDatabase.CreateAsset(kit,file);
   T Keep<T>(T child)where T:UnityEngine.Object{
    AssetDatabase.AddObjectToAsset(child,kit);return child;
   }
   Material Layer(string label,int mode){
    var mat=new Material(shader){name=label,enableInstancing=true};
    mat.SetFloat("_Mode",mode);return Keep(mat);
   }
   kit.canopy=Layer("Copa",0);kit.leaf=Layer("Sub-bosque",1);kit.soil=Layer("Serapilheira",2);
   kit.joinery=Keep(new Material(paint){name="Ferragens e pertences",enableInstancing=true});
   kit.trees=new Mesh[4];kit.distant=new Mesh[4];kit.plants=new Mesh[5];
   for(int i=0;i<4;i++){
    kit.trees[i]=Keep(Growth171(i,false,false));
    kit.distant[i]=Keep(Growth171(i,true,false));
   }
   for(int i=0;i<5;i++)kit.plants[i]=Keep(Growth171(i,false,true));
   kit.lots=new Parish171.House[3];
   for(int i=0;i<3;i++){
    var lot=Lot171(i);
    Keep(lot.walls);Keep(lot.door);Keep(lot.wares);kit.lots[i]=lot;
    Debug.Log($"RC171 lote {i} tábuas={lot.walls.vertexCount} objetos={lot.wares.vertexCount} colisores={lot.solids.Length}");
   }
   EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();
   AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
  }
  static Mesh Painted171(CastMesh ink,string name){
   var mesh=new Mesh{name=name};ink.WriteMesh(mesh);return mesh;
  }
  static Vector3 Radial171(float angle)=>new(Mathf.Cos(angle),0,Mathf.Sin(angle));
  static Color Shade171(Color c,float v)=>new(c.r*v,c.g*v,c.b*v,1);
  static Mesh Growth171(int id,bool far,bool small){
   var m=new CastMesh();
   Vector3 up=Vector3.up;
   float Sin(float t)=>Mathf.Sin(t);
   Vector3 Dir(float t)=>Radial171(t);
   Color bark=C158(new[]{"#574235","#645343","#4A3B30","#826346","#775538"}[id]);
   Color moss=C158("#4B552D"),dark=C158("#243C2B"),light=C158("#809341");
   // Curved midrib, clean split margins on banana blades and pendant pinnae on açaí.
   void Blade(Vector3 at,float angle,float length,float rise,float arch,float width,Color dye,int n,int lobes){
    Vector3 axis=Dir(angle),side=Dir(angle+1.570796f);
    Vector3 P(float u)=>at+axis*(length*u)+up*(rise*u+arch*Sin(u*3.141593f));
    for(int i=0;i<n;i++){
     float t=i/(float)n,u=(i+1f)/n;
     var a=P(t);var b=P(u);
     float r=width*(.085f+Sin(t*3.141593f)),s=width*(.035f+Sin(u*3.141593f));
     if(lobes==2)m.Rod(bark,a,b,.012f,.01f,3);
     for(int j=-1;j<=1;j+=2){
      var tone=Shade171(dye,(j==1?1:.77f)*(.78f+.36f*t+.067f*Sin(39*t+angle)));
      Vector3 offset=side*j-up*(lobes==2?.88f:.21f)+axis*(lobes==0?0:.56f);
      if(lobes==2)m.Quad(tone,a,a+offset*r,b+offset*s-axis*(length*.036f),b);
      else if(lobes==1)m.Tri(tone,a,a+offset*r+axis*.071f,b);
      else m.Quad(tone,a,a+offset*r,b+offset*s,b);
     }
    }
   }
   if(small){
    int count=new[]{12,9,8,23,14}[id];
    for(int i=0;i<count;i++){
     float a=i*2.4f,q=.5f+.5f*Sin(21.75f*i);
     var c=Color.Lerp(dark,light,.12f+.8f*q);
     var offset=Dir(a)*(.17f+.41f*q);
     switch(id){
      case 0:
       Vector3 p=offset+up*(.45f+.75f*q);
       m.Rod(moss,offset*.3f,p,.021f,.009f,4);
       for(int j=0;j<4;j++)Blade(p-up*.104f*j,a+j*2.38f,.41f,.04f+.07f*q,.077f,.119f,c,3,0);
       break;
      case 1:Blade(Vector3.zero,a,.68f+.32f*q,.12f+.49f*q,.27f,.156f,c,10,1);break;
      case 2:
       Vector3 trunk=up*(1.29f+q*.5f)+offset*.4f;
       m.Rod(moss,Vector3.zero,trunk,.118f,.028f,6);
       Blade(trunk,a,1.57f-q*.59f,-.56f+q*1.48f,.48f,.255f,c,8,0);
       break;
      case 3:
       var foot=offset*.88f;
       m.Tri(c,foot-Dir(a+1)*.043f,foot+up*(.19f+.46f*q)+Dir(a)*.16f,foot+Dir(a+1)*.046f);
       break;
      case 4:
       var leaf=offset*1.21f+up*.019f;
       var longAxis=Dir(a+.57f)*(.09f+q*.081f);var cross=Dir(a+2.14f)*.05f;
       m.Quad(Color.Lerp(C158("#64482D"),C158("#B78944"),q),leaf-longAxis,leaf+cross,leaf+longAxis+up*.037f,leaf-cross);
       if(i==2)m.Rod(bark,leaf,leaf+new Vector3(.31f,.019f,.23f),.014f,.006f,4);
       break;
     }
    }
    return Painted171(m,"Chão "+id);
   }
   bool palm=id==3;
   float height=new[]{7.54f,10.5f,12.36f,8.3f}[id],radius=palm?.174f:id==2?.485f:.287f;
   Vector3 Stem(float t)=>up*height*t+Dir(id)*((palm?1.18f:-.72f)*t*t)+Dir(id+1.3f)*(.21f*Sin(4*t)*t);
   int pieces=far?3:palm?12:6;
   for(int j=0;j<pieces;j++){
    float t=j/(float)pieces,u=(j+1f)/pieces;
    m.Rod(Shade171(bark,.96f+.12f*Sin(j*21.2f)),j==0?-up*.33f:Stem(t),Stem(u),
     radius*((palm?1-.38f*t:1-.81f*t)+(j==0?.37f:0)),radius*(1-(palm?.38f:.81f)*u),far?4:7);
   }
   if(!far)for(int j=0;j<(palm?5:9);j++){
    Vector3 axis=Dir(j*2.42f),side=Dir(j*2.42f+1.57f);
    float r=radius*(3.51f+1.25f*Sin(j));
    var elbow=axis*r*.59f+up*.265f;
    var toe=axis*r+side*Sin(j*34)*.21f-up*.094f;
    m.Rod(bark,axis*.081f+up*.38f,elbow,radius*.57f,radius*.29f,5);
    m.Rod(j%3==1?moss:bark,elbow,toe,radius*.31f,.037f,5);
    if(!palm){
     var top=axis*radius*.82f+up*radius*(4+Sin(j)*2);
     m.Tri(bark,top,axis*.15f+side*.23f,elbow);
     m.Tri(Shade171(bark,.82f),top,elbow,axis*.16f-side*.21f);
    }
   }
   if(palm){
    for(int i=0;i<15;i++){
     float q=i/15f;
     Blade(Stem(1),i*2.4f,2.94f-1.32f*q,-1.87f+q*4.03f,1.15f,.478f,Color.Lerp(dark,light,q),far?5:11,far?0:2);
    }
   }else{
    // Off-centre crowns with a broken rim. Matching primary forks at both distances.
    int forks=id==2?10:id==0?8:7;
    for(int i=0;i<forks;i++){
     float t=i/(forks-1f),angle=i*2.39996f+id;
     var axis=Dir(angle);
     var p=Stem(.37f+.58f*t);
     float reach=(id==2?3.72f:id==1?2.37f:2.93f)*(1-t*.78f);
     var center=Stem(.64f+.36f*t)+axis*reach;
     var branch=Vector3.Lerp(p,center,.56f)+axis*.51f-up*.37f;
     m.Rod(bark,p,branch,radius*.48f,.114f,far?3:6);
     m.Rod(bark,branch,center,.113f,.044f,far?3:5);
     Color green=Color.Lerp(id==0?C158("#284B33"):dark,id==1?C158("#5B813D"):C158("#788C40"),.16f+.69f*t+.13f*Sin(angle));
     float span=(id==1?3.74f:id==2?5.66f:4.46f)-.71f*Sin(i*3.78f);
     m.Ball(green,center,new(span,2.13f,span*.85f),far?5:7,far?2:3,Quaternion.Euler(4,i*53,-8*Sin(angle)));
     if(far)continue;
     for(int j=0;j<6;j++){
      var outwards=Dir(angle+j*1.08f);
      var tip=center+outwards*span*.385f+up*(.47f*Sin(j*5.71f+angle)-.2f);
      if(j%2==1)m.Ball(Shade171(green,.84f+.044f*j),tip,new(span*.53f,1.39f,span*.49f),5,2);
      for(int k=0;k<4;k++){
       float yaw=angle+j*1.08f+k*.74f-1.28f;
       Blade(tip,yaw,1.01f,-.91f+.28f*Sin(yaw),.101f,.32f,Shade171(green,.82f+.064f*k),2,0);
      }
     }
     if(i<4&&id!=1){
      var last=branch;
      for(int j=1;j<=9;j++){
       var to=branch-up*(j*.453f)+axis*(.23f*Sin(j*.79f))+Dir(j)*.061f;
       if(to.y<.21f)break;
       m.Rod(moss,last,to,.025f,.018f,4);
       if(j%2==1)Blade(to,j*2.4f,.254f,-.19f,.045f,.093f,light,2,0);
       last=to;
      }
     }
    }
   }
   return Painted171(m,(far?"Distante ":"Dossel ")+id);
  }

  static Parish171.House Lot171(int id){
   bool shed=id==1,fishing=id==2;
   float h=shed?.34f:fishing?.704f:.475f,w=shed?5:3,d=shed?4.5f:3;
   float porch=shed?2.06f:fishing?1.94f:1.61f,rim=-d-porch;
   float eave=h+(shed?3.63f:3.02f),peak=eave+(shed?1.82f:fishing?1.32f:1.91f);
   var parts=new Dictionary<string,Joinery>();
   var solids=new List<Parish171.Solid>();
   Joinery Part(string name){
    if(!parts.TryGetValue(name,out var boards))parts.Add(name,boards=new Joinery());
    return boards;
   }
   var joist=Part("Ipe155");var oak=Part("Cedro155");
   var facing=Part(shed?"Cedro155":fishing?"Anil155":"Verde155");
   var trim=Part(shed?"Acafrao155":"Cal155");
   var roof=Part(id==0?"Telha155":"Zinco155");var rope=Part("Sisal156");
   var cloth=Part("Linho156-3");
   var iron=C158("#353630");var wood=C158("#844F2B");var amber=C158("#DD9F48");
   var reed=C158("#CFB77F");var red=C158("#A3402D");var enamel=C158("#CCD1B8");
   var slate=C158("#334A49");var clay=C158("#BB633C");
   var wares=new CastMesh();var door=new CastMesh();
   Vector3 up=Vector3.up,X=Vector3.right,Z=Vector3.forward;
   int[] signs={-1,1};
   void Barrier(string label,Vector3 at,Vector3 size){
    solids.Add(new Parish171.Solid{name=label,center=at,size=size});
   }
   // Deck, raised sills and load-bearing piles. Keep a single walkable surface across boards.
   float length=d-rim;
   int planks=Mathf.CeilToInt(length/.212f);
   for(int i=0;i<planks;i++)
    (i%8==4?joist:oak).Box(new(0,h-.052f,rim+(i+.5f)*length/planks),new(w*2+.16f,.104f,length/planks-.003f));
   Barrier("Wood floor",new(0,h-.098f,-porch*.5f),new(w*2+.16f,.196f,length));
   for(int j=0;j<=3;j++){
    float z=Mathf.Lerp(rim+.099f,d-.099f,j/3f);
    joist.Box(new(0,h-.17f,z),new(2*w+.17f,.157f,.175f));
    for(int i=-2;i<=2;i++){
     float x=(w-.1f)*i*.5f;
     joist.Rod(new(x,-.28f,z),new(x,h-.1f,z),.133f,.108f,7);
     if(fishing&&i!=0)oak.Timber(new(x,.06f,z),new(x-Mathf.Sign(i)*.66f,h-.13f,z),.084f,.09f);
    }
   }
   int n=shed?2:fishing?4:3;
   const float run=.354f;
   for(int i=0;i<n;i++){
    float z=rim-run*(n-i-.5f),top=h*(i+1)/n;
    oak.Box(new(0,top-.039f,z),new(2.32f,.078f,run-.003f));
    Barrier("Wood step",new(0,top*.5f,z),new(2.32f,top,run));
   }
   foreach(int s in signs){
    joist.Timber(new(s*1.06f,-.01f,rim-run*n),new(s*1.06f,h-.048f,rim),.11f,.125f);
    joist.Box(new(s*1.13f,(h+.87f)*.5f,rim+.082f),new(.145f,h+.87f,.145f));
    if(fishing){
     oak.Box(new(s*1.105f,.48f,rim-run*n+.08f),new(.127f,.96f,.127f));
     trim.Timber(new(s*1.105f,.975f,rim-run*n+.08f),new(s*1.13f,h+.92f,rim+.082f),.118f,.074f);
    }
   }
   // Split siding around physical openings. Walls use continuous collision behind narrow shutters.
   void Span(Vector3 center,Vector3 axis,float a,float b,float low,float high){
    if(b-a<.01f||high-low<.01f)return;
    bool vertical=!fishing;
    int count=Mathf.CeilToInt((vertical?b-a:high-low)/(shed?.264f:.208f));
    var normal=axis==X?Z:X;
    for(int k=0;k<count;k++){
     float t=(k+.5f)/count;
     var pos=center+axis*Mathf.Lerp(a,b,vertical?t:.5f)+up*Mathf.Lerp(low,high,vertical?.5f:t);
     Vector3 size=axis*((b-a)/(vertical?count:1))+up*((high-low)/(vertical?1:count))+normal*(.097f+.012f*Mathf.Sin(k*2.4f));
     ((k+id)%13==5?oak:facing).Box(pos,size);
    }
   }
   void Window(Vector3 root,Vector3 axis,Vector3 outside,float a,float b,float mid){
    float low=h+(shed?1.41f:.91f),high=low+(shed?.82f:1.16f);
    float half=shed?.87f:.61f;
    Span(root,axis,a,mid-half,h,eave+.044f);Span(root,axis,mid+half,b,h,eave+.044f);
    Span(root,axis,mid-half,mid+half,h,low);Span(root,axis,mid-half,mid+half,high,eave+.044f);
    Vector3 p=root+axis*mid+up*.5f*(low+high);
    foreach(int s in signs){
     trim.Box(p+axis*(half*s),axis*.103f+up*(high-low+.08f)+(axis==X?Z:X)*.171f);
     trim.Box(p+up*(high-low)*.5f*s,axis*(2*half+.28f)+up*.096f+(axis==X?Z:X)*.232f);
     if(!shed&&outside==-Z){
      Vector3 shutter=p+axis*(half+.257f)*s+outside*.104f;
      joist.Box(shutter,new(.416f,high-low,.048f));
      for(int k=-4;k<=4;k++)facing.Box(shutter+up*k*.119f+outside*.035f,new(.359f,.092f,.062f));
     }
    }
    if(shed)for(int i=-3;i<=3;i++)joist.Rod(p+axis*(.22f*i)-up*.43f,p+axis*(.22f*i)+up*.43f,.022f);
    else {
     oak.Box(p,up*(high-low)+new Vector3(.058f,.001f,.058f));
     for(int j=0;j<3;j++)oak.Box(p+up*(.468f-j*.097f),axis*1.18f+up*.04f+(axis==X?Z:X)*.113f);
    }
   }
   foreach(int s in signs){
    var edge=X*(w*s);
    Window(edge,Z,X*s,-d,d,fishing?.72f:shed?-1.33f:-.32f);
    Window(-d*Z,X,-Z,s>0?.704f:-w,s>0?w:-.704f,s*(shed?3.33f:1.84f));
    Barrier("Parede",edge+up*(h+1.45f),new(.145f,2.9f,d*2));
    Barrier("Fachada",new(s*(w+.704f)*.5f,h+1.45f,-d),new(w-.704f,2.9f,.129f));
    foreach(int end in signs){
     joist.Box(new(w*s,(eave+h)*.5f,end*d),new(.175f,eave-h+.11f,.173f));
     trim.Box(new(s*w,(eave+h)*.5f,end*d+end*.081f),new(.194f,eave-h,.049f));
    }
    joist.Box(new(s*.712f,h+1.086f,-d),new(.105f,2.179f,.17f));
    trim.Box(new(s*.751f,h+1.096f,-d-.092f),new(.084f,2.19f,.05f));
    joist.Box(new(w*s,eave-.015f,0),new(.167f,.155f,d*2+.55f));
   }
   Span(Z*d,X,-w,w,h,eave+.04f);
   Barrier("Fundo",new(0,h+1.45f,d),new(w*2,2.9f,.135f));
   Span(-d*Z,X,-.704f,.704f,h+2.18f,eave+.04f);
   trim.Box(new(0,h+2.2f,-d),new(1.72f,.119f,.192f));
   Barrier("Verga",new(0,h+2.43f,-d),new(1.41f,.522f,.121f));
   Color stain=fishing?C158("#34716C"):shed?C158("#654028"):C158("#AF632D");
   for(int j=0;j<7;j++)
    door.Box(Shade171(stain,.94f+.11f*Mathf.Sin(4.31f*j)),new((j+.5f)*1.31f/7,1.073f,0),new(.186f,2.11f,.067f));
   foreach(int s in signs){
    foreach(float y in new[]{.259f,1.883f}){
     door.Box(wood,new(.655f,y,.046f*s),new(1.305f,.12f,.039f));
     door.Box(iron,new(.185f,y,.071f*s),new(.352f,.058f,.016f));
     for(int i=0;i<3;i++)door.Ball(amber,new(.063f+i*.121f,y,.083f*s),Vector3.one*.021f,5,3);
    }
    door.Box(iron,new(1.14f,1.036f,s*.049f),new(.092f,.213f,.047f));
    door.Ball(amber,new(1.14f,1.067f,s*.099f),Vector3.one*.094f);
   }
   door.Box(wood,new(.655f,1.067f,.05f),new(.114f,1.882f,.032f),Quaternion.Euler(0,0,36));
   // Roof155 works in the lot frame, including the ridge and the two returned hips.
   float reach=w+.491f,over=d+.421f;
   Roof155(roof,joist,reach,over,eave,peak,fishing?2.349f:0,id==0);
   Barrier("Roof",new(0,eave-.029f,0),new(w*2+.45f,.116f,d*2+.35f));
   foreach(int s in signs){
    float z=s*d;
    joist.Box(new(0,eave-.042f,z),new(w*2+.2f,.199f,.21f));
    if(!fishing){
     int ribs=Mathf.CeilToInt(w/.129f);
     for(int i=-ribs;i<ribs;i++){
      float x=(i+.5f)*w/ribs,dy=(peak-eave)*(1-Mathf.Abs(x)/reach);
      facing.Box(new(x,eave+dy*.5f,z),new(w/ribs+.001f,dy+.045f,.11f));
     }
     foreach(int end in signs){
      trim.Timber(new(0,peak,s*(over+.044f)),new(reach*end,eave,s*(over+.044f)),.123f,.159f);
      joist.Timber(new(w*.52f*end,eave,z+s*.091f),new(0,peak-.15f,z+s*.091f),.121f,.114f);
     }
     trim.Box(new(0,(peak+eave)*.5f,z+s*.118f),new(.174f,peak-eave,.093f));
    }else {
     // Return the cladding up to the hip instead of leaving daylight above the wall plate.
     facing.Box(new(0,eave+.087f,z),new(w*2,.197f,.13f));
    }
   }
   float gap=(peak-eave)*(reach-w)/reach;
   for(int i=-2;i<=2;i++){
    float z=(d-.23f)*i*.5f;
    joist.Box(new(0,eave-.112f,z),new(2*w+.11f,.185f,.125f));
    foreach(int s in signs){
     if(i==0)facing.Box(new(w*s,eave+gap*.47f,0),new(.102f,gap,d*2));
     if(!fishing||i==0)oak.Timber(new(w*s,eave,z),new(0,peak-.084f,z),.112f,.141f);
    }
   }
   float high=h+(shed?3.01f:2.683f),low=h+(shed?2.54f:2.218f),edgeZ=rim+.112f;
   Vector3 Awning(float x,float t)=>new(x,Mathf.Lerp(high,low,t),-d-(porch+.23f)*t);
   roof.Panel(Awning(-w-.24f,0),Awning(w+.24f,0),Awning(w+.24f,1),Awning(-w-.24f,1),false,9,2);
   for(int j=-14;j<=14;j++){
    float x=(w+.231f)*j/14;
    roof.Rod(Awning(x,0),Awning(x,1),id==0?.051f:.022f,-1,5);
    if(j%7==0)joist.Timber(Awning(x,0)-up*.054f,Awning(x,1)-up*.054f,.11f,.107f);
   }
   trim.Box(new(0,low-.043f,rim-.22f),new(2*w+.57f,.132f,.099f));
   joist.Box(new(0,low-.02f,edgeZ),new(2*w+.21f,.135f,.138f));
   Barrier("Awning Roof",new(0,high-.08f,-d-porch*.5f),new(2*w,.09f,porch));
   foreach(int s in signs){
    foreach(float x in new[]{s*1.27f,s*(w-.081f)}){
     joist.Box(new(x,(h+low)*.5f,edgeZ),new(.135f,low-h,.143f));
     oak.Timber(new(x,low-.55f,edgeZ),new(x+(Mathf.Abs(x)>2?-s:s)*.447f,low-.065f,edgeZ),.115f,.11f);
     if(!shed)trim.Box(new(x,h+1.85f,edgeZ),new(.174f,.125f,.173f));
     Barrier("Esteio",new(x,h+1,edgeZ),new(.14f,2,.148f));
    }
    if(!shed){
     foreach(float y in new[]{.179f,.881f})trim.Box(new(s*2.109f,h+y,edgeZ),new(1.683f,.091f,.105f));
     for(int k=0;k<9;k++){
      float x=s*(1.37f+k*.181f);
      facing.Box(new(x,h+.52f,edgeZ),new(fishing?.066f:.106f,.641f,.055f),fishing?0:k%2==0?-9:9);
     }
     Barrier("Guarda-corpo",new(s*2.09f,h+.476f,edgeZ),new(1.731f,.894f,.118f));
    }
   }

   // A single archive anchor per room. Its top is deliberately at the old 1.30 m datum.
   void Table(float x,float z,float top,float width,float depth,bool back=false){
    var p=new Vector3(x,top,z);
    oak.Box(p-up*.039f,new(width,.078f,depth));
    foreach(int sign in signs){
     joist.Box(p+Z*(depth*.5f-.089f)*sign-up*.127f,new(width-.165f,.142f,.062f));
     foreach(int side in signs){
      var foot=new Vector3(x+sign*(width*.5f-.093f),h,z+side*(depth*.5f-.082f));
      joist.Box(foot+up*((top-h)*.5f-.035f),new(.096f,top-h-.07f,.096f));
     }
     if(back){
      var end=p+X*sign*(width*.5f-.092f)+Z*(depth*.5f-.069f);
      joist.Timber(end,end+up*.46f+Z*.096f,.071f,.07f);
     }
    }
    if(back)for(int j=0;j<2;j++)facing.Box(p+up*(.25f+j*.15f)+Z*(depth*.5f),new(width,.11f,.065f));
    Barrier("Wood table",new(x,(h+top)*.5f,z),new(width,top-h,depth));
   }
   void Crock(Vector3 p,float size,Color body){
    wares.Rod(body,p,p+up*size*.65f,.283f*size,.46f*size,9);
    wares.Rod(body,p+up*size*.65f,p+up*size*.907f,.46f*size,.248f*size,9);
    wares.Rod(enamel,p+up*size*.91f,p+up*size,.283f*size,.28f*size,9);
    wares.Rod(iron,p+up*size,p+up*size*1.006f,.214f*size,.211f*size,9);
   }
   void Crate(Vector3 p,float width){
    oak.Box(p+up*.298f,new(width,.596f,.709f));
    foreach(int s in signs){
     joist.Box(p+up*.306f+X*s*(width*.5f-.057f),new(.103f,.61f,.772f));
     joist.Box(p+up*(.308f+s*.246f),new(width,.111f,.781f));
    }
    oak.Timber(p+new Vector3(-width*.42f,.074f,-.406f),p+new Vector3(width*.42f,.537f,-.406f),.097f,.046f);
    Barrier("Caixote",p+up*.307f,new(width,.615f,.799f));
   }
   void Coil(Vector3 p,float scale){
    for(int j=0;j<34;j++){
     Vector3 At(int k)=>p+Radial171(k*.62832f)*scale*(.82f+.12f*Mathf.Sin(k*.86f))+up*(.017f+.0028f*k);
     wares.Rod(reed,At(j),At(j+1),.018f,-1,4);
    }
   }
   void Lamp(Vector3 p,float beam){
    joist.Rod(p+up*.112f,new(p.x,beam,p.z),.014f);
    wares.Rod(iron,p-up*.159f,p-up*.101f,.094f,.076f,9);
    wares.Rod(iron,p+up*.112f,p+up*.192f,.127f,.048f,9);
    foreach(int s in signs)wares.Rod(iron,p+new Vector3(.077f*s,-.126f,0),p+new Vector3(.094f*s,.122f,0),.01f);
   }
   Lamp(new(.22f,h+2.24f,-.26f),eave-.077f);
   joist.Box(new(.22f,eave-.112f,-.14f),new(.082f,.092f,.37f));
   if(!shed)Lamp(new(1.12f,h+2.13f,-d-.61f),high-.082f);
   else Lamp(new(-1.74f,h+2.41f,-d-.981f),high-.157f);
   Table(1,1,1.30f,1.658f,.803f);
   Crock(new(1.64f,1.30f,1.204f),.198f,fishing?clay:enamel);
   wares.Rod(wood,new(1.19f,1.308f,.769f),new(1.35f,1.308f,.874f),.007f);
   wares.Rod(iron,new(1.35f,1.308f,.874f),new(1.37f,1.308f,.887f),.007f,.001f);
   // Fences follow the lot, leaving the branch from the main trail open.
   foreach(int s in signs){
    float x=s*(w+(shed?.887f:1.286f));
    float first=rim-.44f,last=d+.3f;
    int bays=shed?6:5;
    for(int k=0;k<=bays;k++){
     float z=Mathf.Lerp(first,last,k/(float)bays);
     joist.Rod(new(x,-.19f,z),new(x+.053f*Mathf.Cos(k*3),1.13f+.095f*Mathf.Sin(k),z),.078f,.052f,6);
    }
    foreach(float y in new[]{.31f,.87f})oak.Rod(new(x,y,first-.12f),new(x,y,last+.12f),.049f);
    if(!shed)for(int i=0;i<26;i++){
     float z=Mathf.Lerp(first,last,(i+.5f)/26);
     oak.Rod(new(x+s*.057f,.079f,z),new(x+s*.047f,.963f+.098f*Mathf.Sin(i),z+.04f),.039f,.03f,4);
    }
    Barrier("Cerca",new(x,.46f,(first+last)*.5f),new(.155f,1.12f,last-first));
   }
   if(shed){
    // A disused freight shed. A faded brush sign, crossed battens, a manual block and tackle.
    joist.Box(new(0,low-.343f,rim-.104f),new(3.4f,.582f,.101f));
    string[] letters={"010101111101101","110101110101101","101111111101101","010101111101101","111001010100111","111100110100111","101111111101101"};
    for(int j=0;j<7;j++)for(int k=0;k<15;k++)if(letters[j][k]=='1')
     wares.Box(reed,new((j-3)*.414f+(k%3-1)*.085f,low-.347f+(2-k/3)*.083f,rim-.161f),new(.086f,.084f,.022f));
    wares.Box(reed,new(.859f,low-.104f,rim-.163f),new(.128f,.032f,.027f),Quaternion.Euler(0,0,25));
    for(int i=0;i<3;i++){
     var p=new Vector3(-3.47f+i*1.25f,h,-d-.917f);
     Crate(p,1.09f);
     if(i==0)Crate(p+up*.616f,1.003f);
     if(i==1)Coil(p+up*.6f,.31f);
    }
    for(int i=0;i<4;i++){
     var p=new Vector3(2.99f+(i%2)*1.19f,h,.24f+(i/2)*.866f);
     Crate(p,1.1f);
     if(i!=0)Crate(p+up*.616f,1.106f);
    }
    for(int i=0;i<3;i++){
     var at=new Vector3(-3.59f+i*3.59f,h,d-.526f);
     foreach(float x in new[]{-1.04f,1.04f})foreach(float z in new[]{-.33f,.33f})
      joist.Box(at+new Vector3(x,1.119f,z),new(.101f,2.238f,.091f));
     for(int j=0;j<3;j++){
      var y=at+up*(.19f+j*.831f);
      oak.Box(y,new(2.25f,.071f,.824f));
      for(int k=-1;k<=1;k++){
       var sack=y+X*k*.578f;
       if((i+k+j)%4==1)continue;
       int parcel=(i*11+k+4+j*2)%5;
       if(parcel==0||parcel==1){
        float wide=parcel==1?.472f:.379f;
        for(int row=0;row<=parcel;row++){
         var box=sack+up*(.179f+row*.284f);
         wares.Box(Shade171(wood,row==0?1:.76f),box,new(wide,.28f,.429f));
         foreach(int side in signs)wares.Box(reed,box+X*(wide*.32f*side),new(.018f,.288f,.446f));
         wares.Box(enamel,box-Z*.217f,new(.155f,.076f,.011f));
        }
       }else if(parcel==2){
        Crock(sack+up*.036f,.529f,clay);continue;
       }else{
        Color canvas=parcel==4?C158("#957748"):C158("#AC946F");
        var baseAt=sack+up*.036f;
        wares.Rod(canvas,baseAt,baseAt+up*.137f,.194f,.268f,8);
        wares.Rod(canvas,baseAt+up*.137f,baseAt+up*.418f,.268f,.231f,8);
        wares.Rod(canvas,baseAt+up*.418f,baseAt+up*.551f,.231f,.052f,8);
        wares.Rod(wood,baseAt+up*.551f,baseAt+up*.642f,.051f,.139f,6);
        wares.Rod(slate,baseAt+up*.152f,baseAt+up*.185f,.268f,.265f,8);
       }
      }
     }
     Barrier("Prateleiras",at+up*1.15f,new(2.28f,2.3f,.82f));
    }
    foreach(int s in signs)foreach(float z in new[]{-2.36f,2.36f}){
     Vector3 p=new(s*2.52f,h,z);
     joist.Box(p+up*(eave-h)*.5f,new(.19f,eave-h,.19f));
     oak.Timber(p+up*(eave-h-.91f),p+up*(eave-h-.107f)-X*s*.713f,.133f,.132f);
     Barrier("Esteio",p+up*1.55f,new(.19f,3.1f,.19f));
    }
    var pulley=new Vector3(2.94f,low-.376f,edgeZ);
    wares.Rod(iron,pulley-Z*.084f,pulley+Z*.084f,.161f,.161f,12);
    joist.Timber(pulley,pulley+up*.37f,.085f,.062f);
    foreach(int s in signs)rope.Rod(pulley+X*.139f*s,new(pulley.x+.184f*s,h+.031f,edgeZ-.11f),.018f);
    Coil(new(pulley.x,h,edgeZ+.125f),.329f);
    Table(-3.12f,-.665f,h+.824f,1.793f,.781f);
    Coil(new(-3.41f,h+.824f,-.655f),.248f);
    Crock(new(-2.59f,h+.824f,-.689f),.36f,slate);
    Crate(new(-3.394f,h,.634f),1.19f);
    Crate(new(-2.068f,h,.671f),1.2f);
   }else{
    // Rope fastens to posts, not the back wall. The occupied side changes from house to house.
    float a=fishing?-1.04f:-2.72f,b=fishing?2.72f:1.119f;
    foreach(float x in new[]{a,b}){
     joist.Box(new(x,(h+eave)*.5f,2.302f),new(.108f,eave-h,.104f));
     rope.Rod(new(x,h+1.39f,2.302f),new(x,h+1.47f,2.302f),.087f);
    }
    Hammock(rope,fishing?cloth:Part("Acafrao155"),new(a,h+1.438f,2.302f),new(b,h+1.438f,2.302f),.926f);
    Barrier("Rede",new((a+b)*.5f,h+.663f,2.302f),new(b-a,1.1f,.77f));
    Table(-1.996f,-d-.635f,h+.462f,1.636f,.463f,true);
    Table(-2.176f,.939f,h+.831f,1.222f,.643f);
    Crock(new(-2.49f,h+.831f,.976f),.458f,clay);
    Crock(new(-2.046f,h+.831f,.81f),.194f,enamel);
    Table(1.966f,-1.956f,h+.708f,1.647f,.773f);
    Crate(new(1.938f,h,-d-.633f),1.19f);
    // Shared cooking corner. Cast-iron pot, enamel mugs and utensils on a hanging rail.
    var stove=new Vector3(-2.231f,h,-.348f);
    joist.Box(stove+up*.346f,new(.878f,.67f,.838f));
    wares.Box(iron,stove+up*.69f,new(.908f,.084f,.902f));
    wares.Box(iron,stove+X*.451f+up*.399f,new(.04f,.371f,.598f));
    wares.Box(amber,stove+X*.48f+up*.522f,new(.06f,.041f,.364f));
    wares.Rod(slate,stove+up*.734f,stove+up*.955f,.159f,.22f,9);
    wares.Rod(iron,stove+up*.955f,stove+up*1.029f,.232f,.065f,9);
    wares.Ball(wood,stove+up*1.051f,new(.128f,.078f,.123f),6,3);
    foreach(int s in signs)wares.Box(iron,stove+up*.917f+Z*s*.238f,new(.131f,.045f,.106f));
    Barrier("Fogão",stove+up*.446f,new(.94f,.91f,.903f));
    var rail=new Vector3(-2.836f,h+1.88f,-1.693f);
    joist.Box(rail,new(.223f,.086f,1.054f));
    for(int j=0;j<4;j++){
     var hook=rail+Z*(.254f*j-.375f)+X*.117f;
     wares.Rod(iron,hook-X*.086f,hook+X*.049f,.012f);
     wares.Rod(wood,hook,hook-up*.294f,.025f,.016f);
     wares.Ball(j%2==0?reed:slate,hook-up*.355f,new(.058f,.203f,.136f),6,4);
    }
    if(fishing){
     Coil(new(1.968f,h+.599f,-d-.57f),.262f);
     Coil(new(1.359f,1.302f,1.164f),.174f);
     // A pair of paddle blades hangs on pegs above the sleeping net.
     foreach(int sign in signs){
      var start=new Vector3(.457f+sign*1.21f,h+1.277f,2.78f+.044f*sign);
      var end=new Vector3(.457f-sign*.981f,h+2.226f,2.78f+.044f*sign);
      wares.Rod(wood,start,end,.036f,.027f,7);
      wares.Rod(reed,Vector3.Lerp(start,end,.78f),end,.034f,.027f,7);
      wares.Ball(Shade171(wood,1.269f),Vector3.Lerp(start,end,.108f),new(.683f,.221f,.053f),8,4,Quaternion.Euler(0,0,-sign*23));
      wares.Rod(iron,Vector3.Lerp(start,end,.634f)+Z*.153f,Vector3.Lerp(start,end,.634f)-Z*.046f,.019f);
     }
     Vector3 Line(int i)=>new Vector3(-2.64f+i*.156f,h+1.98f-.337f*Mathf.Sin(i*.212f),2.801f);
     for(int i=0;i<15;i++){
      wares.Rod(wood,Line(i),Line(i+1),.016f);
      if(i%2==0)wares.Ball(i%4==0?reed:red,Line(i),new(.109f,.172f,.116f),6,3);
     }
     // Cork floats and a loose woven net across the side of the porch.
     Vector3 Net(float t,float u)=>new(2.847f-.232f*u,h+1.787f-.331f*Mathf.Sin(t*3.14159f)-u*1.042f,-d-.11f-t*1.617f);
     for(int i=0;i<=10;i++){
      float t=i*.1f;
      rope.Rod(Net(t,0),Net(t,1),.008f,-1,3);
      if(i%2==0)wares.Ball(i%4==0?red:reed,Net(t,0),new(.097f,.121f,.105f),6,3);
      if(i==10)continue;
      for(int j=0;j<=7;j++)rope.Rod(Net(t,j/7f),Net(t+.1f,j/7f),.008f,-1,3);
     }
     foreach(int s in signs){
      var root=new Vector3(-2.49f+.294f*s,h+.039f,-2.312f);
      var tip=root+new Vector3(.47f,2.262f,.032f);
      oak.Rod(root,tip,.031f,.029f,6);
      wares.Ball(wood,root+new Vector3(.079f,.334f,.001f),new(.169f,.632f,.051f),7,4,Quaternion.Euler(0,0,-12));
      rope.Rod(tip-new Vector3(.03f,.123f,0),tip,.043f);
     }
     for(int j=0;j<3;j++){
      var p=new Vector3(1.437f+j*.49f,h+.709f,-1.937f);
      for(int k=0;k<9;k++){
       var v=Radial171(k*.69813f);
       wares.Rod(reed,p+v*.193f,p+up*.459f+v*.067f,.013f,-1,4);
      }
      for(int k=0;k<4;k++){
       var center=p+up*(.018f+.141f*k);
       wares.Rod(wood,center,center+up*.021f,.203f-k*.041f);
      }
     }
    }else{
     // Postal sorting cubbies, writing set, a family portrait and a wash line.
     for(int i=0;i<4;i++){
      float x=1.342f+i*.404f;
      joist.Box(new(x,h+1.12f,-2.108f),new(.043f,.831f,.414f));
      if(i==3)continue;
      for(int j=0;j<3;j++){
       float y=h+.982f+j*.269f;
       oak.Box(new(x+.202f,y,-2.104f),new(.403f,.025f,.427f));
       wares.Box(i==1?enamel:reed,new(x+.21f,y-.194f,-2.027f),new(.285f,.116f,.217f));
      }
     }
     for(int j=0;j<4;j++)wares.Box(j%2==1?red:slate,new(1.39f,1.324f+.039f*j,1.122f),new(.281f,.038f,.245f),Quaternion.Euler(0,14*j,0));
     joist.Box(new(1.885f,h+1.657f,2.899f),new(.721f,.935f,.057f));
     wares.Box(reed,new(1.885f,h+1.657f,2.864f),new(.632f,.834f,.016f));
     wares.Ball(slate,new(1.885f,h+1.438f,2.853f),new(.461f,.344f,.026f),7,4);
     wares.Ball(wood,new(1.885f,h+1.728f,2.848f),new(.247f,.362f,.037f),7,4);
     wares.Ball(iron,new(1.887f,h+1.846f,2.831f),new(.288f,.194f,.042f),7,4);
     wares.Ball(wood,new(1.967f,h+1.686f,2.818f),new(.138f,.173f,.037f),7,4);
     // Framed press cuttings above the hammock, outside the gameplay archive.
     for(int i=0;i<3;i++){
      var print=new Vector3(-1.816f+i*.71f,h+1.83f+.109f*Mathf.Sin(i*4.5f),2.871f);
      wares.Box(wood,print,new(.554f,.621f,.079f));
      wares.Box(reed,print-Z*.044f,new(.468f,.55f,.011f));
      wares.Box(slate,print-Z*.057f+up*.087f,new(.402f,.294f,.01f));
      wares.Ball(amber,print-Z*.072f+up*.14f+X*(.074f-i*.073f),new(.087f,.087f,.013f),7,4);
      for(int k=0;k<3;k++)wares.Box(wood,print-Z*.059f-up*(.128f+k*.048f),new(.352f-.049f*k,.019f,.011f));
     }
     var left=new Vector3(-4.022f,1.765f,-3.481f);var right=left+Z*4.21f;
     foreach(var p in new[]{left,right})oak.Rod(new(p.x,-.125f,p.z),p+up*.083f,.049f);
     rope.Rod(left,right,.015f);
     for(int j=0;j<4;j++){
      var p=left+Z*(.597f+j*.992f);
      var clothColor=new[]{enamel,slate,red,reed}[j];
      for(int k=0;k<8;k++){
       Vector3 Fold(float u)=>p+Z*(u*.09f-.36f)+X*(.039f*Mathf.Sin(2.23f*u));
       var drop=up*(.687f+.115f*(j%2))+X*.101f;
       wares.Quad(Shade171(clothColor,k%2==0?.773f:1),Fold(k),Fold(k+1),Fold(k+1)-drop,Fold(k)-drop);
      }
     }
     Crock(new(2.012f,h+.599f,-d-.653f),.529f,clay);
    }
   }
   var joins=new List<CombineInstance>();var finishes=new List<Material>();
   foreach(var pair in parts){
    if(pair.Value.Count==0)continue;
    var finish=Finish156(pair.Key);
    if(!finish)throw new InvalidDataException(pair.Key);
    joins.Add(new CombineInstance{mesh=pair.Value.LocalMesh(pair.Key),transform=Matrix4x4.identity});
    finishes.Add(finish);
   }
   var walls=new Mesh{name=new[]{"Correspondência","Entreposto","Casa de pesca"}[id]};
   walls.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
   walls.CombineMeshes(joins.ToArray(),false,false);
   foreach(var item in joins)UnityEngine.Object.DestroyImmediate(item.mesh);
   return new Parish171.House{walls=walls,door=Painted171(door,"Porta "+id),wares=Painted171(wares,"Ofício "+id),
    floor=h,depth=d,finishes=finishes.ToArray(),solids=solids.ToArray()};
  }
 }
}
