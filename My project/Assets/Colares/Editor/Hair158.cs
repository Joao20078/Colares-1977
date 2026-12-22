using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  static void Hair158(VillageResident10 actor,int id){
   var head=actor.transform.Find("Spine/Head joint");
   var m=new CastMesh();
   Color hair=C158(new[]{"#5C5244","#958B78","#38261F","#352522","#281D18","#63504B","#311D1B","#42322C"}[id]);
   Color glint=C158(new[]{"#B3AA94","#CFC6B3","#704833","#754337","#5A3B2C","#C0AA92","#754336","#886048"}[id]);
   Color metal=C158("#DCA663");
   Color Shade(Color c,float factor)=>new(Mathf.Clamp01(c.r*factor),Mathf.Clamp01(c.g*factor),Mathf.Clamp01(c.b*factor));
   void Rod(Color c,Vector3 a,Vector3 b,float width)=>m.Rod(c,a,b,width,-1,5);
   // Six sided locks taper along a curve. One brighter edge suggests the direction of combing.
   void Lock(Color c,Vector3 a,Vector3 b,Vector3 d,float width,float depth=.75f,float finish=.06f){
    const int sides=6,steps=5;
    var last=new Vector3[sides];
    var edge=new Vector3[sides];
    var across=Vector3.Cross((b-a).normalized,Vector3.forward);
    if(across.sqrMagnitude<.01f)across=Vector3.right;
    for(int k=0;k<=steps;k++){
     float u=k/(float)steps;
     var center=Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(b,d,u),u);
     var axis=Vector3.Lerp(b-a,d-b,u).normalized;
     across=Vector3.ProjectOnPlane(across,axis).normalized;
     var up=Vector3.Cross(axis,across);
     float size=width*(k==0?.68f:k==steps?finish:1-.3f*u);
     for(int j=0;j<sides;j++){
      float t=j*(Mathf.PI*2/sides);
      edge[j]=center+size*(across*Mathf.Cos(t)+up*(depth*Mathf.Sin(t)));
     }
     for(int j=0;j<sides;j++){
      int n=(j+1)%sides;
      if(k==0)m.Tri(c,center,edge[n],edge[j]);
      else m.Quad(Shade(c,j==1?1.21f:j==4?.84f:1),last[j],last[n],edge[n],edge[j]);
      if(k==steps)m.Tri(c,center,edge[j],edge[n]);
     }
     (last,edge)=(edge,last);
    }
   }
   // The lower edge follows the brow, steps above the ear and falls down to the nape.
   void Crown(){
    int sectors=24;
    float full=id==1?.014f:id==5?.017f:id==3?.009f:.005f;
    float front=id switch{0=>.089f,1=>.081f,2=>.073f,3=>.079f,4=>.071f,_=>.078f};
    Vector3 Strand(int j,int k){
     float a=j*Mathf.PI*2/sectors;
     float x=Mathf.Sin(a),z=Mathf.Cos(a);
     float line=Mathf.Lerp(-.088f,front,Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.63f,.68f,z)));
     line+=.004f*Mathf.Cos(5*a+id)+.007f*Mathf.Sin(a*2);
     if(Mathf.Abs(z)<.17f)line=Mathf.Max(line,.034f);
     float p=1+.026f*Mathf.Cos(8*a+id*.81f);
     float rx,rz,y,center;
     switch(k){
      case 0:rx=.09f;rz=.102f;y=line-.003f;center=-.006f;break;
      case 1:rx=.101f+full;rz=.11f+full;y=line;center=-.009f;break;
      case 2:rx=.101f+full;rz=.111f+full;y=Mathf.Lerp(line,.102f,.51f);center=-.009f;break;
      case 3:rx=.092f+full;rz=.1f+full;y=.099f+full*.38f;center=-.012f;break;
      case 4:rx=.07f+full;rz=.079f+full;y=.13f+full*.62f;center=-.014f;break;
      case 5:rx=.037f+full;rz=.044f+full;y=.145f+full*.83f;center=-.018f;break;
      default:return new(0,.15f+full,-.018f);
     }
     return new(x*rx*p,y,z*rz*p+center);
    }
    for(int i=0;i<sectors;i++)for(int k=0;k<=5;k++){
     Color shade=Shade(hair,.89f+.035f*k+.08f*Mathf.Sin(i*2.43f));
     Vector3 a=Strand(i,k),b=Strand(i+1,k),c=Strand(i,k+1);
     if(k==5)m.Tri(shade,a,b,c);else m.Quad(shade,a,b,Strand(i+1,k+1),c);
    }
    for(int sign=-1;sign<=1;sign+=2){
     Lock(hair,new(sign*.087f,.072f,.045f),new(sign*.11f,.052f,.049f),
      new(sign*.101f,id==4?-.046f:-.007f,.034f),id==4?.021f:.014f,.61f);
     Lock(Shade(hair,.8f),new(sign*.093f,.071f,-.046f),new(sign*.115f,-.01f,-.069f),
      new(sign*.069f,-.084f,-.084f),.026f);
     if(id==0||id==1||id==5)
      Lock(glint,new(sign*.095f,.069f,.049f),new(sign*.111f,.046f,.053f),
       new(sign*.102f,.01f,.039f),.005f,.56f);
    }
   }
   // Brim, bound edge, handwoven crown and a pressed-in centre.
   void StrawHat(bool folded){
    int sides=28;
    var straw=C158(folded?"#B78D55":"#D0A15C");
    var band=C158(folded?"#47442C":"#723C2A");
    float[] radii=folded?new[]{.109f,.156f,.183f,.185f,.180f,.137f,.109f,.108f,.104f,.099f,.084f,.067f,.045f,0}:
                           new[]{.107f,.169f,.227f,.228f,.224f,.168f,.114f,.113f,.107f,.106f,.097f,.084f,.063f,0};
    float[] heights=folded?new[]{.089f,.079f,.086f,.094f,.097f,.090f,.097f,.101f,.124f,.131f,.169f,.183f,.173f,.152f}:
                            new[]{.090f,.080f,.072f,.079f,.084f,.091f,.102f,.105f,.123f,.128f,.177f,.192f,.180f,.166f};
    Vector3 Hat(int ring,int n){
     float a=n*(Mathf.PI*2/sides),x=Mathf.Sin(a),z=Mathf.Cos(a);
     float r=radii[ring],sweep=Mathf.Clamp01((r-.11f)/(folded?.075f:.112f));
     float roll=folded?(.054f*x*x-.015f*z):.014f*Mathf.Sin(3*a)+.009f*Mathf.Cos(5*a);
     float dent=ring>=10&&z>.28f?1-.22f*z:1;
     float height=heights[ring]+sweep*roll+x*r*(folded?.089f:-.06f);
     return new(x*r*dent,height,z*r*1.09f-.011f);
    }
    for(int n=0;n<sides;n++)for(int ring=0;ring<radii.Length-1;ring++){
     Color yarn=(ring==7||ring==2)?band:straw;
     yarn=Shade(yarn,(ring<=1?.70f:ring==6||ring==8||ring==12?.79f:1f)+.045f*Mathf.Sin(n*5+ring));
     var p=Hat(ring,n);var q=Hat(ring,n+1);var r=Hat(ring+1,n+1);var s=Hat(ring+1,n);
     if(ring==12)m.Tri(yarn,p,q,s);else m.Quad(yarn,p,q,r,s);
     if(ring==3||ring==9){
      var a=Vector3.Lerp(p,s,.58f);
      var b=Vector3.Lerp(q,r,.29f);
      var direction=Vector3.up*.0018f+new Vector3(p.x,0,p.z).normalized*.0018f;
      var rise=(s-p).normalized*.0022f;
      m.Quad(Shade(straw,.72f),a+direction,b+direction,b+rise+direction,a+rise+direction);
     }
    }
   }
   void Spectacles(bool round){
    Color frames=round?C158("#C49862"):C158("#37231B");
    for(int s=-1;s<=1;s+=2){
     int count=12;
     Vector3 Rim(int i){
      float a=i*(Mathf.PI*2/count);
      float x=Mathf.Sin(a),y=Mathf.Cos(a);
      if(!round){
       x=Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.58f);
       y=Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.46f);
      }
      return new(s*(.046f+x*(round?.031f:.034f)),.014f+y*(round?.028f:.023f),.1255f-x*.007f);
     }
     for(int i=0;i<count;i++){
      var tint=round&&i==10?C158("#F3D8A6"):!round&&i==9?C158("#955638"):frames;
      Rod(tint,Rim(i),Rim(i+1),round?.0022f:.0038f);
     }
     if(!round)m.Ball(metal,Rim(2)+Vector3.forward*.0034f,new(.008f,.0034f,.0026f),6,3);
     Vector3 elbow=new(.107f*s,.019f,.084f);
     Rod(frames,Rim(2),elbow,round?.0024f:.0034f);
     Rod(frames,elbow,new(.108f*s,.025f,-.008f),round?.0021f:.0032f);
     Rod(frames,Rim(10),new(0,.029f,.135f),round?.0025f:.0035f);
    }
   }

   void Moustache(bool grey){
    for(int sign=-1;sign<=1;sign+=2){
     var start=new Vector3(sign*.002f,-.047f,.115f);
     var peak=new Vector3(sign*.018f,-.045f,.124f);
     var tip=new Vector3(sign*(grey?.048f:.04f),grey?-.072f:-.061f,.099f);
     Lock(hair,start,peak,tip,grey?.0138f:.0106f,.75f,.18f);
     Lock(grey?glint:Shade(hair,1.35f),start+Vector3.forward*.006f,
      peak+Vector3.forward*.009f,tip+Vector3.forward*.005f,.0033f);
    }
   }
   void Beard(){
    // A single grizzled jaw covering, with sparse lighter streaks and lobed chin.
    Vector3 Jaw(int n,int ring){
     float f=n/7f,t=Mathf.Abs(f);
     float x=Mathf.Sin(1.43f*f),z=Mathf.Cos(1.43f*f);
     float worn=Mathf.Cos(n*1.72f)*.003f;
     return ring switch{
      0=>new(x*.091f,-.093f+.074f*t*t,.096f*z+.009f),
      1=>new(x*.102f,-.091f+.069f*t*t+worn,.111f*z+.004f),
      2=>new(x*.096f,-.133f+.081f*t*t+worn,.104f*z+.001f),
      3=>new(x*.077f,-.147f+.083f*t*t+worn,.068f*z-.004f),
      _=>new(x*.061f,-.096f+.074f*t*t,.04f*z)
     };
    }
    for(int j=-7;j<7;j++){
     var c=Color.Lerp(hair,glint,(j%5==0)?.53f:.08f);
     for(int k=0;k<4;k++)
      m.Quad(Shade(c,1-k*.093f),Jaw(j,k),Jaw(j,k+1),Jaw(j+1,k+1),Jaw(j+1,k));
     if(j%2!=0)continue;
     var p=Jaw(j,1);var q=Jaw(j,2);var r=Jaw(j,3);
     Lock(glint,p,2*q-.5f*(p+r),r,.0032f);
    }
   }
   void Earrings(bool pearl){
    for(int sign=-1;sign<=1;sign+=2){
     Vector3 p=new(.111f*sign,-.021f,.012f);
     m.Ball(pearl?C158("#E5D4AE"):metal,p,Vector3.one*(pearl?.011f:.008f),6,4);
     if(!pearl){
      Vector3 Bead(int j)=>p+new Vector3(.008f*Mathf.Sin(j*Mathf.PI/4),.012f*(Mathf.Cos(j*Mathf.PI/4)-1),0);
      for(int n=0;n<8;n++)Rod(metal,Bead(n),Bead(n+1),.0019f);
     }
    }
   }
   void KnottedBraid(){
    Color kerchief=C158("#A84635");
    Color edge=C158("#E09963");
    // A folded headcloth rises above the part and ties at the nape.
    Vector3 Band(int i,int k){
     float a=i*Mathf.PI/10f,z=Mathf.Cos(a),x=Mathf.Sin(a);
     float h=.048f+z*.06f+.012f*Mathf.Sin(2*a);
     float r=k==0?.005f:k==1?.003f:k==2?.007f:.003f;
     return new(x*(.113f+r),h+.0115f*k,z*(.12f+r-.026f*Mathf.Max(z,0)-k*.007f)-.012f);
    }
    for(int i=0;i<20;i++){
     for(int j=0;j<3;j++)
      m.Quad(j==1?kerchief:Shade(kerchief,j==0?.76f:1.22f),Band(i,j),Band(i+1,j),Band(i+1,j+1),Band(i,j+1));
     if(i%2==0)continue;
     var p=Band(i,1);
     var q=Band(i+1,2);
     var up=.003f*(q-p).normalized;
     var offset=new Vector3(p.x,0,p.z).normalized*.004f;
     var center=(p+q)*.5f+offset;
     var right=Vector3.Cross(up.normalized,offset);
     m.Quad(edge,center-up,center+right,center+up,center-right);
    }
    for(int sign=-1;sign<=1;sign+=2){
     Lock(hair,new(.006f*sign,.114f,.075f),new(.11f*sign,.074f,.105f),
      new(.101f*sign,.01f,.039f),.013f);
     Lock(hair,new(.107f*sign,.027f,-.039f),new(.122f*sign,-.029f,-.098f),
      new(.015f*sign,-.063f,-.141f),.031f);
     Lock(kerchief,new(0,.005f,-.132f),new(.056f*sign,-.031f,-.156f),
      new(.05f*sign,-.083f,-.145f),.014f,.4f);
    }
    m.Ball(kerchief,new(0,.001f,-.132f),new(.055f,.042f,.04f),7,4);
    for(int i=0;i<7;i++){
     float s=i%2==0?-1:1;
     Vector3 p=new(.012f*Mathf.Sin(.7f*i),-.029f-.021f*i,-.135f);
     Lock(Shade(hair,1.25f-.046f*i),p+new Vector3(-.023f*s,.029f,.018f),
       p+new Vector3(.036f*s,.007f,-.035f),p+new Vector3(.006f*s,-.017f,.009f),
       .027f-i*.0018f,.93f,.52f);
    }
    m.Rod(edge,new(-.01f,-.179f,-.137f),new(-.012f,-.166f,-.137f),.018f);
    m.Rod(hair,new(-.012f,-.179f,-.137f),new(.002f,-.204f,-.147f),.012f,.021f);
   }
   void CombedPart(){
    // Raimundo sweeps his longer top to the right, over a short clipped side.
    for(int i=0;i<4;i++){
     var a=new Vector3(-.057f,.083f+.016f*i,.082f-.018f*i);
     var b=new Vector3(.037f,.062f+.039f*i,.153f-.026f*i);
     var d=new Vector3(.104f,.047f+.017f*i,.027f-.022f*i);
     Lock(Shade(hair,1+i*.074f),a,b,d,.023f,.98f,.45f);
     Lock(glint,a,b+Vector3.forward*.04f,d,.0028f,.87f);
    }
    Lock(Shade(hair,.93f),new(-.051f,.085f,.083f),new(-.111f,.081f,.079f),
     new(-.096f,.014f,.035f),.018f);
    Lock(hair,new(-.054f,.11f,.045f),new(-.11f,.105f,.005f),
     new(-.099f,.03f,-.049f),.025f);
   }
   void SweptBun(bool high){
    float offset=high?0:-.047f;
    var bun=high?new Vector3(0,.087f,-.11f):new Vector3(.021f,.011f,-.138f);
    m.Ball(Shade(hair,.87f),bun,new(.146f,.122f,.122f),10,6);
    for(int j=0;j<6;j++){
     float a=j*Mathf.PI/3;
     var n=new Vector3(Mathf.Sin(a),Mathf.Cos(a),0);
     var side=Vector3.Cross(Vector3.forward,n);
     Lock(Shade(hair,.87f+j*.054f),bun+n*.048f+side*.04f,
      bun+n*.091f-side*.039f-Vector3.forward*.07f,bun-Vector3.forward*.06f,.023f);
    }
    for(int sign=-1;sign<=1;sign+=2){
     float depth=high?.078f:sign==1?.057f:.097f;
     for(int j=0;j<3;j++){
      var front=new Vector3(offset,.084f+j*.017f,.078f-j*.019f);
      var wave=new Vector3(sign*(.099f+.017f*j),.15f+.012f*j,depth+.019f-j*.038f);
      var temple=new Vector3(sign*.103f,.052f+.012f*j,.044f-j*.031f);
      Lock(Shade(hair,1.05f-.093f*j),front,wave,temple,.029f,.87f,.5f);
      Lock(glint,front+Vector3.forward*.014f,wave+new Vector3(0,.017f,.021f),temple,.0048f);
      Lock(Shade(hair,.97f-j*.057f),temple,new(.139f*sign,.065f+.014f*j,-.111f),
        bun,.023f);
     }
     if(!high){
      // Low finger waves and silver temples. The curls sit behind the frames.
      Lock(hair,new(offset,.093f,.079f),new(.06f,.014f,.146f),
       new(.101f,.055f,.037f),.015f,.93f);
      Lock(glint,new(.09f*sign,.071f,.065f),new(.114f*sign,.032f,.048f),
       new(.095f*sign,.009f,.035f),.009f);
     }
    }
    var end=bun+new Vector3(.078f,.047f,-.025f);
    Rod(metal,bun-Vector3.right*.088f,end,.003f);
    m.Ball(high?C158("#428074"):metal,end,new(.017f,.014f,.012f),6,3);
   }
   Crown();
   switch(id){
    case 0:StrawHat(false);Moustache(true);Beard();break;
    case 1:SweptBun(true);Earrings(true);break;
    case 2:CombedPart();Moustache(false);Spectacles(false);break;
    case 3:KnottedBraid();Earrings(false);break;
    case 4:StrawHat(true);break;
    case 6:
     SweptBun(true);Earrings(false);
     // Folded headscarf, tied above the left temple.
     var band=C158("#B44D34");
     Vector3 Wrap(int n,float height){
      float a=n*Mathf.PI/10;
      return new(.125f*Mathf.Sin(a),height+.034f*Mathf.Cos(a),.128f*Mathf.Cos(a)-.012f);
     }
     for(int n=0;n<20;n++){
      m.Quad(band,Wrap(n,.036f),Wrap(n+1,.036f),Wrap(n+1,.078f),Wrap(n,.078f));
      Rod(metal,Wrap(n,.066f),Wrap(n+1,.066f),.0026f);
     }
     m.Ball(band,new(-.1f,.095f,.078f),new(.064f,.048f,.046f));
     Lock(band,new(-.1f,.089f,.08f),new(-.165f,.157f,.04f),new(-.157f,.112f,.019f),.029f);
     break;
    case 7:
     CombedPart();Spectacles(true);
     for(int side=-1;side<=1;side+=2){
      Lock(hair,new(.092f*side,.086f,.03f),new(.125f*side,.039f,.053f),new(.099f*side,-.028f,.041f),.016f);
      Lock(glint,new(.086f*side,.081f,.048f),new(.119f*side,.06f,.065f),new(.111f*side,.019f,.049f),.005f);
     }
     break;
    case 5:SweptBun(false);Earrings(false);Spectacles(true);break;
   }
   m.Mount(head,"Penteado158-"+id);
  }
 }
}
