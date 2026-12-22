using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // The sleeve cutter and bodice share these dyes. Colours are in sRGB, like the atlas.
  static Color Shirt158(int id) => C158(id switch {
   0=>"#C89063", 1=>"#668665", 2=>"#506D82", 3=>"#C57161", 4=>"#96814D",6=>"#316B72",7=>"#BC995D", _=>"#903F42"
  });
  static Color Trim158(int id) => C158(id switch {
   0=>"#614C35", 1=>"#E7C78D", 2=>"#94ACB1", 3=>"#F0CD94", 4=>"#594937",6=>"#F5CD84",7=>"#554933", _=>"#DBB57C"
  });

  // Props are tied to the palms by ResidentAnimation14, independent of the shirt skin.
  static void Handwork158(Transform spine,int id){
   if(id==0||id==4)return;
   var m=new CastMesh();
   var ink=C158("#332729");var brass=C158("#D3A05A");
   var ivory=C158("#E1C9A4");
   if(id==1){
    // Celina wrings a flour-sack cloth with narrow woven borders.
    Vector3 Panel(int j,int row){
     float u=j/8f,v=row/12f;
     return new((u-.5f)*(.14f+.12f*v)+.02f*Mathf.Sin(v*4),.023f-v*.263f+.018f*Mathf.Sin(u*4+v)*v,
      .023f*Mathf.Sin(u*14+v*.95f)+.03f*v);
    }
    for(int j=0;j<8;j++)for(int k=0;k<12;k++){
     var c=k==1||k==10?C158("#525D65"):ivory;
     m.Quad(Dye158(c,.78f+.18f*Mathf.Cos(j*1.75f)),Panel(j,k),Panel(j+1,k),Panel(j+1,k+1),Panel(j,k+1));
    }
   }else if(id==2){
    // Raimundo's portable transistor set. Tuning scale, grille, knobs and whip antenna.
    m.Box(C158("#743E28"),Vector3.zero,new(.191f,.128f,.084f));
    m.Box(ink,new(0,.003f,.041f),new(.181f,.114f,.013f));
    m.Box(ivory,new(.009f,.037f,.048f),new(.145f,.019f,.005f));
    for(int j=0;j<22;j++){
     float x=-.058f+j*.0063f;
     m.Box(j==7?C158("#C53326"):ink,new(x,.035f,.051f),new(.002f,j%4==0?.012f:.007f,.002f));
    }
    for(int j=0;j<9;j++)m.Box(brass,new(-.027f,.015f-j*.0074f,.049f),new(.107f,.003f,.003f));
    for(int j=0;j<2;j++){
     var p=new Vector3(.051f,.005f-j*.034f,.047f);
     m.Rod(brass,p,p+Vector3.forward*.012f,.014f,-1,12);
     m.Rod(ink,p+Vector3.forward*.012f,p+Vector3.forward*.014f,.01f,-1,10);
    }
    m.Rod(ink,new(-.072f,.063f,0),new(-.076f,.094f,0),.008f);
    m.Rod(ivory,new(-.076f,.093f,0),new(-.101f,.288f,0),.0035f,.002f);
    m.Ball(ink,new(-.101f,.288f,0),Vector3.one*.011f,6,4);
   }else if(id==3){
    // Wooden rosary, distinct from Luzia's necklace.
    Vector3 Bead(int n){
     float a=n*Mathf.PI/11;
     return new(.034f*Mathf.Sin(a),-.073f+.091f*Mathf.Cos(a),.012f*Mathf.Sin(2*a));
    }
    for(int j=0;j<22;j++){
     m.Rod(ink,Bead(j),Bead(j+1),.0017f,-1,4);
     m.Ball(j%5==1?brass:C158("#733F2D"),Bead(j),Vector3.one*.015f,6,4);
    }
    m.Box(brass,new(0,-.187f,0),new(.009f,.053f,.005f));
    m.Box(brass,new(0,-.18f,0),new(.034f,.009f,.005f));
   }else{
    // Francisca reviews handwritten notes near her lap.
    for(int s=-1;s<=1;s+=2){
     var q=Quaternion.Euler(0,0,s*11f);
     Vector3 p=new(s*.057f,0,0);
     m.Box(C158("#365952"),p,new(.122f,.012f,.163f),q);
     m.Box(ivory,p+Vector3.up*.008f,new(.11f,.011f,.15f),q);
     for(int j=0;j<8;j++)
      m.Box(ink,p+q*new Vector3(0,.016f,j*.014f-.052f),new(.07f-.013f*Mathf.Cos(j*4),.001f,.002f),q);
    }
   }
   m.Mount(spine,"Oficio158-"+id).gameObject.SetActive(false);
  }

  // Tailor in Spine space. The same sections that describe the silhouette are
  // sampled by the pockets and seams, so they stay on the cloth as its cut changes.
  static void Costume158(VillageResident10 actor,int id){
   if(id<0||id>7)return;
   var m=new CastMesh();
   Color dye=Shirt158(id),edge=Trim158(id),skin=Skin158(id);
   Color cotton=C158("#E4C99A"),brass=C158("#D3A059"),hide=C158("#603D2E");
   Color thread=C158("#422E28"),ivory=C158("#F8DEAD");
   bool blouse=id is 1 or 3 or 5 or 6;
   float waist=blouse?.158f:.171f;
   float fullness=id switch {0=>.025f,1=>.018f,2=>.004f,3=>-.006f,4=>.001f,_=>.012f};
   float chest=id switch {0=>.205f,1=>.187f,2=>.191f,3=>.173f,4=>.197f,6=>.192f,7=>.202f,_=>.184f};
   float back=blouse?.116f:.124f;
   // y, width radius, front depth, back depth
   Vector4[] sections={
    new(.006f,waist,.118f,.115f), new(.039f,waist+.005f,.121f,.119f),
    new(.068f,waist+.015f,.128f,.122f), new(.086f,waist+.008f,.123f,.12f),
    new(.158f,waist+fullness,.116f+fullness,.116f),
    new(.245f,chest-.014f,.123f+fullness*.4f,back),
    new(.31f,chest-.006f,.137f+fullness*.19f,back),
    new(.386f,chest,.123f,back),new(.441f,chest+.006f,.108f,.104f),
    new(.477f,chest-.014f,.093f,.099f),new(.499f,.127f,.081f,.087f),
    new(.512f,.066f,.068f,.068f)
   };
   const int sides=20;
   Vector3 Ring(int row,int k){
    var s=sections[row];
    float a=k*(2*Mathf.PI/sides);
    float cosine=Mathf.Cos(a);
    float crease=row>=2&&row<=5?.003f*Mathf.Sin(7*a+id+row*.43f):0;
    float hem=row>=2&&row<=3?.006f*Mathf.Sin(3*a+id):0;
    return new(Mathf.Sin(a)*(s.y+crease),s.x+hem,cosine*((cosine>=0?s.z:s.w)+crease));
   }
   for(int row=0;row<sections.Length-1;row++){
    for(int k=0;k<sides;k++){
     var a=Ring(row,k);var b=Ring(row,k+1);
     float value=row switch {0=>.82f,1=>1.02f,2=>.79f,3=>.92f,9=>1.08f,_=>1};
     value+=.032f*Mathf.Sin(17*k+id+row*.47f);
     Color c=Color.Lerp(dye,value>1?ivory:thread,Mathf.Abs(value-1));
     m.Quad(c,a,b,Ring(row+1,k+1),Ring(row+1,k));
     if(row==0)m.Tri(c,new(0,.006f,0),b,a);
    }
   }
   float neck=id==0?.067f:blouse?.055f:.062f;
   m.Loft(Color.Lerp(skin,thread,.12f),12,
    new(.451f,.087f,.086f,-.002f),new(.51f,neck+.005f,.066f,-.005f),
    new(.547f,neck,.062f,-.009f),new(.59f,neck+.009f,.066f,-.014f));
   // Seam allowances follow a faceted ellipse around the cut. Tiny shadow
   // underlays on collars and welts keep the major folds legible at PSX scale.
   Vector3 Fit(float x,float y,float lift=.008f,bool rear=false){
    int j=1;
    while(j<sections.Length-1&&sections[j].x<y)j++;
    var a=sections[j-1];var b=sections[j];
    var s=Vector4.Lerp(a,b,Mathf.InverseLerp(a.x,b.x,y));
    float depth=(rear?s.w:s.z)*Mathf.Sqrt(Mathf.Max(.016f,1-x*x/(s.y*s.y)))+lift;
    return new(x,y,rear?-depth:depth);
   }
   void BackStrap(Color fabric,int direction,float end,float width,float lift){
    // The carry strap folds over the shoulder and returns to the opposite hip.
    Vector3 At(float t,float offset){
     float x=Mathf.Lerp(.132f*direction,end,t)+offset;
     return Fit(x,Mathf.Lerp(.47f,.091f,t),lift,true);
    }
    for(int i=0;i<9;i++){
     float a=i/9f,b=(i+1)/9f;
     m.Quad(fabric,At(a,-width),At(a,width),At(b,width),At(b,-width));
    }
    float shoulder=.132f*direction;
    var left=new Vector3(shoulder-width,.504f,-.015f);
    var right=new Vector3(shoulder+width,.504f,-.015f);
    var crestL=new Vector3(shoulder-width,.504f,.026f);
    var crestR=new Vector3(shoulder+width,.504f,.026f);
    var frontL=Fit(shoulder-width,.482f,.025f);
    var frontR=Fit(shoulder+width,.482f,.025f);
    m.Quad(fabric,At(0,-width),At(0,width),right,left);
    m.Quad(fabric,left,right,crestR,crestL);
    m.Quad(fabric,crestL,crestR,frontR,frontL);
    m.Quad(fabric,frontL,frontR,Fit(shoulder+width,.458f,.017f),Fit(shoulder-width,.458f,.017f));
   }
   void Panel(Color color,float left,float right,float y,float top,float lift,int columns=4){
    for(int k=0;k<columns;k++){
     float a=Mathf.Lerp(left,right,k/(float)columns);
     float b=Mathf.Lerp(left,right,(k+1)/(float)columns);
     m.Quad(color,Fit(a,y,lift),Fit(b,y,lift),Fit(b,top,lift),Fit(a,top,lift));
    }
   }
   void Stud(float x,float y,float lift,Color color,float radius=.008f){
    var p=Fit(x,y,lift);
    m.Rod(thread,p,p+Vector3.forward*.005f,radius*1.18f,-1,8);
    m.Rod(color,p+Vector3.forward*.004f,p+Vector3.forward*.008f,radius,-1,8);
   }
   void Placket(float top,Color seam,Color button){
    for(int k=0;k<8;k++){
     float y=.044f+.05f*k;
     if(y<top)Panel(seam,-.012f,.012f,y,Mathf.Min(y+.05f,top),.008f,1);
    }
    for(float y=.111f;y<top;y+=.072f)Stud(0,y,.012f,button,.007f);
   }
   void Collar(Color col,float notch){
    // Open collar. Fit each fold over the neck and across the ridge of the shirt.
    for(int k=0;k<5;k++){
     float a=k*.2f,b=a+.2f;
     Vector3 V(float f,int step)=>Fit((.007f+.046f*f)*step*.5f,.445f+.068f*f,.009f);
     for(int j=-2;j<2;j++)
      m.Quad(Dye158(skin,.88f+.084f*a),V(a,j),V(a,j+1),V(b,j+1),V(b,j));
    }
    for(int side=-1;side<=1;side+=2){
     var loop=new Vector3(.066f*side,.522f,.054f);
     var outer=Fit(.104f*side,.474f,.024f);
     var point=Fit(.073f*side,notch,.03f);
     var lapel=Fit(.011f*side,.432f,.023f);
     var ridge=Fit(.053f*side,.463f,.028f);
     m.Tri(thread,lapel,point-Vector3.up*.012f,outer);
     m.Tri(col,ridge,outer,point);
     m.Tri(Color.Lerp(col,thread,.17f),ridge,point,lapel);
     var inner=Fit(.036f*side,.481f,.022f);
     var seam=Fit(.078f*side,.493f,.029f);
     var facing=Color.Lerp(col,ivory,.09f);
     m.Tri(facing,ridge,lapel,inner);
     m.Quad(facing,ridge,inner,seam,outer);
     m.Tri(Dye158(col,.94f),inner,loop,seam);
     m.Tri(col,loop,seam,outer);
     var backEdge=new Vector3(.066f*side,.529f,-.036f);
     m.Quad(col,loop,backEdge,new(.104f*side,.484f,-.048f),seam);
    }
    m.Quad(col,new(-.066f,.529f,-.036f),new(.066f,.529f,-.036f),
     new(.09f,.48f,-.088f),new(-.09f,.48f,-.088f));
   }
   void Pocket(float x,float y,float baseLift,Color cloth){
    float left=x-.047f,right=x+.047f;
    Panel(cloth,left,right,y-.084f,y-.037f,baseLift+.008f);
    Panel(cloth,left,right,y-.037f,y,baseLift+.008f);
    Panel(thread,left,right,y-.024f,y+.004f,baseLift+.012f);
    Panel(Color.Lerp(cloth,ivory,.2f),left,right,y-.018f,y+.008f,baseLift+.015f);
    m.Tri(cloth,Fit(left,y-.018f,baseLift+.015f),Fit(x,y-.041f,baseLift+.021f),Fit(right,y-.018f,baseLift+.015f));
    Stud(x,y-.022f,baseLift+.02f,brass,.006f);
   }
   // A petal is a single folded patch rather than a decal facing the camera.
   void Stitch(float x,float y,float size,Color yarn,float lift){
    var center=Fit(x,y,lift);
    for(int k=0;k<5;k++){
     float a=2*Mathf.PI*k/5;
     float dx=Mathf.Sin(a)*size,dy=Mathf.Cos(a)*size;
     var l=Fit(x+dx*.64f-dy*.26f,y+dy*.64f+dx*.26f,lift+.002f);
     var h=Fit(x+dx*.64f+dy*.26f,y+dy*.64f-dx*.26f,lift+.002f);
     m.Quad(yarn,center,l,Fit(x+dx,y+dy,lift),h);
    }
    m.Ball(brass,center+Vector3.forward*.002f,new(.009f,.008f,.005f),5,3);
   }
   void Neckerchief(Color cloth,int side){
    m.Loft(cloth,14,new(.449f,.116f,.116f,0),new(.468f,.118f,.108f,0),
     new(.504f,.091f,.088f,0),new(.522f,.073f,.074f,-.001f));
    var knot=Fit(.047f*side,.452f,.027f);
    m.Ball(cloth,knot,new(.067f,.06f,.051f),7,4);
    m.Quad(cloth,knot+new Vector3(-.016f,.004f,0),knot+new Vector3(.018f,0,0),
     Fit(.076f*side,.366f,.032f),Fit(.026f*side,.391f,.044f));
    m.Tri(Color.Lerp(cloth,thread,.21f),knot,Fit(.034f*side,.38f,.043f),Fit(0,.412f,.026f));
   }
   switch(id){
    case 0:{
     // Bento. Open canvas fishing vest, pockets for cork floats and a knotted scarf.
     Color vest=C158("#425F54"),rust=C158("#B7462B");
     for(int k=0;k<6;k++)Panel(cotton,-.063f,.063f,.106f+k*.056f,.114f+k*.056f,.007f);
     for(int side=-1;side<=1;side+=2){
      for(int j=1;j<sections.Length-2;j++){
       for(int k=1;k<10;k++){
        if(j>=6&&k>=4&&k<=6)continue;
        Vector3 Edge(int row,int i){
         var v=Ring(row,i*side);
         v.x*=1.043f;v.z*=1.084f;
         if(i==1&&row>6)v.x+=side*(row-6)*.006f;
         return v;
        }
        m.Quad(k==1||j==1?Color.Lerp(vest,thread,.19f):vest,Edge(j,k),Edge(j,k+1),Edge(j+1,k+1),Edge(j+1,k));
        if(k==1)m.Rod(edge,Edge(j,1),Edge(j+1,1),.004f);
       }
      }
      Pocket(.105f*side,.211f,.016f,vest);
     }
     for(int k=0;k<3;k++){
      var p=Fit(-.086f-k*.021f,.337f,.022f);
      m.Rod(edge,p+Vector3.up*.035f,p-Vector3.up*.044f,.004f);
      m.Rod(k==1?rust:cotton,p,p-Vector3.up*.023f,.009f);
     }
     Neckerchief(rust,1);
     break;
    }
    case 1:{
     // Celina. Hand-stitched flowers and a tied, two-tone bib apron.
     var clay=C158("#A0513F");
     for(int s=-1;s<=1;s+=2){
      for(int i=0;i<6;i++){
       float x=s*(.034f+.017f*i);
       Stitch(x,.43f-.044f*Mathf.Sin(Mathf.PI*i/5),.013f,cotton,.014f);
      }
      m.Quad(clay,Fit(s*.075f,.305f,.012f),Fit(s*.099f,.305f,.012f),Fit(s*.145f,.458f,.017f),Fit(s*.119f,.458f,.017f));
      BackStrap(clay,s,-s*.093f,.013f,s==1?.012f:.017f);
      var tie=Fit(0,.099f,.029f,true);
      m.Tri(clay,tie,Fit(s*.075f,.139f,.025f,true),Fit(s*.062f,.075f,.044f,true));
      m.Tri(clay,tie,Fit(s*.066f,.016f,.037f,true),Fit(s*.029f,.032f,.039f,true));
     }
     m.Loft(clay,18,new(.075f,.184f,.142f,0),new(.109f,.181f,.138f,0));
     for(int j=0;j<7;j++){
      float y=.039f+.041f*j;
      Panel(clay,-.103f,.103f,y,y+.041f,.014f,8);
      if(j==5||j==6)Panel(edge,-.103f,.103f,y+.01f,y+.016f,.017f,8);
     }
     Pocket(0,.209f,.014f,clay);
     Collar(cotton,.424f);
     break;
    }
    case 2:{
     // Raimundo. Pencil and insulated tester in the breast pocket.
     Placket(.428f,Color.Lerp(dye,thread,.27f),cotton);
     Collar(edge,.387f);
     for(int s=-1;s<=1;s+=2){
      Pocket(s*.091f,.333f,.005f,dye);
      m.Quad(Color.Lerp(dye,edge,.24f),Fit(0,.385f,.009f,true),Fit(.146f*s,.395f,.009f,true),
       Fit(.143f*s,.471f,.012f,true),Fit(0,.498f,.011f,true));
      for(int k=0;k<3;k++){
       float x=(.047f+k*.04f)*s;
       for(int j=2;j<=8;j++){
        float a=sections[j].x,b=sections[j+1].x;
        m.Rod(Color.Lerp(dye,edge,.4f),Fit(x,a,.003f),Fit(x,b,.003f),.0017f,-1,4);
       }
      }
     }
     for(int k=0;k<2;k++){
      float x=.089f+k*.02f;var p=Fit(x,.335f,.018f);
      var end=Fit(x,.386f-k*.012f,.017f);
      m.Rod(k==0?brass:C158("#B94B31"),p,end,.007f);
      m.Rod(thread,end,end+Vector3.up*.009f,.007f);
     }
     break;
    }
    case 3:{
     // Luzia. Scalloped yoke and a small wood crucifix, following the neckline.
     for(int i=-6;i<=6;i++){
      float x=i*.022f,y=.365f+x*x*3.1f;
      Stitch(x,y,.014f,cotton,.012f);
      if(i<6){
       float y2=.386f+(x+.022f)*(x+.022f)*3.1f;
       m.Rod(edge,Fit(x,y+.021f,.012f),Fit(x+.022f,y2,.012f),.004f,-1,5);
       m.Rod(edge,Fit(x,y+.021f,.012f,true),Fit(x+.022f,y2,.012f,true),.004f,-1,5);
      }
     }
     for(int s=-1;s<=1;s+=2){
      Vector3 StringPoint(float u)=>Fit(s*.071f*(1-u),.495f-u*.184f,.018f);
      for(int i=0;i<8;i++)m.Rod(thread,StringPoint(i/8f),StringPoint((i+1)/8f),.0026f,-1,5);
     }
     var p=Fit(0,.279f,.025f);
     m.Box(hide,p,new(.012f,.068f,.008f));
     m.Box(hide,p+Vector3.up*.012f,new(.043f,.011f,.01f));
     Stud(0,.291f,.025f,brass,.004f);
     break;
    }
    case 4:{
     // Antônio. Cross-body leather strap with brass slide and a canvas field pouch.
     Placket(.41f,edge,brass);
     Pocket(-.091f,.32f,.007f,dye);
     BackStrap(hide,1,-.148f,.021f,.016f);
     for(int i=0;i<8;i++){
      Vector3 Side(int step,float height){
       float a=(.79f+.054f*step)*Mathf.PI*.5f;
       return new(-.188f*Mathf.Sin(a),height,-.138f*Mathf.Cos(a));
      }
      m.Quad(hide,Side(i,.06f),Side(i+1,.06f),Side(i+1,.113f),Side(i,.113f));
     }
     for(int i=0;i<10;i++){
      Vector3 Strap(int step,float offset){
       float t=step*.1f;
       return Fit(.129f-.277f*t+offset,.466f-.378f*t,.017f);
      }
      m.Quad(hide,Strap(i,-.022f),Strap(i,.022f),Strap(i+1,.022f),Strap(i+1,-.022f));
      m.Rod(edge,Strap(i,.017f),Strap(i+1,.017f),.0024f,-1,4);
     }
     m.Box(brass,Fit(.045f,.3526f,.019f),new(.052f,.015f,.013f),Quaternion.Euler(0,0,-36));
     var p=new Vector3(-.111f,.065f,.101f);
     m.Ball(hide,p,new(.151f,.121f,.089f),8,4);
     m.Box(edge,p+new Vector3(0,.027f,.036f),new(.123f,.056f,.024f));
     m.Ball(brass,p+new Vector3(0,.016f,.051f),new(.015f,.015f,.009f),6,3);
     Neckerchief(C158("#415846"),-1);
     break;
    }
    case 6:{
     // Joana's ochre work apron, gathered waist and a hand-stitched wheat border.
     var bib=C158("#CE9659");
     for(int k=0;k<10;k++){
      float y=.033f+k*.033f,a=.119f+.024f*Mathf.Cos(.17f*k);
      Panel(bib,-a,a,y,y+.033f,.012f,8);
      for(int side=-1;side<=1;side+=2)
       m.Rod(edge,Fit(side*a,y,.017f),Fit(side*a,y+.033f,.017f),.0035f,-1,4);
     }
     for(int s=-1;s<=1;s+=2){
      for(int j=0;j<5;j++){
       float x=.097f+j*.006f,y=.363f+j*.028f;
       m.Quad(bib,Fit(s*x,y,.014f),Fit(s*(x+.029f),y,.014f),
        Fit(s*(x+.035f),y+.028f,.014f),Fit(s*(x+.006f),y+.028f,.014f));
      }
      Stud(.108f*s,.338f,.018f,brass);
     }
     Pocket(.061f,.186f,.022f,Dye158(bib,.78f));
     for(int j=-4;j<=4;j++)Stitch(j*.026f,.302f,.011f,cotton,.021f);
     break;
    }
    case 7:{
     // Nilo keeps a graphite pencil under the flap and a leather sling over his shoulder.
     Placket(.423f,edge,cotton);Collar(dye,.409f);
     Pocket(-.092f,.318f,.006f,dye);Pocket(.092f,.318f,.006f,dye);
     BackStrap(hide,-1,-.13f,.021f,.022f);
     for(int j=0;j<11;j++){
      Vector3 P(int n,float x)=>Fit(-.124f+.023f*n+x,.46f-.037f*n,.035f);
      m.Quad(hide,P(j,-.019f),P(j,.019f),P(j+1,.019f),P(j+1,-.019f));
      m.Rod(edge,P(j,.013f),P(j+1,.013f),.002f,-1,4);
     }
     m.Rod(C158("#92392E"),Fit(.078f,.309f,.021f),Fit(.082f,.393f,.019f),.006f);
     m.Rod(brass,Fit(.082f,.383f,.02f),Fit(.082f,.397f,.02f),.0067f);
     break;
    }
    case 5:{
     // Francisca. Fitted oxblood jacket, ivory inset, wide pointed lapels and a brooch.
     for(int j=0;j<6;j++){
      float y=.202f+.047f*j;
      float radius=.013f+.014f*j;
      Panel(cotton,-radius,radius,y,y+.047f,.009f,6);
      for(int s=-1;s<=1;s+=2){
       m.Quad(edge,Fit(s*radius,y,.016f),Fit(s*(radius+.023f),y,.016f),
        Fit(s*(radius+.037f),y+.047f,.016f),Fit(s*(radius+.014f),y+.047f,.016f));
      }
     }
     Placket(.204f,Color.Lerp(thread,dye,.58f),brass);
     Collar(cotton,.403f);
     Stitch(.104f,.355f,.036f,brass,.021f);
     Stud(.104f,.355f,.025f,C158("#244C50"),.011f);
     break;
    }
   }
   m.Mount(actor.transform.Find("Spine"),"Traje158-"+id);
  }
 }
}
