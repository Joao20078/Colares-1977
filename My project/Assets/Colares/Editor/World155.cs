using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;

namespace Colares.EditorTools
{
 public static partial class Village151
 {
  // Assemble flat-shaded pieces in local coordinates. One renderer per finish per lot.
  sealed class Joinery
  {
   readonly List<Vector3> v=new();
   readonly List<Vector2> uv=new();
   readonly List<int> triangles=new();
   public int Count=>v.Count;
   public void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,bool reverse=false,float u=1,float w=1){
    int k=v.Count;
    v.Add(a);v.Add(b);v.Add(c);v.Add(d);
    uv.Add(new(0,0));uv.Add(new(u,0));uv.Add(new(u,w));uv.Add(new(0,w));
    if(reverse)triangles.AddRange(new[]{k,k+2,k+1,k,k+3,k+2});
    else triangles.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
   }
   public void Rod(Vector3 p,Vector3 q,float radius,float end=-1,int sides=6){
    Vector3 axis=(q-p).normalized;
    var x=Vector3.Cross(axis,Mathf.Abs(axis.y)>.94f?Vector3.right:Vector3.up).normalized;
    var z=Vector3.Cross(axis,x);
    if(end<0)end=radius;
    Vector3 Edge(int i)=>x*Mathf.Cos(2*Mathf.PI*i/sides)+z*Mathf.Sin(2*Mathf.PI*i/sides);
    for(int i=0;i<sides;i++){
     var a=Edge(i);var b=Edge(i+1);
     Panel(p+a*radius,p+b*radius,q+b*end,q+a*end);
     Panel(p,p+b*radius,p+a*radius,p);
     Panel(q,q+a*end,q+b*end,q);
    }
   }
   public void Timber(Vector3 p,Vector3 q,float width,float depth){
    var axis=(q-p).normalized;
    var normal=Mathf.Abs(axis.z)>.96f?Vector3.up:Vector3.forward;
    var a=Vector3.Cross(axis,normal).normalized*width*.5f;
    var b=Vector3.Cross(axis,a).normalized*depth*.5f;
    Block((p+q)*.5f,a,b,(q-p)*.5f);
   }
   public void Box(Vector3 p,Vector3 size,float tilt=0){
    var r=Quaternion.Euler(0,0,tilt);
    Block(p,r*Vector3.right*size.x*.5f,r*Vector3.up*size.y*.5f,Vector3.forward*size.z*.5f);
   }
   void Block(Vector3 o,Vector3 x,Vector3 y,Vector3 z){
    void Pair(Vector3 a,Vector3 b,Vector3 c){
     Panel(o-a-b+c,o+a-b+c,o+a+b+c,o-a+b+c);
     Panel(o-a-b-c,o-a+b-c,o+a+b-c,o+a-b-c);
    }
    Pair(x,y,z);Pair(y,z,x);Pair(z,x,y);
   }
   public Mesh LocalMesh(string title){
    var mesh=new Mesh{name=title};
    if(v.Count>=65535)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
    mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);
    mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
    return mesh;
   }
   public Mesh Model(string title)=>Save(title,v,uv,triangles);
   public Transform Mount(Transform root,string id,Material surface){
    if(!surface||Count==0)throw new InvalidDataException(id);
    var part=Piece(root,id,Model(id),surface,Vector3.zero,Vector3.one);
    return part;
   }
  }

  static Material Grain(string name,Color light,Color dark,int pattern){
   var image=new Texture2D(96,96,TextureFormat.RGB24,true){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Repeat};
   var rng=new System.Random(155+pattern);
   for(int y=0;y<96;y++)for(int x=0;x<96;x++){
    float u=x/96f,v=y/96f;
    float grain=Mathf.PerlinNoise(u*23+Mathf.Sin(v*8)*.34f,v*2.3f);
    float chip=Mathf.PerlinNoise(u*8,v*8);
    float t=grain*.72f+(.16f+.16f*(float)rng.NextDouble());
    if(pattern==1)t=chip<.32f?.85f:t*.63f;
    if(pattern==2)t=grain*.38f+.44f*(.5f+.5f*Mathf.Cos(6.283f*u*6))+.12f*chip;
    if(pattern==3)t=.48f*chip+.38f*(float)rng.NextDouble()+.13f*Mathf.PerlinNoise(u*18,v*18);
    if(pattern==4)t=.1f+.36f*grain+.32f*chip+.18f*Mathf.Pow(Mathf.Cos(u*Mathf.PI),8);
    image.SetPixel(x,y,Color.Lerp(light,dark,t));
   }
   image.Apply();
   var surface=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name,mainTexture=Asset(image,name+"Mapa"),enableInstancing=true};
   surface.SetFloat("_Smoothness",pattern==2?.27f:.075f);
   surface.SetFloat("_Cull",0);
   return Asset(surface,name);
  }

  static Material timber,rosewood,cream,tin,tile,earth,green,ochre,bluePaint;
  static void Finishes(){
   timber=Grain("Cedro155",new(.64f,.4f,.22f),new(.22f,.107f,.061f),0);
   rosewood=Grain("Ipe155",new(.425f,.268f,.173f),new(.103f,.071f,.038f),0);
   cream=Grain("Cal155",new(.84f,.76f,.55f),new(.39f,.285f,.184f),1);
   tin=Grain("Zinco155",new(.52f,.56f,.51f),new(.17f,.215f,.235f),2);
   tile=Grain("Telha155",new(.745f,.356f,.17f),new(.265f,.09f,.046f),4);
   earth=Grain("Barro155",new(.49f,.373f,.225f),new(.212f,.152f,.088f),3);
   green=Grain("Verde155",new(.28f,.49f,.41f),new(.112f,.178f,.116f),1);
   ochre=Grain("Acafrao155",new(.792f,.51f,.21f),new(.35f,.156f,.056f),1);
   bluePaint=Grain("Anil155",new(.245f,.441f,.548f),new(.088f,.122f,.19f),1);
  }
  static void Coat(Transform part,Material finish){
   if(part&&part.TryGetComponent<Renderer>(out var r))r.sharedMaterial=finish;
  }
  static void Hide(Transform part){
   foreach(var r in part.GetComponentsInChildren<Renderer>(true))r.enabled=false;
  }

  // Each roof has two long slopes. Clipping the ridge back produces hipped ends.
  static void Roof155(Joinery roof,Joinery rails,float width,float depth,float baseY,float peak,float inset,bool clay){
   float run=depth-inset;
   foreach(int s in new[]{-1,1}){
    Vector3 Roof(float t,float z)=>new(s*width*t,Mathf.Lerp(peak,baseY,t),z*(run+inset*t));
    int rows=clay?12:1;
    for(int j=0;j<rows;j++){
     float a=j/(float)rows,b=(j+1f)/rows;
     var edge=Vector3.up*(clay?.038f:0);
     roof.Panel(Roof(a,-1),Roof(a,1),Roof(b,1)+edge,Roof(b,-1)+edge,s<0,clay?24:4,1);
     if(clay)roof.Panel(Roof(b,-1)+edge,Roof(b,1)+edge,Roof(b,1),Roof(b,-1),s<0,24,.12f);
    }
    rails.Box(new(s*width,baseY-.06f,0),new(.13f,.22f,depth*2+.1f));
    if(inset>.01f)roof.Panel(new(-width,baseY,depth*s),new(0,peak,s*run),new(width,baseY,depth*s),new(0,baseY,depth*s),s<0,6,2);
    for(int i=0;i<=28;i++){
     float z=i/14f-1;
     roof.Rod(Roof(0,z)+Vector3.up*.02f,Roof(1,z)+Vector3.up*.02f,clay?.049f:.022f,-1,5);
    }
    foreach(int end in new[]{-1,1})rails.Timber(Roof(0,end),Roof(1,end),.13f,.18f);
   }
   rails.Rod(new(0,peak,-run-.12f),new(0,peak,run+.12f),.138f,-1,9);
  }
  static void Lot(Transform house,int id){
   int type=new[]{0,2,4,3,1,5,2,0,4,1,3,5,2}[id];
   var wall=new[]{green,rosewood,ochre,bluePaint,cream,timber}[type];
   Material lintel=type==4?bluePaint:cream;
   float peak=new[]{5.59f,5.02f,4.82f,5.27f,5.9f,5.2f}[type];
   bool hip=type==1||type==3||type==5;
   bool clay=type==0||type==1||type==4;
   float width=type==1?4.26f:3.94f;
   var frame=new Joinery();var paint=new Joinery();var roof=new Joinery();var siding=new Joinery();
   foreach(Transform part in house.GetComponentsInChildren<Transform>(true)){
    switch(part.name){
     case "Roof":case "Roof ribs":case "Roof ridge cap":case "Closed gable":case "Eave fascia":
     case "Porch canopy":case "Canopy fascia":case "Canopy rafter":case "Talha da varanda":Hide(part);break;
     case "Front board":case "Rear board":case "Side board":case "Window sill wall":case "Front lintel":Coat(part,wall);break;
     case "Window frame upright":case "Window frame crosspiece":case "Window frame bottom":case "Window frame top":
     case "Porch baluster":case "Stair post":case "Window crossbar":case "Door jamb L":case "Door jamb R":Coat(part,lintel);break;
     case "Stilt":case "Step":case "Porch deck surface":Coat(part,timber);break;
     case "Porch handrail":case "Stair handrail":case "Porch lower rail":case "Front fascia":Coat(part,rosewood);break;
    }
   }
   Roof155(roof,frame,width,3.74f,3.37f,peak,hip?2.32f:0,clay);
   // Close the gable with lapped weatherboards and a louvred vent.
   float top=hip?3.37f+(peak-3.37f)*.37f:peak;
   for(int s=-1;s<=1;s+=2){
    for(int j=0;j<12;j++){
     float a=j/12f,b=(j+1)/12f;
     Vector3 Edge(float t,int side)=>new(side*3.63f*(hip?1-.325f*t:1-t),3.29f+(top-3.29f)*t,s*(2.972f+.018f*(j%2)));
     siding.Panel(Edge(a,-1),Edge(a,1),Edge(b,1),Edge(b,-1),s<0,5,1);
    }
    frame.Box(new(s*3.36f,2.03f,-3),new(.2f,2.79f,.19f));
    frame.Box(new(s*3.09f,1.95f,-4.85f),new(.2f,2.5f,.19f));
    frame.Box(new(s*3.09f,.92f,-4.85f),new(.31f,.37f,.31f));
    paint.Box(new(s*3.09f,2.93f,-4.85f),new(.33f,.17f,.33f));
    frame.Timber(new(s*3.09f,2.33f,-4.85f),new(s*2.34f,3.14f,-4.85f),.135f,.14f);
    for(int j=0;j<4;j++){
     frame.Timber(new(s*3.32f,.01f,j*2.35f-4.4f),new(s*3.32f,.64f,j*2.35f-2.21f),.088f,.075f);
     if(type==2||type==4)siding.Box(new(s*3.43f,.26f,j*1.87f-3.64f),new(.09f,.55f,1.84f));
    }
    // Projecting shutter blades on either side of the clear opening.
    for(int side=-1;side<=1;side+=2){
     float x=2.1f*s+side*.914f;
     frame.Box(new(x,2.24f,-3.115f),new(.447f,1.33f,.08f));
     for(int j=0;j<9;j++)paint.Box(new(x,1.713f+j*.133f,-3.172f),new(.387f,.082f,.064f));
    }
    if(type%2==0){
     for(int j=0;j<7;j++){
      float x=s*(1.28f+.273f*j);
      paint.Timber(new(x,.91f,-4.946f),new(x+.125f*s,1.19f,-4.946f),.047f,.046f);
      paint.Timber(new(x+.125f*s,1.19f,-4.946f),new(x,1.46f,-4.946f),.047f,.046f);
     }
    }
    // A stack of framed, shuttered side windows breaks up long blank elevations.
    for(int j=0;j<2;j++){
     float z=j==0?-1.42f:1.44f;
     frame.Box(new(s*3.495f,2.18f,z),new(.13f,1.42f,1.32f));
     for(int k=0;k<8;k++)paint.Box(new(s*3.578f,1.645f+k*.156f,z),new(.092f,.113f,1.167f));
     frame.Box(new(s*3.606f,1.49f,z),new(.3f,.09f,1.47f));
    }
   }
   if(!hip){
    float y=3.48f+(peak-4.6f)*.21f;
    frame.Box(new(0,y+.34f,-3.047f),new(1.23f,.69f,.136f));
    for(int j=0;j<5;j++)paint.Box(new(0,y+.077f+j*.129f,-3.137f),new(1.04f,.064f,.098f));
    foreach(int side in new[]{1,-1})paint.Timber(new(side*3.45f,3.49f,-3.18f),new(0,peak-.115f,-3.18f),.105f,.095f);
   }
   float awning=type==3?5.91f:type==1?5.68f:5.29f;
   int strips=clay?26:18;
   for(int j=0;j<strips;j++){
    float a=Mathf.Lerp(-width,width,j/(float)strips),b=Mathf.Lerp(-width,width,(j+1f)/strips);
    roof.Panel(new(a,3.59f,-2.91f),new(b,3.59f,-2.91f),new(b,3.104f,-awning),new(a,3.104f,-awning));
    roof.Rod(new(a,3.59f,-2.91f),new(a,3.104f,-awning),clay?.054f:.023f);
    if(type==0||type==3||type==4){
     paint.Panel(new(a,3.099f,-awning),new(b,3.099f,-awning),new((a+b)/2,2.852f-(j%2)*.056f,-awning),new(a,3.099f,-awning));
    }
   }
   frame.Box(new(0,3.086f,-awning),new(width*2,.139f,.115f));
   if(type==0||type==4){
    // Cross gable over the main stair.
    foreach(int s in new[]{1,-1}){
     roof.Panel(new(0,4.045f,-5.6f),new(0,4.045f,-2.99f),new(1.53f*s,3.225f,-2.99f),new(1.53f*s,3.12f,-5.6f));
     frame.Timber(new(0,4.045f,-5.62f),new(1.57f*s,3.103f,-5.62f),.156f,.16f);
     for(int j=1;j<=6;j++)paint.Box(new(s*j*.194f,3.135f+(7-j)*.062f,-5.57f),new(.104f,(7-j)*.124f,.096f));
    }
    frame.Box(new(0,3.128f,-5.57f),new(3.09f,.13f,.14f));
    paint.Box(new(0,3.64f,-5.57f),new(.131f,1.03f,.12f));
   }
   frame.Mount(house,"Esteios155-"+id,rosewood);
   siding.Mount(house,"Oitao155-"+id,wall);
   paint.Mount(house,"Persianas155-"+id,lintel);
   roof.Mount(house,"Cobertura155-"+id,clay?tile:tin);
  }

  static void Setback(Transform house,int number,Transform[] clues){
   // Keep the four journal landmarks and their bearings, stagger the intervening lots.
   if(number==0||number==1||number==2||number==6||number==8)return;
   Vector3 offset=new Vector3(Mathf.Sign(house.position.x)*(.58f+.54f*Mathf.Sin(number*3.7f)),0,Mathf.Sin(number*1.8f)*.84f);
   foreach(var clue in clues){
    if(!clue||clue.IsChildOf(house))continue;
    var p=house.InverseTransformPoint(clue.position);
    if(Mathf.Abs(p.x)<3.43f&&Mathf.Abs(p.z)<3)clue.position+=offset;
   }
   foreach(string title in new[]{"Yard ","Rear yard ","Household detail "}){
    var attached=GameObject.Find(title+house.name);
    if(attached&&!attached.transform.IsChildOf(house))attached.transform.position+=offset;
   }
   house.position+=offset;
  }
  static void Yard(Transform house,int i){
   var rails=new Joinery();var slats=new Joinery();var stones=new Joinery();
   var rng=new System.Random(105+i);
   float Jitter()=>(float)rng.NextDouble()-.5f;
   for(int side=-1;side<=1;side+=2){
    if(side>0&&i%3==1)continue;
    float x=4.32f*side;
    float start=1.34f+i%3*.37f;
    float height=.86f+.11f*(i%3);
    for(int j=0;j<16;j++){
     float k=start+j*.212f;
     float h=height+Jitter()*.13f;
     float w=k*side;
     if(j%5==0)rails.Rod(new(w,-.12f,-6.57f),new(w,h+.17f,-6.57f),.077f,.063f,7);
     if(i%3!=2){
      slats.Box(new(w,h*.47f,-6.62f),new(.132f,h,.056f),Jitter()*5);
      slats.Panel(new(w-.066f,h*.96f,-6.65f),new(w+.066f,h*.96f,-6.65f),new(w,h+.098f,-6.65f),new(w-.066f,h*.96f,-6.65f));
     }
    }
    for(int k=0;k<2;k++){
     float y=.27f+k*.41f;
     rails.Box(new((start+1.59f)*side,y,-6.567f),new(3.22f,.096f,.081f));
    }
    // Low physical boundary follows the pickets, leaving both stair approaches free.
    var barrier=new GameObject("Cerca de frente").transform;
    barrier.SetParent(house,false);barrier.localPosition=new((start+1.59f)*side,height*.45f,-6.58f);
    barrier.gameObject.AddComponent<BoxCollider>().size=new(3.21f,height,.13f);
    if(i%2==0&&side<0){
     for(int j=0;j<3;j++)rails.Box(new(-3.6f,.42f,-5.35f+j*.117f),new(1.47f,.09f,.115f));
     foreach(int s in new[]{1,-1})rails.Rod(new(-3.6f+s*.59f,-.07f,-5.22f),new(-3.6f+s*.59f,.39f,-5.22f),.091f);
    }
   }
   for(int j=0;j<8;j++){
    float t=j/7f;
    float dx=Mathf.Sin(t*3.14f+i)*.12f;
    var start=house.TransformPoint(dx,0,-5.94f-.253f*j);
    if(Physics.Raycast(start+Vector3.up*.31f,Vector3.down,out var hit,.78f,~0,QueryTriggerInteraction.Ignore)){
     var p=house.InverseTransformPoint(hit.point);
     if(p.y<.15f)stones.Box(p+Vector3.up*.018f,new(1.48f+Jitter()*.18f,.052f,.22f));
    }
   }
   rails.Mount(house,"Cerca155-"+i,rosewood);
   if(slats.Count>0)slats.Mount(house,"Ripas155-"+i,i%2==0?timber:cream);
   if(stones.Count>0)stones.Mount(house,"Passagem155-"+i,i%3==0?timber:rosewood);
  }

  static void Rooms(Transform home,int id,Mesh rounded,Mesh pad,Mesh glass,Mesh turned,Mesh enamel){
   Interior98.Align(home);
   var shade=home.Find("Lamp shade");
   if(shade){
    Replace(shade,glass);shade.localScale=Vector3.one;
    var metal=new Joinery();
    metal.Rod(new(0,2.32f,.4f),new(0,3.34f,.4f),.013f);
    metal.Rod(new(0,2.284f,.4f),new(0,2.344f,.4f),.135f,.047f,12);
    metal.Rod(new(0,1.89f,.4f),new(0,1.968f,.4f),.116f,.156f,12);
    for(int j=0;j<4;j++){
     Vector3 delta=Quaternion.Euler(0,j*90,0)*Vector3.right*.144f;
     metal.Rod(new Vector3(0,1.934f,.4f)+delta,new Vector3(0,2.314f,.4f)+delta,.012f);
    }
    metal.Mount(home,"Lampiao155-"+id,rosewood);
   }
   var decor=new Joinery();var trim=new Joinery();var panel=new Joinery();
   var entry=home.parent.GetComponentsInChildren<HouseDoor91>().First(t=>t.transform.Find("Door"));
   var leaf=entry.transform.Find("Door");
   Coat(leaf,id%2==0?bluePaint:green);
   var inlay=new Joinery();
   foreach(int side in new[]{-1,1}){
    float z=side*.083f;
    for(int j=0;j<3;j++){
     float y=.36f+j*.69f;
     inlay.Box(new(.78f,y,z),new(1.22f,.515f,.04f));
     inlay.Box(new(.78f,y,z*1.26f),new(1.065f,.394f,.024f));
    }
    inlay.Rod(new(1.411f,1.02f,z),new(1.411f,1.02f,z*1.96f),.051f,.069f,9);
    decor.Box(new(side*.861f,1.09f,-2.904f),new(.252f,2.224f,.12f));
    decor.Box(new(side*2.1f,.752f,-2.829f),new(1.49f,.085f,.208f));
    foreach(int k in new[]{-1,1})trim.Box(new(side*2.1f+.634f*k,1.454f,-2.856f),new(.099f,1.426f,.144f));
    trim.Box(new(side*2.1f,2.185f,-2.849f),new(1.45f,.115f,.144f));
    panel.Box(new(side*3.24f,1.196f,-2.44f),new(.16f,2.3f,.2f));
    panel.Box(new(side*3.24f,1.196f,2.45f),new(.16f,2.3f,.2f));
    for(int j=0;j<3;j++)decor.Timber(new(0,3.63f,j*2.31f-2.3f),new(side*3.33f,2.47f,j*2.31f-2.3f),.14f,.15f);
   }
   inlay.Mount(entry.transform,"Porta155-"+id,timber);
   decor.Box(new(0,2.21f,-2.86f),new(1.93f,.145f,.14f));
   for(int j=0;j<3;j++)panel.Box(new(0,2.464f,j*2.31f-2.3f),new(6.66f,.165f,.153f));
   var bed=home.Find("Single bed");
   for(int s=-1;s<=1;s+=2){
    var delta=bed.localPosition+new Vector3(.486f*s,0,.921f);
    Piece(home,"Cabeceira torneada",turned,rosewood,delta,new(.109f,1.13f,.109f));
    if(s==1)for(int k=0;k<3;k++)decor.Box(new(-2.35f,.647f+k*.139f,2.224f),new(.947f,.106f,.076f));
   }
   var couch=home.Find("RC83 Period interiors/Upholstered bench");
   var upholstery=Mat(couch.Find("Cushion"));
   var bolster=new Joinery();
   for(int s=-1;s<=1;s+=2){
    Piece(couch,"Braço acolchoado",pad,upholstery,new(.554f*s,.691f,-.018f),new(.136f,.18f,.508f));
    bolster.Box(new(.535f*s,.536f,0),new(.065f,.27f,.42f));
    for(int row=0;row<3;row++)bolster.Rod(new(s*(.09f+.156f*row),.819f,.071f),new(s*(.09f+.156f*row),.819f,.027f),.017f);
   }
   bolster.Mount(couch,"Assento155-"+id,rosewood);
   var radio=home.Find("Period radio");
   Replace(radio.Find("Radio cabinet"),rounded,rosewood);
   var knobs=new Joinery();
   for(int j=0;j<8;j++)knobs.Box(new(-.164f+j*.021f,0,-.109f),new(.009f,.134f,.012f));
   knobs.Box(new(0,.184f,0),new(.253f,.017f,.027f));
   for(int s=-1;s<=1;s+=2)knobs.Box(new(.118f*s,.153f,0),new(.018f,.078f,.027f));
   knobs.Mount(radio,"Sintonia155-"+id,cream);
   var tv=home.Find("RC98 Period details/Vintage CRT television");
   if(tv){
    var stand=new Joinery();
    stand.Box(new(0,.586f,0),new(.776f,.174f,.433f));
    for(int k=0;k<10;k++)stand.Box(new(-.338f+k*.074f,.594f,-.225f),new(.026f,.146f,.034f));
    for(int s=-1;s<=1;s+=2){
     stand.Box(new(.313f*s,1.022f,0),new(.038f,.526f,.46f));
     stand.Box(new(0,1.022f+.239f*s,-.021f),new(.665f,.042f,.452f));
    }
    stand.Mount(tv,"Jacaranda155-"+id,timber);
    if(Vector3.Dot(-tv.forward,(couch.position-tv.position).normalized)<.999f||Vector3.Dot(tv.forward,couch.forward)>-.999f)throw new InvalidDataException("Televisão "+id);
   }
   foreach(var leg in home.Find("Dining table").Cast<Transform>().Where(t=>t.name=="Leg")){
    var p=leg.localPosition;var size=leg.localScale;
    Replace(leg,turned,rosewood);leg.localPosition=p-Vector3.up*size.y*.5f;
   }
   var cabinet=new Joinery();
   // Small wall cupboard on the right, clear of the dining chair and radio.
   for(int i=0;i<3;i++)cabinet.Box(new(3.106f,1.14f+i*.428f,1.016f),new(.413f,.064f,1.52f));
   foreach(int s in new[]{-1,1}){
    cabinet.Box(new(3.103f,1.576f,1.016f+.724f*s),new(.406f,.824f,.065f));
    trim.Box(new(2.927f,1.79f,1.016f+.347f*s),new(.062f,.377f,.656f));
    cabinet.Rod(new(2.92f,1.77f,1.016f+.116f*s),new(2.843f,1.77f,1.016f+.116f*s),.042f);
   }
   for(int j=0;j<4;j++){
    float size=.73f+.12f*((id+j)%4);
    Piece(home,"Pote de mantimentos",enamel,j%2==0?cream:bluePaint,new(3.068f,1.172f,.506f+j*.326f),Vector3.one*size);
   }
   var oven=home.Find("RC1185 Period furnishings/Period enamel stove");
   var iron=new Joinery();
   for(int k=0;k<4;k++){
    float x=k<2?-.17f:.17f,z=k%2==0?-.14f:.14f;
    for(int j=0;j<3;j++){
     var r=Quaternion.Euler(0,60*j,0)*Vector3.right*.109f;
     iron.Rod(new Vector3(x,.895f,z)+r,new Vector3(x,.895f,z)-r,.01f);
    }
   }
   iron.Box(new(.306f,.986f,0),new(.045f,.255f,.602f));
   iron.Mount(oven,"Trempes155-"+id,rosewood);
   cabinet.Mount(home,"Louceiro155-"+id,timber);
   panel.Mount(home,"Vigas155-"+id,rosewood);
   trim.Mount(home,"Molduras155-"+id,id%2==0?green:bluePaint);
   decor.Mount(home,"Marcenaria155-"+id,timber);
  }

  public static void Belfry155(){
   // Refit this shared mesh only, keeping the chapel and scene IDs intact.
   if(!AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Campanario155.asset"))throw new FileNotFoundException("Campanario155");
   BellFrame().Model("Campanario155");
   AssetDatabase.SaveAssets();
  }
  static Joinery BellFrame(){
   var boards=new Joinery();
   boards.Box(new(0,3.2f,-5.2f),new(7.35f,.26f,.4f));
   foreach(int side in new[]{-1,1}){
    // A closed stepped gable carries the roof brace to the bell tower posts.
    for(int j=0;j<14;j++){
     float height=.13f+j*.089f;
     boards.Box(new(side*(2.96f-j*.145f),3.29f+height*.5f,-5.176f),new(.15f,height,.126f));
    }
    boards.Box(new(side*1.04f,4.52f,-5.028f),new(.228f,.19f,1.93f));
    boards.Timber(new(side*3.09f,3.302f,-5.247f),new(side*1.024f,4.58f,-5.247f),.22f,.223f);
    for(int n=0;n<2;n++)boards.Box(new(side*1.04f,4.58f,-5.92f+n*1.8f),new(.24f,2.9f,.24f));
    boards.Box(new(side*3.26f,1.62f,-5.17f),new(.32f,3.1f,.27f));
    boards.Box(new(side*2.15f,1.765f,-5.13f),new(1.14f,1.45f,.17f));
   }
   for(int j=0;j<=12;j++)boards.Box(new(-.97f+j*.16f,3.9f,-5.936f),new(.158f,1.45f,.12f));
   boards.Box(new(0,5.913f,-5),new(2.62f,.184f,2.41f));
   return boards;
  }
  static void Institutions(){
   var chapel=GameObject.Find("Capela secundaria").transform;
   var bell=new Joinery();var boards=BellFrame();var crown=new Joinery();
   foreach(Transform t in chapel){
    if(t.name=="Front"||t.name=="Side"||t.name=="Door lintel")Coat(t,cream);
    if(t.name=="Cruzeiro")Hide(t);
   }
   foreach(int side in new[]{-1,1}){
    for(int n=0;n<2;n++)bell.Box(new(side*1.04f,5.816f,-5.92f+n*1.8f),new(.36f,.251f,.36f));
    for(int i=0;i<8;i++)bell.Box(new(side*2.15f,1.18f+.17f*i,-5.245f),new(.92f,.092f,.085f));
   }
   for(int i=0;i<4;i++){
    Vector3 Corner(int k)=>new Vector3(0,6,-5)+Quaternion.Euler(0,90*k,0)*new Vector3(1.44f,0,1.33f);
    crown.Panel(Corner(i),Corner(i+1),new(0,7.45f,-5),Corner(i));
   }
   bell.Box(new(0,7.639f,-5),new(.14f,1.46f,.14f));bell.Box(new(0,7.97f,-5),new(.95f,.13f,.13f));
   bell.Rod(new(0,4.817f,-5.45f),new(0,5.02f,-5.45f),.48f,.34f,12);
   bell.Rod(new(0,5,-5.45f),new(0,5.646f,-5.45f),.34f,.227f,12);
   bell.Rod(new(0,5.63f,-5.45f),new(0,5.92f,-5.45f),.068f);
   boards.Mount(chapel,"Campanario155",cream);bell.Mount(chapel,"Sino155",rosewood);crown.Mount(chapel,"Torre155",tile);
   foreach(string name in new[]{"Comercio local","Posto de investigacao"}){
    bool shop=name=="Comercio local";
    var house=GameObject.Find(name).transform;
    var finish=shop?green:cream;
    var rack=new Joinery();var rail=new Joinery();
    foreach(Transform t in house)if(t.name=="Front"||t.name=="Side")Coat(t,finish);
    foreach(int s in new[]{1,-1}){
     float x=s*2.28f;
     rack.Box(new(x,.661f,-4.121f),new(2.35f,.12f,.603f));
     for(int j=0;j<3;j++)rail.Box(new(x+s*(j-1)*1.045f,.33f,-4.114f),new(.127f,.68f,.476f));
     for(int j=0;j<4;j++){
      float z=-2.1f+j*1.36f;
      rail.Box(new(s*4.11f,1.711f,z),new(.14f,1.666f,1.01f));
      for(int k=0;k<7;k++)rack.Box(new(s*4.187f,1.1f+k*.2f,z),new(.116f,.137f,.876f));
     }
     if(shop)for(int i=0;i<10;i++){
      float pos=x+.21f*(i-4);
      rack.Rod(new(pos,.714f,-4.185f),new(pos,.908f+.029f*(i%3),-4.185f),.086f,.116f,8);
      rail.Rod(new(pos,.913f+.029f*(i%3),-4.185f),new(pos,.968f+.029f*(i%3),-4.185f),.121f,.074f);
     }
    }
    if(!shop){
     rail.Box(new(0,3.445f,-3.318f),new(.275f,1.34f,.19f));
     rail.Box(new(0,3.492f,-3.318f),new(1.234f,.272f,.191f));
    }
    rack.Mount(house,shop?"Venda155":"BancoPosto155",shop?ochre:green);
    rail.Mount(house,shop?"Balcao155":"Posto155",shop?rosewood:tile);
   }
  }

  static Mesh GroveLeaf(int kind){
   var vertices=new List<Vector3>();var tex=new List<Vector2>();var tris=new List<int>();
   int leaves=kind==0?12:kind==1?9:kind==2?8:17;
   for(int j=0;j<leaves;j++){
    float angle=j*137.51f;
    var rot=Quaternion.Euler(0,angle,0);
    bool palm=kind==0,fern=kind==1;
    float span=palm?3.3f:fern?1.13f:kind==2?1.57f:.36f;
    float lift=palm?1.37f:fern?.79f:kind==2?2.2f:.79f;
    float sweep=.55f+.45f*Mathf.Abs(Mathf.Sin(j*3.74f));
    Vector3 Curve(float t)=>rot*new Vector3(t*t*.19f*Mathf.Cos(j),lift*(t*(1.9f-sweep*.5f)-t*t*sweep*(palm?2.15f:1.31f)),span*t*sweep);
    for(int k=0;k<=10;k++){
     float t=k*.1f;
     float width=(.05f+Mathf.Sin(t*Mathf.PI))*(palm?.093f:fern?.032f:kind==2?.29f:.049f);
     for(int side=-1;side<=1;side++){
      int q=vertices.Count;
      vertices.Add(Curve(t)+rot*new Vector3(side*width,-Mathf.Abs(side)*width*.58f,0));
      tex.Add(new Vector2(.5f+side*.5f,t));
      if(k>0&&side>-1)tris.AddRange(new[]{q-4,q-1,q,q-4,q,q-3});
     }
    }
    if(palm||fern)for(int k=1;k<=12;k++)foreach(int side in new[]{-1,1}){
     float t=.069f*k;
     float width=(.21f+Mathf.Sin(Mathf.PI*t))*(palm?.53f:.154f);
     int q=vertices.Count;
     var p=Curve(t);
     var tip=p+rot*new Vector3(width*side,-width*(palm?.77f:.28f),width*.57f);
     vertices.Add(p);vertices.Add(Curve(t+.057f));
     vertices.Add(tip+rot*Vector3.forward*(palm?.092f:.032f));vertices.Add(tip);
     tex.Add(new(.51f,t));tex.Add(new(.54f,t+.052f));tex.Add(new(1,t+.11f));tex.Add(new(1,t+.09f));
     tris.AddRange(new[]{q,q+1,q+2,q,q+2,q+3});
    }
   }
   return Save("Ramal155-"+kind,vertices,tex,tris);
  }
  static void Forest(Transform root){
   var rng=new System.Random(155);
   float Next(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
   var shader=Shader.Find("Colares/Folhagem151");
   var surfaces=new Material[4];var models=new Mesh[4];
   Color[] palette={new(.21f,.485f,.22f),new(.356f,.584f,.159f),new(.13f,.355f,.203f),new(.44f,.53f,.198f)};
   for(int i=0;i<4;i++){
    var m=new Material(shader){enableInstancing=true};
    m.SetColor("_BaseColor",palette[i]);
    surfaces[i]=Asset(m,"Mata155-"+i);
    models[i]=GroveLeaf(i);
   }
   var trunk=new Joinery();
   Vector3 Stem(float t)=>new(.4f*t*t,6.3f*t,.65f*t*t);
   for(int k=0;k<8;k++){
    trunk.Rod(Stem(k/8f),Stem((k+1)/8f),.163f-k*.005f,.141f-k*.005f,8);
    trunk.Rod(Stem((k+.92f)/8f),Stem((k+1)/8f),.175f-k*.005f,.168f-k*.005f,8);
   }
   for(int k=0;k<7;k++)trunk.Rod(Stem(.086f),Quaternion.Euler(0,k*51,0)*new Vector3(.82f,-.12f,0),.137f,.046f,6);
   var stemMesh=trunk.Model("Estipe155");
   var buildings=GameObject.Find("Village homes").transform.Cast<Transform>().ToArray();
   var refs=Object.FindObjectsByType<HouseDoor91>();
   bool Ground(float x,float z,out Vector3 p){
    p=Vector3.zero;
    if(!Physics.Raycast(new(x,3,z),Vector3.down,out var hit,3.85f,~0,QueryTriggerInteraction.Ignore)||hit.normal.y<.89f||hit.point.y>.186f||hit.point.y<-.163f)return false;
    p=hit.point;
    foreach(var h in buildings){
     var d=h.InverseTransformPoint(p);
     if(Mathf.Abs(d.x)<3.94f&&d.z<3.43f&&d.z> -5.31f||Doorstep169.Reserved(h,p,1.52f))return false;
    }
    foreach(var door in refs)if((door.transform.position-p).sqrMagnitude<8)return false;
    return true;
   }
   int palms=0,shrubs=0,fallen=0;
   void Fan(int kind,Vector3 p,float scale){
    var plant=Piece(root,"Folhagem de margem",models[kind],surfaces[kind],p,Vector3.one*scale);
    plant.localRotation=Quaternion.Euler(0,Next(0,360),0);
    plant.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   }
   void Grove(float x,float z,bool tall,int count){
    if(!Ground(x,z,out var center))return;
    if(tall){
     float size=Next(.59f,1.36f);
     var tree=Piece(root,"Açaizeiro",stemMesh,rosewood,center-Vector3.up*.03f,Vector3.one*size);
     tree.localRotation=Quaternion.Euler(0,Next(0,360),0);
     var bole=tree.gameObject.AddComponent<CapsuleCollider>();
     bole.center=new(.11f,1.2f,.13f);bole.radius=.166f;bole.height=2.6f;
     Fan(0,tree.TransformPoint(Stem(1)),size);
     palms++;
    }
    for(int i=0;i<count;i++){
     float px=x+Next(-1.93f,1.93f),pz=z+Next(-1.93f,1.93f);
     if(Mathf.Abs(pz)<2.08f||Mathf.Abs(px)<4.85f||Mathf.Abs(pz+32)<2.75f||!Ground(px,pz,out var hit))continue;
     Fan(i%3==0?1:i%3==1?2:3,hit-Vector3.up*.036f,Next(.41f,1.01f));shrubs++;
    }
   }
   for(int s=-1;s<=1;s+=2){
    for(int i=0;i<47;i++){
     float z=Next(3.08f,14.2f)*s;
     Grove(24+i*1.27f,z,i%5==0,7);
    }
    for(int i=0;i<39;i++){
     float z=-76+i*3.36f;
     if(Mathf.Abs(z+32)<3.7f||Mathf.Abs(z)<4.1f)continue;
     Grove(Next(5.97f,8.11f)*s,z,i%4==0,5);
    }
    for(int i=0;i<16;i++){
     float z=101+5.7f*i;
     Grove(Next(22,25)*s,z,i%2==0,6);
    }
    for(int i=0;i<8;i++)Grove(s*Next(6.8f,11),177+Next(-3,9),i%3==0,6);
   }
   for(int i=0;i<30;i++)if(Mathf.Abs(-74+i*4.5f+32)>4)Grove(-50+Next(-1,3),-74+i*4.5f,i%4==1,5);
   for(int i=0;i<11;i++){
    float x=26+i*5.2f,z=(i%2==0?-1:1)*Next(3.12f,6.35f);
    if(!Ground(x,z,out var p))continue;
    var log=Piece(root,"Tronco caído",stemMesh,timber,p+Vector3.up*.097f,Vector3.one*.536f);
    log.localRotation=Quaternion.Euler(0,Next(-15,15),88);
    fallen++;
   }
   Debug.Log($"RC155 palmeiras={palms} touceiras={shrubs} troncos={fallen}");
  }
  static void Waterfront155(Transform root){
   var planks=new Joinery();var ropes=new Joinery();var beams=new Joinery();var shed=new Joinery();
   var landing=GameObject.Find("RC07 Waterfront").transform;
   var pad=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Almofada.asset");
   var grass=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Palha154.asset");
   var fiber=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Indigo154.asset");
   int board=0;
   foreach(Transform part in landing){
    if(part.name=="Deck plank"){
     Coat(part,board++%3==1?rosewood:timber);
     for(int n=0;n<3;n++){
      float z=-33.63f+n*1.1f,off=.036f*Mathf.Sin(part.position.x+n);
      planks.Box(new(part.position.x,.316f+off*.085f,z+.54f),new(.512f,.022f,1.068f));
     }
    }
    if(part.name=="Lantern"){
     var p=part.position;
     beams.Rod(new(p.x,-.61f,p.z),p+Vector3.down*.121f,.089f,.058f);
     beams.Rod(p+Vector3.down*.124f,p+Vector3.down*.105f,.149f);
     beams.Rod(p+Vector3.up*.12f,p+Vector3.up*.222f,.169f,.03f);
    }
    if(part.name=="Railing post")Coat(part,rosewood);
    if(part.name=="Railing")Coat(part,timber);
    if(!part.name.StartsWith("Fishing canoe "))continue;
    int i=int.Parse(part.name.Substring("Fishing canoe ".Length));
    var work=new Joinery();var fittings=new Joinery();
    // Follow the actual RC99 double hull radius and the sheer line on both sides.
    foreach(int side in new[]{-1,1}){
     Vector3 Side(float u,float a)=>new(side*(.681f*Mathf.Cos(a)*Mathf.Pow(Mathf.Max(.025f,Mathf.Cos(u*1.570796f)),.65f)+.006f),
      .24f*Mathf.Pow(Mathf.Abs(u),3)-.42f*Mathf.Sin(a),u*2.7f);
     for(int j=-16;j<16;j++){
      float a=j/16f,b=(j+1)/16f;
      work.Panel(Side(a,0),Side(b,0),Side(b,.29f),Side(a,.29f));
      fittings.Rod(Side(a,.31f),Side(b,.31f),.014f);
     }
    }
    foreach(float z in new[]{-.78f,.75f}){
     for(int side=-1;side<=1;side+=2)fittings.Rod(new(.59f*side,.008f,z),new(.59f*side,.135f,z),.033f,.044f,6);
    }
    var basket=part.Find("Matapi de tala");
    if(basket)Coat(basket,grass);
    var prow=part.Find("Roda de proa");
    if(prow)Coat(prow,rosewood);
    work.Mount(part,"Costado155-"+i,i==0?bluePaint:i==1?tile:green);
    fittings.Mount(part,"Borda155-"+i,cream);
    if(i!=2){
     var hood=new Joinery();
     for(int j=0;j<10;j++){
      Vector3 Canopy(int k,float z){
       float a=k*Mathf.PI/10;
       return new Vector3(.659f*Mathf.Cos(a),.78f+.338f*Mathf.Sin(a),z);
      }
      hood.Panel(Canopy(j,-1.51f),Canopy(j+1,-1.51f),Canopy(j+1,-.41f),Canopy(j,-.41f));
     }
     foreach(int s in new[]{1,-1})foreach(float z in new[]{-1.45f,-.46f})hood.Rod(new(.517f*s,-.13f,z),new(.641f*s,.808f,z),.026f);
     hood.Mount(part,"Tolda155-"+i,i==0?fiber:grass);
    }
   }
   // Covered sorting bench and an open boarding edge at the far end.
   foreach(int side in new[]{-1,1}){
    float z=-32+side*1.556f;
    foreach(float x in new[]{-58.5f,-54.38f}){
     beams.Rod(new(x,-1.3f,z),new(x,2.86f,z),.142f,.106f,8);
     beams.Timber(new(x,2.18f,z),new(x,3.09f,z-side*.8f),.131f,.143f);
     beams.Timber(new(x,2.81f,z),new(x,3.733f,-32),.142f,.151f);
     for(int k=0;k<4;k++)ropes.Rod(new(x,1.3f+.043f*k,z),new(x,1.338f+.043f*k,z),.151f);
    }
    beams.Box(new(-56.44f,2.736f,z),new(4.98f,.17f,.149f));
    shed.Panel(new(-59,3.736f,-32),new(-53.9f,3.736f,-32),new(-53.9f,2.57f,-32+side*2.11f),new(-59,2.57f,-32+side*2.11f),side==1,4,1);
    for(int j=0;j<21;j++){
     float x=-59+j*.255f;
     shed.Rod(new(x,3.736f,-32),new(x,2.57f,-32+side*2.11f),.027f);
    }
    for(int j=0;j<5;j++){
     float x=-59.32f-j*2.36f;
     beams.Rod(new(x,-1,z),new(x,1.35f,z),.106f,.087f);
     if(j==4)continue;
     for(int k=0;k<10;k++){
      Vector3 Sag(int u)=>new(x-u*.236f,1.25f-.29f*Mathf.Sin(u*Mathf.PI*.1f),z);
      ropes.Rod(Sag(k),Sag(k+1),.027f);
     }
    }
   }
   beams.Box(new(-56.42f,3.71f,-32),new(5.25f,.13f,.136f));
   // A net hung parallel to the deck. Leave the rod and NPC route unobstructed.
   for(int k=0;k<=17;k++){
    float x=-58.17f+k*.19f;
    float drop=Mathf.Sin(k*Mathf.PI/17);
    ropes.Rod(new(x,2.61f,-30.505f),new(x,2.05f-.66f*drop,-30.505f),.008f);
    Piece(root,"Flutuador",pad,ochre,new(x,2.05f-.66f*drop,-30.505f),new(.111f,.084f,.082f));
   }
   for(int row=0;row<7;row++)for(int k=0;k<17;k++){
    Vector3 Knot(int t)=>new(-58.17f+t*.19f,2.61f-row*(.56f+.66f*Mathf.Sin(t*Mathf.PI/17))/6,-30.505f);
    ropes.Rod(Knot(k),Knot(k+1),.009f);
   }
   planks.Mount(root,"Passarela155",timber);beams.Mount(root,"Trapiche155",rosewood);
   ropes.Mount(root,"Amarras155",grass);shed.Mount(root,"Barracao155",tin);
  }

  static void Estuary(){
   var horizon=GameObject.Find("Continuous horizon water").GetComponent<MeshFilter>();
   var river=GameObject.Find("River").GetComponent<Renderer>();
   var bounds=horizon.GetComponent<Renderer>().bounds;
   if(bounds.min.x> -138||bounds.max.x< -42||bounds.min.z> -100||bounds.max.z<110)
    throw new InvalidDataException("Cobertura do estuário "+bounds);
   // Use a single continuous surface. Reserve fine triangles for the navigable channel.
   float[] Axis(float min,float lo,float hi,float max,int count){
    var values=new List<float>{min,lo-25,lo-8,lo-3};
    for(int i=0;i<=count;i++)values.Add(Mathf.Lerp(lo,hi,i/(float)count));
    values.AddRange(new[]{hi+3,hi+8,hi+25,max});return values.ToArray();
   }
   var xs=Axis(bounds.min.x,-138,-43,bounds.max.x,116);
   var zs=Axis(bounds.min.z,-99,106,bounds.max.z,226);
   var points=new List<Vector3>();var tex=new List<Vector2>();var tris=new List<int>();
   for(int j=0;j<zs.Length;j++)for(int i=0;i<xs.Length;i++){
    int k=points.Count;
    points.Add(horizon.transform.InverseTransformPoint(new(xs[i],-.213f,zs[j])));
    tex.Add(new(xs[i]*.5f,zs[j]*.5f));
    if(i>0&&j>0)tris.AddRange(new[]{k-xs.Length-1,k-1,k,k-xs.Length-1,k,k-xs.Length});
   }
   horizon.sharedMesh=Save("Estuario155",points,tex,tris);
   horizon.GetComponent<Renderer>().sharedMaterial=river.sharedMaterial;
   river.enabled=false;
  }
  static void Cast155(){
   var cast=Object.FindObjectsByType<VillageResident10>();
   var tuft=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Mecha.asset");
   foreach(var person in cast){
    var spine=person.transform.Find("Spine");var head=spine.Find("Head joint");
    int id=Objectives1201.ResidentIndex(person.residentName);
    var face=head.Find("Face");var hair=Mat(head.Find("Hair"));
    bool blouse=id%2==1;
    float jaw=new[]{.371f,.36f,.395f,.32f,.391f,.34f}[id];
    float cheek=new[]{.478f,.507f,.469f,.459f,.488f,.515f}[id];
    var profile=Loft("Perfil155-"+id,16,new(-.454f,.149f,.183f,.125f),new(-.391f,jaw*.76f,.316f,.103f),
     new(-.284f,jaw,.401f,.056f),new(-.177f,cheek*.902f,.437f,.023f),new(-.063f,cheek,.475f,.004f),
     new(.075f,.475f,.474f,-.004f),new(.162f,.481f,.484f,-.006f),new(.31f,.462f,.471f,-.013f),
     new(.43f,.335f,.376f,0),new(.498f,.11f,.13f,0));
    Replace(face,profile);
    var shirt=spine.Find("Shirt");
    var coat=Loft("Camisa155-"+id,14,new(-.499f,.438f,.499f,0),new(-.454f,.468f,.503f,0),
     new(-.396f,.422f,.437f,0),new(-.329f,.456f,.488f,.016f),new(-.287f,.433f,.471f,0),
     new(-.097f,blouse?.388f:.446f,id==0?.527f:.454f,.019f),new(.174f,.453f,.509f,.021f),
     new(.313f,.478f,.471f,0),new(.391f,.471f,.396f,0),new(.452f,.342f,.344f,-.02f),new(.49f,.192f,.31f,0));
    Replace(shirt,coat);
    foreach(int s in new[]{-1,1}){
     if(id==0||id==2){
      for(int k=0;k<5;k++)Piece(head,"Barba aparada",tuft,hair,
       new(s*(.013f+k*.017f),-.115f+k*k*.00231f,.075f-k*k*.0024f),
       new(.043f,(id==0?.067f:.035f)+.008f*Mathf.Cos(k),.043f)).localRotation=Quaternion.Euler(-23,11*s*k,13*s);
     }
     if(blouse){
      int count=id==3?7:4;
      for(int i=0;i<count;i++){
       var p=id==3?new Vector3(s*(.106f+.007f*Mathf.Cos(i*3)),.042f-i*.04f,.032f+i*.008f):
        new Vector3(s*(.084f+i*.008f),.11f-i*.029f,.067f-i*.022f);
       float w=id==3?.058f-.002f*i:.068f;
       Piece(head,"Madeixa",tuft,hair,p,new(w,w*1.4f,w)).localRotation=Quaternion.Euler(-11,23,i%2==0?-23:23);
      }
     }
     if(id==0||id==4||id==5){
      string label="Colete155-"+id+"-"+s;
      Piece(spine,label,Waistcoat(shirt,s,label),id==0?green:id==4?rosewood:bluePaint,Vector3.zero,Vector3.one);
     }
    }
   }
   if(cast.Length!=6)throw new InvalidDataException("Elenco incompleto");
  }

  // Follow the shirt rings through the waist and shoulders instead of intersecting the chest.
  static Mesh Waistcoat(Transform shirt,int sign,string label){
   var panels=new Joinery();
   var points=shirt.GetComponent<MeshFilter>().sharedMesh.vertices;
   Vector3 Fit(int row,int n){
    var v=points[row*15+n];
    v.x*=sign*1.072f;v.z*=1.084f;
    return shirt.localPosition+shirt.localRotation*Vector3.Scale(shirt.localScale,v);
   }
   for(int j=1;j<10;j++){
    int end=j>6?2:6;
    for(int k=1;k<end;k++)
     panels.Panel(Fit(j,k),Fit(j,k+1),Fit(j+1,k+1),Fit(j+1,k),sign<0,.28f,.29f);
   }
   return panels.Model(label);
  }

  static void Understory(Transform root){
   var rng=new System.Random(1977155);
   float N(float min,float max)=>Mathf.Lerp(min,max,(float)rng.NextDouble());
   var m=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Mata155-2.asset");
   var plant=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Ramal155-2.asset");
   int groups=0;
   // Render by short trail segments so frustum culling works around each bend.
   void Fringe(Vector3 start,Vector3 delta,float radius){
    int runs=Mathf.CeilToInt(delta.magnitude/12);
    Vector3 side=Vector3.Cross(Vector3.up,delta.normalized);
    for(int tileIndex=0;tileIndex<runs;tileIndex++){
     var blades=new Joinery();
     for(int k=0;k<322;k++){
      float t=(N(0,1)+tileIndex)/runs;
      float dist=radius+.26f+Mathf.Pow(N(0,1),1.4f)*14;
      var pos=start+t*delta+side*(k%2==0?dist:-dist);
      if(!Physics.Raycast(pos+Vector3.up*3,Vector3.down,out var hit,3.4f,~0,QueryTriggerInteraction.Ignore)
        ||hit.point.y>.15f||hit.point.y<-.16f||hit.normal.y<.96f)continue;
      var p=hit.point-Vector3.up*.024f;
      if(k%17==0&&dist>radius+1.45f){
       var clump=Piece(root,"Pacova",plant,m,p,Vector3.one*N(.67f,1.76f));
       clump.localRotation=Quaternion.Euler(0,N(0,360),0);
       clump.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
      }
      float length=N(.21f,dist<radius+1?.41f:.89f);
      for(int i=0;i<7;i++){
       var rot=Quaternion.Euler(0,i*137.5f+k*47,0);
       var rib=rot*Vector3.forward*length;
       var wide=rot*Vector3.right*length*.072f;
       var mid=p+rib*.39f+Vector3.up*length*N(.44f,.82f);
       var tip=mid+rib*N(.24f,.56f)+Vector3.up*N(-.09f,.16f);
       blades.Panel(p,mid-wide,tip,mid+wide);
      }
      groups++;
     }
     if(blades.Count==0)continue;
     var cluster=blades.Mount(root,"SubBosque155-"+groups,m);
     cluster.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
   }
   Fringe(new(27,0,0),new(118,0,0),1.53f);
   var loam=Grain("Humus155",new(.413f,.359f,.206f),new(.137f,.103f,.069f),3);
   var trails=Object.FindObjectsByType<MeshFilter>().Where(f=>f.name=="East trail"||f.name=="Trail")
    .OrderBy(f=>f.transform.position.x).ToArray();
   foreach(var f in trails){
    var t=f.transform;bool east=t.name=="East trail";
    var size=t.lossyScale;
    Vector3 axis=(east?t.right:t.forward)*(east?size.x:size.z);
    var start=t.position-axis*.5f;
    if(!east)Fringe(start,axis,1.31f);
    var right=Vector3.Cross(Vector3.up,axis.normalized);
    var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
    int steps=Mathf.CeilToInt(axis.magnitude*2);
    for(int i=0;i<=steps;i++){
     float along=i/(float)steps;
     var a=start+axis*along+Vector3.up*(size.y*.5f);
     float bend=Mathf.Sin(a.x*.63f+a.z*.45f)*.29f*Mathf.Sin(Mathf.PI*along);
     foreach(int s in new[]{-1,1}){
      Vector3 p=a+right*(bend+s*(east?1.29f:1.1f)*N(.82f,1.19f));
      v.Add(t.InverseTransformPoint(p));uv.Add(new(p.x*.51f,p.z*.51f));
     }
     int j=2*i;
     if(i>0)tri.AddRange(new[]{j-2,j,j-1,j-1,j,j+1});
    }
    Replace(t,Save("Picada155-"+Mathf.RoundToInt(t.position.x),v,uv,tri),loam);
   }
   Debug.Log($"RC155 sub-bosque={groups} trechos de trilha={trails.Length}");
  }

  public static void Details155(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(GameObject.Find("Sub-bosque 155"))throw new InvalidDataException("Acabamento já aplicado");
   Finishes();
   Understory(new GameObject("Sub-bosque 155").transform);
   foreach(var actor in Object.FindObjectsByType<VillageResident10>()){
    var spine=actor.transform.Find("Spine");
    foreach(Transform part in spine)if(part.name.StartsWith("Colete155-"))
     Replace(part,Waistcoat(spine.Find("Shirt"),part.name.EndsWith("--1")?-1:1,part.name));
   }
   int boards=0;
   foreach(Transform boat in GameObject.Find("RC07 Waterfront").transform){
    if(!boat.name.StartsWith("Fishing canoe "))continue;
    foreach(Transform board in boat.Find("RC91 Boat details")){
     if(board.name!="Floor plank")continue;
     // Narrow the plank at the outside corner and raise both ends with the keel.
     var size=board.localScale;var p=board.localPosition;
     float u=(Mathf.Abs(p.z)+size.z*.5f)/2.7f;
     float rise=.24f*u*u*u;
     p.y=-.249f+rise*.93f;
     float depth=(rise-p.y+size.y*.5f)/.365f;
     size.x=1.235f*Mathf.Pow(Mathf.Cos(u*1.570796f),.65f)*Mathf.Sqrt(1-depth*depth);
     board.localPosition=p;board.localScale=size;
     boards++;
    }
   }
   if(boards!=33)throw new InvalidDataException("Pisos das canoas "+boards);
   Debug.Log($"RC155 tábuas no casco={boards}");
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }

  public static void Lanes155(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   Finishes();
   var street=GameObject.Find("Main street").transform;
   var tracks=GameObject.Find("Mud tracks").transform;
   // Retain the original solid walking surface. Only the visual verge meanders.
   float Bend(float z)=>.53f*Mathf.Sin(z*.145f)+.34f*Mathf.Sin(z*.31f);
   void Ribbon(Transform part,float start,float end,bool ruts){
    var v=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
    foreach(float lane in ruts?new[]{-.935f,.935f}:new[]{0f}){
     for(float z=start;z<=end;z+=.5f){
      int k=v.Count;
      float variation=Mathf.PerlinNoise(z*.29f+58,12+lane);
      float half=ruts?.046f+variation*variation*.63f:2.95f+variation*.67f;
      foreach(float side in new[]{-1f,1f}){
       float x=Bend(z)+lane+side*half+.079f*Mathf.Sin(2.52f*z+lane);
       var w=new Vector3(x,ruts?.085f:.066f,z);
       v.Add(part.InverseTransformPoint(w));uv.Add(new(x*.41f,z*.41f));
      }
      if(z>start)tris.AddRange(new[]{k-2,k,k-1,k-1,k,k+1});
     }
    }
    Replace(part,Save(ruts?"Sulco155":"Estrada155",v,uv,tris),ruts?
     Grain("Argila155",new(.379f,.299f,.157f),new(.178f,.13f,.084f),3):earth);
   }
   Ribbon(street,-75,75,false);Ribbon(tracks,-73,73,true);
   foreach(Transform home in GameObject.Find("Village homes").transform){
    var inside=home.Find("RC06 Interior");if(inside)Interior98.Align(inside);
   }
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }

  public static void Grove155(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(GameObject.Find("Mata e rio 155"))throw new InvalidDataException("Paisagismo já aplicado");
   Finishes();
   var root=new GameObject("Mata e rio 155").transform;
   Forest(root);Waterfront155(root);Estuary();Cast155();
   int count=0;
   foreach(Transform h in GameObject.Find("Village homes").transform){
    var inside=h.Find("RC06 Interior");if(!inside)continue;
    Interior98.Align(inside);
    var tv=inside.Find("RC98 Period details/Vintage CRT television");
    var couch=inside.Find("RC83 Period interiors/Upholstered bench");
    if(!tv||!couch)continue;
    var view=(tv.position-couch.position).normalized;
    if(Vector3.Dot(tv.forward,view)<.999f||Vector3.Dot(-couch.forward,view)<.999f)
     throw new InvalidDataException("Orientação da sala "+h.name);
    count++;
   }
   Debug.Log($"RC155 pares CRT/sofá frente a frente={count}");
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
  public static void Homes155(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(GameObject.Find("Campanario155"))throw new InvalidDataException("Casas já reconstruídas");
   Finishes();
   var turned=Loft("PeMesa155",9,new(0,.51f,.51f,0),new(.09f,.52f,.52f,0),new(.17f,.354f,.354f,0),
    new(.61f,.409f,.409f,0),new(.69f,.54f,.54f,0),new(.77f,.391f,.391f,0),new(1,.51f,.51f,0));
   var glass=Loft("Chamine155",10,new(-.16f,.125f,.125f,0),new(-.09f,.142f,.142f,0),new(.065f,.12f,.12f,0),
    new(.1f,.074f,.074f,0),new(.21f,.062f,.062f,0));
   var enamel=Loft("Pote155",10,new(0,.08f,.08f,0),new(.026f,.102f,.102f,0),new(.157f,.103f,.103f,0),new(.184f,.084f,.084f,0),
    new(.199f,.119f,.119f,0),new(.221f,.107f,.107f,0),new(.239f,.025f,.025f,0),new(.257f,.027f,.027f,0));
   var rounded=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Vivo.asset");
   var pad=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Almofada.asset");
   var inv=Object.FindAnyObjectByType<Investigation11>();
   var clues=Enumerable.Range(0,inv.Length).Select(inv.Item).Concat(Object.FindAnyObjectByType<OptionalArchive68>().documents).ToArray();
   var houses=GameObject.Find("Village homes").transform.Cast<Transform>().Where(t=>t.Find("RC06 Interior")).OrderBy(t=>int.Parse(t.name.Substring(5))).ToArray();
   int i=0;
   foreach(var house in houses){
    Setback(house,int.Parse(house.name.Substring(5)),clues);Physics.SyncTransforms();
    Lot(house,i);Yard(house,i);Rooms(house.Find("RC06 Interior"),i,rounded,pad,glass,turned,enamel);
    i++;
   }
   Institutions();
   Debug.Log($"RC155 casas {i}, campanário, comércio e posto");
   AssetDatabase.SaveAssets();
   if(i!=13||!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
 }
}
