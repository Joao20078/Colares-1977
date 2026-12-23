using UnityEngine;
using UnityEditor;
using System.IO;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Only export this collection. No changes to existing models, GUIDs or scenes.
  public static void Bake175(){
   const string path="Assets/Resources/Colares/Memorias175.asset";
   if(File.Exists(path))throw new IOException("Coleção de retratos já existe.");
   var set=ScriptableObject.CreateInstance<Keepsakes175>();
   AssetDatabase.CreateAsset(set,path);
   T Keep<T>(T o) where T:Object{AssetDatabase.AddObjectToAsset(o,set);return o;}
   set.stain=Keep(new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Colares/Portrait158.shader")){
    name="Cedro, algodão e latão",enableInstancing=true});
   var m=new CastMesh();
   Mesh Take(string title){
    var mesh=new Mesh{name=title};
    m.WriteMesh(mesh);m=new CastMesh();return Keep(mesh);
   }
   var wood=C158("#663A21");var dark=C158("#321F1C");var brass=C158("#C58942");
   var straw=C158("#BC8246");var cream=C158("#E4C694");var ink=C158("#251E21");
   var X=Vector3.right;var Y=Vector3.up;var Z=Vector3.forward;
   void Ring(Color c,Vector3 p,Vector3 u,Vector3 v,float r,int n=12){
    Vector3 Pos(int j)=>p+Mathf.Cos(j*6.283185f/n)*u+Mathf.Sin(j*6.283185f/n)*v;
    for(int j=0;j<n;j++)m.Rod(c,Pos(j),Pos(j+1),r,-1,5);
   }
   // Frame, stepped moulding, brass nails, hanging wire and the paper lip.
   m.Box(wood,new(-.014f,0,0),new(.081f,.78f,1.032f));
   m.Box(cream,new(.03f,0,0),new(.018f,.69f,.928f));
   for(int s=-1;s<=1;s+=2){
    m.Box(dark,new(.035f,s*.358f,0),new(.052f,.071f,1.029f));
    m.Box(dark,new(.035f,0,s*.481f),new(.052f,.651f,.069f));
    m.Box(brass,new(.052f,s*.325f,0),new(.014f,.011f,.901f));
    m.Box(brass,new(.052f,0,s*.446f),new(.014f,.65f,.011f));
    m.Rod(ink,new(-.036f,.38f,.25f*s),new(-.037f,.54f,0),.0045f);
    for(int j=-1;j<=1;j+=2)m.Ball(brass,new(.063f,s*.359f,.485f*j),Vector3.one*.018f);
   }
   m.Rod(brass,new(-.081f,.54f,0),new(-.028f,.54f,0),.011f);
   set.frame=Take("Porta-retrato de cedro");
   var image=new Mesh{name="Prova em sépia"};
   image.vertices=new Vector3[]{new(.042f,-.28f,.401f),new(.042f,-.28f,-.401f),new(.042f,.28f,-.401f),new(.042f,.28f,.401f)};
   image.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};
   image.triangles=new[]{0,1,2,0,2,3};image.RecalculateNormals();
   set.photo=Keep(image);
   set.paper=new Material[14];set.rooms=new Mesh[14];
   string[] names={"A mala do repórter","Ponto de cruz","Rede do amanhecer","Café coado","", "Casa da peneira",
    "Boias do trapiche","Fita da costureira","Mudança","Vestido de domingo","Última torra","Casa fechada","Pescaria interrompida","Farinha na mesa"};
   string[] dyes={"#6C786A","#B75039","#327478","#A97335","#805445","#6E4533","#43617B","#924244","#80775D","#43705A","#99432D","#59453B","#295658","#C08742"};
   for(int i=0;i<14;i++){
    if(i==4)continue;
    var paper=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=names[i],enableInstancing=true};
    paper.SetTexture("_BaseMap",Keep(Print175(i)));paper.SetFloat("_Smoothness",.04f);
    set.paper[i]=Keep(paper);
    Color dye=C158(dyes[i]);
    bool worn=i==8||i==11;
    // The mosquito canopy is gathered at either end of the bed. No panel crosses
    // the aisle, the divider, the reading station or the centre of the photograph.
    float end=i%2==0?2.26f:.38f;
    float opposite=i%2==0?.38f:2.26f;
    foreach(float side in new[]{.38f,2.26f}){
     m.Rod(wood,new(-3.13f,2.264f,side),new(-1.84f,2.264f,side),.023f);
     m.Rod(straw,new(-1.91f,2.264f,side),new(-1.91f,2.58f,side),.01f);
    }
    for(int k=0;k<16;k++){
     Vector3 Net(int n,float t)=>new(-3.09f+n*.075f,2.267f-.124f*Mathf.Sin(Mathf.PI*t)+.019f*(n%2),
      Mathf.Lerp(.38f,2.26f,t));
     for(int j=0;j<8;j++){
      float a=j*.125f,b=a+.125f;
      m.Quad(k%5==0?cream:dye,Net(k,a),Net(k+1,a),Net(k+1,b),Net(k,b));
     }
    }
    // Folded cotton, seams and a woven tie.
    void Curtain(float from,float width,bool torn){
     Vector3 P(int n,int row){
      float u=n/12f,t=row/8f;
      float pinch=.76f*Mathf.Exp(-26*(t-.61f)*(t-.61f));
      return new(-3.07f+width*(u+(.52f-u)*pinch)+.046f*Mathf.Sin(t*7),
       2.26f-t*(1.57f+.028f*Mathf.Cos(23*u)+(torn?.17f*Mathf.Sin(n*2):0)),
       from+.048f*(n%2)+.028f*Mathf.Sin(6*t+u));
     }
     for(int r=0;r<8;r++)for(int n=0;n<12;n++){
      if(torn&&r>5&&n%5==2)continue;
      Color tone=r==5?brass:r==7||n%6==0?cream:n%2==0?dye:dye*.74f;
      var a=P(n,r);var b=P(n+1,r);var c=P(n+1,r+1);var d=P(n,r+1);
      m.Quad(tone,a,b,c,d);m.Quad(tone,d,c,b,a);
     }
     m.Rod(straw,P(10,5),P(10,5)+new Vector3(.09f,-.21f,-.046f),.012f,.004f);
    }
    Curtain(end,i%3==0?.92f:1.17f,worn);
    if(i==1||i==5||i==7||i==10)Curtain(opposite,.58f,false);
    // A different article left on the peg beside the portrait.
    Vector3 hook=new(-3.02f,1.81f,1.86f);
    m.Rod(wood,hook-X*.15f,hook+X*.065f+Y*.018f,.024f);
    if(i==2||i==6||i==12){
     for(int j=0;j<4;j++)
      Ring(j==1?dye:straw,hook+X*j*.018f-Y*.238f,Z*(.104f+j*.006f),Y*(.24f-j*.004f),.012f);
     for(int j=0;j<3;j++)m.Ball(j==1?dye:cream,hook+new Vector3(.082f,-.14f-.105f*j,.066f),new(.066f,.102f,.066f));
    }else if(i==1||i==7||i==9||i==13){
     for(int s=-1;s<=1;s+=2){
      m.Rod(brass,hook,hook+new Vector3(.018f,-.152f,s*.175f),.008f);
      m.Rod(dye,hook+new Vector3(.018f,-.17f,s*.116f),hook+new Vector3(.04f,-.314f,s*.188f),.074f,.047f);
     }
     Vector3 p=hook+new Vector3(.019f,-.166f,0);
     for(int j=0;j<9;j++){
      Vector3 Fold(int q,float y)=>p+new Vector3(.026f+.03f*(q%2),-y,(q-4.5f)*(.032f+y*.019f));
      m.Quad(j%3==0?cream:dye,Fold(j,0),Fold(j,.46f),Fold(j+1,.46f),Fold(j+1,0));
     }
    }else{
     var p=hook-Y*.134f;
     m.Rod(straw,p,p+X*.022f,.194f,.201f,16);
     m.Rod(brass,p+X*.022f,p+X*.145f,.105f,.087f,12);
     m.Rod(dye,p+X*.027f,p+X*.059f,.108f,.104f,12);
     for(int j=0;j<4;j++)Ring(j==0?wood:cream,p+X*.025f,Z*(.187f-.019f*j),Y*(.187f-.019f*j),.003f,16);
    }
    set.rooms[i]=Take(names[i]);
   }
   // Dust sheet over the foot of the bed, striped selvage, no physics.
   for(int i=0;i<14;i++){
    Vector3 Q(int n,int j)=>new(-.469f+n*.067f,.576f+.009f*Mathf.Sin(n*2.53f+j*.63f)-(j==0?.36f:0),j==0?-1.049f:-.96f+j*.104f);
    for(int j=0;j<7;j++){
     var a=Q(i,j);var b=Q(i,j+1);var c=Q(i+1,j+1);var d=Q(i+1,j);
     m.Quad(i==2||i==11?wood:cream*(i%2==0?.83f:.72f),a,b,c,d);
    }
   }
   set.shroud=Take("Lençol sobre a cama");

   // Front posts of the three houses on the northern branch. Leave
   // the 2.54 m approach, stairs, arch and the RC68 workbench free.
   set.porches=new Mesh[3];
   for(int id=0;id<3;id++){
    float s=id==0?-1:1;
    float width=id==1?4.92f:2.92f;
    Vector3 Cord(float t)=>new(s*Mathf.Lerp(1.27f,width,t),1.886f-.17f*Mathf.Sin(t*3.14f),-.079f);
    for(int j=0;j<15;j++)m.Rod(straw,Cord(j/15f),Cord((j+1)/15f),.012f);
    for(int i=1;i<=5;i++){
     var a=Cord(i/6f);
     m.Rod(wood,a+Y*.046f,a-Y*.072f,.016f);
     if(id==0){
      // Faded dish towels, a stitched hem and broad indigo stripes.
      for(int j=0;j<5;j++){
       Vector3 P(int n,float t)=>a+new Vector3(.04f*n-.1f,-t*(.35f+i%3*.107f),.023f*Mathf.Sin(2*n+t)+t*.042f);
       Color fabric=j==1?C158("#4A686C"):i%2==1?cream:straw;
       m.Quad(fabric,P(j,0),P(j+1,0),P(j+1,1),P(j,1));
       m.Rod(wood,P(j,1),P(j+1,1),.005f);
      }
     }else if(id==1){
      var bottom=a-Y*(.1f+.185f*(i%3));
      m.Rod(wood,a,bottom,.012f);
      if(i==3)continue;
      for(int j=0;j<3;j++)Ring(j==2?straw:dark,bottom-Y*.19f-Z*j*.024f,Y*.205f,X*.104f,.017f);
     }else{
      var middle=a-Y*(.161f+i*.027f);
      m.Rod(ink,a,middle,.008f);
      m.Ball(i%2==1?straw:cream,middle,new(.084f,.287f,.121f),7,5);
      m.Tri(wood,middle-Y*.109f,middle-Y*.204f-X*.087f,middle-Y*.204f+X*.087f);
      for(int j=0;j<4;j++)m.Rod(wood,middle+new Vector3(-.03f,.044f-.026f*j,-.044f),
       middle+new Vector3(.03f,.011f-.026f*j,-.044f),.005f);
     }
    }
    set.porches[id]=Take(new[]{"Panos de copa","Amarras vazias","Peixe na salga"}[id]);
   }
   // Half-case and flexible leather camera strap, stitched by hand.
   for(int s=-1;s<=1;s+=2){
    m.Rod(brass,new(.095f*s,.039f,0),new(.123f*s,.039f,0),.008f,-1,8);
    Ring(brass,new(.123f*s,.028f,0),X*.012f,Y*.013f,.0026f);
    Vector3 Band(float t,float u)=>new(s*(.123f+.047f*Mathf.Sin(4*t)+u*.012f),.018f-.259f*t,-.137f*t-.038f*Mathf.Sin(t*5));
    for(int i=0;i<12;i++){
     float a=i/12f,b=(i+1)/12f;
     m.Quad(wood,Band(a,-1),Band(a,1),Band(b,1),Band(b,-1));
     m.Quad(wood,Band(b,-1),Band(b,1),Band(a,1),Band(a,-1));
     m.Rod(straw,Band(a,.78f)-Z*.001f,Band(a+.046f,.78f)-Z*.001f,.00076f,-1,4);
    }
    m.Box(wood,new(.087f*s,-.025f,-.046f),new(.039f,.055f,.011f));
    m.Rod(brass,new(.087f*s,-.012f,-.052f),new(.087f*s,-.012f,-.055f),.0042f);
   }
   m.Box(dark,new(0,-.048f,0),new(.202f,.016f,.104f));
   for(int j=-12;j<=12;j++)m.Box(straw,new(.008f*j,-.048f,-.053f),new(.004f,.0014f,.001f));
   set.strap=Take("Estojo de couro cru");
   // Retaining spring, three index marks and the protective cage of the torch.
   for(int j=0;j<3;j++){
    float d=.098f+j*.021f,r=.048f+j*.011f;
    Ring(j==2?brass:ink,Z*d,X*r,Y*r,.0037f,16);
   }
   for(int j=0;j<8;j++){
    var dir=Quaternion.Euler(0,j*45,0)*Y;
    m.Rod(j%2==0?brass:dark,Z*.095f+dir*.047f,Z*.14f+dir*.07f,.0037f);
   }
   set.collar=Take("Aro de proteção");
   // Receiver carrying handle and coiled antenna lead.
   m.Rod(brass,new(-.177f,.107f,.033f),new(-.145f,.31f,.037f),.006f,.003f);
   m.Ball(ink,new(-.145f,.31f,.037f),Vector3.one*.013f);
   for(int i=0;i<5;i++)Ring(ink,new(.162f,.123f,.021f+i*.01f),X*.028f,Y*.026f,.003f,8);
   set.dial=Take("Antena e fio de cobre");
   EditorUtility.SetDirty(set);AssetDatabase.SaveAssets();
   Debug.Log("RC175 coleção gravada. 13 retratos e enxovais, três varandas e três equipamentos.");
  }

  // Original, limited-palette portraits. Coordinates refer to the negative,
  // with grain and vignetting applied to the entire emulsion after exposure.
  static Texture2D Print175(int id){
   const int w=112,h=78;
   var print=new Texture2D(w,h,TextureFormat.RGBA32,true){name="Retrato de família "+id,
    filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
   var f=new int[w*h];
   var rng=new System.Random(1977+id*43);
   void Dot(int x,int y,int v){if(x>=0&&x<w&&y>=0&&y<h)f[x+y*w]=v;}
   void Oval(int x,int y,int a,int b,int v){
    for(int j=-b;j<=b;j++)for(int k=-a;k<=a;k++)
     if(j*j*a*a+k*k*b*b<=a*a*b*b)Dot(x+k,y+j,v);
   }
   void Stroke(int x,int y,int dx,int dy,int v){
    int n=Mathf.Max(1,Mathf.Abs(dx)+Mathf.Abs(dy));
    for(int i=0;i<=n;i++)Dot(x+dx*i/n,y+dy*i/n,v);
   }
   for(int x=0;x<w;x++)for(int y=0;y<h;y++)Dot(x,y,y>37?8:y>21?6:4+x%3);
   int tree=id%2==0?11:93;
   for(int i=0;i<6;i++)Stroke(tree+i,33,-7,30,1);
   for(int n=-4;n<=4;n++)
    for(int i=0;i<5;i++)Stroke(tree-4,63,n*7,14-2*n*n+i,1+rng.Next(2));
   for(int i=0;i<25;i++)Stroke(rng.Next(w),rng.Next(22,37),rng.Next(3,18),0,7);
   int count=2+id%3;
   for(int j=0;j<count;j++){
    int cx=56+(2*j-count+1)*(count==2?17:count==3?14:12);
    int cy=44+rng.Next(-4,6);
    int hair=1+rng.Next(2),skin=4+rng.Next(3),cloth=(j+id)%2==0?7:2;
    bool longHair=(j+id)%2==1;
    Oval(cx,cy-4,11,longHair?17:13,hair);
    Oval(cx,cy-34,19,18,cloth);
    Oval(cx,cy-39,16,22,cloth);
    Oval(cx,cy-14,5,8,skin-1);
    Oval(cx,cy,10,12,skin);
    Oval(cx-1,cy+1,9,11,skin+1);
    Oval(cx,cy+10,10,5,hair);
    Oval(cx-7,cy+7,4,6,hair);
    if(!longHair&&id%3!=1){Oval(cx,cy+14,10,7,6);Oval(cx,cy+10,15,2,3);}
    for(int s=-1;s<=1;s+=2){
     Stroke(cx+s*2,cy+3,s*5,1,2);
     Oval(cx+s*4,cy,2,1,2);Dot(cx+s*4,cy+1,7);
     Stroke(cx+s*8,cy-17,-s*8,-7,cloth==7?3:7);
     if(longHair)Oval(cx+s*10,cy-6,1,2,8);
    }
    Stroke(cx+1,cy,-1,-4,skin-2);Stroke(cx-2,cy-5,4,0,skin-2);
    Stroke(cx-3,cy-8,6,rng.Next(2),2);
    if(!longHair&&id%3==1)Oval(cx,cy-6,5,1,1);
    for(int k=0;k<3;k++)Oval(cx,cy-27-k*7,1,1,5);
   }
   Color lo=C158("#261A17"),hi=C158("#FFE5B8");
   int scratch=rng.Next(5,105);
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){
    float tone=f[x+y*w]+rng.Next(-10,11)*.063f-1.24f*Mathf.Pow((x-56)/56f,2);
    if(x==scratch&&rng.Next(3)>0||rng.Next(301)==1)tone+=1.8f;
    if(x<2||x>w-3||y<2||y>h-3)tone=8;
    if(id==11&&x+y*1.3f<39+3*Mathf.Sin(y))tone*=.24f;
    print.SetPixel(x,y,Color.Lerp(lo,hi,tone/8));
   }
   print.Apply(true,true);return print;
  }
 }
}
