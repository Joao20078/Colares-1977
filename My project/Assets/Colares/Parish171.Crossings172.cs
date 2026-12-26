using System.Collections.Generic;
using UnityEngine;

namespace Colares {
 public sealed partial class Parish171 {
  // The north road splits BEFORE the square benches. The last two paths run along
  // opposite sides of the chapel, then meet the pre-existing road to the three lots.
  static readonly Vector2[][] DistrictRoutes={
   new Vector2[]{new(0,90),new(0,115),new(0,145),new(0,167),new(0,177.6f)},
   new Vector2[]{new(0,166),new(-2.39f,169.33f),new(-6.24f,171.61f),new(-5.7f,183)},
   new Vector2[]{new(0,166),new(2.39f,169.33f),new(6.25f,171.61f),new(5.64f,185),new(5.33f,189),new(0,196)},
   new Vector2[]{new(0,102),new(-9,101),new(-17,103),new(-26,101),new(-36.6f,104),new(-37,108.4f)},
   new Vector2[]{new(0,126),new(10,125.9f),new(21,125.6f),new(28,130),new(35.7f,135.6f),new(36,141.48f)},
   new Vector2[]{new(-6.24f,171.61f),new(-12,174.1f),new(-22,174.8f),new(-30,170),new(-36,171),new(-36,174.48f)}
  };
  static float DistrictDistance(float x,float z){
   float d=DistanceTo(DistrictRoutes,x,z);
   float ax=Mathf.Abs(x);
   if(ax<15){
    float lane=Vector2.Distance(new(Mathf.Max(0,ax-12),Mathf.Min(0,z-111)),new(0,0));
    if(z<=111.5f)d=Mathf.Min(d,lane);
    for(int row=0;row<4;row++){
     float t=Mathf.Clamp01((ax-1.42f)/12.12f);
     int lot=row*2+(x>0?1:0);
     float bend=Mathf.Sin(Mathf.PI*t)*(.72f*Mathf.Sin(lot*2.6f)+Mathf.Sin(t*9+lot)*.26f);
     d=Mathf.Min(d,Mathf.Abs(z-132-12*row+(x>0?1:-1)*bend));
    }
   }
   return d;
  }
  static float DistrictLevel(float x,float z,float road){
   float ax=Mathf.Abs(x);
   float plain=Blend(20.5f,28,ax)*(1-Blend(30,33,ax))+Blend(40,47,ax);
   float rise=.081f+.391f*Noise(x,z,.106f);
   float margin=.017f*Mathf.Sin(.84f*x+.42f*z)+.019f*Noise(x,z,.39f);
   float lane=Blend(1.04f,3.12f,road);
   // Keep the existing porches, chapel, photo tables and outer cabins on their surveyed datums.
   float top=Mathf.Lerp(.014f,-.049f,lane)+lane*plain*rise+margin*Blend(2,5,road)*plain;
   if(ax>31&&ax<41&&((x<0&&(Mathf.Abs(z-112)<4.6f||Mathf.Abs(z-178)<4.6f))||
     (x>0&&Mathf.Abs(z-145)<4.6f)))top=.004f;
   return top;
  }
  static float EdgeHeight(MeshCollider original,float x,float z){
   var ray=new Ray(new Vector3(Mathf.Clamp(x,-54.999f,54.999f),4,Mathf.Clamp(z,-89.999f,89.999f)),Vector3.down);
   return original.Raycast(ray,out var hit,8)?hit.point.y:-.05f;
  }
  // Resolve the difference between the actual last row of RC081 and the two extensions.
  // Do not sample physics globally here. The raised path and the roof of a hut may be closer.
  static float[] Seam(MeshCollider original,bool east,int count){
   var edge=new float[count];
   for(int i=0;i<count;i++)edge[i]=east?EdgeHeight(original,55,i-90):EdgeHeight(original,(i-126)*.5f,90);
   return edge;
  }
  static Mesh EastBank(MeshCollider original){
   const int nx=91,nz=181;
   var left=Seam(original,true,nz);
   var points=new Vector3[nx*nz];var colors=new Color32[points.Length];
   var triangles=new int[(nx-1)*(nz-1)*6];int slot=0;
   for(int j=0;j<nz;j++)for(int i=0;i<nx;i++){
    int k=j*nx+i;
    float x=55+i,z=j-90;
    float verge=Blend(1.14f,2.24f,Mathf.Abs(z));
    float edge=Blend(0,6.7f,i)*(1-Blend(85,90,i));
    float h=Mathf.Lerp(left[j],-.05f,Blend(0,6.7f,i))+
     edge*((1-verge)*.076f+.041f*Noise(x,z,.155f)*verge);
    points[k]=new(x,h,z);
    var c=Color.Lerp(new Color(.46f,.344f,.226f),new Color(.291f,.338f,.159f),verge);
    c*=.74f+.39f*Noise(x,z,.39f);c.a=1-.75f*edge*(1-verge)*Blend(.57f,.761f,Noise(x,z,.35f));
    colors[k]=c;
    if(i*j==0)continue;
    triangles[slot++]=k-nx-1;triangles[slot++]=k-1;triangles[slot++]=k;
    triangles[slot++]=k-nx-1;triangles[slot++]=k;triangles[slot++]=k-nx;
   }
   var mesh=new Mesh{name="Picada do igarapé",vertices=points,triangles=triangles,colors32=colors};
   mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
  }

  // The benches share two meshes with the posts and altar. Shift just the two benches,
  // in their own local coordinates. Keep shared scene assets intact.
  const float BenchShift=5.31f;
  static void Square(List<Mesh> owned){
   var square=GameObject.Find("Caminhos 157/Largo das promessas");
   if(!square)return;
   var benches=new List<Transform>();
   foreach(Transform t in square.transform)
    if(t.name=="Banco do largo"&&Mathf.Abs(t.localPosition.z+13.62f)<.04f)benches.Add(t);
   if(benches.Count!=2)return;
   var selected=new List<(MeshFilter filter,Mesh mesh)>();
   foreach(var filter in square.GetComponentsInChildren<MeshFilter>()){
    var source=filter.sharedMesh;
    if(!source||!source.isReadable||!source.name.StartsWith("Largo157-"))continue;
    if(source.name!="Largo157-Cedro155"&&source.name!="Largo157-Ipe155")continue;
    var v=source.vertices;int moved=0;
    for(int i=0;i<v.Length;i++){
     if(Mathf.Abs(Mathf.Abs(v[i].x)-4.38f)>.29f||Mathf.Abs(v[i].z+13.62f)>1.27f||v[i].y>1.07f)continue;
     v[i].z-=BenchShift;moved++;
    }
    if(moved==0)continue;
    var mesh=Instantiate(source);mesh.vertices=v;mesh.RecalculateBounds();
    owned.Add(mesh);selected.Add((filter,mesh));
   }
   if(selected.Count!=2){Debug.LogError("Geometria dos bancos do largo não reconhecida.");return;}
   foreach(var part in selected)part.filter.sharedMesh=part.mesh;
   foreach(var t in benches)t.localPosition-=Vector3.forward*BenchShift;
  }

  static void Retire(Transform root,string part){
   var old=root.Find(part);if(old)old.gameObject.SetActive(false);
  }
  // Project the original vegetation to the actual triangles along the new paths.
  // Both planting tools store a crown as the sibling following the stem.
  static bool ReserveLot(float x,float z,float radius){
   foreach(var c in District172.Sites){
    if(Mathf.Abs(x-c.x)<3.75f+radius&&z>c.z-5.38f-radius&&z<c.z+4.31f+radius)return true;
   }
   float ax=Mathf.Abs(x);
   if(Mathf.Abs(ax-12)<4.7f+radius&&Mathf.Abs(z-114)<5.74f+radius)return true;
   if(ax<4.3f+radius&&Mathf.Abs(z-183)<6+radius)return true;
   if(ax>12-radius&&ax<21.9f+radius)
    for(int row=0;row<4;row++)if(Mathf.Abs(z-132-12*row)<3.86f+radius)return true;
   return false;
  }
  static void AlignVerge(MeshCollider ground){
   int moved=0;
   foreach(var rootName in new[]{"Mata e rio 155","RC1181 Village vegetation","RC1163 Northern understory","Vida ribeirinha 151"}){
    var root=GameObject.Find(rootName);
    if(!root)continue;
    foreach(Transform t in root.transform){
     if(!t.gameObject.activeSelf)continue;
     var p=t.position;
     if(p.z<96||p.z>190||Mathf.Abs(p.x)>54)continue;
     bool palm=t.name=="Açaizeiro",trunk=t.name=="Village tropical trunk";
     bool banana=t.name=="Bananeira";
     if(!palm&&!trunk&&!banana&&(p.y>1||t.name is not ("Folhagem de margem" or "Village fern" or "Tropical cluster")))continue;
     bool tall=palm||trunk;
     float margin=banana?2.33f:tall?1.13f:1.32f;
     Vector3 q=p;
     bool Reserved(Vector3 point)=>ReserveLot(point.x,point.z,margin)||Trail(point.x,point.z)<margin+1.51f;
     // Search around each original root. Move the whole LOD group, including the
     // two foliage meshes. Never move only the visible mesh of the current LOD.
     if(Reserved(p)){
      float start=p.x*1.419f+p.z*.86f;
      for(int k=0;k<54;k++){
       float angle=start+k*2.39996f;
       var attempt=p+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*(1.58f+.247f*k);
       if(Mathf.Abs(attempt.x)>53.4f||attempt.z<97||attempt.z>191||Reserved(attempt))continue;
       q=attempt;break;
      }
     }else if(Mathf.Abs(p.x)<20&&p.z<171)continue;
     if(!ground.Raycast(new Ray(new(q.x,3,q.z),Vector3.down),out var hit,6))continue;
     float baseY=trunk?t.localScale.y-.03f:palm?-.04f:-.036f;
     q=hit.point+Vector3.up*baseY;
     int next=t.GetSiblingIndex()+1;
     if(tall&&next<t.parent.childCount){
      var pair=t.parent.GetChild(next);
      if(pair.name==(palm?"Folhagem de margem":"Village tropical crown"))pair.position+=q-p;
     }
     if((q-p).sqrMagnitude>.04f)moved++;
     t.position=q;
    }
   }
   #if UNITY_EDITOR
   Debug.Log($"RC172 vegetação deslocada mais de 20 cm junto às trilhas: {moved}");
   #endif
  }
  // RC117.2 uses a half-metre grid with a constant datum (-5 cm) through
  // the trail, bridge ends and cabin. Only compress the depressions below it.
  // At the deepest point the ground must clear the crest of River25
  // (-.213 + .035 + .025 + .014 = -.139 m). Do not touch the creek bed.
  static void DrainBanks(Transform woods,Transform crowns,List<Mesh> owned){
   if(!woods)return;
   var banks=woods.Find("RC1172 Natural terrain");
   if(!banks)return;
   void Bank(string name,int first,int width){
    var bank=banks.Find(name);
    if(!bank||!bank.TryGetComponent<MeshFilter>(out var filter)||!bank.TryGetComponent<MeshCollider>(out var collider))return;
    var old=filter.sharedMesh;
    if(!old||!old.isReadable||old.vertexCount!=width*301||old.bounds.min.y>=-.12f||old!=collider.sharedMesh)return;
    var points=old.vertices;
    if(Mathf.Abs(points[0].x-first)>.01f||Mathf.Abs(points[width].z+74.5f)>.01f)return;
    var rise=new float[points.Length];
    for(int i=0;i<points.Length;i++){
     float depth=-.05f-points[i].y;
     if(depth<=0)continue;
     rise[i]=depth*depth/(.067f+depth);
     points[i].y+=rise[i];
    }
    // Same diagonal as the triangles in Terrain1172. Move the whole LOD
    // parent once. Moving only the near fern would make it jump at a distance.
    void Settle(Transform group){
     if(!group)return;
     foreach(Transform t in group){
      var p=t.position;
      float u=(p.x-first)*2,v=(p.z+75)*2;
      if(u<0||u>width-1||v<0||v>300)continue;
      if(t.name is not ("Deep forest trunk" or "Deep forest canopy" or "Exposed root" or "Fern cluster"
       or "Fallen log" or "Bank stone" or "Copa de várzea" or "Bifurcação"))continue;
      int x=Mathf.Min((int)u,width-2),z=Mathf.Min((int)v,299),k=x+z*width;
      u-=x;v-=z;
      float dy=u+v<=1?rise[k]*(1-u-v)+rise[k+1]*u+rise[k+width]*v:
       rise[k+1+width]*(u+v-1)+rise[k+1]*(1-v)+rise[k+width]*(1-u);
      if(dy>.0001f)t.position=p+Vector3.up*dy;
     }
    }
    var model=Instantiate(old);owned.Add(model);
    model.name=old.name+" • barranco";
    model.vertices=points;model.RecalculateNormals();model.RecalculateBounds();
    filter.sharedMesh=model;collider.sharedMesh=model;
    Settle(woods);Settle(crowns);
    Settle(woods.Find("RC1171 Details"));Settle(woods.Find("RC1173 Living forest"));
   }
   Bank("Western sculpted terrain",145,93);
   Bank("Eastern sculpted terrain",198,111);
  }
  static void JoinRoads(Transform district,Transform street,Transform area,List<Mesh> owned,Mesh east,Material soil,MeshCollider ground){
   // Existing limits at X ±55 on the north lots, Z 280 and X 253 remain the perimeter.
   // Clear only former internal seams. The creek safety boxes still fence the water.
   Retire(district,"Northern district terrain");
   Retire(district,"North trail");
   Retire(district,"North boundary");
   Retire(district,"Eastern forest terrain");
   Retire(district,"East trail");
   Retire(district,"East boundary");
   // Only 150 m of the 180 m legacy edge has walkable ground on the far side.
   foreach(int sign in new[]{-1,1}){
    var tip=Node(area,"Limite exterior",new(145,2,sign*82.5f));
    Box(tip,Vector3.zero,new(.5f,5,15.5f));
   }
   foreach(Transform t in street){
    if(t.name!="Map boundary"||!t.TryGetComponent<BoxCollider>(out var box))continue;
    if(Mathf.Abs(t.position.x-54)<.1f&&box.bounds.size.z>170||
       Mathf.Abs(t.position.z-89)<.1f&&box.bounds.size.x>100)box.enabled=false;
   }
   var fields=GameObject.Find("Campos e margens");
   if(fields)foreach(Transform t in fields.transform)
    if(t.name=="Limite lateral da rua"&&Mathf.Abs(t.position.z-89)<.1f)t.gameObject.SetActive(false);
   var path=Node(area,"Picada de terra",Vector3.zero);
   Shape(path,east,soil).shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   path.gameObject.AddComponent<MeshCollider>().sharedMesh=east;
   // The 157 walkways were flat, decorative strips at a fixed Y. The new soil
   // contains their curved tracks. Keep the railings and the actual timber steps.
   var lanes=GameObject.Find("Caminhos 157");
   if(lanes)for(int i=0;i<8;i++){
    var strip=lanes.transform.Find($"Entrada {i}/Lote{i}-157-Barro155");
    if(strip&&strip.TryGetComponent<MeshRenderer>(out var overlay))overlay.enabled=false;
   }
   Square(owned);
   // The old lowland forest contains detached crowns. Shift trunks and their crown pairs as a group.
   var treeLine=GameObject.Find("RC05 Natural forest");
   var crowns=GameObject.Find("Ribeira 156");
   DrainBanks(GameObject.Find("RC117 Deep Amazon")?.transform,crowns?crowns.transform:null,owned);
   // The old spur deformation stopped two planks short of the landing.
   // Align just those vertices with the same incline as the rest of the approach.
   var deck=crowns?crowns.transform.Find("Estiva156"):null;
   if(deck&&deck.TryGetComponent<MeshFilter>(out var filter)&&filter.sharedMesh&&filter.sharedMesh.isReadable){
    var vertices=filter.sharedMesh.vertices;
    int changed=0;
    for(int i=0;i<vertices.Length;i++){
     var p=vertices[i];
     if(Mathf.Abs(Mathf.Abs(p.x+43.5f)-1.02f)>.001f||p.z< -26.2f||p.z> -25.81f||p.y>.07f)continue;
     vertices[i].y+=-.442f+.5f*Mathf.Clamp01((p.z+30.63f)/4.6f);
     changed++;
    }
    if(changed>0){
     var spur=Instantiate(filter.sharedMesh);owned.Add(spur);
     spur.vertices=vertices;spur.RecalculateNormals();spur.RecalculateBounds();
     filter.sharedMesh=spur;
    }
   }
   if(treeLine)foreach(Transform t in treeLine.transform){
    if(!t.name.StartsWith("Tree ")||!t.gameObject.activeSelf)continue;
    var p=t.position;
    if(p.x<24||p.x>55||Mathf.Abs(p.z)>2.33f)continue;
    float side=p.z>0?1:-1;
    var move=new Vector3(0,0,side*(3.135f+.67f*Mathf.Sin(p.x*2f))-p.z);
    if(crowns)foreach(Transform top in crowns.transform){
     if(top.name!="Copa de várzea"&&top.name!="Bifurcação")continue;
     var d=top.position-p;if(d.x*d.x+d.z*d.z<.17f)top.position+=move;
    }
    t.position+=move;
   }
   AlignVerge(ground);
   Physics.SyncTransforms();
  }
 }
}
