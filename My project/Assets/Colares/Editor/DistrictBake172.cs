using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

namespace Colares.EditorTools {
 public static partial class Village151 {
  public static void Bake172(){
   const string path="Assets/Resources/Colares/Distrito172.asset";
   if(File.Exists(path))throw new IOException(path+" já existe");
   var village=ScriptableObject.CreateInstance<District172>();village.name="Distrito172";
   AssetDatabase.CreateAsset(village,path);
   Mesh Store(Mesh model){AssetDatabase.AddObjectToAsset(model,village);return model;}
   village.detailMaterial=Resources.Load<Parish171>("Colares/Ramal171").joinery;
   village.lots=new District172.Group[7];
   var garden=new CastMesh();
   for(int k=0;k<7;k++){
    var o=Radial171(k*2.4f)*(.67f+.12f*Mathf.Sin(k*19));
    for(int i=0;i<9;i++){
     Color dye=C158(new[]{"#6A8935","#415D2B","#618541","#849C41"}[(i+k)%4]);
     var a=Radial171(i*2.397f+k);var b=Radial171(i*2.397f+k+1.57f);
     Vector3 Leaf(float t)=>o+a*t*(.42f+.13f*Mathf.Sin(i))+Vector3.up*(t*.57f+.31f*Mathf.Sin(t*3.07f));
     for(int j=0;j<4;j++){
      float u=j*.25f,v=u+.25f;
      var p=b*(.105f*Mathf.Sin(3.14f*u));var q=b*(.105f*Mathf.Sin(3.14f*v));
      garden.Quad(dye,Leaf(u),Leaf(u)+p,Leaf(v)+q,Leaf(v));
      garden.Quad(Shade171(dye,.73f),Leaf(u),Leaf(u)-p,Leaf(v)-q,Leaf(v));
     }
    }
    var stalk=o+Vector3.up*(1.09f+.133f*Mathf.Sin(k*11));
    garden.Rod(C158("#536922"),o,stalk,.022f,.009f,4);
    for(int j=0;j<6;j++){
     var bud=stalk-Vector3.up*(j*.054f);
     garden.Rod(j%2==0?C158("#B53E21"):C158("#D77921"),bud,bud+new Vector3(.151f*(j%2==0?1:-1),.131f,.064f),.06f,.006f,5);
    }
   }
   village.leaves=Store(Painted171(garden,"Helicônias"));
   for(int id=0;id<7;id++){
    var parts=new Dictionary<string,Joinery>();
    Joinery Boards(string name){
     if(!parts.TryGetValue(name,out var panel))parts.Add(name,panel=new Joinery());return panel;
    }
    var oak=Boards("Cedro155");var dark=Boards("Ipe155");var chalk=Boards("Cal155");
    var rope=Boards("Sisal156");
    var coat=Boards(new[]{"Verde155","Cal155","Anil155","Acafrao155","Anil155","Verde155","Cal155"}[id]);
    var border=Boards(new[]{"Acafrao155","Anil155","Acafrao155","Verde155","Cal155","Acafrao155","Anil155"}[id]);
    bool tiles=id==1||id==3||id==5;
    var roofing=Boards(tiles?"Telha155":"Zinco155");
    var ink=new CastMesh();
    int[] sides={-1,1};
    Vector3 up=Vector3.up,aft=Vector3.forward;
    var black=C158("#29271D");var straw=C158("#B1854A");var iron=C158("#4F544D");var linen=C158("#C5B591");
    void Lines(Vector3 a,Vector3 b,Color dye){
     Vector3 Cloth(float u)=>Vector3.Lerp(a,b,u)-up*(.138f*Mathf.Sin(3.14159f*u));
     for(int i=0;i<10;i++)ink.Rod(straw,Cloth(i*.1f),Cloth((i+1)*.1f),.013f,.013f,4);
     for(int j=0;j<3;j++){
      var shade=Color.Lerp(dye,linen,j*.36f);
      Vector3 Panel(int i,float t)=>Cloth(.075f+j*.29f+i*.036f)-up*t*(.561f+.099f*j)
       +aft*(.037f*Mathf.Sin(2*i+j)-t*.137f);
      for(int i=0;i<6;i++)ink.Quad(Shade171(shade,.82f+.12f*(i%2)),Panel(i,0),Panel(i+1,0),Panel(i+1,1),Panel(i,1));
     }
    }
    void Basket(Vector3 foot,float r){
     for(int k=0;k<12;k++){
      var v=Radial171(k*.5235988f);
      ink.Rod(straw,foot+v*(r*.68f),foot+up*(1.38f*r)+v*r,.019f,.013f,4);
     }
     ink.Rod(Shade171(straw,.68f),foot,foot+up*r*1.31f,.69f*r,.96f*r,12);
     for(int j=0;j<4;j++)ink.Rod(straw,foot+up*r*j*.45f,foot+up*r*(j*.45f+.086f),r*(.763f+j*.099f),-1,12);
     ink.Rod(black,foot+up*r*1.438f,foot+up*r*1.443f,r*.93f,-1,12);
    }
    void Cross(Vector3 at,float h){
     chalk.Box(at,new(.091f,h,.116f));
     chalk.Box(at+up*h*.204f,new(.6f*h,.081f,.126f));
    }
    if(id<3){
     // The original archive tables, door width and floor stay at their original datums.
     float low=id==1?3.29f:3.145f,peak=id==1?5.38f:id==2?4.27f:4.82f;
     Roof155(roofing,dark,3.51f,4.199f,low,peak,id==0?2.2f:0,tiles);
     foreach(int side in sides){
      // Side shutters are inset between the planks.
      for(int i=0;i<33;i++){
       float z=(i-16)*.213f;
       if(Mathf.Abs(i-15)<4){
        oak.Box(new(side*3,.637f,z),new(.129f,.87f,.212f));
        oak.Box(new(side*3,(2.34f+low)*.5f,z),new(.129f,low-2.08f,.212f));
       }else (i%6==1?dark:oak).Box(new(side*3,(low+.404f)*.5f,z),new(.129f,low-.068f,.212f));
      }
      for(int i=0;i<8;i++)coat.Box(new(side*3,1.169f+i*.153f,-.211f),new(.115f,.138f,1.488f));
      foreach(float y in new[]{1.05f,2.365f})border.Box(new(3*side,y,-.21f),new(.196f,.121f,1.747f));
      foreach(float z in new[]{-.982f,.56f})dark.Box(new(3*side,1.71f,z),new(.185f,1.314f,.109f));
      dark.Box(new(3*side,low-.05f,0),new(.19f,.174f,7.9f));
      foreach(int end in sides){
       dark.Box(new(3*side,1.649f,3.5f*end),new(.243f,3.287f,.249f));
       border.Box(new(3*side,1.649f,3.627f*end),new(.213f,3.298f,.056f));
      }
      // Closed gables, including the return of the hipped roof.
      for(int k=-15;k<15;k++){
       float x=(k+.5f)*.2f;
       float top=low+(peak-low)*Mathf.Min(id==0?.33f:1,1-Mathf.Abs(x)/3.51f);
       float y=side==-1&&Mathf.Abs(x)<.901f?2.472f:.199f;
       if(side<0&&Mathf.Abs(x)>1.337f&&Mathf.Abs(x)<2.53f){
        coat.Box(new(x,.611f,-3.5f),new(.2f,.832f,.114f));y=2.28f;
       }
       (k%7==2&&id!=1?oak:coat).Box(new(x,(top+y)*.5f,3.5f*side),new(.2f,top-y+.023f,.128f));
      }
      dark.Box(new(0,low-.046f,3.5f*side),new(6.29f,.158f,.235f));
      if(id!=0)border.Timber(new(0,peak,-4.271f),new(side*3.536f,low,-4.271f),.153f,.177f);
      float mid=side*1.9f;
      foreach(int sign in sides){
       float x=mid+sign*.544f;
       dark.Box(new(x,1.642f,-3.502f),new(.126f,1.39f,.198f));
       border.Box(new(mid,1.654f+.631f*sign,-3.516f),new(1.338f,.143f,.194f));
      }
      if(id==2){
       oak.Box(new(mid,1.507f,-3.5f),new(1.104f,.897f,.102f));
       for(int j=-2;j<=2;j++)dark.Box(new(mid+j*.22f,2.099f,-3.5f),new(.024f,.362f,.071f));
      }else for(int j=0;j<7;j++){
       if(id==0&&(j+side)%5==0)continue;
       (id==0?dark:border).Box(new(mid,1.151f+j*.164f,-3.52f),new(1.065f,.113f,.082f),id==0?2.6f*Mathf.Sin(j):0);
      }
      dark.Box(new(.934f*side,1.365f,-3.545f),new(.138f,2.394f,.23f));
      oak.Box(new(.93f*side,1.401f,-3.665f),new(.094f,2.47f,.062f));
      // Hinges remain on the abandoned jambs, where the missing door was lifted out.
      foreach(float y in new[]{.59f,2.082f})ink.Box(iron,new(.958f*side,y,-3.702f),new(.157f,.073f,.053f));
      for(int k=0;k<2;k++){
       var y=new Vector3(.93f*side,.209f,k==0?-3.91f:-4.211f);
       oak.Box(y,new(.12f,.107f,.303f));
      }
     }
     border.Box(new(0,2.508f,-3.59f),new(2.223f,.18f,.239f));
     for(int k=-2;k<=2;k++){
      dark.Box(new(0,low-.109f,k*1.597f),new(6.1f,.123f,.118f));
      if(k==0||id!=0)foreach(int side in sides)
       oak.Timber(new(0,peak-.09f,k*1.597f),new(3*side,low,k*1.597f),.107f,.127f);
     }
     if(id==0){
      // Sagging woven bed, wash line with two bleached sheets and the remaining shutter.
      oak.Box(new(-1.8f,.628f,1.6f),new(1,.135f,2));
      foreach(int s in sides)foreach(int t in sides)
       dark.Box(new(-1.8f+s*.429f,.531f,1.6f+t*.894f),new(.11f,.61f,.12f));
      for(int j=-8;j<=8;j++)rope.Rod(new(-2.26f,.735f,1.6f+j*.11f),new(-1.34f,.735f,1.6f+j*.11f),.048f);
      ink.Ball(linen,new(-1.81f,.818f,2.178f),new(.71f,.19f,.411f),7,4);
      Basket(new(-2.41f,.24f,-1.34f),.271f);
      Basket(new(-1.815f,.24f,-1.63f),.188f);
      foreach(int s in sides)dark.Box(new(3.79f+s*1.38f,.96f,-4.66f),new(.095f,2.32f,.117f));
      Lines(new(2.41f,2,-4.66f),new(5.17f,2,-4.66f),C158("#884130"));
      var flap=Boards("Verde155");
      for(int j=0;j<8;j++)flap.Box(new(-1.913f,1.174f+.141f*j,-3.666f),new(1.079f,.128f,.07f),-6);
     }else if(id==1){
      // Whitewashed mission chapel. Open bellcote with a turned bronze bell.
      foreach(int s in sides){
       dark.Box(new(s*.481f,5.586f,-3.42f),new(.131f,1.46f,.306f));
       roofing.Timber(new(0,6.607f,-3.42f),new(s*.745f,6.195f,-3.42f),.142f,.973f);
       border.Box(new(s*.481f,6.157f,-3.42f),new(.219f,.142f,.41f));
      }
      dark.Box(new(0,6.172f,-3.42f),new(1.32f,.193f,.438f));
      Cross(new(0,6.95f,-3.45f),.964f);Cross(new(0,2.102f,3.376f),1.669f);
      var brass=C158("#B38A43");
      ink.Rod(brass,new(0,5.54f,-3.46f),new(0,6.139f,-3.46f),.141f,.099f,9);
      ink.Rod(brass,new(0,5.48f,-3.46f),new(0,5.69f,-3.46f),.258f,.122f,10);
      ink.Ball(black,new(0,5.412f,-3.46f),new(.092f,.156f,.092f));
      for(int j=0;j<3;j++)foreach(int s in sides){
       var p=new Vector3(s*1.65f,.641f,-1.5f+j*1.25f);
       oak.Box(p,new(1.81f,.109f,.461f));dark.Box(p+new Vector3(0,.311f,-.204f),new(1.8f,.224f,.066f));
       foreach(int k in sides)dark.Box(p+new Vector3(k*.73f,-.077f,-.139f),new(.081f,.724f,.118f));
      }
      for(int j=-3;j<=3;j++)if(j!=0){
       var p=new Vector3(j*.19f,1.101f,2.788f);
       ink.Rod(linen,p,p+up*(.156f+.023f*j),.035f,-1,6);
      }
     }else{
      // The observation shelter is a manual station, with a mast, wire and optical stand.
      dark.Rod(new(-2.815f,-.087f,-3.795f),new(-2.815f,7.09f,-3.795f),.084f,.045f);
      for(int j=0;j<4;j++){
       float y=5.76f+j*.354f;
       ink.Rod(iron,new(-3.58f,y,-3.789f),new(-2.07f,y,-3.789f),.019f);
      }
      Cord(rope,new(-2.815f,6.89f,-3.794f),new(2.87f,3.18f,-3.61f),.63f,.016f);
      oak.Box(new(-2,.55f,2.5f),new(.85f,.613f,.7f));
      foreach(int s in sides)ink.Box(black,new(-2+.303f*s,.56f,2.5f),new(.064f,.642f,.713f));
      var p=new Vector3(2.13f,1.416f,-1.32f);
      for(int j=0;j<3;j++)dark.Rod(p,p+Radial171(j*2.094f)*.497f-up*1.176f,.036f,.028f);
      ink.Rod(iron,p+aft*.37f,p-aft*.646f,.061f,.134f,9);
      ink.Rod(black,p-aft*.649f,p-aft*.68f,.107f,-1,9);
      var canvas=Boards("Linho156-3");
      canvas.Panel(new(-3.117f,2.93f,-3.539f),new(3.117f,2.93f,-3.539f),new(3.117f,2.5f,-5.593f),new(-3.117f,2.5f,-5.593f),false,4,2);
      foreach(int s in sides)oak.Rod(new(2.78f*s,-.13f,-5.387f),new(2.78f*s,2.594f,-5.387f),.064f);
     }
    }else{
     // Keep the furnished RC148 interiors. Close the open ridge and vary the family frontage.
     float y=id%2==0?4.434f:4.842f;
     Roof155(roofing,dark,3.552f,3.676f,3.214f,y,id==4?1.38f:0,tiles);
     foreach(int s in sides){
      for(int j=-13;j<13;j++){
       float x=(j+.5f)*3/13;
       float top=3.214f+(y-3.214f)*Mathf.Min(id==4?.49f:1,1-Mathf.Abs(x)/3.552f);
       coat.Box(new(x,(top+3.031f)*.5f,3.092f*s),new(.231f,top-2.993f,.047f));
      }
      border.Box(new(0,3.117f,s*3.123f),new(6.212f,.14f,.162f));
      border.Box(new(s*2.507f,1.596f,-4.536f),new(.197f,.212f,.207f));
      border.Timber(new(s*2.523f,2.279f,-4.564f),new(s*1.96f,2.762f,-4.564f),.094f,.123f);
      if(id!=4)border.Timber(new(0,y,-3.76f),new(s*3.552f,3.214f,-3.76f),.161f,.114f);
     }
     // One small domestic activity per entrance, outside the central door arc.
     if(id==3||id==6){
      dark.Rod(new(3.89f,-.14f,-1.758f),new(3.89f,2,-1.758f),.044f);
      dark.Rod(new(3.89f,-.17f,1.75f),new(3.89f,2,1.75f),.044f);
      Lines(new(3.89f,1.94f,-1.758f),new(3.89f,1.94f,1.75f),id==3?C158("#B54732"):C158("#336563"));
     }else{
      for(int k=0;k<3;k++){
       var basePt=new Vector3(-2.22f+k*.38f,.246f,-3.676f);
       Basket(basePt,.154f+.017f*k);
      }
     }
     for(int k=0;k<5;k++){
      var peg=new Vector3(-1.411f+k*.251f,2.181f,2.857f);
      ink.Rod(straw,peg+aft*.081f,peg-aft*.087f,.023f);
      ink.Rod(k%2==1?iron:straw,peg-aft*.096f,peg-up*(.325f+.038f*k)-aft*.096f,.023f);
      ink.Ball(k%2==1?black:linen,peg-up*(.355f+.038f*k)-aft*.096f,new(.121f,.168f,.041f),6,4);
     }
    }
    var joins=new List<CombineInstance>();var finishes=new List<Material>();
    foreach(var pair in parts){
     if(pair.Value.Count==0)continue;
     var mat=Finish156(pair.Key);if(!mat)throw new InvalidDataException(pair.Key);
     joins.Add(new CombineInstance{mesh=pair.Value.LocalMesh(pair.Key),transform=Matrix4x4.identity});finishes.Add(mat);
    }
    var mesh=new Mesh{name="Lote "+id};
    mesh.CombineMeshes(joins.ToArray(),false,false);
    foreach(var item in joins)Object.DestroyImmediate(item.mesh);
    village.lots[id]=new District172.Group{boards=Store(mesh),detail=Store(Painted171(ink,"Pertences "+id)),finishes=finishes.ToArray()};
   }
   EditorUtility.SetDirty(village);AssetDatabase.SaveAssets();
   AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
   Debug.Log("RC172 marcenaria salva");
  }
 }
}
