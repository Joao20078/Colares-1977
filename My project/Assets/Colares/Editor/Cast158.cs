using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class Village151 {
  [Serializable] sealed class Portraits158 { public Profile158[] heads=null; }
  [Serializable] sealed class Profile158 {
   public Vector3[] v=null,n=null;
   public Color[] c=null;
   public int[] tri=null;
   public Vector3 Surface(float x,float y,float gap){
    float z=-1;
    // Interpolate this person's actual painted cheek, even at a crease.
    for(int j=0;j<tri.Length;j+=3){
     var a=v[tri[j]];var b=v[tri[j+1]]-a;var d=v[tri[j+2]]-a;
     float det=b.x*d.y-b.y*d.x;
     if(Mathf.Abs(det)<1e-10f)continue;
     float u=((x-a.x)*d.y-(y-a.y)*d.x)/det;
     float w=((y-a.y)*b.x-(x-a.x)*b.y)/det;
     if(u>=-.0001f&&w>=-.0001f&&u+w<=1.0001f)z=Mathf.Max(z,a.z+b.z*u+d.z*w);
    }
    if(z<0)throw new InvalidDataException($"Superfície do rosto {x} / {y}");
    return new(x,y,z+gap);
   }
  }
  static void Portrait158(VillageResident10 actor,int id,Profile158 shape){
   var head=actor.transform.Find("Spine/Head joint");
   var face=new CastMesh();
   var eyes=new CastMesh();var brow=new CastMesh();var jaw=new CastMesh();
   var skin=Skin158(id);
   var dark=C158("#301E1A");
   var hair=C158(new[]{"#504238","#736054","#36241E","#372221","#241A16","#503831","#251715","#3D2A20"}[id]);
   bool woman=id is 1 or 3 or 5 or 6;
   bool elder=id==0||id==1||id==5;
   for(int i=0;i<shape.tri.Length;i+=3){
    int a=shape.tri[i],b=shape.tri[i+1],c=shape.tri[i+2];
    var n=Vector3.Cross(shape.v[b]-shape.v[a],shape.v[c]-shape.v[a]);n/=n.magnitude;
    Vector3 Shade(int j)=>Vector3.Lerp(shape.n[j],n,.35f).normalized;
    face.Face(shape.v[a],shape.v[b],shape.v[c],shape.c[a],shape.c[b],shape.c[c],Shade(a),Shade(b),Shade(c));
   }
   float width=id switch{0=>.021f,1=>.019f,2=>.0205f,3=>.021f,4=>.02f,_=>.0205f};
   float openness=id switch{0=>.0061f,1=>.0064f,2=>.007f,3=>.0092f,6=>.0075f,7=>.0057f,4=>.0067f,_=>.0076f};
   float tilt=id switch{0=>-.0023f,1=>-.002f,2=>0,3=>.0026f,4=>.0012f,_=>.0006f};
   var iris=C158(new[]{"#61341E","#805332","#4B301F","#693D22","#482D1D","#684432","#532B1E","#503B2B"}[id]);
   for(int s=-1;s<=1;s+=2){
    var ear=new Vector3(s*.101f,-.001f,-.001f);
    face.Ball(skin,ear,new(.04f,elder?.075f:.064f,.044f),9,6);
    face.Ball(Dye158(skin,.71f),ear+new Vector3(s*.011f,0,.008f),new(.021f,.045f,.028f),8,5);
    face.Ball(skin,ear+new Vector3(s*.01f,-.016f,.016f),new(.016f,.024f,.018f),6,5);
    if(woman){
     var p=ear+new Vector3(s*.009f,-.026f,.013f);
     face.Ball(C158("#E8BB6C"),p,new(.012f,.015f,.013f),7,4);
    }
    float xc=.042f+(id==1?-.003f:id==4?.003f:0);
    // A curved almond, with the lash line and iris inside the same blink transform.
    Vector3 Lens(float x,float y,float push=0)=>new(s*(xc+x),y+tilt*x/width,
      .104f-x*.39f-x*x*2.5f+push);
    Vector3 EyeLine(int k,float scale){
     float t=(k-5)*.2f;
     float arc=1-t*t;
     return Lens(width*t,openness*arc*scale);
    }
    var white=C158("#E4CFB2");
    for(int k=0;k<10;k++){
     var a=EyeLine(k,1);var b=EyeLine(k+1,1);
     var c=EyeLine(k+1,-.83f);var d=EyeLine(k,-.83f);
     eyes.Quad(white,a,b,c,d);
     eyes.Rod(dark,a,b,woman?.00178f:.00156f,-1,5);
     eyes.Rod(Dye158(skin,.64f),c,d,.00107f,-1,4);
     var attachment=Vector3.up*.016f;
     var l=shape.Surface(a.x,a.y+.023f,.001f);
     var r=shape.Surface(b.x,b.y+.023f,.001f);
     face.Quad(Dye158(skin,.84f),a+attachment,b+attachment,r,l);
     face.Quad(Dye158(skin,.955f),d+attachment,c+attachment,shape.Surface(c.x,c.y+.009f,.001f),shape.Surface(d.x,d.y+.009f,.001f));
    }
    float r0=Mathf.Min(.0079f,openness*1.02f);
    void Disc(float radius,float depth,Color c){
     for(int j=0;j<12;j++){
      Vector3 Point(int i)=>Lens(-.0013f+Mathf.Cos(i*Mathf.PI/6)*radius,.0005f+Mathf.Sin(i*Mathf.PI/6)*radius*.86f,depth);
      eyes.Tri(c,Lens(-.0013f,.0005f,depth),Point(j),Point(j+1));
     }
    }
    Disc(r0+.0007f,.0016f,dark);Disc(r0,.00195f,iris);Disc(.0039f,.0024f,C158("#191914"));
    eyes.Ball(C158("#FFF4D4"),Lens(-.0013f-s*.0028f,.003f,.0031f),new(.0029f,.0027f,.0013f),5,4);
    float raise=(s==1&&id==2?.005f:0)+(id==4?-.003f:0);
    Vector3 Ridge(float t,float h){
     float y=.036f+Mathf.Sin(2.9f*t)*(woman?.0115f:.0075f)+raise+tilt*t;
     float x=s*(.015f+.059f*t);
     return shape.Surface(x,y+h,.0027f);
    }
    for(int k=0;k<7;k++){
     float a=k/7f,b=(k+1)/7f;
     float h=(woman?.0071f:.0115f)*(1-.72f*a);
     brow.Quad(hair,Ridge(a,0),Ridge(b,0),Ridge(b,h*.86f),Ridge(a,h));
     var p=shape.Surface(s*(xc+(a-.5f)*.047f),.0035f-.004f*Mathf.Sin(a*3),.0012f);
     var q=shape.Surface(s*(xc+(b-.5f)*.047f),.0035f-.004f*Mathf.Sin(b*3),.0012f);
     face.Rod(Dye158(skin,elder?.737f:.855f),p,q,.00091f,.00068f,4);
    }
    var nostril=shape.Surface(s*(id==4?.014f:.012f),-.037f,.0018f);
    face.Ball(Dye158(skin,.42f),nostril,new(.0105f,.0053f,.006f),7,4);
    if(elder){
     for(int r=0;r<2;r++){
      for(int j=0;j<4;j++){
       Vector3 Crease(int n)=>shape.Surface(s*(.063f+.0046f*n),.012f-r*.004f+n*(r==0?.001f:-.0017f),.0011f);
       face.Rod(Dye158(skin,.705f),Crease(j),Crease(j+1),.00084f,.0006f,4);
      }
     }
     for(int j=0;j<5;j++){
      Vector3 Fold(int n)=>shape.Surface(s*(.022f+.0041f*n),-.042f-.0062f*n,.0012f);
      face.Rod(Dye158(skin,.782f),Fold(j),Fold(j+1),.001f,.0007f,5);
     }
    }
   }
   float span=id==1?.029f:id==4?.038f:.033f;
   float smile=id switch{0=>-.002f,1=>.0048f,2=>-.001f,3=>.0027f,6=>.0032f,7=>-.002f,4=>.0015f,_=>-.0032f};
   Color tint=Color.Lerp(skin,C158("#7C302B"),woman?.53f:.25f);
   Vector3 Lip(int n,int row){
    float u=n/6f-1;
    float falloff=1-u*u;
    float h=-.067f+smile*u*u+.001f*u+(row==1?falloff*(.0046f+.0041f*Mathf.Sin(Mathf.Abs(u)*Mathf.PI)):row==-1?-.008f*falloff:0);
    return shape.Surface(span*u,h,.001f+falloff*(row==0?.005f:row==1?.002f:.0047f));
   }
   for(int n=0;n<12;n++){
    var p=Lip(n,0);var q=Lip(n+1,0);
    face.Quad(Dye158(tint,.831f),Lip(n,1),Lip(n+1,1),q,p);
    face.Rod(Dye158(dark,.87f),p,q,.0011f,-1,5);
    Vector3 Gap(Vector3 edge){
     float a=Mathf.Clamp01(1-Mathf.Pow(edge.x/span,2));
     return edge-new Vector3(0,.007f,.0027f)*a;
    }
    face.Quad(dark,p,q,Gap(q),Gap(p));
    jaw.Quad(Dye158(tint,1.128f),p,q,Lip(n+1,-1),Lip(n,-1));
   }
   face.Mount(head,"Rosto158-"+id);
   eyes.Mount(head,"Olhar158-"+id).localPosition=Vector3.up*.016f;
   brow.Mount(head,"Expressao158-"+id);
   jaw.Mount(head,"Labio158-"+id);
  }

  // Merge cloth and limbs under a single skin, weighting the bend across both sides of
  // each seam. Work props, eyelids and the draped skirt retain their independent pivots.
  static void Stitch158(VillageResident10 actor,int id){
   var root=actor.transform;
   var rig=actor.GetComponent<ResidentAnimation14>();
   Transform Foot(Transform knee){
    var a=knee.Find("Tornozelo");
    if(a)return a;
    a=new GameObject("Tornozelo").transform;
    a.SetParent(knee,false);
    a.localPosition=new Vector3(0,-.352f,0);
    return a;
   }
   var bones=new[]{rig.torso,actor.leftArm,actor.rightArm,rig.leftElbow,rig.rightElbow,
    actor.leftLeg,actor.rightLeg,rig.leftKnee,rig.rightKnee,rig.head,Foot(rig.leftKnee),Foot(rig.rightKnee)};
   if(bones.Any(t=>!t)||bones.Distinct().Count()!=bones.Length)throw new InvalidDataException("Pivôs "+actor.name);
   var positions=new System.Collections.Generic.List<Vector3>();
   var colors=new System.Collections.Generic.List<Color32>();
   var normals=new System.Collections.Generic.List<Vector3>();
   var uv=new System.Collections.Generic.List<Vector2>();
   var weights=new System.Collections.Generic.List<BoneWeight>();
   int joints=0;
   float Ramp(float y,float min,float max)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(min,max,y));
   var items=root.GetComponentsInChildren<MeshFilter>().Where(t=>t.sharedMesh&&!EditorUtility.IsPersistent(t.sharedMesh)&&t.name.Contains("158-")).ToArray();
   if(items.Length!=10)throw new InvalidDataException($"Costura {id}: {items.Length}");
   foreach(var part in items){
    var mesh=part.sharedMesh;
    int joint=Array.IndexOf(bones,part.transform.parent);
    var matrix=root.worldToLocalMatrix*part.transform.localToWorldMatrix;
    var verts=mesh.vertices;
    var ns=mesh.normals;
    colors.AddRange(mesh.colors32);uv.AddRange(mesh.uv);
    for(int i=0;i<verts.Length;i++){
     var p=verts[i];int other=0;float f=0;
     // Painted shadows under the neckline, sleeves and trouser cuffs travel with the fabric.
     float shade=1;
     if(joint==0)shade-=.19f*Ramp(p.y,.382f,.52f)*(1-Ramp(Mathf.Abs(p.x),.042f,.148f));
     if(joint==1||joint==2)shade-=.18f*(1-Ramp(p.x*Mathf.Sign(bones[joint].localPosition.x),-.063f,.012f));
     if(joint>=3&&joint<=8)shade-=.135f*Ramp(p.y,-.151f,.032f);
     int vertex=positions.Count;
     colors[vertex]=Dye158(colors[vertex],shade);
     if(joint==0){
      if(p.y>.482f){other=9;f=.54f*Ramp(p.y,.49f,.59f);}
      else if(Mathf.Abs(p.x)>.14f&&p.y>.338f){
       other=p.x*bones[1].localPosition.x>0?1:2;
       f=.49f*Ramp(Mathf.Abs(p.x),.14f,.236f)*Ramp(p.y,.338f,.44f);
      }else if(p.y<-.041f){
       other=p.x*bones[5].localPosition.x>0?5:6;
       f=.68f*Ramp(-p.y,.045f,.18f);
      }
     }else if(joint<=2){
      // Cut a sloping shoulder cap, following the angle of the clavicle.
      float side=Mathf.Sign(bones[joint].localPosition.x);
      float crown=Ramp(p.y,-.114f,.052f);
      p.y-=crown*(.022f+side*p.x*.54f);
      p.x-=side*crown*.024f;
      if(p.y<-.14f){other=joint+2;f=Ramp(-p.y,.225f,.358f);}
      else f=.59f*Ramp(p.y,-.077f,.061f);
     }else if(joint<=4){
      other=joint-2;f=Ramp(p.y,-.069f,.068f);
     }else if(joint<=6){
      if(p.y<-.22f){other=joint+2;f=Ramp(-p.y,.353f,.502f);}
      else f=.62f*Ramp(p.y,-.103f,.049f);
     }else if(p.y<-.221f){
      other=joint+3;f=Ramp(-p.y,.292f,.379f);
     }else{
      other=joint-2;f=Ramp(p.y,-.076f,.072f);
     }
     if(f>.015f&&f<.985f)joints++;
     weights.Add(f>.5f
      ?new BoneWeight{boneIndex0=other,weight0=f,boneIndex1=joint,weight1=1-f}
      :new BoneWeight{boneIndex0=joint,weight0=1-f,boneIndex1=other,weight1=f});
     positions.Add(matrix.MultiplyPoint3x4(p));normals.Add(matrix.MultiplyVector(ns[i]).normalized);
    }
    Object.DestroyImmediate(part.gameObject);
    Object.DestroyImmediate(mesh);
   }
   if(joints<75)throw new InvalidDataException("Pesos do corpo");
   string label="Corpo158-"+id;
   var skin=Prepare158(label,true);
   if(positions.Count>=65535)skin.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
   skin.SetVertices(positions);skin.SetTriangles(Enumerable.Range(0,positions.Count).ToArray(),0);
   skin.SetNormals(normals);skin.SetColors(colors);skin.SetUVs(0,uv);
   skin.bindposes=bones.Select(t=>t.worldToLocalMatrix*root.localToWorldMatrix).ToArray();
   skin.boneWeights=weights.ToArray();skin.RecalculateBounds();
   if(workshop169){Save158(skin);return;}
   var node=new GameObject(label);node.transform.SetParent(root,false);
   var body=node.AddComponent<SkinnedMeshRenderer>();
   body.bones=bones;body.rootBone=root;body.quality=SkinQuality.Bone2;
   body.sharedMesh=Save158(skin);
   body.sharedMaterial=cotton158;
   body.localBounds=new Bounds(new(0,.96f,.12f),new(2.2f,2.16f,2.14f));
   Debug.Log($"RC158 {id} corpo={positions.Count/3} triângulos, vértices com peso duplo={joints}");
  }
  public static void Cast158(){
   if(!Application.isBatchMode)throw new InvalidOperationException("Somente em sessão de importação");
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   var shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Colares/Portrait158.shader");
   if(!shader||!shader.isSupported||ShaderUtil.ShaderHasError(shader))throw new InvalidDataException("Shader de pele");
   cotton158=Asset(new Material(shader){name="Pigmento158",enableInstancing=true},"Pigmento158");
   var heads=JsonUtility.FromJson<Portraits158>(File.ReadAllText("Tools/Rostos158.json")).heads;
   if(heads.Length!=6)throw new InvalidDataException("Modelos");
   int mask=0;
   foreach(var actor in Object.FindObjectsByType<VillageResident10>()){
    int id=Objectives1201.ResidentIndex(actor.residentName);
    if(id<0||id>=6)continue;
    if((mask&(1<<id))!=0)throw new InvalidDataException("Morador duplicado "+actor.name);
    mask|=1<<id;
    var t=actor.transform;var spine=t.Find("Spine");
    var old=spine.Find("Saia de algodão");
    if(old&&!old.GetComponent<MeshFilter>().sharedMesh.name.StartsWith("Saia158-"))old.name="Saia RC157";
    foreach(var r in t.GetComponentsInChildren<Renderer>(true)){
     if(r.name=="Vara de pesca")continue;
     var mesh=r is SkinnedMeshRenderer sk?sk.sharedMesh:r.GetComponent<MeshFilter>()?.sharedMesh;
     if(mesh&&mesh.name.Contains("158-")&&AssetDatabase.GetAssetPath(mesh).StartsWith(Folder)){
      if(r.transform.childCount!=0||r.GetComponent<Collider>()||r.GetComponent<MonoBehaviour>())
       throw new InvalidDataException("Inspecionar referência "+r.name);
      Object.DestroyImmediate(r.gameObject);
      continue;
     }
     if(r is MeshRenderer||r is SkinnedMeshRenderer)r.enabled=false;
    }
    float breadth=id switch{0=>.218f,1=>.197f,2=>.21f,3=>.187f,4=>.214f,_=>.199f};
    foreach(var pivot in new[]{actor.leftArm,actor.rightArm}){
     var socket=pivot.localPosition;
     socket.x=Mathf.Sign(socket.x)*breadth;
     pivot.localPosition=socket;
    }
    Costume158(actor,id);Limbs158(actor,id);Stitch158(actor,id);
    Handwork158(spine,id);
    Portrait158(actor,id,heads[id]);Hair158(actor,id);
   }
   if(mask!=63)throw new InvalidDataException("Faltam moradores");
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
  }
 }
}
