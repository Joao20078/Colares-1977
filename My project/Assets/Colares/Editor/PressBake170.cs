using System.IO;
using UnityEngine;
using UnityEditor;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // The print shop is an offline tool. No texture generation, scene saves or cloning at startup.
  public static void Bake170(){
   const string file="Assets/Resources/Colares/Acervo170.asset";
   if(File.Exists(file))throw new IOException("Acervo já exportado.");
   var book=ScriptableObject.CreateInstance<Press170>();
   AssetDatabase.CreateAsset(book,file);
   T Keep<T>(T obj) where T:UnityEngine.Object{
    AssetDatabase.AddObjectToAsset(obj,book);return obj;
   }
   var paint=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Colares/Portrait158.shader");
   var paper=Shader.Find("Universal Render Pipeline/Lit");
   book.paint=Keep(new Material(paint){name="Marcenaria",enableInstancing=true});
   book.sheets=new Mesh[10];book.prints=new Material[10];
   for(int i=0;i<10;i++){
    var art=Keep(Engrave170(i));
    var mat=new Material(paper){name=art.name,enableInstancing=true};
    mat.SetTexture("_BaseMap",art);mat.SetFloat("_Smoothness",.035f);mat.SetFloat("_Cull",0);
    book.prints[i]=Keep(mat);book.sheets[i]=Keep(Fold170(i));
   }
   book.page=Keep(Engrave170(10));
   book.wood=new Mesh[4*8];
   for(int kind=0;kind<4;kind++)Carve170(kind,(i,mesh)=>book.wood[8*kind+i]=Keep(mesh));
   EditorUtility.SetDirty(book);AssetDatabase.SaveAssets();
   AssetDatabase.ImportAsset(file);
   Debug.Log("RC170 Acervo gravado");
  }

  static Mesh Fold170(int style){
   const int n=12;
   bool thick=style==5||style==7;
   float w=style==1?.226f:style==2?.307f:style==8?.19f:.243f;
   float d=style==1?.131f:style==2?.38f:style==8?.174f:.314f;
   var v=new System.Collections.Generic.List<Vector3>();
   var uv=new System.Collections.Generic.List<Vector2>();
   var tri=new System.Collections.Generic.List<int>();
   for(int j=0;j<=n;j++)for(int i=0;i<=n;i++){
    float x=(float)i/n,z=(float)j/n,ear=Mathf.Max(0,x+z-1.807f);
    float ridge=Mathf.Max(0,1-Mathf.Abs(.5f-(style%2==0?z:x))*7);
    float curl=Mathf.Pow(Mathf.Abs(2*x-1),6)*(.002f+.003f*z);
    float h=thick?.018f+.007f*Mathf.Pow(1-x,4):.002f+curl+.005f*ridge+.12f*ear;
    v.Add(new((x-.5f)*w-ear*.038f,h,(z-.5f)*d-ear*.05f));
    uv.Add(new(x,z));
    if(i*j==0)continue;
    int a=v.Count-1,b=a-n-1;
    tri.AddRange(new[]{b-1,a-1,a,b-1,a,b});
   }
   // The sides are sewn to the same contour as the top, including the turned corner.
   void Edge(int a,int b){
    int h=v.Count;
    v.AddRange(new[]{v[a],v[b],new(v[b].x,0,v[b].z),new(v[a].x,0,v[a].z)});
    uv.AddRange(new[]{uv[a],uv[b],uv[b]*.97f,uv[a]*.97f});
    tri.AddRange(new[]{h,h+1,h+2,h,h+2,h+3});
   }
   for(int i=0;i<n;i++){
    Edge(i+1,i);Edge(n*(n+1)+i,n*(n+1)+i+1);
    Edge(i*(n+1),(i+1)*(n+1));Edge((i+1)*(n+1)+n,i*(n+1)+n);
   }
   var mesh=new Mesh{name="Dobra "+style};
   mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);
   mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
  }

  // Refresh only the baked furniture in the isolated art review project. References
  // are kept by writing into the existing mesh objects, leaving the prints intact.
  public static void ReviewJoinery170(){
   var book=Press170.Library;
   if(!book||book.wood.Length!=32)throw new InvalidDataException("Acervo da vila");
   for(int kind=0;kind<4;kind++)Carve170(kind,(index,generated)=>{
    var mesh=book.wood[8*kind+index];
    if(mesh.name!=generated.name)throw new InvalidDataException(mesh.name);
    mesh.Clear();
    mesh.vertices=generated.vertices;mesh.colors=generated.colors;
    mesh.normals=generated.normals;mesh.uv=generated.uv;mesh.triangles=generated.triangles;
    mesh.RecalculateBounds();
    EditorUtility.SetDirty(mesh);
    UnityEngine.Object.DestroyImmediate(generated);
   });
   AssetDatabase.SaveAssets();
  }
  // Hand-set capitals, ink bleed, line engravings and water stains in paper space.
  static Texture2D Engrave170(int id){
   bool plain=id==10;
   int w=plain?384:192,h=plain?480:id==1?112:248;
   var tex=new Texture2D(w,h,TextureFormat.RGBA32,!plain){
    name=new[]{"Carta","Envelope","Gazeta","Rádio","Posto","Livro de caixa","Carta do rio","Caderneta","Recado","Carbono","Miolo"}[id],
    filterMode=plain?FilterMode.Bilinear:FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
   var pixels=new Color32[w*h];
   var rng=new System.Random(1977+id);
   Color red=C158("#963E29"),blue=C158("#2A5261"),black=C158("#352C27");
   Color baseTone=C158(new[]{"#F5DDA9","#D0A168","#DED2AC","#DAD7AD","#E6DBC0","#355B51","#E9C794","#753329","#F4DC95","#898CB1","#E8D4AA"}[id]);
   void Dot(int x,int y,Color c,float alpha=1){
    if(x<0||x>=w||y<0||y>=h)return;
    int p=(h-1-y)*w+x;
    pixels[p]=Color.Lerp(pixels[p],c,alpha);
   }
   void Rect(int x,int y,int a,int b,Color c,float alpha=1){
    for(int u=0;u<a;u++)for(int r=0;r<b;r++)Dot(x+u,y+r,c,alpha);
   }
   void Line(int x,int y,int a,int b,Color c,float alpha=1){
    int length=Mathf.Max(1,Mathf.Max(Mathf.Abs(a-x),Mathf.Abs(b-y)));
    for(int t=0;t<=length;t++)Dot(x+(a-x)*t/length,y+(b-y)*t/length,c,alpha);
   }
   void Ring(int x,int y,int radius,Color c){
    for(int i=0;i<270;i++)Dot(x+Mathf.RoundToInt(radius*Mathf.Cos(i*.024f)),y+Mathf.RoundToInt(radius*Mathf.Sin(i*.024f)),c,.62f);
   }
   void Type(int x,int y,string title,int size,Color c){
    const string letters="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    string[] face={"25755","65656","34443","65556","74647","74644","34553","55755","72227","11152","55655","44447","57755","57775","25552","65644","25573","65655","34216","72222","55557","55552","55775","55255","55222","71247","75557","26227","71247","71217","55711","74617","64757","71122","75757","75711"};
    foreach(char letter in title){
     int g=letters.IndexOf(letter);
     if(g>=0)for(int row=0;row<5;row++)for(int u=0;u<3;u++)
      if(((face[g][row]-'0')&(4>>u))!=0)Rect(x+size*u,y+size*row,size,size,c);
     x+=4*size;
    }
   }
   void Script(int x,int y,int width,int rows,int dy,bool cursive){
    for(int j=0;j<rows;j++){
     int stop=x+width-rng.Next(3,j==rows-1?width/2:width/6);
     for(int i=x;i<stop;){
      int len=rng.Next(4,18);
      for(int u=i;u<i+len;u++){
       int v=y+dy*j+(cursive?(int)(2*Mathf.Sin(.14f*u+j)-.023f*(u-x)):0);
       if(cursive)Line(u,v,u+2,v-rng.Next(1,7),blue,.89f);
       else Rect(u,v-rng.Next(1,4),1,3,black,.34f+rng.Next(55)*.01f);
      }
      i+=len+rng.Next(2,6);
     }
    }
   }
   for(int i=0;i<pixels.Length;i++)pixels[i]=baseTone;
   if(!plain)for(int i=0;i<6;i++){
    int x=rng.Next(w),y=rng.Next(h),r=rng.Next(5,34);
    for(int a=-r;a<=r;a++)for(int b=-r;b<=r;b++)
     if(a*a+b*b<r*r)Dot(x+a,y+b,C158("#975E29"),.07f);
    Ring(x,y,r,new Color(.52f,.30f,.16f));
   }
   switch(id){
    case 0:
     Type(82,18,"PARA 1977",2,blue);Script(16,52,57,1,10,true);
     Script(16,82,151,4,14,true);Script(16,148,148,3,14,true);
     Script(108,214,50,1,12,true);Line(96,219,170,213,blue);break;
    case 1:
     for(int j=0;j<4;j++){
      Line(0,j,96,74+j,black,.27f);Line(191,j,96,74+j,black,.27f);
     }
     Line(0,111,73,58,black);Line(191,111,119,58,black);
     Rect(146,9,30,32,Color.white,.7f);Rect(148,11,26,28,red);Type(152,19,"77",3,baseTone);
     Ring(140,27,17,blue);Ring(140,27,14,blue);Ring(95,71,11,red);
     for(int i=1;i<=9;i++)Ring(95,71,i,red);
     Script(45,21,72,1,10,true);break;
    case 2:
     Type(14,9,"GAZETA",7,black);Rect(9,48,174,3,black);
     Type(16,55,"COLARES   1977",2,red);Rect(9,69,174,1,black);
     for(int i=10;i<114;i++){
      int bank=(int)(110+4*Mathf.Cos(i*.22f)+5*Mathf.Sin(i*.092f)-rng.Next(6));
      Line(i,76,i,bank,blue,.28f);Line(i,bank,i,132,black,.91f);
      if(i%2==1)Line(i,132,i,155,blue,.65f);
     }
     for(int a=0;a<9;a++)Line(40,95,40+(int)(19*Mathf.Cos(a*.73f)),95+(int)(9*Mathf.Sin(a*.73f)),black);
     Line(40,95,45,120,black);Line(39,95,44,120,black);
     Script(120,78,54,14,6,false);for(int i=0;i<3;i++)Script(11+58*i,169,52,11,6,false);break;
    case 3: case 4: case 9:
     Rect(11,15,170,24,id==4?red:blue);Type(17,20,id==4?"POSTO":id==3?"RADIO":"COPIA",3,baseTone);
     Type(138,22,"1977",2,baseTone);
     for(int i=0;i<14;i++)Line(11,48+i*12,181,48+i*12,blue,.64f);
     Line(11,48,11,204,red);
     Line(55,48,55,204,blue);Line(145,48,145,204,blue);
     Script(17,56,31,11,12,false);Script(60,56,73,11,12,id!=9);
     Script(149,56,25,8,12,false);Ring(139,203,23,red);Ring(139,203,19,red);
     Type(129,199,"PA",2,red);Script(19,224,70,1,11,true);break;
    case 5: case 7:
     Rect(9,0,11,h,black,.77f);Rect(23,0,2,h,black);
     for(int i=0;i<16;i++)Rect(13,5+i*16,2,8,C158("#C39A69"));
     Rect(36,55,140,90,C158("#EED395"));Rect(41,59,130,82,red);Rect(43,61,126,78,C158("#EED395"));
     Type(55,75,id==7?"NOTAS":"CAIXA",5,black);Type(82,115,"1977",3,blue);
     Rect(0,195,w,6,black,.6f);Rect(148,0,5,h,black,.86f);break;
    case 6:
     for(int i=12;i<h-10;i++){
      int x=(int)(69+37*Mathf.Cos(i*.048f)+21*Mathf.Sin(i*.019f));
      Rect(x,i,16,1,blue,.77f);Dot(x-3,i,black);Dot(x+19,i,black);
      if(i%6==1)Rect(x+31,i,2,3,red);
     }
     for(int i=0;i<105;i++){
      int x=rng.Next(132,184),y=rng.Next(72,223);
      Line(x,y,x+4,y-5,blue);Line(x+4,y-5,x+7,y,blue);
     }
     Type(11,15,"PARA",3,black);Ring(164,34,15,black);Line(164,13,164,57,red);
     Line(144,34,184,34,black);Ring(98,92,14,red);break;
    case 8:
     for(int i=0;i<11;i++)Line(0,28+i*20,191,28+i*20,blue,.35f);
     Line(22,0,22,247,red,.55f);Script(29,47,131,5,20,true);Script(32,187,115,2,20,true);break;
   }
   for(int j=0;j<h;j++)for(int i=0;i<w;i++){
    int edge=Mathf.Min(Mathf.Min(i,w-1-i),Mathf.Min(j,h-1-j));
    float pulp=Mathf.PerlinNoise(i*.031f+id,j*.038f);
    float age=Mathf.Max(0,1-edge*.065f);
    float tone=.92f+.13f*pulp+rng.Next(-45,46)*.001f-age*age*(plain?.13f:.32f);
    if(!plain&&id!=5&&id!=7){
     int crease=id%2==0?j-h/2:i-w/2;
     if(crease>=-4&&crease<=3)tone+=crease<0?.08f:-.09f;
    }
    var c=(Color)pixels[j*w+i];c*=tone;c.a=1;pixels[j*w+i]=c;
   }
   tex.SetPixels32(pixels);tex.Apply(!plain,true);return tex;
  }
  static void Carve170(int k,System.Action<int,Mesh> store){
   var m=new CastMesh();
   var wood=C158(new[]{"#7D4730","#8A5D32","#74402B","#593D35"}[k]);
   var lacquer=C158(new[]{"#506C6B","#985444","#688465","#C39350"}[k]);
   Color dark=C158("#35251D"),tin=C158("#50483C"),brass=C158("#CD924F"),cotton=C158("#EDCC93"),rope=C158("#A58350");
   var x=Vector3.right;var y=Vector3.up;var z=Vector3.forward;
   void Save(int index,string label){
    var mesh=new Mesh{name=label+" "+k};m.WriteMesh(mesh);store(index,mesh);m=new CastMesh();
   }
   void Loop(Vector3 p,Vector3 u,Vector3 v,Color c,float radius,int count=12){
    Vector3 P(int n)=>p+u*Mathf.Cos(n*2*Mathf.PI/count)+v*Mathf.Sin(n*2*Mathf.PI/count);
    for(int n=0;n<count;n++)m.Rod(c,P(n),P(n+1),radius,-1,4);
   }
   // Bakelite feet sit on the table. Protect the grille and both original tuning knobs.
   foreach(int s in new[]{-1,1}){
    m.Box(dark,new(s*.149f,-.125f,0),new(.055f,.02f,.132f));
    m.Box(lacquer,new(s*.209f,0,0),new(.012f,.242f,.181f));
    m.Box(brass,new(0,s*.109f,-.092f),new(.404f,.006f,.008f));
    m.Rod(tin,new(s*.114f,.113f,0),new(s*.087f,.174f,0),.011f);

   }
   for(int i=0;i<3;i++)m.Rod(brass,new(.009f,.015f*i-.092f,-.091f),new(.009f,.015f*i-.092f,-.10f),.003f);
   m.Rod(dark,new(-.095f,.17f,0),new(.095f,.17f,0),.016f);
   for(int i=0;i<17;i++){
    float u=.058f+.0076f*i;
    m.Box(i==3+k*3?lacquer:cotton,new(u,.041f,-.112f),new(.0026f,i%4==0?.037f:.016f,.003f));
   }
   for(int i=0;i<11;i++)m.Box(rope,new(-.169f+.016f*i,0,-.113f),new(.003f,.152f,.002f));
   Save(0,"Rádio de ondas curtas");

   for(int s=-1;s<=1;s+=2){
    m.Rod(wood,new(-.17f,.155f,.17f*s),new(.17f,.155f,.17f*s),.019f);
    m.Rod(wood,new(.17f*s,.183f,-.17f),new(.17f*s,.183f,.17f),.023f);
    m.Rod(wood,new(.19f*s,.451f,.19f),new(.19f*s,.954f,.19f),.025f);
    m.Ball(lacquer,new(.19f*s,.954f,.19f),.069f*Vector3.one,6,4);
   }
   for(int i=0;i<13;i++){
    m.Box(i%3==0?rope:cotton,new(i*.029f-.174f,.471f,0),new(.022f,.008f,.36f));
    m.Box(i%2==0?rope:cotton,new(0,.475f,i*.028f-.168f),new(.367f,.004f,.012f));
   }
   for(int i=-5;i<=5;i++)m.Rod(lacquer,new(i*.028f,.53f,.155f),new(i*.032f,.835f,.155f),.01f,.006f);
   Save(1,"Cadeira de palhinha");

   foreach(int s in new[]{-1,1})foreach(int end in new[]{-1,1}){
    var p=new Vector3(s*.494f,0,end*.975f);
    float h=end>0?1.043f:.485f;
    m.Rod(wood,p,p+y*.342f,.053f,.042f,8);
    m.Rod(wood,p+y*.32f,p+y*h,.041f,.033f,8);
    m.Rod(lacquer,p+y*(h-.048f),p+y*h,.05f,.043f,8);
    m.Ball(wood,p+y*(h+.021f),.098f*Vector3.one,8,4);
   }
   for(int i=-6;i<=6;i++){
    float u=.074f*i,high=.975f+.136f*Mathf.Cos(i*.25f);
    m.Box(i%2==0?wood:Dye158(wood,1.16f),new(u,.5f*(.604f+high),.944f),new(.071f,high-.604f,.03f));
    m.Ball(brass,new(u,high-.038f,.926f),new(.018f,.018f,.009f),5,3);
   }
   m.Box(lacquer,new(0,.677f,.92f),new(.946f,.035f,.036f));
   for(int i=-3;i<=3;i++)
    m.Box(i%2==0?cotton:lacquer,new(i*.115f,.562f,.17f),new(.076f,.008f,.076f),Quaternion.Euler(0,45,0));
   Save(2,"Cama torneada");

   // A slatted flour cupboard below. The upper shelves hold different families of clay vessels.
   m.Box(wood,new(0,1.412f,0),new(1.196f,.076f,.426f));
   m.Box(lacquer,new(0,1.457f,0),new(1.218f,.034f,.453f));
   for(int i=-5;i<=5;i++)m.Box(i%2==0?wood:Dye158(wood,.86f),new(i*.098f,.836f,.193f),new(.096f,1.105f,.025f));
   for(int s=-1;s<=1;s+=2){
    var p=x*.273f*s+y*.49f-z*.208f;
    m.Box(wood,p,new(.53f,.405f,.031f));
    for(int i=-3;i<=3;i++)m.Box(i%2==0?lacquer:Dye158(lacquer,1.16f),p+x*.066f*i-z*.017f,new(.059f,.32f,.012f));
    m.Rod(brass,p-x*.193f*s,p-x*.193f*s-z*.068f,.018f,.027f);
   }
   for(int i=0;i<4;i++){
    var p=new Vector3(-.383f+.251f*i,.765f,-.019f);
    float h=.19f+.055f*((i+k)%4);
    var c=(i+k)%3==0?cotton:C158("#B6663D");
    m.Rod(c,p,p+y*h*.45f,.067f,.104f,10);
    m.Rod(c,p+y*h*.45f,p+y*h*.85f,.104f,.042f,10);
    m.Rod(c,p+y*h*.85f,p+y*h,.042f,.052f,10);
    m.Rod(dark,p+y*h,p+y*(h+.004f),.038f);
    m.Rod(lacquer,p+y*(h*.45f-.013f),p+y*(h*.45f+.011f),.106f,.105f,10);
    if((k+i)%2==0)Loop(p+x*.08f+y*h*.67f,x*.042f,y*h*.21f,c,.012f,7);
   }
   for(int i=0;i<3+k;i++)m.Rod(cotton,new(-.301f,1.245f+i*.018f,-.07f),new(-.301f,1.269f+i*.018f,-.07f),.102f,.132f,9);
   m.Rod(tin,new(.18f,1.245f,0),new(.18f,1.359f,0),.104f,.144f,10);
   m.Rod(rope,new(.18f,1.357f,0),new(.18f,1.376f,0),.15f,.15f,10);
   Save(3,"Guarda-comida e moringas");

   foreach(int s in new[]{-1,1}){
    var bolt=new Vector3(0,2.10f,s*2.85f);
    m.Box(wood,bolt+z*s*.054f,new(.183f,.25f,.117f));
    Loop(bolt,y*.059f,z*.047f,tin,.015f);
    // The original RC98 cloth narrows to ONE point. The last four rows
    // use the exact 24 by 8 weave of Interior98.Hammock, including the sag.
    for(int j=0;j<=8;j++){
     float side=(j-4)/4f;
     Vector3 Row(int i){
      float sag=Mathf.Sin(i*Mathf.PI/24);
      return new(.48f*side*sag,1.55f+(.18f*side*side-.78f)*sag,(1.9f-3.8f*i/24)*s);
     }
     for(int i=1;i<=4;i++)m.Rod(j%3==1?rope:cotton,Row(i),Row(i-1),.0065f,-1,4);
    }
    var joint=new Vector3(0,1.55f,s*1.9f);
    m.Rod(rope,joint,bolt,.014f,.019f);
    for(int n=0;n<4;n++)m.Ball(cotton,Vector3.Lerp(joint,bolt,.014f*n),new(.054f,.037f,.042f),6,3);
    for(int i=0;i<6;i++)m.Ball(rope,bolt+new Vector3(0,-i*.01f,-s*i*.017f),new(.069f,.055f,.061f),5,3);
   }
   Save(4,"Punhos da rede");

   // Deep pressed tin shade with scalloped rim and two concentric beads.
   for(int i=0;i<16;i++){
    Vector3 Rim(int j,float r,float h)=>Quaternion.Euler(0,j*22.5f,0)*x*r+y*h;
    m.Quad(i%2==0?lacquer:Dye158(lacquer,.88f),Rim(i,.098f,.157f),Rim(i+1,.098f,.157f),Rim(i+1,.231f,.035f),Rim(i,.231f,.035f));
    m.Tri(brass,Rim(i,.231f,.035f),Rim(i+1,.231f,.035f),Rim(i,.233f,.007f));
   }
   Loop(y*.033f,x*.231f,z*.231f,brass,.008f,16);
   Loop(y*.154f,x*.099f,z*.099f,tin,.013f,16);
   Save(5,"Lampião de folha");

   // Table edge and raised enamel rims. Leave space for the notes at the opposite corner.
   for(int s=-1;s<=1;s+=2){
    m.Box(lacquer,new(0,.769f,s*.426f),new(1.5f,.02f,.006f));
    m.Box(lacquer,new(.751f*s,.769f,0),new(.006f,.022f,.859f));
   }
   var mug=new Vector3(.30f,.862f,.1f);
   Loop(mug+x*.048f,x*.031f,y*.039f,cotton,.008f,9);
   Loop(mug+y*.06f,x*.046f,z*.046f,lacquer,.005f);
   m.Rod(dark,mug+y*.059f,mug+y*.061f,.039f);
   Loop(new(-.35f,.841f,0),x*.112f,z*.112f,lacquer,.006f);
   for(int i=0;i<3;i++)m.Ball(i==0?brass:wood,new(-.39f+.043f*i,.853f,-.021f+i*.017f),new(.054f,.042f,.063f),7,4);
   Save(6,"Café e louça");
   // Signed stopping places between the harbour, the market and the northern district.
   var word=new[]{"CAIS","POSTO","CAPELA","VILA"}[k];
   m.Rod(wood,new(0,-.12f,0),new(0,2.11f,0),.089f,.062f,7);
   m.Rod(tin,y*2.06f,y*2.18f,.11f,.014f,7);
   m.Box(lacquer,new(0,1.75f,-.081f),new(1.339f,.381f,.067f),Quaternion.Euler(0,0,1.2f));
   if(k==0){
    m.Tri(lacquer,new(-.662f,1.538f,-.115f),new(-.662f,1.916f,-.115f),new(-.899f,1.74f,-.115f));
   }
   string[] glyph={"25755","34443","72227","34216","65644","25552","72222","74647","44447","55552"};
   for(int j=0;j<word.Length;j++){
    var letter=glyph["ACISPOTELV".IndexOf(word[j])];
    float u=(j-.5f*(word.Length-1))*.194f;
    for(int row=0;row<5;row++)for(int i=0;i<3;i++)
     if(((letter[row]-48)&(4>>i))!=0)
      m.Box(cotton,new(u+(i-1)*.05f,1.75f+(2-row)*.05f+.022f*u,-.12f),new(.051f,.051f,.01f));
   }
   if(k!=0){
    for(int s=-1;s<=1;s+=2){
     m.Rod(wood,new(.65f*s,-.079f,-.46f),new(.65f*s,.42f,-.46f),.068f);
     m.Rod(wood,new(.65f*s,-.079f,-.14f),new(.65f*s,.42f,-.14f),.068f);
     m.Rod(wood,new(.65f*s,.41f,-.41f),new(.65f*s,1.03f,-.03f),.046f);
    }
    for(int i=0;i<4;i++)m.Box(i==2?lacquer:wood,new(0,.435f,-.12f-i*.115f),new(1.62f,.065f,.109f));
    for(int i=0;i<3;i++)m.Box(i==0?wood:lacquer,new(0,.701f+i*.12f,-.254f+i*.075f),new(1.55f,.11f,.034f),Quaternion.Euler(32,0,0));
    var p=new Vector3(.5f,.47f,-.32f);
    m.Rod(rope,p,p+y*.29f,.121f,.178f,10);
    for(int i=0;i<6;i++)Loop(p+y*(.039f+i*.047f),x*(.131f+.009f*i),z*(.131f+.009f*i),i%2==0?cotton:wood,.008f,10);
    Loop(p+y*.28f,x*.144f,y*.182f,rope,.014f);
    for(int i=0;i<5;i++)m.Ball(i%2==0?brass:lacquer,p+new Vector3(.066f*(i%3-1),.295f+.016f*i,.032f*(i-2)),new(.13f,.105f,.127f),7,4);
   }
   Save(7,word);
  }
 }
}
