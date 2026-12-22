using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Dimensions are in metres, relative to the RC14 shoulder, elbow, hip and knee pivots.
  static Color Dye158(Color c,float k)=>new Color(c.r*k,c.g*k,c.b*k);
  static Color Twill158(int id)=>C158(id switch {
   0=>"#475C67",1=>"#92493C",2=>"#594837",3=>"#435F66",4=>"#494F39",6=>"#683C35",7=>"#404A39",_=>"#613936"
  });

  static void Limbs158(VillageResident10 actor,int id){
   var spine=actor.transform.Find("Spine");
   bool skirt=(id is 1 or 3 or 5 or 6);
   var denim=Twill158(id);
   var hide=C158(id==4?"#4D3725":"#57372C");
   var thread=Trim158(id);
   var belt=new CastMesh();
   if(skirt){
    Skirt158(spine,id,denim,thread);
   }else{
    // Saddle under the waist joins the two trouser legs without a waist-level gap.
    belt.Loft(denim,12,new(-.172f,.11f,.086f,0),new(-.139f,.165f,.112f,-.006f),
     new(-.062f,.19f,.137f,-.007f),new(-.01f,.185f,.128f,0),new(.052f,.175f,.12f,0));
   }
   float width=skirt?.172f:.19f;
   float depth=skirt?.128f:.134f;
   var band=skirt?Dye158(denim,.72f):hide;
   belt.Loft(band,16,new(-.004f,width,depth,0),new(.026f,width+.001f,depth+.001f,0),
    new(.041f,width-.003f,depth-.002f,0));
   if(!skirt){
    var bronze=C158(id==2?"#CCAC6B":"#B18C59");
    belt.Box(bronze,new(0,.018f,depth),new(.062f,.043f,.014f));
    belt.Box(hide,new(0,.018f,depth+.007f),new(.048f,.03f,.008f));
    belt.Box(bronze,new(.016f,.018f,depth+.013f),new(.029f,.006f,.007f));
    for(int side=-1;side<=1;side+=2){
     belt.Box(denim,new(side*.101f,.02f,.111f),new(.015f,.054f,.015f),Quaternion.Euler(0,side*26,0));
     belt.Rod(Dye158(denim,.71f),new(side*.108f,-.009f,.105f),new(side*.172f,-.095f,.052f),.007f,.004f,4);
    }
    belt.Rod(Dye158(denim,.71f),new(.006f,-.005f,.129f),new(.012f,-.119f,.113f),.003f,.004f,4);
   }
   belt.Mount(spine,"Cintura158-"+id);
   foreach(Transform joint in spine)
    if(joint.name=="Shoulder")Sleeve158(joint,id,joint.localPosition.x>0?1:-1);
   foreach(Transform hip in actor.transform)
    if(hip.name=="Hip")Trousers158(hip,id,hip.localPosition.x>0?1:-1,skirt,denim);
  }

  // One mesh so the original Drape animation can still deform every pleat and hem together.
  static void Skirt158(Transform spine,int id,Color dyed,Color braid){
   var cloth=new CastMesh();
   int sides=id==1?24:id==3?20:28;
   float hem=id==1?-.543f:id==3?-.476f:-.57f;
   float flare=id==1?.282f:id==3?.306f:.263f;
   Vector3 Fold(int i,float h){
    float a=i*(Mathf.PI*2/sides),u=Mathf.InverseLerp(.042f,hem,h);
    float w=Mathf.Lerp(.163f,flare,u);
    float k=i%2==0?1f:1-u*(id==3?.098f:.07f);
    float d=Mathf.Lerp(.123f,.236f,u);
    return new(w*Mathf.Sin(a)*k,h+.008f*Mathf.Sin(a*4+id)*u*u,d*Mathf.Cos(a)*k);
   }
   float[] rows={hem,hem+.016f,hem+.031f,hem+.067f,hem+.079f,-.298f,-.157f,-.04f,.042f};
   for(int i=0;i<sides;i++){
    for(int j=0;j<rows.Length-1;j++){
     float a=rows[j],b=rows[j+1];
     var fill=j==1||j==3&&id!=5?braid:dyed;
     if(id==1&&j==2&&i%2==1)fill=C158("#DAAF77");
     if(id==3&&(i%5==3||i%5==4)&&j>=4)fill=Color.Lerp(fill,braid,.19f);
     cloth.Quad(Dye158(fill,i%2==1?.86f:1),Fold(i,a),Fold(i+1,a),Fold(i+1,b),Fold(i,b));
    }
   }
   cloth.Mount(spine,"Saia158-"+id).name="Saia de algodão";
  }

  static void Sleeve158(Transform pivot,int id,int side){
   var arm=new CastMesh();
   Color shirt=Shirt158(id),skin=Skin158(id),binding=Trim158(id);
   float length=id switch{0=>.188f,1=>.169f,2=>.244f,3=>.222f,4=>.237f,_=>.199f};
   bool puff=id==1||id==3;
   float r=(id is 1 or 3 or 5 or 6)?.049f:id==2?.055f:.059f;
   float billow=puff?.081f:r+.011f;
   // Bare upper arm tucks inside the cloth. Rounded end overlaps the forearm as it turns.
   arm.Loft(skin,8,new(-.324f,.028f,.024f,-.007f),new(-.303f,r*.83f,r*.92f,-.004f),
    new(-.266f,r*.9f,r,0),new(-.203f,r,r*1.08f,.004f),new(-.125f,r*.98f,r,.002f));
   arm.Loft(shirt,10,new(-length,r+.014f,r+.018f,0),new(-length+.038f,billow,billow+.005f,.004f),
    new(-.079f,billow*.986f,billow+.009f,0),new(-.025f,.071f,.08f,0),
    new(.009f,.066f,.076f,0),new(.035f,.051f,.06f,0),new(.054f,.022f,.034f,-.003f));
   float w=r+.017f;
   if(id==2||id==4){
    // Stacked, uneven turns of a rolled work sleeve.
    arm.Loft(Dye158(shirt,.72f),10,new(-length-.012f,w,w+.004f,0),new(-length+.042f,w+.01f,w+.015f,0));
    for(int j=0;j<2;j++){
     float y=-length+j*.025f;
     float a=w+.012f+.004f*j;
     arm.Loft(j==1?shirt:Color.Lerp(binding,shirt,.57f),10,new(y-.009f,a-.008f,a,0),
      new(y,a,a+.003f,0),new(y+.014f,a-.003f,a,.002f));
    }
   }else{
    arm.Loft(binding,10,new(-length-.013f,w-.012f,w-.009f,0),new(-length-.01f,w,w+.004f,0),
     new(-length+.009f,w+.003f,w+.008f,0),new(-length+.014f,w-.004f,w+.002f,0));
   }
   // Raised seams over the outside shoulder.
   arm.Rod(Dye158(shirt,.78f),new(side*.061f,.026f,0),new(side*billow,-.079f,0),.0026f,.003f,4);
   arm.Rod(Dye158(shirt,.78f),new(side*billow,-.079f,0),new(side*billow,-length+.041f,.004f),.003f,.0024f,4);
   string suffix=id+(side<0?"E":"D");
   arm.Mount(pivot,"Manga158-"+suffix);
   var elbow=pivot.Find("Elbow");
   var fore=new CastMesh();
   float u=r*.9f;
   fore.Loft(skin,9,new(-.239f,.024f,.027f,0),new(-.21f,.029f,.034f,0),
    new(-.168f,u*.62f,u*.76f,0),new(-.085f,u,u*1.06f,-.003f),
    new(-.031f,u*1.04f,u*1.11f,-.006f),new(.011f,u*.95f,u,-.006f),new(.043f,.031f,.035f,-.003f));
   if(id==2&&side<0||id==5&&side>0){
    // Raimundo's watch or a brass bangle for Francisca.
    var gold=C158("#CB9D59");
    fore.Loft(id==2?C158("#4C3329"):gold,10,new(-.206f,.035f,.04f,0),new(id==2?-.181f:-.195f,.036f,.041f,0));
    if(id==2){
     fore.Rod(gold,new(-.03f,-.193f,0),new(-.041f,-.193f,0),.021f,.021f,10);
     fore.Rod(C158("#F0DEC4"),new(-.041f,-.193f,0),new(-.044f,-.193f,0),.017f,.017f,10);
     fore.Rod(C158("#2E2D27"),new(-.045f,-.193f,0),new(-.045f,-.186f,.007f),.0017f,.001f,4);
    }
   }
   Hand158(fore,skin,side,id==0&&side>0,(id is 1 or 3 or 5 or 6)?.91f:1);
   fore.Mount(elbow,"Pulso158-"+suffix);
  }
  static void Hand158(CastMesh m,Color skin,int side,bool fishing,float scale){
   // x grows towards the back of the hand. In the fishing grip the palm is offset
   // so that the rod passes between it and the pads of the curled fingers.
   Vector3 P(float x,float y,float z)=>new(side*x*scale,-.213f-y*scale,z*scale);
   var warm=Color.Lerp(skin,C158("#C47F5D"),.18f);
   var nails=Color.Lerp(skin,C158("#FFE6CA"),.31f);
   float back=fishing?.023f:.003f;
   m.Ball(skin,P(back,.052f,0),new Vector3(.049f,.115f,.088f)*scale,8,5);
   m.Ball(warm,P(back-.01f,.044f,.022f),new Vector3(.044f,.077f,.052f)*scale,7,4);
   for(int k=0;k<4;k++){
    float z=.031f-.0208f*k;
    float length=k switch{0=>.069f,1=>.075f,2=>.071f,_=>.056f};
    float r=(.0116f-k*.00068f)*scale;
    float h=.086f-(k==3?.011f:0);
    Vector3 baseJoint,bend,tip;
    if(fishing){
     // Four stacked curls around the shaft, with the index above the rest.
     h=.037f+.019f*k;
     baseJoint=P(.027f,h,-.012f);bend=P(.002f,h+.002f,-.031f);tip=P(-.022f,h+.004f,-.013f);
    }else{
     baseJoint=P(.004f,h,z);
     bend=P(-.001f-k*.002f,h+length*.54f,z*1.08f);
     tip=P(-.018f-k*.005f,h+length,z*1.01f+.001f);
    }
    m.Rod(skin,baseJoint,bend,r,r*.94f,6);
    m.Ball(warm,bend,Vector3.one*(2*r),6,3);
    m.Rod(warm,bend,tip,r*.95f,r*.72f,6);
    m.Ball(warm,tip,Vector3.one*(1.46f*r),5,3);
    if(!fishing){
     Vector3 nail=Vector3.Lerp(tip,bend,.18f)+new Vector3(side*r*.64f,-.004f,0);
     m.Ball(nails,nail,new Vector3(.004f,.014f,.011f)*scale,5,3,Quaternion.Euler(0,0,-side*36));
    }
   }
   var root=P(back-.007f,.029f,.028f);
   var middle=fishing?P(.004f,.052f,.033f):P(-.017f,.059f,.046f);
   var end=fishing?P(-.024f,.069f,.017f):P(-.036f,.088f,.051f);
   m.Rod(skin,root,middle,.022f*scale,.015f*scale,7);
   m.Rod(warm,middle,end,.015f*scale,.011f*scale,6);
   m.Ball(warm,end,Vector3.one*(.022f*scale),6,4);
  }

  static void Trousers158(Transform hip,int id,int side,bool dress,Color cloth){
   string suffix=id+(side<0?"E":"D");
   var thigh=new CastMesh();var shin=new CastMesh();
   var shade=Dye158(cloth,.79f);var faded=Dye158(cloth,1.15f);
   var skin=Skin158(id);
   if(!dress){
    // Separate trouser blocks overlap behind the kneecap, including at full stride.
    float hipWidth=id==4?.093f:.088f;
    thigh.Loft(cloth,10,new(-.478f,.045f,.047f,0),new(-.445f,.074f,.079f,0),
     new(-.392f,.074f,.078f,.009f),new(-.372f,.081f,.086f,.006f),
     new(-.33f,.077f,.081f,.009f),new(-.201f,.084f,.097f,.009f),
     new(-.087f,hipWidth,.112f,0),new(.011f,hipWidth,.114f,-.007f),
     new(.057f,.077f,.09f,0));
    // Welt at the outside seam and worn knee patches on the guide's trousers.
    thigh.Rod(shade,new(side*hipWidth,-.084f,0),new(.078f*side,-.34f,.006f),.0036f,.003f,4);
    if(id==4){
     thigh.Quad(faded,new(-.051f,-.409f,.072f),new(.05f,-.397f,.074f),
      new(.048f,-.302f,.087f),new(-.047f,-.309f,.088f));
    }
   }else{
    // Dark fabric under the pleats prevents skin from poking through the moving hem.
    thigh.Loft(shade,8,new(-.441f,.045f,.046f,0),new(-.396f,.054f,.054f,0),
     new(-.123f,.063f,.072f,0),new(.016f,.064f,.074f,-.008f));
   }
   thigh.Mount(hip,"Coxa158-"+suffix);
   if(dress||id==0){
    shin.Loft(skin,9,new(-.408f,.033f,.036f,0),new(-.344f,.036f,.041f,-.007f),
     new(-.285f,.032f,.036f,-.012f),new(-.158f,.051f,.065f,-.02f),
     new(-.096f,.058f,.064f,-.016f),new(-.018f,.05f,.059f,0),new(.046f,.039f,.048f,0));
   }
   if(!dress){
    float length=id==0?.12f:id==4?.225f:.351f;
    float width=id==2?.072f:.077f;
    shin.Loft(cloth,10,new(-length,width,.081f,-.003f),new(-length+.044f,width-.004f,.085f,-.009f),
     new(-.052f,.072f,.084f,-.002f),new(-.016f,.077f,.085f,.001f),
     new(.025f,.074f,.076f,.004f),new(.059f,.046f,.047f,0));
    if(id==2){
     shin.Loft(shade,10,new(-.353f,.073f,.085f,0),new(-.344f,.075f,.086f,0));
     shin.Rod(faded,new(0,-.058f,.082f),new(0,-.336f,.084f),.0026f,.002f,4);
    }else if(id==0){
     for(int j=0;j<2;j++){
      float y=-length-.032f+j*.036f;
      shin.Loft(j==1?cloth:faded,10,new(y,.078f,.084f,-.009f),new(y+.012f,.09f,.092f,-.008f),
       new(y+.038f,.082f,.09f,-.006f));
     }
    }
   }
   Shoes158(shin,id,skin);
   shin.Mount(hip.Find("Knee"),"Passo158-"+suffix);
  }

  static void Shoes158(CastMesh m,int id,Color skin){
   var leather=C158(id switch {0=>"#7A5031",1=>"#87482D",2=>"#55382D",3=>"#975B3E",4=>"#373A31",_=>"#54342E"});
   var welt=Dye158(leather,1.23f);var rubber=C158("#292321");
   bool sandal=id==0||id==1||id==6;
   float foot=(id is 1 or 3 or 5 or 6)?.94f:1f;
   m.Loft(rubber,12,new(-.445f,.061f*foot,.126f*foot,.057f),new(-.436f,.066f*foot,.136f*foot,.057f),
    new(-.421f,.066f*foot,.135f*foot,.057f));
   m.Loft(welt,12,new(-.422f,.066f*foot,.135f*foot,.057f),new(-.411f,.064f*foot,.131f*foot,.057f));
   if(sandal){
    m.Loft(skin,10,new(-.413f,.061f,.094f,.032f),new(-.39f,.057f,.104f,.036f),
     new(-.349f,.04f,.047f,.005f),new(-.323f,.031f,.035f,0));
    for(int k=0;k<5;k++){
     float x=(k-2)*.0192f;
     float z=.155f-Mathf.Abs(x)*.42f;
     m.Ball(skin,new(x,-.396f,z),new Vector3(.023f,.031f,.055f)*foot,6,3);
    }
    for(int j=0;j<2;j++){
     float s=j==0?1:-1;
     Vector3 Heel(int n,float u){
      float a=n*Mathf.PI/8;
      return new(.062f*Mathf.Cos(a),-.416f+.058f*Mathf.Sin(a),.085f+s*.034f*Mathf.Cos(a)+u);
     }
     for(int i=0;i<8;i++)m.Quad(j==0?leather:welt,Heel(i,0),Heel(i+1,0),Heel(i+1,.023f),Heel(i,.023f));
    }
   }else{
    m.Loft(leather,12,new(-.414f,.064f*foot,.13f*foot,.055f),new(-.383f,.064f*foot,.126f*foot,.055f),
     new(-.367f,.06f*foot,.109f*foot,.045f),new(-.332f,.051f,.065f,.009f),
     new(-.318f,.05f,.058f,.002f));
    if(id==4){
     m.Loft(leather,10,new(-.359f,.055f,.072f,.012f),new(-.299f,.058f,.064f,-.006f),
      new(-.23f,.083f,.093f,-.004f),new(-.192f,.085f,.099f,-.008f));
     m.Loft(welt,10,new(-.212f,.089f,.103f,-.008f),new(-.191f,.089f,.104f,-.008f));
    }else if(id==2||id==7){
     for(int j=0;j<3;j++){
      Vector3 p=new(0,-.345f-.008f*j,.084f+.014f*j);
      m.Rod(welt,p-Vector3.right*.034f,p+Vector3.right*.034f,.003f,.003f,5);
     }
    }else{
     m.Loft(welt,10,new(-.333f,.054f,.067f,.009f),new(-.316f,.051f,.061f,.007f));
     m.Box(C158("#BD9562"),new(.039f,-.326f,.042f),new(.014f,.019f,.012f));
    }
   }
  }
 }
}
