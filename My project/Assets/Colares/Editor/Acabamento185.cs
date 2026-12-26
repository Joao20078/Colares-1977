using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Colares.EditorTools {
 public static partial class Village151 {
  // Authoring only. Local measurements are in metres. Never rebake the scene.
  public static void Bake185(){
   const string path="Assets/Resources/Colares/Ribeira185.asset";
   var library=new Dictionary<string,Mesh>();
   if(System.IO.File.Exists(path)){
    foreach(var obj in AssetDatabase.LoadAllAssetsAtPath(path))
     if(obj is Mesh mesh)library.Add(mesh.name,mesh);
    if(!library.ContainsKey("Ribeira185"))throw new System.IO.InvalidDataException(path);
   }
   void Store(string name,CastMesh geometry){
    bool existing=library.TryGetValue(name,out var mesh);
    if(!existing)mesh=new Mesh{name=name};
    else mesh.Clear();
    geometry.WriteMesh(mesh);
    if(!existing){
     if(library.Count==0)AssetDatabase.CreateAsset(mesh,path);
     else AssetDatabase.AddObjectToAsset(mesh,path);
     library.Add(name,mesh);
    }
    EditorUtility.SetDirty(mesh);
    Debug.Log($"RC185 malha {name} vértices={mesh.vertexCount} triângulos={mesh.triangles.Length/3}");
   }
   var m=new CastMesh();
   var x=Vector3.right;var y=Vector3.up;var z=Vector3.forward;
   var clay=C158("#B95535");var palm=C158("#627443");var leaf=C158("#87964E");
   var brass=C158("#E0A954");var reed=C158("#BF864A");var iron=C158("#323936");
   var oak=C158("#74402A");var umber=C158("#42291F");var milk=C158("#E8D5AB");
   var tin=C158("#93B1A4");var teal=C158("#346465");
   // Woven rim and hand-bound ribs. All vessels have a visible opening.
   void Loop(Vector3 center,float r,float ry,float gauge,Color c,int count=14){
    Vector3 P(int i)=>center+r*x*Mathf.Cos(i*2*Mathf.PI/count)+ry*z*Mathf.Sin(i*2*Mathf.PI/count);
    for(int i=0;i<count;i++)m.Rod(i%4==0?c*.82f:c,P(i),P(i+1),gauge,-1,5);
   }
   void Weir(Vector3 p,float scale){
    for(int i=0;i<16;i++){
     float t=i*Mathf.PI/8;
     var axis=x*Mathf.Cos(t)+z*Mathf.Sin(t);
     var bend=p+(.28f*axis+.33f*y)*scale;
     var top=p+(.116f*axis+.695f*y)*scale;
     m.Rod(i%2==0?reed:brass,p+.175f*axis*scale,bend,.012f*scale,-1,4);
     m.Rod(reed,bend,top,.011f*scale,-1,4);
     m.Rod(oak,top,p+(.038f*axis+.518f*y)*scale,.008f*scale,-1,4);
    }
    for(int i=0;i<6;i++){
     float r=new[]{.18f,.212f,.281f,.233f,.127f,.116f}[i]*scale;
     Loop(p+new[]{.019f,.122f,.33f,.435f,.668f,.694f}[i]*scale*y,r,r,.016f*scale,i%2==0?oak:reed,16);
    }
   }
   void Fish(Vector3 basePoint,float yaw,float length,Color back){
    // Rounded head, glint, gill slit, lateral line and forked tail on a broad leaf.
    var turn=Quaternion.Euler(0,yaw,0);
    Vector3 F(float a,float b,float c)=>basePoint+turn*new Vector3(a,b,c)*length;
    m.Ball(back,F(0,.105f,-.025f),new Vector3(.36f,.195f,.78f)*length,10,6,turn);
    m.Ball(tin,F(.066f,.116f,-.058f),new Vector3(.243f,.151f,.637f)*length,9,5,turn);
    m.Ball(milk,F(.067f,.174f,-.279f),new Vector3(.084f,.038f,.084f)*length,7,4,turn);
    m.Ball(iron,F(.071f,.192f,-.28f),new Vector3(.042f,.012f,.042f)*length,6,3,turn);
    m.Rod(brass,F(-.032f,.204f,-.149f),F(-.015f,.14f,.31f),.006f,-1,4);
    m.Rod(iron,F(-.124f,.128f,-.174f),F(.002f,.196f,-.169f),.005f,-1,4);
    m.Rod(iron,F(.002f,.196f,-.169f),F(.142f,.139f,-.162f),.004f,-1,4);
    foreach(int s in new[]{-1,1}){
     var tip=F(s*.198f,.045f,.519f);
     var root=F(0,.096f,.278f);
     var tail=F(0,.061f,.426f);
     m.Tri(back,root,tail,tip);m.Tri(back,root,tip,tail);
     m.Rod(clay,root,tip,.009f,.003f,4);
     m.Rod(teal,F(s*.141f,.084f,-.076f),F(s*.228f,.024f,.156f),.026f,.004f,5);
    }
   }
   // Matching the fishmonger's original counter at y=1.176 plus the 156 lift.
   foreach(int sign in new[]{-1,1}){
    float a=-57.5f+.55f*sign;
    var pan=new Vector3(a,1.78f,-21);
    m.Rod(brass,pan,pan+y*.087f,.052f,.224f,12);
    m.Rod(umber,pan+y*.087f,pan+y*.093f,.197f,-1,12);
    Loop(pan+y*.093f,.222f,.222f,.012f,brass);
    if(sign<0)for(int i=0;i<3;i++){
     var p=pan+y*.093f+new Vector3(.072f*(i-1),0,.055f*(i%2));
     m.Rod(iron,p,p+y*.065f,.033f,.027f,8);
     m.Ball(brass,p+y*.074f,new(.04f,.03f,.04f),7,4);
    }
   }
   // The old pulley stopped at y=3.18, well short of the 4.47 m ridge.
   m.Rod(iron,new(-57.5f,3.14f,-21),new(-57.5f,4.43f,-21),.024f,-1,6);
   m.Rod(oak,new(-60.16f,3.076f,-21),new(-54.84f,3.076f,-21),.079f,-1,6);
   for(int j=0;j<2;j++){
    var p=new Vector3(-58.119f+1.146f*j,1.176f,-20.32f);
    m.Box(umber,p+y*.024f,new(1.108f,.047f,.858f));
    foreach(int s in new[]{-1,1}){
     m.Box(reed,p+y*.067f+z*(.422f*s),new(1.114f,.094f,.023f));
     m.Box(oak,p+y*.067f+x*(.549f*s),new(.022f,.094f,.843f));
    }
    for(int i=0;i<6;i++){
     var q=p+x*((i-2.5f)*.17f);
     m.Box(i%2==0?palm:leaf,q+y*.053f,new(.168f,.011f,.762f),Quaternion.Euler(0,i%2==0?4:-3,0));
    }
    for(int i=0;i<3;i++)Fish(p+y*.061f+x*((i-1)*.346f)+z*((i%2)*.091f-.067f),
       (i%3-1)*12+(j==1?180:0),.51f+.047f*((i+j)%3),j==0?teal:C158("#904730"));
   }
   // Splayed table legs meet the boards and floor. Keep both aisles empty.
   foreach(float a in new[]{-59.32f,-55.68f})foreach(float d in new[]{-20.64f,-19.91f}){
    m.Box(oak,new(a,1.088f,d),new(.169f,.066f,.159f));
    m.Rod(reed,new(a,.666f,d),new(Mathf.Lerp(a,-57.5f,.31f),1.076f,d),.058f,-1,5);
   }
   Weir(new(-55.165f,.294f,-18.378f),1.06f);
   Weir(new(-55.26f,.294f,-17.76f),.86f);
   // Stitched striped cloth hung between the uprights at the back.
   for(int side=-1;side<=1;side+=2){
    float a=-57.5f+side*2.62f;
    for(int j=0;j<14;j++){
     var p=new Vector3(a,2.752f,-23.989f+j*.445f);
     var q=p+z*.446f;
     Vector3 Hem(Vector3 at)=>at+new Vector3(-side*.089f,-.624f+.118f*Mathf.Cos((at.z+21)*2),0);
     var c=j%3==0?teal:milk*.84f;
     m.Quad(c,p,q,Hem(q),Hem(p));m.Quad(c,q,p,Hem(p),Hem(q));
     m.Rod(umber,Hem(p),Hem(q),.015f,-1,4);
    }
    m.Rod(oak,new(a,2.75f,-24.4f),new(a,2.75f,-17.6f),.039f,-1,5);
   }
   Store("Ribeira185",m);
   m=new CastMesh();
   // Two working traps on the bank. The open route to the sale is 3 m wide.
   Weir(Vector3.zero,1);
   Store("Matapi",m);
   m=new CastMesh();
   for(int i=0;i<3;i++){
    var a=new Vector3(-3.19f+i*.21f,-.12f,-80.98f);
    m.Rod(reed,a,a+new Vector3(-.28f,1.06f+.24f*i,.29f),.044f,.023f,7);
   }
   // Salt-stained drip cap and diagonal braces on the net rack.
   foreach(float d in new[]{-91.67f,-87.94f}){
    var q=new Vector3(1.39f,2.32f,d);
    m.Rod(clay,q,q+.104f*y,.087f,-1,7);
    m.Rod(reed,q+.104f*y,q+.159f*y,.083f,-1,7);
   }
   m.Rod(oak,new(-1.38f,2.257f,-88.64f),new(-.925f,2.771f,-88.64f),.032f,-1,6);
   Store("Matapis da chegada",m);
   for(int k=0;k<3;k++){
    m=new CastMesh();
    var c=k==0?teal:k==1?clay:iron;
    // Porcelain and tin, on the original narrow armoire. Leave the moving
    // lid and the note on the dresser completely independent.
    var p=Vector3.zero;
    m.Rod(milk,p,p+.017f*y,.114f,.14f,12);
    m.Rod(c,p+.017f*y,p+.022f*y,.139f,-1,12);
    m.Rod(milk,p+.022f*y,p+.032f*y,.13f,.116f,12);
    m.Rod(c,p+.032f*y,p+.178f*y,.071f,.087f,12);
    m.Rod(milk,p+.178f*y,p+.186f*y,.087f,-1,12);
    m.Rod(umber,p+.186f*y,p+.187f*y,.074f,-1,12);
    for(int i=0;i<8;i++){
     Vector3 At(int j)=>p+x*(.075f+.069f*Mathf.Sin(j*Mathf.PI/8))+y*(.112f+.046f*Mathf.Cos(j*Mathf.PI/8));
     m.Rod(c,At(i),At(i+1),.012f,-1,5);
    }
    Store("Ágata • "+k,m);
   }
  }
 }
}
