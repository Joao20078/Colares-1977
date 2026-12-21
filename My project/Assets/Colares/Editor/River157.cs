using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  static void River157(Transform root){
   var dock=GameObject.Find("RC1272 Waterfront details").transform.Cast<Transform>().ToArray();
   var ties=dock.Where(t=>t.name=="Mooring rope").OrderByDescending(t=>t.position.x).ToArray();
   var posts=dock.Where(t=>t.name=="Mooring bollard").OrderByDescending(t=>t.position.x).ToArray();
   if(ties.Length!=6||posts.Length!=3)throw new InvalidDataException("Pontos de amarração no trapiche");
   var boats=GameObject.Find("RC07 Waterfront").transform;
   var cord=Finish156("Sisal156");
   for(int n=0;n<3;n++){
    var boat=boats.Find("Fishing canoe "+n);
    var link=new SerializedObject(boat.GetComponent<CanoeMotion25>());
    int p=2*n;
    if(ties[p].position.y<ties[p+1].position.y)p++;
    link.FindProperty("bollard").objectReferenceValue=posts[n];
    link.FindProperty("pierHalf").objectReferenceValue=ties[p];
    link.FindProperty("bowHalf").objectReferenceValue=ties[p==2*n?p+1:p-1];
    link.ApplyModifiedPropertiesWithoutUndo();

    // Hand-hewn frames sit against the inside of the double shell.
    var frame=new Joinery();
    foreach(int j in new[]{-5,-4,-2,-1,1,2,4,5}){
     float z=.35f*j,u=Mathf.Abs(z)/2.7f;
     float r=.61f*Mathf.Pow(Mathf.Cos(u*Mathf.PI*.5f),.65f);
     Vector3 Rib(int k){
      float a=k*Mathf.PI/12;
      return new(r*Mathf.Cos(a),u*u*u*.24f-.351f*Mathf.Sin(a),z);
     }
     for(int k=0;k<12;k++)frame.Timber(Rib(k),Rib(k+1),.031f,.053f);
    }
    for(int side=-1;side<=1;side+=2){
     frame.Rod(new(0,.15f,2.48f*side),new(0,.381f,2.702f*side),.049f,.034f);
     frame.Rod(new(-.095f,.265f,2.497f*side),new(.095f,.265f,2.497f*side),.019f);
    }
    frame.Mount(boat,"Cavernas157-"+n,n==0?timber:rosewood);

    // Split floats on the headline of a seine drying on the gunwale.
    var net=new Joinery();var floats=new Joinery();
    int hand=n==1?1:-1;
    float middle=n==0?.84f:n==1?-1.14f:-.79f;
    Vector3 Knot(int k,int row){
     float a=k/14f;
     float z=middle+(a-.5f)*1.218f;
     float u=Mathf.Abs(z)/2.7f;
     float x=.683f*Mathf.Pow(Mathf.Cos(u*Mathf.PI*.5f),.65f);
     float fold=Mathf.Sin(a*9.425f);
     float drop=row/4f;
     return new(hand*(x+.036f+.024f*fold-.104f*Mathf.Max(0,1-row)),.24f*u*u*u+.093f-drop*(.15f+.047f*fold),z);
    }
    for(int k=0;k<14;k++){
     for(int row=0;row<4;row++){
      bool up=(row+k)%2==0;
      net.Rod(Knot(k,up?row:row+1),Knot(k+1,up?row+1:row),.007f,-1,4);
     }
     net.Rod(Knot(k,0),Knot(k+1,0),.012f);
     net.Rod(Knot(k,4),Knot(k+1,4),.011f);
     if(k%3==0)floats.Rod(Knot(k,0),Knot(k+1,0),.034f,.04f);
    }
    for(int j=0;j<3;j++){
     float y=.216f+j*.017f;
     net.Rod(new(-.036f,y,2.487f),new(.036f,y,2.487f),.017f);
    }
    net.Mount(boat,"Malhadeira157-"+n,cord);
    floats.Mount(boat,"Boias157-"+n,n==1?tile:ochre);
   }
   // Side landing steps with round pegs, clear of the deck and mooring lines.
   var rack=new Joinery();var braces=new Joinery();
   foreach(float x in new[]{-67.89f,-66.72f}){
    braces.Rod(new(x,-.96f,-34.67f),new(x,.97f,-34.67f),.089f,.073f);
    braces.Timber(new(x,-.22f,-34.78f),new(x,.58f,-33.44f),.118f,.099f);
    braces.Rod(new(x,.96f,-34.67f),new(x,1.14f,-33.51f),.045f);
   }
   for(int j=0;j<4;j++){
    float z=-33.67f-.286f*j;
    rack.Box(new(-67.305f,.511f-.172f*j,z),new(1.204f,.076f,.285f));
    foreach(float x in new[]{-67.8f,-66.81f})
     braces.Rod(new(x,.531f-.172f*j,z),new(x,.553f-.172f*j,z),.016f);
   }
   rack.Mount(root,"Degraus157",timber);
   braces.Mount(root,"Cais157",rosewood);
   Debug.Log("RC157 três canoas com cabeços, cavernas e redes");
  }
 }
}
