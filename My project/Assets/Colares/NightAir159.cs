using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Colares {
 // One shared mesh, expanded in the vertex shader. Anchors stay put when Miguel turns.
 internal sealed class NightAir159 {
  readonly Material material;
  readonly Mesh mesh;
  readonly MeshRenderer renderer;
  internal NightAir159(Transform owner,Light[] entries){
   var shader=Resources.Load<Shader>("Nightfall");
   if(!shader){Debug.LogError("Shader Nightfall ausente");return;}
   var air=new GameObject("Várzea ao anoitecer");
   air.transform.SetParent(owner,true);
   var vertices=new List<Vector3>();
   var corner=new List<Vector2>();
   var size=new List<Vector4>();
   var tris=new List<int>();
   var random=new System.Random(197710);
   float Range(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
   void Patch(Vector3 center,float width,float height,int kind){
    int k=vertices.Count;
    var settings=new Vector4(width,height,kind,Range(.1f,97));
    for(int i=0;i<4;i++){
     vertices.Add(center);
     corner.Add(new Vector2(i==0||i==3?-1:1,i<2?-1:1));
     size.Add(settings);
    }
    tris.Add(k);tris.Add(k+1);tris.Add(k+2);
    tris.Add(k+2);tris.Add(k+3);tris.Add(k);
   }
   void Fireflies(float x,float z){
    for(int i=0;i<6;i++){
     float span=Range(.29f,.55f);
     Patch(new Vector3(x+Range(-2.4f,2.4f),Range(.56f,1.74f),z+Range(-2,2)),span,span,1);
    }
   }
   // The open channel, the forest trail, the banks of the igarapé and the chapel yard.
   for(int row=0;row<3;row++)
    for(int j=0;j<16;j++)Patch(new(-72-row*17+Range(-5,4),Range(.13f,.63f),-99+j*11+Range(-4,4)),Range(18,37),Range(1.4f,3.1f),0);
   for(int j=0;j<24;j++){
    float x=24+j*6.9f;
    Patch(new(x,Range(.27f,.93f),Range(-7,7)),Range(10,17),Range(1.7f,3.1f),0);
    Fireflies(x,(j%2==0?1:-1)*Range(2,5));
   }
   for(int i=0;i<11;i++){
    Patch(new(194+Range(-3,3),.48f,-18+i*5),Range(8,14),1.87f,0);
    Patch(new(Range(-10,10),.31f,141+4*i),12.6f,1.6f,0);
   }
   for(int row=0;row<2;row++){
    for(int j=0;j<17;j++)Fireflies(row==0?-4.8f:4.8f,-76+j*15+Range(-5,5));
    for(int j=0;j<6;j++)Fireflies(row==0?189:199,-8+7*j);
   }
   for(int i=0;i<6;i++)Fireflies(-47+Range(-4,4),-54+7*i);
   foreach(var light in entries){
    if(light.intensity>0&&(light.name=="Warm lantern"||light.name=="Lampião do largo"))Patch(light.transform.position,1.85f,1.85f,2);
   }
   // A single movable light shaft. Its position and life are owned by AnomalyDirector.
   // Small banks of vapour between the buttresses, never a wall across the path.
   for(int j=0;j<17;j++){
    float side=j%2==0?1:-1;
    Patch(new(side*Range(6,31),Range(.51f,1.65f),194+j*4.62f),Range(9,18),Range(2.1f,4.42f),0);
    Patch(new(34+j*8.7f,Range(.38f,1.42f),side*Range(4,16)),Range(9,17),Range(2.5f,4.5f),0);
   }
   Patch(Vector3.zero,1,1,3);
   // Six depth-tested cross sections scatter light from the lens through humid air.
   for(int i=0;i<6;i++)Patch(Vector3.zero,(i+.5f)/6,1,4);
   mesh=new Mesh{name="Bruma, vaga-lumes e halos"};
   mesh.SetVertices(vertices);mesh.SetUVs(0,corner);mesh.SetUVs(1,size);
   mesh.SetTriangles(tris,0);
   var bounds=mesh.bounds;bounds.Expand(new Vector3(64,56,64));mesh.bounds=bounds;
   mesh.UploadMeshData(true);
   air.AddComponent<MeshFilter>().sharedMesh=mesh;
   renderer=air.AddComponent<MeshRenderer>();
   renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
   renderer.lightProbeUsage=LightProbeUsage.Off;renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
   material=new Material(shader){name="Ar do estuário"};
   renderer.sharedMaterial=material;renderer.enabled=false;
  }
  public void Show(bool visible){if(renderer&&renderer.enabled!=visible)renderer.enabled=visible;}
  public void Dispose(){
   if(renderer)Object.Destroy(renderer.gameObject);
   if(material)Object.Destroy(material);
   if(mesh)Object.Destroy(mesh);
  }
 }
}
