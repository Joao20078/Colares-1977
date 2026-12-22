using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Local axes of the old counter face +Z. Other pieces face the door at -Z.
  static class Housewares159 {
   static readonly Color Cedar=C158("#844831"),Ipe=C158("#48291F"),Honey=C158("#B37A4A"),
    Reed=C158("#DEAE66"),Milk=C158("#F3E4BA"),Copper=C158("#D99949"),Iron=C158("#343233"),
    Clay=C158("#C36038"),Glass=C158("#4D7972"),Blue=C158("#284760"),Tea=C158("#44281E");
   static readonly Color[] dyes={C158("#1F6666"),C158("#983B32"),C158("#315079"),C158("#807D3D")};
   static Vector3 V(float x,float y,float z)=>new(x,y,z);
   static void Pot(CastMesh m,Vector3 o,float r,float h,Color c,bool handle=false){
    Vector3 P(float a,float y)=>o+V(0,y*h,0)+Vector3.right*(a*r);
    m.Rod(c,o,P(0,.13f),r*.53f,r*.82f,10);
    m.Rod(c,P(0,.13f),P(0,.62f),r*.82f,r,10);
    m.Rod(c,P(0,.62f),P(0,.87f),r,r*.62f,10);
    m.Rod(Milk,P(0,.51f),P(0,.59f),r*1.014f,r*1.04f,10);
    m.Rod(c,P(0,.87f),P(0,1),r*.58f,r*.71f,10);
    m.Rod(Ipe,P(0,1),P(0,1.008f),r*.54f);
    if(handle){
     m.Rod(c,P(.55f,.93f),P(1.33f,.84f),.014f);
     m.Rod(c,P(1.33f,.84f),P(1.37f,.54f),.014f);
     m.Rod(c,P(1.37f,.54f),P(.87f,.35f),.014f);
    }
   }
   static void Pull(CastMesh m,Vector3 p){
    m.Rod(Ipe,p,p+V(0,0,.042f),.025f,.014f);
    m.Ball(Copper,p+V(0,0,.044f),V(.074f,.063f,.047f),8,4);
   }
   static CastMesh Cabinet(){
    var m=new CastMesh();
    m.Box(Ipe,V(0,.004f,-.21f),V(.78f,.866f,.029f));
    foreach(int side in new[]{-1,1}){
     m.Box(Cedar,V(side*.378f,0,0),V(.043f,.899f,.45f));
     m.Box(Honey,V(side*.374f,-.02f,.222f),V(.049f,.85f,.019f));
     m.Box(Ipe,V(side*.245f,.552f,-.165f),V(.043f,.188f,.048f));
    }
    foreach(float h in new[]{-.368f,-.036f,.3f,.44f})
     m.Box(h>.42f?Honey:Cedar,V(0,h,0),V(h>.42f?.866f:.767f,.034f,h>.42f?.472f:.443f));
    m.Box(Ipe,V(0,-.409f,.147f),V(.75f,.08f,.07f));
    for(int j=0;j<3;j++)Pot(m,V(-.23f+j*.224f,-.35f,.043f),.091f,.21f+j*.025f,j==1?Clay:Glass);
    for(int j=0;j<6;j++)m.Rod(j%2==0?Blue:Milk,V(-.148f,j*.023f-.019f,0),V(-.148f,j*.023f+.004f,0),.112f,.145f,10);
    Pot(m,V(.16f,-.019f,0),.101f,.236f,Milk,true);
    // Wood wall bracket and low porcelain pendant above the switches.
    m.Box(Ipe,V(0,.823f,-.188f),V(.111f,.48f,.042f));
    m.Box(Honey,V(0,1.07f,-.062f),V(.116f,.046f,.294f));
    m.Rod(Iron,V(0,1.05f,.078f),V(0,.988f,.078f),.019f);
    m.Rod(Glass,V(0,.937f,.078f),V(0,1.015f,.078f),.146f,.047f,12);
    m.Rod(Milk,V(0,.924f,.078f),V(0,.937f,.078f),.15f,.146f,12);
    return m;
   }
   static CastMesh Shutter(int kind){
    var m=new CastMesh();var color=dyes[kind];
    m.Box(Ipe,Vector3.zero,V(.779f,.65f,.036f));
    foreach(int sign in new[]{-1,1}){
     m.Box(Honey,V(0,sign*.293f,.021f),V(.76f,.055f,.036f));
     m.Box(Cedar,V(sign*.349f,0,.023f),V(.068f,.628f,.045f));
     m.Rod(Iron,V(-.39f,.197f*sign-.046f,.018f),V(-.39f,.197f*sign+.046f,.018f),.018f);
     float x=sign*.155f;
     m.Box(color,V(x,0,.019f),V(.278f,.48f,.018f));
     for(int i=0;i<7;i++){
      if(kind%2==0)m.Box(Dye158(color,i%2==0?1.24f:1.1f),V(x,i*.065f-.19f,.034f),V(.26f,.054f,.02f),Quaternion.Euler(20,0,0));
      else m.Box(i%2==0?Reed:Honey,V(x,(i-3)*.052f,.042f),V(.034f*(4-Mathf.Abs(i-3)),.047f,.008f));
     }
    }
    Pull(m,V(.349f,.032f,.046f));
    return m;
   }
   static CastMesh Drawer(){
    var m=new CastMesh();
    m.Box(Cedar,V(0,0,.049f),V(.72f,.124f,.052f));
    m.Box(Honey,V(0,0,.077f),V(.642f,.078f,.018f));
    m.Box(Ipe,V(0,-.049f,-.149f),V(.674f,.018f,.37f));
    m.Box(Honey,V(0,0,-.326f),V(.67f,.099f,.017f));
    foreach(int i in new[]{-1,1}){
     m.Box(Cedar,V(.327f*i,0,-.152f),V(.019f,.1f,.362f));Pull(m,V(i*.215f,0,.081f));
    }
    for(int i=0;i<4;i++){
     float x=i*.072f-.14f;
     m.Rod(Honey,V(x,-.024f,-.055f),V(x+.026f,-.024f,-.202f),.012f,.008f);
     m.Ball(i==1?Honey:Iron,V(x+.03f,-.024f,-.228f),V(.052f,.02f,.067f),6,4);
    }
    return m;
   }
   static CastMesh Parcel(){
    var m=new CastMesh();
    m.Box(Cedar,Vector3.zero,V(.226f,.191f,.226f));
    for(int i=0;i<3;i++)m.Box(i==0?Reed:Honey,V(0,.096f,i*.076f-.076f),V(.229f,.008f,.072f));
    foreach(float x in new[]{-.072f,.072f}){
     m.Box(Ipe,V(x,0,0),V(.024f,.202f,.232f));
     m.Box(Reed,V(x,0,.117f),V(.016f,.087f,.006f));
    }
    m.Box(Milk,V(0,-.012f,.114f),V(.091f,.054f,.007f));
    m.Rod(Clay,V(0,-.012f,.116f),V(0,-.012f,.12f),.019f);
    return m;
   }
   static CastMesh Chest(bool top){
    var m=new CastMesh();
    if(top){
     for(int i=0;i<5;i++)m.Box(i%2==0?Honey:Cedar,V(0,.011f,-.424f+.1f*i),V(.876f,.043f,.098f));
     foreach(int side in new[]{-1,1}){
      m.Box(Iron,V(side*.319f,.016f,-.224f),V(.037f,.052f,.51f));
      for(int j=0;j<4;j++)m.Ball(Copper,V(side*.319f,.042f,-.425f+j*.138f),V(.025f,.012f,.025f),5,3);
     }
     m.Box(Copper,V(0,-.023f,-.48f),V(.09f,.08f,.018f));
     m.Rod(Ipe,V(0,-.037f,-.492f),V(0,-.037f,-.52f),.014f);
    }else{
     for(int side=-1;side<=1;side+=2){
      float a=side*.38f;
      for(int z=-1;z<=1;z+=2){
       m.Rod(Ipe,V(a,.006f,.191f*z),V(a,.594f,.191f*z),.028f,.047f,6);
       m.Rod(Honey,V(a,.33f,.191f*z),V(a,.398f,.191f*z),.058f,.046f,6);
      }
      m.Box(Cedar,V(side*.407f,.727f,0),V(.028f,.286f,.466f));
      for(int k=0;k<3;k++)m.Box(k==1?Cedar:Honey,V(0,.633f+.092f*k,side*.218f),V(.8f,.089f,.033f));
      m.Box(Iron,V(side*.315f,.724f,-.236f),V(.037f,.282f,.009f));
      m.Box(Copper,V(side*.315f,.64f,-.244f),V(.021f,.025f,.009f));
     }
     m.Box(Ipe,V(0,.579f,0),V(.85f,.046f,.469f));
     m.Box(Cedar,V(0,.19f,0),V(.83f,.034f,.432f));
     m.Rod(Reed,V(-.077f,.21f,0),V(-.077f,.345f,0),.136f,.19f,11);
     m.Rod(Cedar,V(-.077f,.345f,0),V(-.077f,.364f,0),.187f,.194f,11);
     m.Rod(Tea,V(-.077f,.364f,0),V(-.077f,.368f,0),.169f,.169f,11);
    }
    return m;
   }
   static CastMesh Belongings(int kind,bool inside){
    var m=new CastMesh();
    // The little repair supplies below the lid and the work above the ledge
    // share shapes, but the ledge is taller and viewed from across the room.
    Vector3 o=inside?V(0,.605f,0):V(1.53f,1.621f,2.65f);
    Vector3 P(float x,float y,float z)=>o+V(x,y,z);
    if(kind==0){
     for(int i=0;i<3;i++){
      float x=-.22f+i*.19f;
      m.Rod(Reed,P(x,0,0),P(x,.089f,0),.069f,.09f);
      m.Rod(Clay,P(x,.089f,0),P(x,.151f,0),.09f,.062f);
      m.Rod(Ipe,P(x,.151f,0),P(x,.212f,0),.022f,.019f);
     }
     if(!inside){
      // A string of cork floats and diamond net draped over the rail.
      Vector3 Net(int i,int j)=>V(1.53f+i*.079f,1.584f-j*.112f+.009f*i*i,2.446f+.017f*j);
      for(int i=-4;i<=4;i++){
       m.Ball(i%2==0?Reed:Clay,Net(i,0),V(.089f,.096f,.081f),6,3);
       for(int j=0;j<4;j++){
        int k=i+(j%2==0?0:1);
        if(k<4)m.Rod(Milk,Net(k,j),Net(k+1,j+1),.005f,-1,3);
        if(k>-4)m.Rod(Milk,Net(k,j),Net(k-1,j+1),.005f,-1,3);
       }
      }
     }
    }else if(kind==1){
     for(int i=-2;i<=2;i++){
      float x=i*.131f,h=i%2==0?.157f:.114f;
      m.Rod(Reed,P(x,0,0),P(x,h,0),.056f,.056f);
      m.Rod(dyes[(i+2)%4],P(x,.014f,0),P(x,h-.014f,0),.048f);
      m.Rod(Ipe,P(x,h,0),P(x,h+.017f,0),.015f);
     }
     if(!inside){
      // Tambour frame and hanging skeins.
      for(int i=-1;i<=1;i++){
       float x=.232f*i;
       Vector3 Q(int j)=>P(x+.095f*Mathf.Sin(j*Mathf.PI/6),.41f+.104f*Mathf.Cos(j*Mathf.PI/6),.053f);
       for(int j=0;j<12;j++)m.Rod(i==0?Honey:Milk,Q(j),Q(j+1),.013f,-1,4);
       m.Rod(Copper,P(x,.512f,.02f),P(x,.512f,.165f),.015f);
       m.Rod(dyes[i+1],P(x,.319f,.047f),P(x-.026f,.181f,.04f),.007f,.036f);
      }
     }
    }else if(kind==2){
     if(inside){
      for(int i=-1;i<=1;i++)Pot(m,P(i*.21f,0,0),.083f,.178f,i==0?Blue:Milk,true);
     }else{
      // Two-chamber clay filter, lid and porcelain tap.
      var center=P(-.12f,0,0);
      for(int j=0;j<2;j++){
       Vector3 a=center+Vector3.up*j*.225f;
       m.Rod(Clay,a,a+Vector3.up*.201f,.133f,.164f,12);
       m.Rod(Cedar,a+Vector3.up*.201f,a+Vector3.up*.225f,.172f,.164f,12);
       m.Rod(Milk,a+Vector3.up*.146f,a+Vector3.up*.158f,.16f,.16f,12);
      }
      m.Rod(Honey,P(-.12f,.45f,0),P(-.12f,.49f,0),.174f,.045f,10);
      m.Ball(Ipe,P(-.12f,.499f,0),V(.06f,.05f,.06f));
      m.Rod(Milk,P(-.12f,.088f,-.126f),P(-.12f,.088f,-.227f),.02f);
      m.Rod(Milk,P(-.12f,.115f,-.223f),P(-.12f,.043f,-.223f),.017f);
      Pot(m,P(.196f,0,0),.092f,.19f,Glass,true);
     }
    }else{
     for(int i=-1;i<=1;i++){
      float x=i*.228f,h=i==0&&!inside?.322f:.184f;
      m.Rod(Reed,P(x,0,0),P(x,h,0),.074f,.112f,10);
      for(int j=1;j<=4;j++)m.Rod(j%2==0?Honey:Cedar,P(x,h*j/4-.012f,0),P(x,h*j/4,0),.079f+j*.01f);
      m.Ball(Milk,P(x,h,0),V(.199f,.065f,.199f));
     }
     if(!inside)for(int i=0;i<4;i++){
      float x=i*.15f-.211f;
      m.Rod(Honey,P(x,.594f,.075f),P(x+.06f,.391f,.082f),.012f);
      m.Ball(i%2==0?Reed:Clay,P(x+.068f,.356f,.08f),V(.081f,.126f,.056f));
     }
    }
    return m;
   }
   static CastMesh Walls(){
    var m=new CastMesh();
    // A hanging plate rack set into battens at the back, plus a wash set above the shelving.
    m.Box(Ipe,V(1.53f,1.975f,2.847f),V(.917f,.911f,.041f));
    for(int i=0;i<7;i++)m.Box(i%2==0?Glass:Blue,V(1.154f+i*.125f,1.975f,2.813f),V(.117f,.842f,.036f));
    foreach(float y in new[]{1.59f,2.388f})m.Box(Honey,V(1.53f,y,2.677f),V(.945f,.062f,.356f));
    foreach(float x in new[]{1.114f,1.944f})
     m.Rod(Cedar,V(x,1.589f,2.532f),V(x,2.38f,2.532f),.027f,.02f);
    m.Box(Cedar,V(2.631f,1.87f,2.731f),V(1.025f,.068f,.242f));
    m.Box(Glass,V(2.631f,1.861f,2.603f),V(1.025f,.057f,.023f));
    Pot(m,V(2.37f,1.906f,2.702f),.109f,.333f,Milk,true);
    m.Rod(Milk,V(2.827f,1.907f,2.7f),V(2.827f,2.055f,2.7f),.115f,.183f,12);
    m.Rod(Blue,V(2.827f,2.055f,2.7f),V(2.827f,2.07f,2.7f),.183f,.186f,12);
    // Brackets under both shelves.
    foreach(float x in new[]{1.17f,1.89f,2.251f,3.019f}){
     float h=x<2?1.56f:1.834f;
     m.Rod(Cedar,V(x,h-.233f,2.872f),V(x,h,2.579f),.028f,-1,4);
    }
    return m;
   }
   static CastMesh Kitchen(){
    var m=new CastMesh();
    // Enamel stove latch, fascia, pilot window and vent grille.
    foreach(float x in new[]{.417f,.883f})m.Rod(Iron,V(x,.56f,2.144f),V(x,.56f,2.065f),.022f);
    m.Rod(Milk,V(.399f,.56f,2.062f),V(.901f,.56f,2.062f),.023f);
    for(int i=0;i<3;i++)m.Box(Iron,V(.65f,.063f+i*.026f,2.158f),V(.42f,.013f,.025f));
    m.Box(Copper,V(.65f,.176f,2.132f),V(.196f,.041f,.022f));
    for(int i=0;i<4;i++)m.Rod(Milk,V(.429f+i*.147f,.711f,2.099f),V(.429f+i*.147f,.739f,2.097f),.005f);
    // Peg rail and cooking spoons.
    m.Box(Ipe,V(.66f,2.122f,2.829f),V(.814f,.07f,.095f));
    for(int i=-1;i<=1;i++){
     float x=.66f+i*.279f;
     m.Rod(Copper,V(x,2.12f,2.81f),V(x,2.12f,2.688f),.014f);
     m.Rod(Honey,V(x,2.13f,2.709f),V(x+.047f,1.84f,2.709f),.014f);
     m.Ball(i==0?Iron:Reed,V(x+.05f,1.827f,2.709f),V(.084f,.13f,.045f));
    }
    return m;
   }
   static CastMesh Linen(int index,bool table){
    var m=new CastMesh();
    Color dye=dyes[index],stripe=index%2==0?Clay:Blue;
    void Weave(int count,int rows,Func<int,int,Vector3> pt){
     for(int j=0;j<rows;j++)for(int i=0;i<count;i++){
      int hem=Math.Min(j,rows-j-1);
      int x=Math.Abs((i+index)%6*2-5),y=Math.Abs(j%6*2-5);
      Color c=hem==1||i==0||i==count-1?Reed:hem==2||hem==0?stripe:
        x+y==6?Milk:x+y<6?stripe:dye;
      m.Quad(Dye158(c,.925f+.075f*Mathf.Cos(i*2+j*.7f)),pt(i,j),pt(i,j+1),pt(i+1,j+1),pt(i+1,j));
     }
    }
    if(table){
    // A folded front valance. Leave the tabletop and its paper trail available.
    Weave(24,10,(i,j)=>V(.915f+.0611f*i,.521f+.028f*j+.018f*Mathf.Sin(1.33f*i)*(1-j*.1f),
      .449f+.014f*Mathf.Sin(i*1.61f)));
    m.Box(dye,V(1.65f,.795f,.478f),V(1.468f,.016f,.082f));
     return m;
    }
    Weave(18,24,(i,j)=>V(-.615f+1.23f*i/18,.031f,-1.689f+1.78f*j/24));
    for(int side=-1;side<=1;side+=2)
     for(int i=0;i<23;i++){
      float x=-.597f+i*.054f,z=-.8f+side*.889f;
      m.Rod(i%3==0?Milk:Reed,V(x,.03f,z),V(x+.016f,.011f,z+side*.068f),.008f,-1,3);
     }
    // Tuck both edges down over the sides of the bed.
    Weave(24,18,(i,j)=>{
     float edge=Mathf.Max(0,Mathf.Abs(i-12)-8);
     float x=Mathf.Clamp((i-12)*.0655f,-.526f,.526f);
     return V(-2.35f+x+Mathf.Sin(j*2)*edge*.003f,.61f+.01f*Mathf.Cos(i*2)-edge*.079f,.31f+j*.076f);
    });
    // Tie-back along the left side of the headboard.
    m.Rod(Honey,V(-3.223f,2.399f,2.433f),V(-1.715f,2.399f,2.433f),.023f);
    for(int side=-1;side<=1;side+=2){
     Vector3 Fall(int i,int j){
      float v=j/12f;
      float width=.265f+.221f*v-.219f*Mathf.Sin(v*Mathf.PI);
      return V(-2.407f+side*(.713f-i*width/8),.618f+1.76f*v+.023f*Mathf.Sin(i),
        2.411f+.034f*Mathf.Cos(i*2.61f+v));
     }
     for(int i=0;i<8;i++)for(int j=0;j<12;j++)
      m.Quad(Dye158(j==4||i==7?Reed:i%2==0?dye:Milk,.83f+.12f*Mathf.Cos(i)),Fall(i,j),Fall(i+1,j),Fall(i+1,j+1),Fall(i,j+1));
    }
    return m;
   }
   static CastMesh RiverPrint(int index){
    var m=new CastMesh();
    Vector3 P(float u,float v,float d=0)=>V(d,v,u);
    m.Box(Ipe,P(0,0,-.018f),V(.078f,.826f,1.38f));
    m.Box(Milk,P(0,0,.024f),V(.011f,.746f,1.298f));
    m.Box(index==0?Clay:Blue,P(0,.122f,.034f),V(.009f,.374f,1.19f));
    m.Box(Glass,P(0,-.187f,.035f),V(.009f,.245f,1.19f));
    float moon=index==0?.202f:-.136f;
    m.Rod(Reed,P(moon,.127f,.04f),P(moon,.127f,.043f),.127f,-1,14);
    for(int i=0;i<38;i++){
     float z=-.574f+i*.031f;
     float h=.08f+.045f*Mathf.Sin(i*2.122f)+.029f*Mathf.Cos(i);
     m.Box(Iron,P(z,-.109f+h*.28f,.046f),V(.004f,h*.55f,.037f));
     m.Ball(Iron,P(z,-.112f+h*.58f,.046f),V(.006f,h*.69f,.054f),6,3);
    }
    for(int i=0;i<9;i++)m.Box(Reed,P(moon+.019f*Mathf.Cos(i*2),-.132f-i*.019f,.049f),V(.004f,.009f,.127f-i*.012f));
    m.Quad(Ipe,P(-.35f,-.17f,.055f),P(-.25f,-.229f,.055f),P(.099f,-.229f,.055f),P(.182f,-.166f,.055f));
    m.Rod(Iron,P(-.163f,-.1f,.059f),P(-.293f,-.269f,.059f),.01f,-1,4);
    m.Ball(Iron,P(-.166f,-.135f,.059f),V(.013f,.093f,.056f),6,4);
    m.Ball(Iron,P(-.166f,-.076f,.059f),V(.015f,.049f,.049f),6,4);
    for(int sign=-1;sign<=1;sign+=2){
     float z=.395f*sign;
     m.Rod(Iron,P(z,-.094f,.061f),P(z-.043f*sign,.189f,.061f),.026f,.012f,5);
     for(int i=-2;i<=2;i++){
      float crown=z-.043f*sign;
      var a=P(crown,.189f,.063f);
      var b=P(crown+i*.068f,.258f-.027f*Mathf.Abs(i),.063f);
      var c=P(crown+i*.092f+.013f,.228f-.057f*Mathf.Abs(i),.063f);
      m.Tri(Iron,a,b,c);m.Tri(Iron,a,c,P(crown+i*.064f-.012f,.199f-.025f*Mathf.Abs(i),.063f));
     }
    }
    foreach(float x in new[]{-.512f,.512f})m.Box(Ipe,P(x,0,-.166f),V(.272f,.058f,.068f));
    return m;
   }
   static CastMesh Alcove(int kind){
    var m=new CastMesh();
    var stain=dyes[kind];
    // Short half-wall in the flour house, diagonal screen by the river,
    // turned spindles at the coffee house and a woven panel in the seamstress's room.
    float sill=kind==3?.78f:kind==2?.594f:.96f;
    float head=kind==0?2.01f:kind==1?2.18f:1.84f;
    for(int sign=-1;sign<=1;sign+=2){
     var a=V(0,0,sign*.579f);
     m.Box(Ipe,a+Vector3.up*1.20f,V(.091f,2.414f,.091f));
     foreach(float h in new[]{.139f,sill,head,2.23f})
      m.Box(Honey,a+Vector3.up*h,V(.123f,.07f,.117f));
     m.Rod(Cedar,a+Vector3.up*2.31f,V(0,2.01f,sign*.268f),.034f,-1,4);
    }
    foreach(float y in new[]{.115f,sill,head,2.359f})
     m.Box(Honey,V(0,y,0),V(.088f,.072f,1.184f));
    for(int i=-4;i<=4;i++){
     float z=i*.115f;
     m.Box(i%2==0?stain:Cedar,V(0,.517f*sill+.044f,z),V(.047f,sill-.112f,.109f));
     if(kind==2){
      m.Rod(Cedar,V(0,sill,z),V(0,head,z),.019f,-1,6);
      for(int k=0;k<2;k++){
       float y=.823f+k*.62f;
       m.Rod(Honey,V(0,y-.132f,z),V(0,y,z),.019f,.048f,7);
       m.Rod(Honey,V(0,y,z),V(0,y+.132f,z),.048f,.019f,7);
       m.Rod(Reed,V(0,y-.017f,z),V(0,y+.017f,z),.051f,-1,7);
      }
     }else if(kind==1){
      for(int j=0;j<14;j++){
       float y=sill+.055f+j*.083f;
       var color=Mathf.Abs(i)+Mathf.Abs(j-6)==4?stain:(i+j)%2==0?Reed:Honey;
       m.Box(color,V(.007f,y,z),V(.032f,.074f,.107f),Quaternion.Euler(0,0,(i+j)%2==0?10:-10));
      }
     }else if(kind==0){
      float y=sill+.055f+(i+4)*.107f;
      m.Box(i%3==0?Glass:Cedar,V(.012f,y,0),V(.075f,.074f,1.057f),Quaternion.Euler(0,0,-31));
     }else if(i%2==0){
      var p=V(0,head-.065f,z);
      m.Rod(Reed,p,V(0,head,z),.008f);
      m.Rod(stain,p,p-Vector3.up*(.298f+i*.037f),.018f,.082f,8);
      m.Rod(Honey,p-Vector3.up*(.298f+i*.037f),p-Vector3.up*(.319f+i*.037f),.084f);
     }
    }
    // Ventilation grille under the rafters. Keep the upper opening clear.
    for(int i=-3;i<=3;i++){
     float x=.145f*i;
     m.Rod(stain,V(0,head,x-.071f),V(0,2.34f,x+.071f),.017f,-1,4);
     m.Rod(stain,V(0,head,x+.071f),V(0,2.34f,x-.071f),.017f,-1,4);
    }
    return m;
   }

   static void Rim(CastMesh m,Vector3 center,float radius,float thick,Color color,int count=16){
    Vector3 Pt(int i)=>center+Quaternion.Euler(0,0,360f*i/count)*Vector3.up*radius;
    for(int i=0;i<count;i++)m.Rod(color,Pt(i),Pt(i+1),thick,-1,5);
   }

   static CastMesh Wheel(int kind){
    var m=new CastMesh();var iron=kind==1?Iron:Ipe;
    float radius=kind==1?.154f:.128f;
    int spokes=kind==0?4:kind==2?3:6;
    m.Rod(iron,V(0,0,-.041f),V(0,0,.059f),.037f,.032f);
    if(kind!=2)Rim(m,Vector3.zero,radius,.016f,kind==0?Honey:iron);
    for(int i=0;i<spokes;i++){
     var p=Quaternion.Euler(0,0,360f*i/spokes)*Vector3.right*radius;
     m.Rod(kind==2?Copper:iron,Vector3.zero,p,.017f,.01f,5);
     if(i==0||kind==0||kind==2){
      m.Rod(Iron,p,p-V(0,0,.086f),.009f);
      m.Rod(i==0?Clay:Honey,p-V(0,0,.021f),p-V(0,0,.094f),.014f,.023f);
     }
    }
    m.Rod(Copper,V(0,0,-.04f),V(0,0,-.049f),.023f);
    return m;
   }

   static void FishingKit(CastMesh m){
    // A little split-cane matapi. The inner cone is visible through the open slats.
    Vector3 Cane(float x,float radius,int i){
     float angle=i*Mathf.PI/9;
     return V(x,.286f+radius*Mathf.Cos(angle),-.07f+radius*Mathf.Sin(angle));
    }
    for(int i=0;i<18;i++){
     var color=i%3==0?Reed:Honey;
     m.Rod(color,Cane(-.392f,.148f,i),Cane(.351f,.148f,i),.011f,-1,4);
     m.Rod(Honey,Cane(.351f,.148f,i),Cane(.153f,.051f,i),.008f,-1,3);
     foreach(float x in new[]{-.372f,-.204f,.159f,.33f})
      m.Rod(x<0?Ipe:Glass,Cane(x,.154f,i),Cane(x,.154f,i+1),.013f,-1,4);
    }
    for(int j=0;j<2;j++){
     var foot=V(j==0?-.297f:.262f,.067f,-.067f);
     m.Box(Ipe,foot,V(.064f,.134f,.321f));
    }
    // A worn paddle hangs in front of the net. Bands distinguish the handle in torch light.
    Vector3 P(float h)=>V(-.53f+.073f*h,h,.085f);
    m.Rod(Honey,P(1.338f),P(2.052f),.022f,.018f);
    m.Rod(Cedar,P(2.051f)+V(-.071f,.005f,0),P(2.051f)+V(.071f,-.005f,0),.027f);
    for(int i=0;i<4;i++)
     m.Rod(i%2==0?Milk:Glass,P(1.61f+i*.039f),P(1.65f+i*.039f),.024f);
    m.Rod(Ipe,P(1.931f),V(-.389f,1.931f,.24f),.03f);
    float[] heights={1.011f,1.069f,1.25f,1.38f,1.45f};
    float[] widths={.046f,.096f,.082f,.049f,.021f};
    for(int i=0;i<4;i++){
     Vector3 Edge(int j,int sign)=>P(heights[j])+V(sign*widths[j],0,sign==0?-.026f:0);
     m.Quad(i==1?Clay:Cedar,Edge(i,-1),Edge(i+1,-1),Edge(i+1,0),Edge(i,0));
     m.Quad(i==1?Glass:Honey,Edge(i,0),Edge(i+1,0),Edge(i+1,1),Edge(i,1));
     m.Quad(Ipe,Edge(i,1),Edge(i+1,1),Edge(i+1,-1),Edge(i,-1));
    }
    // Three individually lashed floats with a wider gap before the last.
    for(int i=0;i<3;i++){
     float x=i==2?.51f:-.233f+.144f*i;
     float h=i==0?1.39f:i==1?1.32f:1.21f;
     Vector3 C(float y)=>V(x,h+y,.022f);
     m.Rod(Cedar,V(x,1.93f,.024f),V(x,1.93f,.251f),.016f);
     m.Rod(Reed,V(x,1.93f,.024f),C(.109f),.006f,-1,4);
     m.Rod(Ipe,C(-.139f),C(.144f),.011f);
     m.Rod(Milk,C(-.105f),C(-.027f),.022f,.051f);
     m.Rod(i==2?Clay:Blue,C(-.027f),C(.047f),.051f,.048f);
     m.Rod(Copper,C(.047f),C(.108f),.048f,.016f);
     m.Rod(Milk,C(-.01f),C(.003f),.053f);
    }
   }

   static CastMesh Worktop(int kind){
    var m=new CastMesh();
    Color paint=dyes[kind];
    var legs=kind==1?Iron:kind==0?Cedar:Ipe;
    for(int side=-1;side<=1;side+=2){
     float x=side*.533f;
     for(int j=-1;j<=1;j+=2){
      float foot=x+side*.028f;
      m.Rod(legs,V(foot,.006f,j*.23f),V(x,.791f,j*.17f),.031f,.047f,6);
      m.Rod(Honey,V(foot,.016f,j*.229f),V(foot,.046f,j*.227f),.036f,.039f);
     }
     m.Box(legs,V(x,.172f,0),V(.046f,.049f,.438f));
     m.Box(legs,V(0,.711f,.197f*side),V(1.12f,.112f,.058f));
     m.Box(paint,V(0,.8f,.271f*side),V(1.275f,.056f,.019f));
     m.Rod(legs,V(x,.426f,-.185f),V(x*.48f,.721f,-.185f),.022f,-1,5);
    }
    for(int i=-1;i<=1;i++)
     m.Box(i==0?Cedar:Honey,V(0,.799f,i*.18f),V(1.273f,.059f,.176f));
    m.Rod(Ipe,V(-.535f,.195f,.112f),V(.535f,.195f,.112f),.032f);
    m.Rod(Iron,V(.185f,1.08f,-.125f),V(.185f,1.08f,.047f),.022f);
    // Hung tools are part of the same draw as the bench, never separate update scripts.
    m.Box(Cedar,V(0,1.925f,.265f),V(1.23f,.095f,.067f));
    foreach(float x in new[]{-.511f,.511f})
     m.Box(legs,V(x,1.392f,.264f),V(.047f,1.16f,.058f));

    if(kind==0){
     FishingKit(m);
     // A line winder with a wire axle, twine barrel and cork floats.
     for(int i=-1;i<=1;i+=2){
      m.Rod(Cedar,V(.185f+i*.162f,.827f,.015f),V(.185f,1.08f,.015f),.048f,.032f,5);
      m.Rod(Honey,V(.185f,1.08f,.053f*i),V(.185f,1.08f,.072f*i),.138f);
     }
     for(int j=0;j<8;j++)
      m.Rod(j%2==0?Reed:Milk,V(.185f,1.08f,j*.013f-.052f),V(.185f,1.08f,j*.013f-.039f),.093f);
     Vector3 Knot(int i,int j)=>V((i-5)*.109f,1.906f-.078f*j-.145f*Mathf.Sin(.314f*i),.194f+.019f*Mathf.Cos(i+j));
     for(int i=0;i<=10;i++){
      var top=Knot(i,0);
      m.Ball(i%2==0?Clay:Reed,top,V(.075f,.123f,.072f),6,4);
      if(i<10)m.Rod(Milk,top,Knot(i+1,0),.009f);
      for(int j=0;j<6;j++){
       if((i+j)%2!=0)continue;
       if(i<10)m.Rod(Reed,Knot(i,j),Knot(i+1,j+1),.004f,-1,3);
       if(i>0)m.Rod(Reed,Knot(i,j),Knot(i-1,j+1),.004f,-1,3);
      }
     }
     m.Rod(Cedar,V(-.34f,.831f,0),V(-.34f,.951f,0),.143f,.198f,10);
     for(int i=0;i<4;i++){
      float x=-.453f+.075f*i;
      m.Ball(i%2==0?Glass:Reed,V(x,.97f,0),V(.09f,.092f,.091f),6,4);
     }
    }else if(kind==1){
     // Cast-iron treadle, curved arm, presser foot, belt wheel and spool.
     m.Box(Iron,V(0,.231f,-.09f),V(.489f,.034f,.263f),Quaternion.Euler(13,0,0));
     for(int i=-3;i<=3;i++)m.Box(Honey,V(.061f*i,.254f,-.09f),V(.009f,.009f,.214f),Quaternion.Euler(13,0,0));
     m.Box(Iron,V(-.096f,.855f,0),V(.689f,.049f,.31f));
     m.Box(Copper,V(-.096f,.881f,-.135f),V(.631f,.007f,.009f));
     m.Rod(Iron,V(.08f,.874f,0),V(.134f,1.157f,0),.11f,.081f,9);
     m.Ball(Iron,V(.127f,1.157f,0),V(.168f,.173f,.179f));
     m.Rod(Iron,V(.13f,1.177f,0),V(-.316f,1.148f,0),.065f,.047f,9);
     m.Rod(Copper,V(.148f,1.153f,-.074f),V(-.308f,1.138f,-.053f),.008f);
     m.Rod(Iron,V(-.312f,1.183f,0),V(-.318f,1.003f,0),.07f,.044f);
     m.Rod(Milk,V(-.318f,1.01f,0),V(-.318f,.892f,0),.005f);
     m.Rod(Reed,V(-.155f,1.221f,0),V(-.155f,1.325f,0),.012f);
     m.Rod(Clay,V(-.155f,1.236f,0),V(-.155f,1.308f,0),.037f);
     for(int i=0;i<5;i++){
      var c=i%2==0?Milk:Clay;
      m.Box(c,V(-.34f,.897f+.016f*i,-.20f),V(.249f,.015f,.162f));
      m.Box(c,V(-.34f,.716f,-.294f-.01f*i),V(.25f,.391f,.01f));
     }
     for(int i=0;i<3;i++){
      var pos=V(-.328f+i*.326f,1.752f,.168f);
      m.Rod(Honey,pos+Vector3.up*.167f,pos+V(0,.167f,.105f),.014f);
      Rim(m,pos,.143f,.011f,i==1?Reed:Honey);
      m.Rod(i==0?Milk:i==1?Glass:Clay,pos-Vector3.up*.131f,pos-Vector3.up*.321f,.013f,.04f);
     }
     for(int i=0;i<3;i++)m.Rod(dyes[i],V(.475f,.829f,.15f-i*.143f),V(.475f,1.033f,.15f-i*.143f),.056f);
    }else if(kind==2){
     // Burr mill, cloth strainer, enamel jug and a line of cups.
     m.Box(Cedar,V(.183f,.933f,0),V(.338f,.209f,.26f));
     m.Box(Honey,V(.183f,.911f,-.141f),V(.293f,.09f,.029f));
     m.Ball(Copper,V(.183f,.911f,-.161f),V(.042f,.034f,.037f));
     m.Rod(Iron,V(.185f,1.03f,0),V(.185f,1.148f,0),.072f,.101f,9);
     m.Rod(Copper,V(.185f,1.148f,0),V(.185f,1.317f,0),.043f,.156f,10);
     m.Rod(Tea,V(.185f,1.314f,0),V(.185f,1.324f,0),.144f);
     m.Rod(Ipe,V(-.498f,.828f,0),V(-.498f,1.322f,0),.021f);
     m.Rod(Ipe,V(-.498f,1.3f,0),V(-.21f,1.3f,0),.016f);
     m.Rod(Milk,V(-.26f,1.12f,0),V(-.26f,1.315f,0),.04f,.134f,9);
     m.Rod(Tea,V(-.26f,1.313f,0),V(-.26f,1.318f,0),.127f, .126f,9);
     Pot(m,V(-.26f,.829f,0),.117f,.243f,Blue,true);
     for(int i=-2;i<=2;i++){
      float x=.213f*i;
      m.Rod(Copper,V(x,1.918f,.282f),V(x,1.918f,.107f),.011f);
      Rim(m,V(x,1.876f,.14f),.046f,.009f,Milk,8);
      m.Rod(i%2==0?Milk:Glass,V(x,1.84f,.136f),V(x,1.697f,.136f),.066f,.079f);
      m.Rod(Blue,V(x,1.705f,.136f),V(x,1.692f,.136f),.08f);
     }
    }else{
     // Wooden cassava grater with hopper and sieves of split cane.
     m.Box(Cedar,V(.185f,.938f,0),V(.419f,.216f,.328f));
     m.Rod(Iron,V(.185f,1.08f,-.131f),V(.185f,1.08f,.103f),.119f,-1,10);
     foreach(int s in new[]{-1,1})
      m.Box(Honey,V(.185f+s*.117f,1.269f,0),V(.035f,.292f,.292f),Quaternion.Euler(0,0,-s*24));
     m.Box(Cedar,V(.185f,1.269f,-.128f),V(.183f,.274f,.027f));
     for(int i=0;i<4;i++){
      float x=-.472f+i*.093f;
      m.Rod(Honey,V(x,.867f,-.187f),V(x+.053f,.945f,.144f),.046f,.033f,6);
      m.Rod(Milk,V(x,.867f,-.187f),V(x,.865f,-.196f),.039f);
     }
     foreach(int s in new[]{-1,1}){
      var p=V(s*.27f,1.712f,.165f);
      Rim(m,p,.224f,.024f,Reed);
      for(int i=-5;i<=5;i++){
       float x=i*.041f,h=Mathf.Sqrt(.219f*.219f-x*x);
       m.Rod(Honey,p+V(x,h,0),p+V(x,-h,0),.008f,-1,4);
       m.Rod(Reed,p+V(h,x,.008f),p+V(-h,x,.008f),.008f,-1,4);
      }
     }
    }
    return m;
   }
   internal static void Make(){
    const string path="Assets/Resources/Colares/Casa159.asset";
    var kit=AssetDatabase.LoadAssetAtPath<Domestic159>(path);
    if(!kit){kit=ScriptableObject.CreateInstance<Domestic159>();AssetDatabase.CreateAsset(kit,path);}
    var yard=Resources.Load<VillageSet159>("Colares/Quintais159");
    if(!yard||!yard.paint||!yard.glow)throw new InvalidDataException("Pigmentos da vila");
    kit.paint=yard.paint;kit.fire=yard.glow;
    var saved=AssetDatabase.LoadAllAssetsAtPath(path);
    int count=0,faces=0;
    Mesh Bake(string label,CastMesh model){
     var mesh=saved.OfType<Mesh>().FirstOrDefault(x=>x.name==label);
     if(!mesh){mesh=new Mesh{name=label};AssetDatabase.AddObjectToAsset(mesh,kit);}
     mesh.Clear(false);model.WriteMesh(mesh);
     // Bake the shadow under the weave and the rails into the PSX vertex palette.
     // One shared material, no extra lights or texture lookups per house.
     var colors=mesh.colors;var points=mesh.vertices;var normals=mesh.normals;
     bool fabric=label.StartsWith("Enxoval",StringComparison.Ordinal);
     for(int j=0;j<colors.Length;j+=3){
      var p=(points[j]+points[j+1]+points[j+2])/3;
      float grain=Mathf.Sin(p.x*80+p.y*17+p.z*52)*.033f;
      float lift=normals[j].y*.108f+normals[j].x*.062f;
      float strength=(fabric?.69f:.79f)+lift+grain;
      if(fabric&&p.y<.1f)strength-=.125f;
      for(int k=j;k<j+3;k++){
       var ink=colors[k]*strength;ink.a=1;colors[k]=ink;
      }
     }
     mesh.colors32=Array.ConvertAll(colors,c=>(Color32)c);
     EditorUtility.SetDirty(mesh);
     count++;faces+=mesh.vertexCount/3;
     return mesh;
    }
    Mesh[] Set(string label,int count,Func<int,CastMesh> build)=>Enumerable.Range(0,count).Select(i=>Bake(label+" "+i,build(i))).ToArray();
    kit.carcass=Bake("Guarda-louça",Cabinet());
    kit.drawer=Bake("Gaveta",Drawer());
    kit.box=Bake("Caixote",Parcel());
    var rotary=new CastMesh();
    rotary.Box(Ipe,V(0,0,-.022f),V(.103f,.146f,.042f));
    rotary.Rod(Milk,V(0,0,-.004f),V(0,0,.03f),.049f,.048f,10);
    rotary.Box(Iron,V(0,0,.036f),V(.023f,.064f,.026f),Quaternion.Euler(0,0,28));
    kit.switchPlate=Bake("Chave",rotary);
    var lamp=new CastMesh();
    lamp.Ball(Milk,Vector3.zero,V(.081f,.112f,.081f));
    kit.wick=Bake("Lâmpada",lamp);
    kit.stove=Bake("Cozinha",Kitchen());kit.frame=Bake("Prateleiras",Walls());
    kit.stand=Bake("Arca",Chest(false));kit.lid=Bake("Tampa",Chest(true));
    kit.cupboards=Set("Folha",4,Shutter);
    kit.linens=Set("Enxoval",4,i=>Linen(i,false));
    kit.hems=Set("Enxoval de mesa",4,i=>Linen(i,true));
    kit.worktops=Set("Bancada",4,Worktop);
    kit.wheels=Set("Manivela",4,Wheel);
    kit.screens=Set("Divisória",4,Alcove);
    kit.contents=Set("Dentro da arca",4,i=>Belongings(i,true));
    kit.occupations=Set("Prateleira",4,i=>Belongings(i,false));
    kit.prints=Set("Gravura",2,RiverPrint);
    EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();
    Debug.Log($"RC159 marcenaria {count} modelos {faces} triângulos no conjunto compartilhado");
   }
  }
  public static void BakeRooms159(){
   if(!Application.isBatchMode)throw new InvalidOperationException("Gerar em lote");
   Housewares159.Make();
  }
 }
}
